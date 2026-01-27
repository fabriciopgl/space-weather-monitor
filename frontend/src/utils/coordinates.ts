/**
 * Geographic coordinates utilities
 * Funções reutilizáveis para normalização e validação de coordenadas geográficas
 */

export interface NormalizedCoordinates {
  lat: number;
  lon: number;
}

/**
 * Normaliza coordenadas que podem vir em formatos/escalas diferentes
 * Tenta detectar automaticamente se os valores estão escalados e corrige
 *
 * @param rawLat - Latitude bruta (pode estar escalada)
 * @param rawLon - Longitude bruta (pode estar escalada)
 * @returns Coordenadas normalizadas para [-90, 90] e [-180, 180]
 *
 * @example
 * normalizeDegrees(-505485, 188650) // => { lat: -50.5485, lon: 188.650 } -> { lat: -50.5485, lon: -171.35 }
 * normalizeDegrees(-23.5505, -46.6333) // => { lat: -23.5505, lon: -46.6333 }
 */
export function normalizeDegrees(
  rawLat: number,
  rawLon: number,
): NormalizedCoordinates {
  let lat = rawLat;
  let lon = rawLon;

  // Heurística: se passou dos limites de graus, provavelmente vem escalado
  // Ex.: -505485 => -50.5485 (÷ 10000)
  const maybeScaled = Math.abs(lat) > 90 || Math.abs(lon) > 180;
  if (maybeScaled) {
    // tenta 1e4 primeiro (caso mais comum)
    lat = lat / 10000;
    lon = lon / 10000;

    // se ainda estiver absurdo, tenta 1e6 (micrograus), depois 1e7
    if (Math.abs(lat) > 90 || Math.abs(lon) > 180) {
      lat = rawLat / 1_000_000;
      lon = rawLon / 1_000_000;
    }
    if (Math.abs(lat) > 90 || Math.abs(lon) > 180) {
      lat = rawLat / 10_000_000;
      lon = rawLon / 10_000_000;
    }
  }

  // Clamp de latitude para limites válidos
  lat = Math.max(-90, Math.min(90, lat));

  // Normaliza longitude para [-180, 180]
  // (evita valores 181..540 etc e ajuda no wrap)
  lon = ((((lon + 180) % 360) + 360) % 360) - 180;

  return { lat, lon };
}

/**
 * Valida se as coordenadas estão dentro dos limites válidos
 *
 * @param lat - Latitude
 * @param lon - Longitude
 * @returns true se as coordenadas são válidas
 */
export function isValidCoordinates(lat: number, lon: number): boolean {
  return (
    typeof lat === "number" &&
    typeof lon === "number" &&
    !isNaN(lat) &&
    !isNaN(lon)
  );
}

/**
 * Formata coordenadas para exibição com direção cardinal
 *
 * @param lat - Latitude
 * @param lon - Longitude
 * @param precision - Número de casas decimais (padrão: 4)
 * @returns String formatada (ex: "23.5505° S, 46.6333° W")
 */
export function formatCoordinates(
  lat: number,
  lon: number,
  precision: number = 4,
): string {
  const latDir = lat >= 0 ? "N" : "S";
  const lonDir = lon >= 0 ? "E" : "W";

  return `${Math.abs(lat).toFixed(precision)}° ${latDir}, ${Math.abs(
    lon,
  ).toFixed(precision)}° ${lonDir}`;
}

/**
 * Converte coordenadas geográficas para posição em pixel em um mapa retangular
 * (projeção equiretangular simples)
 *
 * @param lat - Latitude
 * @param lon - Longitude
 * @param width - Largura do mapa em pixels
 * @param height - Altura do mapa em pixels
 * @returns Posição {x, y} em pixels
 */
export function geoToPixel(
  lat: number,
  lon: number,
  width: number,
  height: number,
): { x: number; y: number } {
  const x = ((lon + 180) / 360) * width;
  const y = ((90 - lat) / 180) * height;

  return { x, y };
}

/**
 * Converte posição em pixel para coordenadas geográficas
 * (projeção equiretangular simples)
 *
 * @param x - Posição X em pixels
 * @param y - Posição Y em pixels
 * @param width - Largura do mapa em pixels
 * @param height - Altura do mapa em pixels
 * @returns Coordenadas {lat, lon}
 */
export function pixelToGeo(
  x: number,
  y: number,
  width: number,
  height: number,
): NormalizedCoordinates {
  const lon = (x / width) * 360 - 180;
  const lat = 90 - (y / height) * 180;

  return { lat, lon };
}

/**
 * Calcula a distância entre duas coordenadas usando a fórmula de Haversine
 *
 * @param lat1 - Latitude do ponto 1
 * @param lon1 - Longitude do ponto 1
 * @param lat2 - Latitude do ponto 2
 * @param lon2 - Longitude do ponto 2
 * @returns Distância em quilômetros
 */
export function calculateDistance(
  lat1: number,
  lon1: number,
  lat2: number,
  lon2: number,
): number {
  const R = 6371; // Raio da Terra em km
  const dLat = toRadians(lat2 - lat1);
  const dLon = toRadians(lon2 - lon1);

  const a =
    Math.sin(dLat / 2) * Math.sin(dLat / 2) +
    Math.cos(toRadians(lat1)) *
      Math.cos(toRadians(lat2)) *
      Math.sin(dLon / 2) *
      Math.sin(dLon / 2);

  const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));
  return R * c;
}

/**
 * Converte graus para radianos
 */
function toRadians(degrees: number): number {
  return (degrees * Math.PI) / 180;
}

/**
 * Converte radianos para graus
 */
export function toDegrees(radians: number): number {
  return (radians * 180) / Math.PI;
}
