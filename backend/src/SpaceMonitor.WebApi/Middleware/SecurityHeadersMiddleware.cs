namespace SpaceMonitor.WebApi.Middleware;

/// <summary>
/// Middleware que adiciona headers de segurança em todas as respostas.
/// Protege contra XSS, clickjacking, sniffing de MIME type, etc.
/// </summary>
public class SecurityHeadersMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        // Previne clickjacking - ninguém pode embeddar a API em iframe
        context.Response.Headers.XFrameOptions = "DENY";

        // Previne MIME type sniffing
        context.Response.Headers.XContentTypeOptions = "nosniff";

        // Ativa proteção XSS do browser
        context.Response.Headers.XXSSProtection = "1; mode=block";

        // Controla quais recursos podem ser carregados
        context.Response.Headers.ContentSecurityPolicy = "default-src 'self'; frame-ancestors 'none'";

        // Controla informações enviadas no header Referer
        context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

        // Remove header que expõe tecnologia usada
        context.Response.Headers.Remove("X-Powered-By");
        context.Response.Headers.Remove("Server");

        // Permissões de features do browser
        context.Response.Headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()";

        await next(context);
    }
}
