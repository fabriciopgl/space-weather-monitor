using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace SpaceMonitor.WebApi.Middleware;

/// <summary>
/// Middleware de validação de requests para proteger contra ataques comuns.
/// - Bloqueia requests suspeitas (path traversal, SQL injection patterns)
/// - Limita tamanho do body
/// - Valida Content-Type
/// - Bloqueia User-Agents maliciosos conhecidos
/// </summary>
public class RequestValidationMiddleware(RequestDelegate next, ILogger<RequestValidationMiddleware> logger)
{
    private readonly ConcurrentDictionary<string, (int Count, DateTime FirstRequest)> _suspiciousIps = new();

    // Regex pré-compilados para patterns suspeitos
    private static readonly Regex[] SuspiciousPatterns =
    [
        new Regex(@"\.\./", RegexOptions.IgnoreCase | RegexOptions.Compiled),              // Path traversal
        new Regex(@"\.\.\\", RegexOptions.IgnoreCase | RegexOptions.Compiled),             // Path traversal Windows
        new Regex(@"<script", RegexOptions.IgnoreCase | RegexOptions.Compiled),            // XSS attempt
        new Regex(@"javascript:", RegexOptions.IgnoreCase | RegexOptions.Compiled),        // XSS attempt
        new Regex(@";\s*drop\s+", RegexOptions.IgnoreCase | RegexOptions.Compiled),        // SQL injection
        new Regex(@";\s*delete\s+", RegexOptions.IgnoreCase | RegexOptions.Compiled),      // SQL injection
        new Regex(@";\s*insert\s+", RegexOptions.IgnoreCase | RegexOptions.Compiled),      // SQL injection
        new Regex(@";\s*update\s+", RegexOptions.IgnoreCase | RegexOptions.Compiled),      // SQL injection
        new Regex(@"union\s+select", RegexOptions.IgnoreCase | RegexOptions.Compiled),     // SQL injection
        new Regex(@"exec\s*\(", RegexOptions.IgnoreCase | RegexOptions.Compiled),          // Command injection
        new Regex(@"cmd\.exe", RegexOptions.IgnoreCase | RegexOptions.Compiled),           // Command injection
        new Regex(@"/etc/passwd", RegexOptions.IgnoreCase | RegexOptions.Compiled),        // File access attempt
        new Regex(@"proc/self", RegexOptions.IgnoreCase | RegexOptions.Compiled),          // Linux proc access
        new Regex(@"\bor\b\s+1\s*=\s*1", RegexOptions.IgnoreCase | RegexOptions.Compiled), // SQL injection OR 1=1
        new Regex(@"'\s*or\s+'", RegexOptions.IgnoreCase | RegexOptions.Compiled),         // SQL injection ' or '
    ];

    // User-Agents de scanners/bots maliciosos conhecidos
    private static readonly string[] MaliciousUserAgents =
    [
        "sqlmap",
        "nikto",
        "nessus",
        "openvas",
        "nmap",
        "masscan",
        "zgrab",
        "gobuster",
        "dirbuster",
        "wpscan",
        "nuclei",
        "acunetix",
        "netsparker",
        "burpsuite",
    ];

    // Máximo de requests suspeitas antes de logar warning
    private const int SuspiciousThreshold = 5;

    public async Task InvokeAsync(HttpContext context)
    {
        var clientIp = GetClientIp(context);
        var path = context.Request.Path.Value ?? string.Empty;
        var queryString = context.Request.QueryString.Value ?? string.Empty;
        var userAgent = context.Request.Headers.UserAgent.ToString();

        // 1. Verificar User-Agent malicioso
        if (IsMaliciousUserAgent(userAgent))
        {
            logger.LogWarning(
                "Blocked request from malicious User-Agent. IP: {ClientIp}, UserAgent: {UserAgent}, Path: {Path}",
                clientIp, userAgent, path);

            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new { error = "Forbidden" });
            return;
        }

        // 2. Verificar patterns suspeitos na URL
        var fullUrl = path + queryString;
        if (ContainsSuspiciousPattern(fullUrl))
        {
            TrackSuspiciousIp(clientIp);
            logger.LogWarning(
                "Blocked suspicious request pattern. IP: {ClientIp}, URL: {Url}",
                clientIp, fullUrl);

            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new { error = "Invalid request" });
            return;
        }

        // 3. Limitar tamanho do body (5MB max)
        if (context.Request.ContentLength > 5 * 1024 * 1024)
        {
            logger.LogWarning(
                "Blocked oversized request. IP: {ClientIp}, Size: {Size}",
                clientIp, context.Request.ContentLength);

            context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
            await context.Response.WriteAsJsonAsync(new { error = "Request too large" });
            return;
        }

        // 4. Para POST/PUT/PATCH, validar Content-Type
        if (HttpMethods.IsPost(context.Request.Method) ||
            HttpMethods.IsPut(context.Request.Method) ||
            HttpMethods.IsPatch(context.Request.Method))
        {
            var contentType = context.Request.ContentType?.ToLowerInvariant() ?? string.Empty;

            // Permitir apenas JSON e form-data (ou requests sem body)
            if (!string.IsNullOrEmpty(context.Request.ContentType) &&
                !contentType.Contains("application/json") &&
                !contentType.Contains("multipart/form-data") &&
                !contentType.Contains("application/x-www-form-urlencoded"))
            {
                logger.LogWarning(
                    "Blocked invalid Content-Type. IP: {ClientIp}, ContentType: {ContentType}",
                    clientIp, contentType);

                context.Response.StatusCode = StatusCodes.Status415UnsupportedMediaType;
                await context.Response.WriteAsJsonAsync(new { error = "Unsupported content type" });
                return;
            }
        }

        await next(context);
    }

    private static string GetClientIp(HttpContext context)
    {
        // Tenta pegar o IP real (considerando proxy/ngrok)
        var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
        {
            return forwardedFor.Split(',')[0].Trim();
        }

        return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }

    private static bool IsMaliciousUserAgent(string userAgent)
    {
        if (string.IsNullOrEmpty(userAgent))
            return false;

        return MaliciousUserAgents.Any(ua =>
            userAgent.Contains(ua, StringComparison.OrdinalIgnoreCase));
    }

    private static bool ContainsSuspiciousPattern(string input)
    {
        if (string.IsNullOrEmpty(input))
            return false;

        return SuspiciousPatterns.Any(pattern => pattern.IsMatch(input));
    }

    private void TrackSuspiciousIp(string ip)
    {
        var now = DateTime.UtcNow;

        _suspiciousIps.AddOrUpdate(
            ip,
            _ => (1, now),
            (_, existing) =>
            {
                // Reset contador se passou mais de 1 hora
                if (now - existing.FirstRequest > TimeSpan.FromHours(1))
                {
                    return (1, now);
                }

                var newCount = existing.Count + 1;
                if (newCount >= SuspiciousThreshold)
                {
                    logger.LogError(
                        "IP {ClientIp} exceeded suspicious request threshold ({Count} requests)",
                        ip, newCount);
                }

                return (newCount, existing.FirstRequest);
            });
    }
}