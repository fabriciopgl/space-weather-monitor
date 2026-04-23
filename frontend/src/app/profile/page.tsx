"use client";

import { useState } from "react";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { useRouter } from "next/navigation";
import { api } from "@/lib/api";
import { useAuthStore } from "@/lib/auth";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Badge } from "@/components/ui/badge";
import { LoadingPage } from "@/components/ui/loading";
import {
  User,
  Mail,
  Calendar,
  MapPin,
  Plus,
  Trash2,
  LogOut,
  Shield,
} from "lucide-react";
import { formatDate } from "@/lib/utils";

export default function ProfilePage() {
  const router = useRouter();
  const { user, logout, isAuthenticated } = useAuthStore();
  const queryClient = useQueryClient();

  const [showAddLocation, setShowAddLocation] = useState(false);
  const [locationName, setLocationName] = useState("");
  const [latitude, setLatitude] = useState("");
  const [longitude, setLongitude] = useState("");
  const [altitude, setAltitude] = useState("");
  const [error, setError] = useState("");

  // Redirecionar se não autenticado
  if (typeof window !== "undefined" && !isAuthenticated) {
    router.push("/login");
    return null;
  }

  const { data: profile, isLoading: loadingProfile } = useQuery({
    queryKey: ["profile"],
    queryFn: () => api.getProfile(),
    enabled: isAuthenticated,
  });

  const { data: locations, isLoading: loadingLocations } = useQuery({
    queryKey: ["saved-locations"],
    queryFn: () => api.getSavedLocations(),
    enabled: isAuthenticated,
  });

  const addLocationMutation = useMutation({
    mutationFn: (data: {
      name: string;
      latitude: number;
      longitude: number;
      altitude?: number;
    }) => api.addSavedLocation(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["saved-locations"] });
      setShowAddLocation(false);
      setLocationName("");
      setLatitude("");
      setLongitude("");
      setAltitude("");
      setError("");
    },
    onError: (err) => {
      setError(err instanceof Error ? err.message : "Erro ao adicionar localização");
    },
  });

  const removeLocationMutation = useMutation({
    mutationFn: (id: string) => api.removeSavedLocation(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["saved-locations"] });
    },
  });

  const handleAddLocation = (e: React.FormEvent) => {
    e.preventDefault();
    setError("");

    const lat = parseFloat(latitude);
    const lon = parseFloat(longitude);
    const alt = altitude ? parseFloat(altitude) : undefined;

    if (isNaN(lat) || lat < -90 || lat > 90) {
      setError("Latitude inválida (deve estar entre -90 e 90)");
      return;
    }

    if (isNaN(lon) || lon < -180 || lon > 180) {
      setError("Longitude inválida (deve estar entre -180 e 180)");
      return;
    }

    if (altitude && isNaN(alt!)) {
      setError("Altitude inválida");
      return;
    }

    addLocationMutation.mutate({
      name: locationName,
      latitude: lat,
      longitude: lon,
      altitude: alt,
    });
  };

  const handleLogout = () => {
    logout();
    router.push("/");
  };

  if (loadingProfile) return <LoadingPage />;

  return (
    <div className="space-y-8 max-w-4xl mx-auto">
      {/* Header */}
      <div className="text-center space-y-2">
        <h1 className="text-3xl md:text-4xl font-bold bg-gradient-to-r from-cosmic-400 to-nebula-400 bg-clip-text text-transparent">
          Perfil do Usuário
        </h1>
        <p className="text-gray-400">
          Gerencie suas informações e localizações salvas
        </p>
      </div>

      {/* Security Badge */}
      <div className="flex justify-center">
        <Badge variant="success" className="flex items-center gap-2">
          <Shield className="w-4 h-4" />
          Sistema de Login Seguro com JWT
        </Badge>
      </div>

      {/* Profile Info */}
      {profile && (
        <Card className="glow-cosmic">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <User className="w-5 h-5 text-cosmic-400" />
              Informações da Conta
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="grid md:grid-cols-2 gap-4">
              <div>
                <div className="flex items-center gap-2 text-sm text-gray-400 mb-1">
                  <User className="w-4 h-4" />
                  Nome
                </div>
                <p className="text-lg font-medium">
                  {profile.displayName || "Não informado"}
                </p>
              </div>

              <div>
                <div className="flex items-center gap-2 text-sm text-gray-400 mb-1">
                  <Mail className="w-4 h-4" />
                  Email
                </div>
                <p className="text-lg font-mono">{profile.email}</p>
              </div>

              <div>
                <div className="flex items-center gap-2 text-sm text-gray-400 mb-1">
                  <Calendar className="w-4 h-4" />
                  Membro desde
                </div>
                <p className="text-lg">{formatDate(profile.createdAt)}</p>
              </div>

              <div>
                <div className="flex items-center gap-2 text-sm text-gray-400 mb-1">
                  <MapPin className="w-4 h-4" />
                  Localizações Salvas
                </div>
                <p className="text-lg font-bold text-cosmic-400">
                  {locations?.length || 0}
                </p>
              </div>
            </div>

            <div className="pt-4 border-t border-space-700">
              <Button
                onClick={handleLogout}
                variant="outline"
                className="w-full md:w-auto"
              >
                <LogOut className="w-4 h-4 mr-2" />
                Sair da Conta
              </Button>
            </div>
          </CardContent>
        </Card>
      )}

      {/* Saved Locations */}
      <Card>
        <CardHeader className="flex flex-row items-center justify-between">
          <CardTitle className="flex items-center gap-2">
            <MapPin className="w-5 h-5 text-nebula-400" />
            Localizações Salvas
          </CardTitle>
          <Button
            onClick={() => setShowAddLocation(!showAddLocation)}
            size="sm"
            variant={showAddLocation ? "outline" : "primary"}
          >
            <Plus className="w-4 h-4 mr-2" />
            {showAddLocation ? "Cancelar" : "Adicionar"}
          </Button>
        </CardHeader>
        <CardContent className="space-y-4">
          {/* Add Location Form */}
          {showAddLocation && (
            <form onSubmit={handleAddLocation} className="space-y-4 p-4 rounded-lg bg-space-800 border border-space-700">
              {error && (
                <div className="p-3 rounded-lg bg-danger-500/10 border border-danger-500/30 text-danger-400 text-sm">
                  {error}
                </div>
              )}

              <div>
                <label className="text-sm text-gray-400">Nome da Localização</label>
                <Input
                  value={locationName}
                  onChange={(e) => setLocationName(e.target.value)}
                  placeholder="Ex: Casa, Trabalho, Observatório..."
                  required
                />
              </div>

              <div className="grid md:grid-cols-2 gap-4">
                <div>
                  <label className="text-sm text-gray-400">Latitude</label>
                  <Input
                    type="number"
                    step="any"
                    value={latitude}
                    onChange={(e) => setLatitude(e.target.value)}
                    placeholder="-90 a 90"
                    required
                  />
                </div>

                <div>
                  <label className="text-sm text-gray-400">Longitude</label>
                  <Input
                    type="number"
                    step="any"
                    value={longitude}
                    onChange={(e) => setLongitude(e.target.value)}
                    placeholder="-180 a 180"
                    required
                  />
                </div>
              </div>

              <div>
                <label className="text-sm text-gray-400">Altitude (opcional)</label>
                <Input
                  type="number"
                  step="any"
                  value={altitude}
                  onChange={(e) => setAltitude(e.target.value)}
                  placeholder="Em metros"
                />
              </div>

              <Button type="submit" className="w-full" disabled={addLocationMutation.isPending}>
                {addLocationMutation.isPending ? "Salvando..." : "Salvar Localização"}
              </Button>
            </form>
          )}

          {/* Locations List */}
          {loadingLocations ? (
            <p className="text-gray-400 text-center py-4">Carregando...</p>
          ) : locations && locations.length > 0 ? (
            <div className="space-y-2">
              {locations.map((location) => (
                <div
                  key={location.id}
                  className="flex items-center justify-between p-4 rounded-lg bg-space-800 border border-space-700 hover:border-cosmic-500 transition-colors"
                >
                  <div className="flex-1">
                    <h4 className="font-semibold mb-1">{location.name}</h4>
                    <p className="text-sm text-gray-400 font-mono">
                      LAT: {location.latitude.toFixed(4)}° / LON:{" "}
                      {location.longitude.toFixed(4)}°
                      {location.altitude && ` / ALT: ${location.altitude}m`}
                    </p>
                  </div>
                  <Button
                    onClick={() => removeLocationMutation.mutate(location.id)}
                    variant="outline"
                    size="sm"
                    disabled={removeLocationMutation.isPending}
                    className="text-danger-400 hover:text-danger-300"
                  >
                    <Trash2 className="w-4 h-4" />
                  </Button>
                </div>
              ))}
            </div>
          ) : (
            <div className="text-center py-8">
              <MapPin className="w-12 h-12 text-gray-600 mx-auto mb-2" />
              <p className="text-gray-400">Nenhuma localização salva</p>
              <p className="text-sm text-gray-500 mt-1">
                Adicione suas localizações favoritas para rastrear passagens da ISS
              </p>
            </div>
          )}
        </CardContent>
      </Card>

      {/* Security Info */}
      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <Shield className="w-5 h-5 text-success-400" />
            Segurança
          </CardTitle>
        </CardHeader>
        <CardContent>
          <div className="space-y-3 text-sm">
            <div className="flex items-start gap-3">
              <div className="w-2 h-2 rounded-full bg-success-400 mt-1.5" />
              <div>
                <p className="font-medium">Autenticação JWT</p>
                <p className="text-gray-400">
                  Tokens seguros com expiração automática
                </p>
              </div>
            </div>
            <div className="flex items-start gap-3">
              <div className="w-2 h-2 rounded-full bg-success-400 mt-1.5" />
              <div>
                <p className="font-medium">Senhas Criptografadas</p>
                <p className="text-gray-400">
                  Hash BCrypt com salt individual
                </p>
              </div>
            </div>
            <div className="flex items-start gap-3">
              <div className="w-2 h-2 rounded-full bg-success-400 mt-1.5" />
              <div>
                <p className="font-medium">Proteção HTTPS</p>
                <p className="text-gray-400">
                  Comunicação criptografada end-to-end
                </p>
              </div>
            </div>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
