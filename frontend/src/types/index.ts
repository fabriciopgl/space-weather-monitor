// Auth
export interface AuthResponse {
  accessToken: string;
  tokenType: string;
  expiresIn: number;
  user: UserProfile;
}

export interface UserProfile {
  id: string;
  email: string;
  displayName: string | null;
  createdAt: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  displayName?: string;
}

// ISS Tracker
export interface IssPosition {
  latitude: number;
  longitude: number;
  timestamp: string;
}

export interface IssPass {
  riseTime: string;
  durationSeconds: number;
}

export interface IssPassPredictions {
  latitude: number;
  longitude: number;
  passes: IssPass[];
}

// Astronomy Gallery (APOD)
export interface AstronomyPicture {
  id: string;
  date: string;
  title: string;
  explanation: string;
  url: string;
  hdUrl: string | null;
  mediaType: string;
  copyright: string | null;
}

export interface PaginatedAstronomyPictures {
  items: AstronomyPicture[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

// Asteroids
export interface Asteroid {
  id: string;
  neoReferenceId: string;
  name: string;
  estimatedDiameterMinKm: number;
  estimatedDiameterMaxKm: number;
  isPotentiallyHazardous: boolean;
  isSentryObject: boolean;
  nasaJplUrl: string;
  closeApproaches: CloseApproach[];
}

export interface CloseApproach {
  closeApproachDate: string;
  relativeVelocityKmPerHour: number;
  missDistanceKm: number;
  missDistanceLunar: number;
  orbitingBody: string;
}

export interface AsteroidSummary {
  id: string;
  neoReferenceId: string;
  name: string;
  estimatedDiameterMinKm: number;
  estimatedDiameterMaxKm: number;
  isPotentiallyHazardous: boolean;
  nextCloseApproachDate: string;
  nextCloseApproachDistanceKm: number;
}

// Paginated responses
export interface PaginatedAsteroids {
  items: AsteroidSummary[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

// Space Weather
export interface SolarFlare {
  id: string;
  flareId: string;
  beginTime: string;
  peakTime: string | null;
  endTime: string | null;
  classType: string;
  sourceLocation: string | null;
  note: string | null;
}

export interface CoronalMassEjection {
  id: string;
  activityId: string;
  startTime: string;
  sourceLocation: string | null;
  note: string | null;
  speed: number | null;
}

export interface SpaceWeatherSummary {
  totalFlaresLast7Days: number;
  totalCMEsLast7Days: number;
  mostRecentFlareClass: string | null;
  mostRecentFlareTime: string | null;
  mostRecentCMETime: string | null;
}

export interface PaginatedSolarFlares {
  items: SolarFlare[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface PaginatedCoronalMassEjections {
  items: CoronalMassEjection[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

// Dashboard
export interface DashboardSummary {
  todaysPicture: AstronomyPicture | null;
  upcomingAsteroidsCount: number;
  hazardousAsteroidsCount: number;
  nearestAsteroid: AsteroidSummary | null;
  currentIssPosition: IssPosition | null;
  spaceWeather: SpaceWeatherSummary;
}

// Saved Locations
export interface SavedLocation {
  id: string;
  name: string;
  latitude: number;
  longitude: number;
  altitude: number | null;
}

// API Response wrapper
export interface ApiError {
  error: string;
  details?: string[];
}
