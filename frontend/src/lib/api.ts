import type {
  AuthResponse,
  LoginRequest,
  RegisterRequest,
  IssPosition,
  IssPassPredictions,
  AstronomyPicture,
  PaginatedAstronomyPictures,
  AsteroidSummary,
  Asteroid,
  PaginatedAsteroids,
  SpaceWeatherSummary,
  SolarFlare,
  PaginatedSolarFlares,
  CoronalMassEjection,
  PaginatedCoronalMassEjections,
  DashboardSummary,
  UserProfile,
  SavedLocation,
} from "@/types";

const API_URL = process.env.NEXT_PUBLIC_API_URL || "http://localhost:8080";

class ApiClient {
  private baseUrl: string;

  constructor(baseUrl: string) {
    this.baseUrl = baseUrl;
  }

  private getToken(): string | null {
    if (typeof window === "undefined") return null;
    return localStorage.getItem("token");
  }

  private async request<T>(
    endpoint: string,
    options: RequestInit = {}
  ): Promise<T> {
    const token = this.getToken();
    const headers: HeadersInit = {
      "Content-Type": "application/json",
      // Header para pular a página de aviso do ngrok gratuito
      "ngrok-skip-browser-warning": "true",
      ...options.headers,
    };

    if (token) {
      (headers as Record<string, string>)["Authorization"] = `Bearer ${token}`;
    }

    const response = await fetch(`${this.baseUrl}${endpoint}`, {
      ...options,
      headers,
    });

    if (!response.ok) {
      const error = await response.json().catch(() => ({ error: "Request failed" }));
      throw new Error(error.error || `HTTP ${response.status}`);
    }

    // Handle empty responses
    const text = await response.text();
    return text ? JSON.parse(text) : (null as unknown as T);
  }

  // Auth
  async login(data: LoginRequest): Promise<AuthResponse> {
    return this.request<AuthResponse>("/api/auth/login", {
      method: "POST",
      body: JSON.stringify(data),
    });
  }

  async register(data: RegisterRequest): Promise<AuthResponse> {
    return this.request<AuthResponse>("/api/auth/register", {
      method: "POST",
      body: JSON.stringify(data),
    });
  }

  // User Profile
  async getProfile(): Promise<UserProfile> {
    return this.request<UserProfile>("/api/users/me");
  }

  async getSavedLocations(): Promise<SavedLocation[]> {
    return this.request<SavedLocation[]>("/api/users/me/locations");
  }

  async addSavedLocation(data: { name: string; latitude: number; longitude: number }): Promise<SavedLocation> {
    return this.request<SavedLocation>("/api/users/me/locations", {
      method: "POST",
      body: JSON.stringify(data),
    });
  }

  async removeSavedLocation(id: string): Promise<void> {
    return this.request<void>(`/api/users/me/locations/${id}`, {
      method: "DELETE",
    });
  }

  // ISS Tracker
  async getIssPosition(): Promise<IssPosition> {
    return this.request<IssPosition>("/api/iss/position");
  }

  async getIssPasses(latitude: number, longitude: number, altitude?: number): Promise<IssPassPredictions> {
    const params = new URLSearchParams({
      latitude: latitude.toString(),
      longitude: longitude.toString(),
    });
    if (altitude !== undefined) {
      params.append("altitude", altitude.toString());
    }
    return this.request<IssPassPredictions>(`/api/iss/passes?${params.toString()}`);
  }

  // Astronomy Gallery (APOD)
  async getTodaysPicture(): Promise<AstronomyPicture> {
    return this.request<AstronomyPicture>("/api/astronomy-gallery/today");
  }

  async getPictureByDate(date: string): Promise<AstronomyPicture> {
    return this.request<AstronomyPicture>(`/api/astronomy-gallery/${date}`);
  }

  async getPictureHistory(page: number = 1, pageSize: number = 10): Promise<PaginatedAstronomyPictures> {
    return this.request<PaginatedAstronomyPictures>(`/api/astronomy-gallery?page=${page}&pageSize=${pageSize}`);
  }

  // Asteroids
  async getUpcomingAsteroids(days: number = 7, page: number = 1, pageSize: number = 20): Promise<PaginatedAsteroids> {
    return this.request<PaginatedAsteroids>(`/api/asteroids?days=${days}&page=${page}&pageSize=${pageSize}`);
  }

  async getHazardousAsteroids(days: number = 7, page: number = 1, pageSize: number = 20): Promise<PaginatedAsteroids> {
    return this.request<PaginatedAsteroids>(`/api/asteroids/hazardous?days=${days}&page=${page}&pageSize=${pageSize}`);
  }

  async getAsteroidDetails(id: string): Promise<Asteroid> {
    return this.request<Asteroid>(`/api/asteroids/${id}`);
  }

  // Space Weather
  async getSpaceWeatherSummary(): Promise<SpaceWeatherSummary> {
    return this.request<SpaceWeatherSummary>("/api/space-weather/summary");
  }

  async getRecentFlares(days: number = 7, page: number = 1, pageSize: number = 20): Promise<PaginatedSolarFlares> {
    return this.request<PaginatedSolarFlares>(`/api/space-weather/flares?days=${days}&page=${page}&pageSize=${pageSize}`);
  }

  async getRecentCMEs(days: number = 30, page: number = 1, pageSize: number = 20): Promise<PaginatedCoronalMassEjections> {
    return this.request<PaginatedCoronalMassEjections>(`/api/space-weather/cme?days=${days}&page=${page}&pageSize=${pageSize}`);
  }

  // Dashboard
  async getDashboard(): Promise<DashboardSummary> {
    return this.request<DashboardSummary>("/api/dashboard");
  }
}

export const api = new ApiClient(API_URL);
