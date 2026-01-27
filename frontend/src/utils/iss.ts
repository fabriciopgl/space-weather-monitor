/**
 * ISS (International Space Station) specific utilities
 * Funções reutilizáveis para trabalhar com dados da ISS
 */

import type { IssPosition } from "@/types";
import { isValidCoordinates, normalizeDegrees } from "./coordinates";

/**
 * Valida se uma posição ISS tem dados válidos
 * Type guard que faz narrowing do tipo para IssPosition
 *
 * @param position - Posição da ISS
 * @returns true se a posição é válida
 */
export function isValidIssPosition(
  position: IssPosition | null | undefined,
): position is IssPosition {
  if (!position) return false;

  return (
    isValidCoordinates(position.latitude, position.longitude) &&
    typeof position.timestamp === "string" &&
    position.timestamp.length > 0
  );
}

/**
 * Normaliza uma posição ISS que pode ter coordenadas em formato incorreto
 *
 * @param position - Posição da ISS (possivelmente com coordenadas escaladas)
 * @returns Posição com coordenadas normalizadas
 */
export function normalizeIssPosition(position: IssPosition): IssPosition {
  const normalized = normalizeDegrees(position.latitude, position.longitude);

  return {
    ...position,
    latitude: normalized.lat,
    longitude: normalized.lon,
  };
}

/**
 * Calcula a direção de movimento da ISS baseado em duas posições consecutivas
 *
 * @param currentPos - Posição atual
 * @param previousPos - Posição anterior
 * @returns Ângulo em radianos (0 = leste, π/2 = sul, π = oeste, 3π/2 = norte)
 */
export function calculateIssDirection(
  currentPos: IssPosition,
  previousPos: IssPosition,
): number {
  const dx = currentPos.longitude - previousPos.longitude;
  const dy = currentPos.latitude - previousPos.latitude;

  return Math.atan2(dy, dx);
}

/**
 * Calcula a velocidade aproximada da ISS baseado em duas posições
 *
 * @param currentPos - Posição atual
 * @param previousPos - Posição anterior
 * @param timeIntervalSeconds - Intervalo de tempo entre as posições em segundos
 * @returns Velocidade aproximada em km/h
 */
export function calculateIssSpeed(
  currentPos: IssPosition,
  previousPos: IssPosition,
  timeIntervalSeconds: number,
): number {
  // Estimativa simplificada: distância em graus * fator de conversão
  const dx = currentPos.longitude - previousPos.longitude;
  const dy = currentPos.latitude - previousPos.latitude;
  const distanceDegrees = Math.sqrt(dx * dx + dy * dy);

  // Conversão aproximada: 1 grau ≈ 111 km no equador
  const distanceKm = distanceDegrees * 111;
  const speedKmPerHour = (distanceKm / timeIntervalSeconds) * 3600;

  return speedKmPerHour;
}

/**
 * Formata o timestamp da posição ISS para exibição
 *
 * @param timestamp - Timestamp ISO string
 * @param options - Opções de formatação
 * @returns String formatada
 */
export function formatIssTimestamp(
  timestamp: string,
  options: {
    includeDate?: boolean;
    includeSeconds?: boolean;
    locale?: string;
  } = {},
): string {
  const {
    includeDate = false,
    includeSeconds = true,
    locale = "pt-BR",
  } = options;

  const date = new Date(timestamp);

  if (!includeDate) {
    return date.toLocaleTimeString(locale, {
      hour: "2-digit",
      minute: "2-digit",
      second: includeSeconds ? "2-digit" : undefined,
    });
  }

  return date.toLocaleString(locale, {
    dateStyle: "short",
    timeStyle: includeSeconds ? "medium" : "short",
  });
}

/**
 * Calcula há quanto tempo foi a última atualização
 *
 * @param timestamp - Timestamp ISO string
 * @returns String descritiva (ex: "há 5 segundos", "há 2 minutos")
 */
export function getTimeSinceUpdate(timestamp: string): string {
  const now = new Date();
  const then = new Date(timestamp);
  const diffMs = now.getTime() - then.getTime();
  const diffSeconds = Math.floor(diffMs / 1000);

  if (diffSeconds < 60) {
    return `há ${diffSeconds} segundo${diffSeconds !== 1 ? "s" : ""}`;
  }

  const diffMinutes = Math.floor(diffSeconds / 60);
  if (diffMinutes < 60) {
    return `há ${diffMinutes} minuto${diffMinutes !== 1 ? "s" : ""}`;
  }

  const diffHours = Math.floor(diffMinutes / 60);
  return `há ${diffHours} hora${diffHours !== 1 ? "s" : ""}`;
}

/**
 * Determina se a ISS está sobre terra ou mar (aproximação simplificada)
 * Baseado apenas em continentes principais
 *
 * @param lat - Latitude
 * @param lon - Longitude
 * @returns "terra" ou "mar"
 */
export function getIssTerrainType(lat: number, lon: number): "terra" | "mar" {
  // Aproximação muito simplificada - apenas para fins visuais
  // Continentes principais (retângulos aproximados)

  // América do Norte
  if (lat >= 15 && lat <= 72 && lon >= -168 && lon <= -52) return "terra";

  // América do Sul
  if (lat >= -56 && lat <= 12 && lon >= -82 && lon <= -34) return "terra";

  // Europa
  if (lat >= 36 && lat <= 71 && lon >= -10 && lon <= 40) return "terra";

  // África
  if (lat >= -35 && lat <= 37 && lon >= -18 && lon <= 52) return "terra";

  // Ásia
  if (lat >= -10 && lat <= 78 && lon >= 26 && lon <= 180) return "terra";

  // Oceania
  if (lat >= -47 && lat <= -10 && lon >= 113 && lon <= 179) return "terra";

  return "mar";
}

/**
 * Retorna informações sobre qual região/oceano a ISS está sobrevoando
 *
 * @param lat - Latitude
 * @param lon - Longitude
 * @returns Nome da região aproximada
 */
export function getIssRegion(lat: number, lon: number): string {
  const terrain = getIssTerrainType(lat, lon);

  if (terrain === "mar") {
    // Oceanos
    if (lon >= -180 && lon <= -70) return "Oceano Pacífico";
    if (lon >= -70 && lon <= 20) return "Oceano Atlântico";
    if (lon >= 20 && lon <= 147) return "Oceano Índico";
    return "Oceano";
  }

  // Continentes
  if (lat >= 15 && lat <= 72 && lon >= -168 && lon <= -52)
    return "América do Norte";
  if (lat >= -56 && lat <= 12 && lon >= -82 && lon <= -34)
    return "América do Sul";
  if (lat >= 36 && lat <= 71 && lon >= -10 && lon <= 40) return "Europa";
  if (lat >= -35 && lat <= 37 && lon >= -18 && lon <= 52) return "África";
  if (lat >= -10 && lat <= 78 && lon >= 26 && lon <= 180) return "Ásia";
  if (lat >= -47 && lat <= -10 && lon >= 113 && lon <= 179) return "Oceania";

  return "Região desconhecida";
}

/**
 * Formata coordenadas ISS para display compacto
 *
 * @param position - Posição da ISS
 * @returns String formatada (ex: "23.5°S, 46.6°W")
 */
export function formatIssCoordinates(position: IssPosition): string {
  const latDir = position.latitude >= 0 ? "N" : "S";
  const lonDir = position.longitude >= 0 ? "E" : "W";

  return `${Math.abs(position.latitude).toFixed(1)}°${latDir}, ${Math.abs(
    position.longitude,
  ).toFixed(1)}°${lonDir}`;
}
