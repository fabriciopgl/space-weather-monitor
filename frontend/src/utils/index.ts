/**
 * Utilities barrel export
 * Exporta todas as funções utilitárias para fácil importação
 */

// Re-exportar todas as funções de coordinates
export {
  normalizeDegrees,
  isValidCoordinates,
  formatCoordinates,
  geoToPixel,
  pixelToGeo,
  calculateDistance,
  toDegrees,
  type NormalizedCoordinates,
} from "./coordinates";

// Re-exportar todas as funções de ISS
export {
  isValidIssPosition,
  normalizeIssPosition,
  calculateIssDirection,
  calculateIssSpeed,
  formatIssTimestamp,
  getTimeSinceUpdate,
  getIssTerrainType,
  getIssRegion,
  formatIssCoordinates,
} from "./iss";
