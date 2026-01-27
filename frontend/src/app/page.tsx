"use client";

import { useState, useEffect } from "react";
import { useQuery } from "@tanstack/react-query";
import { api } from "@/lib/api";
import { useIssPosition } from "@/hooks/useIssPosition";
import { IssPositionConsole } from "@/components/iss/IssPositionConsole";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { LoadingPage } from "@/components/ui/loading";
import {
  formatDistance,
  formatVelocity,
  formatDate,
  getFlareClass,
} from "@/lib/utils";
import {
  Satellite,
  Rocket,
  Sun,
  Image,
  AlertTriangle,
  MapPin,
  Zap,
} from "lucide-react";
import Link from "next/link";
import type { IssPosition } from "@/types";
import {
  isValidIssPosition,
  getIssRegion,
  normalizeIssPosition,
} from "@/utils/iss";

export default function DashboardPage() {
  const {
    data: dashboard,
    isLoading,
    error,
  } = useQuery({
    queryKey: ["dashboard"],
    queryFn: () => api.getDashboard(),
    refetchInterval: 60000, // Refresh every minute
  });

  // WebSocket para posição da ISS em tempo real
  const { position: issPosition, isConnected } = useIssPosition();
  const [issPositionHistory, setIssPositionHistory] = useState<IssPosition[]>(
    [],
  );
  const [issTelemetryCount, setIssTelemetryCount] = useState<number>(0);

  // Manter histórico das últimas 15 posições
  useEffect(() => {
    if (isValidIssPosition(issPosition)) {
      setIssTelemetryCount((prev) => prev + 1);
      setIssPositionHistory((prev) => {
        const newHistory = [...prev, issPosition];
        return newHistory.slice(-15); // Manter apenas as últimas 15
      });
    }
  }, [issPosition]);

  if (isLoading) return <LoadingPage />;

  if (error) {
    return (
      <div className="flex items-center justify-center min-h-[60vh]">
        <Card className="max-w-md">
          <CardContent className="pt-6 text-center">
            <AlertTriangle className="w-12 h-12 text-danger-500 mx-auto mb-4" />
            <h2 className="text-xl font-semibold mb-2">
              Erro ao carregar dados
            </h2>
            <p className="text-gray-400">Não foi possível conectar à API.</p>
          </CardContent>
        </Card>
      </div>
    );
  }

  return (
    <div className="space-y-8">
      {/* Header */}
      <div className="text-center space-y-2">
        <h1 className="text-3xl md:text-4xl font-bold bg-linear-to-r from-cosmic-400 to-nebula-400 bg-clip-text text-transparent">
          Space Monitor Dashboard
        </h1>
        <p className="text-gray-400">
          Acompanhe eventos espaciais em tempo real
        </p>
      </div>

      {/* Quick Stats */}
      <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
        <Link href="/iss">
          <Card className="card-hover cursor-pointer">
            <CardContent className="pt-6 text-center">
              <Satellite className="w-8 h-8 text-cosmic-400 mx-auto mb-2" />
              <p className="text-sm text-gray-400">ISS</p>
              <p className="font-semibold">Ao Vivo</p>
            </CardContent>
          </Card>
        </Link>

        <Link href="/asteroids">
          <Card className="card-hover cursor-pointer">
            <CardContent className="pt-6 text-center">
              <Rocket className="w-8 h-8 text-solar-400 mx-auto mb-2" />
              <p className="text-sm text-gray-400">Asteroides Próximos</p>
              <p className="font-semibold">
                {dashboard?.upcomingAsteroidsCount || 0}
              </p>
            </CardContent>
          </Card>
        </Link>

        <Link href="/asteroids">
          <Card className="card-hover cursor-pointer">
            <CardContent className="pt-6 text-center">
              <AlertTriangle className="w-8 h-8 text-danger-500 mx-auto mb-2" />
              <p className="text-sm text-gray-400">Potencialmente Perigosos</p>
              <p className="font-semibold">
                {dashboard?.hazardousAsteroidsCount || 0}
              </p>
            </CardContent>
          </Card>
        </Link>

        <Link href="/weather">
          <Card className="card-hover cursor-pointer">
            <CardContent className="pt-6 text-center">
              <Sun className="w-8 h-8 text-solar-500 mx-auto mb-2" />
              <p className="text-sm text-gray-400">Erupções Solares</p>
              <p className="font-semibold">
                {dashboard?.spaceWeather?.totalFlaresLast7Days || 0}
              </p>
            </CardContent>
          </Card>
        </Link>
      </div>

      {/* Main Grid */}
      <div className="grid lg:grid-cols-2 gap-6">
        {/* ISS Position - WebSocket Real-Time Console */}
        <Card className="glow-cosmic">
          <CardHeader className="flex flex-row items-center gap-2">
            <Satellite className="w-5 h-5 text-cosmic-400" />
            <CardTitle>Telemetria ISS em Tempo Real</CardTitle>
            <Badge
              variant={isConnected ? "success" : "default"}
              className={isConnected ? "ml-auto animate-pulse" : "ml-auto"}
            >
              {isConnected ? "🟢 WebSocket" : "⚫ Offline"}
            </Badge>
          </CardHeader>
          <CardContent className="space-y-4">
            {issPosition && (
              <div className="space-y-4 mb-4">
                <div className="grid grid-cols-2 gap-4">
                  <div>
                    <p className="text-sm text-gray-400">Posição Atual</p>
                    <p className="font-mono text-sm text-cosmic-400">
                      LAT: {issPosition.latitude.toFixed(4)}°
                    </p>
                    <p className="font-mono text-sm text-nebula-400">
                      LON: {issPosition.longitude.toFixed(4)}°
                    </p>
                  </div>
                  <div>
                    <p className="text-sm text-gray-400">Atualizações</p>
                    <p className="font-mono text-lg text-success-400">
                      {issTelemetryCount}
                    </p>
                    <p className="text-xs text-gray-500">posições recebidas</p>
                  </div>
                </div>
                <div>
                  <p className="text-sm text-gray-400">Região Atual</p>
                  <p className="text-sm font-semibold text-cosmic-400">
                    {getIssRegion(issPosition.latitude, issPosition.longitude)}
                  </p>
                </div>
              </div>
            )}

            <div>
              <p className="text-sm text-gray-400 mb-2">Console de Dados:</p>
              <IssPositionConsole positions={issPositionHistory} />
            </div>

            <Link
              href="/iss"
              className="block text-center text-sm text-cosmic-400 hover:text-cosmic-300 transition-colors"
            >
              Ver rastreador completo →
            </Link>
          </CardContent>
        </Card>

        {/* Today's Picture */}
        {dashboard?.todaysPicture && (
          <Card>
            <CardHeader className="flex flex-row items-center gap-2">
              <Image className="w-5 h-5 text-nebula-400" />
              <CardTitle>Imagem do Dia</CardTitle>
            </CardHeader>
            <CardContent>
              <div className="relative aspect-video rounded-lg overflow-hidden mb-4">
                {dashboard.todaysPicture.mediaType === "image" ? (
                  <img
                    src={dashboard.todaysPicture.url}
                    alt={dashboard.todaysPicture.title}
                    className="object-cover w-full h-full"
                  />
                ) : (
                  <iframe
                    src={dashboard.todaysPicture.url}
                    className="w-full h-full"
                    allowFullScreen
                  />
                )}
              </div>
              <h3 className="font-semibold mb-2">
                {dashboard.todaysPicture.title}
              </h3>
              <p className="text-sm text-gray-400 line-clamp-2">
                {dashboard.todaysPicture.explanation}
              </p>
              <Link
                href="/gallery"
                className="block text-center text-sm text-cosmic-400 hover:text-cosmic-300 transition-colors mt-4"
              >
                Ver galeria completa →
              </Link>
            </CardContent>
          </Card>
        )}
      </div>

      {/* Nearest Asteroid */}
      {dashboard?.nearestAsteroid && (
        <Card>
          <CardHeader className="flex flex-row items-center gap-2">
            <Rocket className="w-5 h-5 text-solar-400" />
            <CardTitle>Asteroide Mais Próximo</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="space-y-4">
              <div>
                <p className="text-sm text-gray-400">Nome</p>
                <p className="font-mono text-lg">
                  {dashboard.nearestAsteroid.name}
                </p>
              </div>
              <div className="grid grid-cols-2 gap-4">
                <div>
                  <p className="text-sm text-gray-400">Data de Aproximação</p>
                  <p className="font-medium">
                    {formatDate(
                      dashboard.nearestAsteroid.nextCloseApproachDate,
                    )}
                  </p>
                </div>
                <div>
                  <p className="text-sm text-gray-400">Distância</p>
                  <p className="font-medium">
                    {formatDistance(
                      dashboard.nearestAsteroid.nextCloseApproachDistanceKm,
                    )}
                  </p>
                </div>
                <div>
                  <p className="text-sm text-gray-400">Diâmetro Estimado</p>
                  <p className="font-medium">
                    {dashboard.nearestAsteroid.estimatedDiameterMinKm.toFixed(
                      2,
                    )}{" "}
                    -{" "}
                    {dashboard.nearestAsteroid.estimatedDiameterMaxKm.toFixed(
                      2,
                    )}{" "}
                    km
                  </p>
                </div>
                <div>
                  <p className="text-sm text-gray-400">Status</p>
                  {dashboard.nearestAsteroid.isPotentiallyHazardous ? (
                    <Badge variant="danger">Perigoso</Badge>
                  ) : (
                    <Badge variant="success">Seguro</Badge>
                  )}
                </div>
              </div>
            </div>
            <Link
              href="/asteroids"
              className="block text-center text-sm text-cosmic-400 hover:text-cosmic-300 transition-colors mt-4"
            >
              Ver todos asteroides →
            </Link>
          </CardContent>
        </Card>
      )}

      {/* Space Weather Summary */}
      {dashboard?.spaceWeather && (
        <Card>
          <CardHeader className="flex flex-row items-center gap-2">
            <Zap className="w-5 h-5 text-solar-500" />
            <CardTitle>Clima Espacial</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="grid sm:grid-cols-2 lg:grid-cols-3 gap-4">
              <div className="p-4 rounded-lg bg-space-700/50 border border-space-600">
                <p className="text-sm text-gray-400 mb-1">
                  Erupções Solares (7 dias)
                </p>
                <p className="text-3xl font-bold text-solar-400">
                  {dashboard.spaceWeather.totalFlaresLast7Days}
                </p>
              </div>
              <div className="p-4 rounded-lg bg-space-700/50 border border-space-600">
                <p className="text-sm text-gray-400 mb-1">CMEs (7 dias)</p>
                <p className="text-3xl font-bold text-nebula-400">
                  {dashboard.spaceWeather.totalCMEsLast7Days}
                </p>
              </div>
              {dashboard.spaceWeather.mostRecentFlareClass && (
                <div className="p-4 rounded-lg bg-space-700/50 border border-space-600">
                  <p className="text-sm text-gray-400 mb-1">Última Erupção</p>
                  <p className="text-3xl font-bold text-danger-400">
                    {dashboard.spaceWeather.mostRecentFlareClass}
                  </p>
                  {dashboard.spaceWeather.mostRecentFlareTime && (
                    <p className="text-xs text-gray-500 mt-1">
                      {formatDate(dashboard.spaceWeather.mostRecentFlareTime)}
                    </p>
                  )}
                </div>
              )}
            </div>
            <Link
              href="/weather"
              className="block text-center text-sm text-cosmic-400 hover:text-cosmic-300 transition-colors mt-4"
            >
              Ver clima espacial completo →
            </Link>
          </CardContent>
        </Card>
      )}

      {/* Footer */}
      <div className="text-center text-sm text-gray-500">
        <p>
          Dados fornecidos pela{" "}
          <a
            href="https://api.nasa.gov/"
            target="_blank"
            rel="noopener noreferrer"
            className="text-cosmic-400 hover:underline"
          >
            NASA API
          </a>
        </p>
      </div>
    </div>
  );
}
