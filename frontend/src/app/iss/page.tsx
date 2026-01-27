"use client";

import { useState, useEffect } from "react";
import { useIssPosition } from "@/hooks/useIssPosition";
import { IssMap } from "@/components/iss/IssMap";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { LoadingPage } from "@/components/ui/loading";
import { formatTime } from "@/lib/utils";
import { Satellite, Navigation, WifiOff, RefreshCw } from "lucide-react";
import { Button } from "@/components/ui/button";
import type { IssPosition } from "@/types";

export default function IssPage() {
  const { position, isConnected, error, reconnect } = useIssPosition();
  const [trail, setTrail] = useState<IssPosition[]>([]);

  // Manter histórico das últimas 50 posições para o trail
  useEffect(() => {
    if (position) {
      setTrail((prev) => {
        const newTrail = [...prev, position];
        // Manter apenas as últimas 50 posições
        return newTrail.slice(-50);
      });
    }
  }, [position]);

  // Mostrar loading apenas se não há posição e não há erro
  if (!position && !error) return <LoadingPage />;

  // Mostrar erro com opção de reconectar
  if (error && !position) {
    return (
      <div className="text-center py-12 space-y-4">
        <WifiOff className="w-16 h-16 text-danger-500 mx-auto" />
        <p className="text-danger-500">{error}</p>
        <Button onClick={reconnect} variant="outline">
          <RefreshCw className="w-4 h-4 mr-2" />
          Tentar Reconectar
        </Button>
      </div>
    );
  }

  return (
    <div className="space-y-8">
      {/* Header */}
      <div className="text-center space-y-2">
        <h1 className="text-3xl md:text-4xl font-bold bg-linear-to-r from-cosmic-400 to-nebula-400 bg-clip-text text-transparent flex items-center justify-center gap-3">
          <Satellite className="w-10 h-10 text-cosmic-400 animate-pulse-slow" />
          ISS Tracker
        </h1>
        <p className="text-gray-400">
          Rastreamento em tempo real da Estação Espacial Internacional
        </p>
        <div className="flex items-center justify-center gap-2">
          <Badge
            variant={isConnected ? "success" : error ? "danger" : "default"}
            className={isConnected ? "animate-pulse" : ""}
          >
            {isConnected
              ? "🟢 Conectado via WebSocket"
              : error
                ? "🔴 Desconectado"
                : "🟡 Conectando..."}
          </Badge>
        </div>
      </div>

      {/* Position Cards */}
      <div className="grid md:grid-cols-2 gap-4">
        <Card className="glow-cosmic">
          <CardContent className="pt-6">
            <div className="flex items-center gap-3 mb-2">
              <Navigation className="w-5 h-5 text-cosmic-400" />
              <span className="text-sm text-gray-400">Latitude</span>
            </div>
            <p className="text-3xl font-mono font-bold">
              {position?.latitude.toFixed(4)}°
            </p>
            <p className="text-sm text-gray-500 mt-1">
              {position && position.latitude > 0 ? "Norte" : "Sul"}
            </p>
          </CardContent>
        </Card>

        <Card className="glow-cosmic">
          <CardContent className="pt-6">
            <div className="flex items-center gap-3 mb-2">
              <Navigation className="w-5 h-5 text-cosmic-400 rotate-90" />
              <span className="text-sm text-gray-400">Longitude</span>
            </div>
            <p className="text-3xl font-mono font-bold">
              {position?.longitude.toFixed(4)}°
            </p>
            <p className="text-sm text-gray-500 mt-1">
              {position && position.longitude > 0 ? "Leste" : "Oeste"}
            </p>
          </CardContent>
        </Card>
      </div>

      {/* Map */}
      {position && (
        <Card>
          <CardHeader>
            <CardTitle>Mapa de Posição em Tempo Real</CardTitle>
          </CardHeader>
          <CardContent>
            <IssMap position={position} trail={trail} />
            <p className="text-sm text-gray-500 text-center mt-4">
              A ISS orbita a Terra aproximadamente 16 vezes por dia a uma
              velocidade de ~28.000 km/h. O rastro mostra as últimas 50
              posições.
            </p>
          </CardContent>
        </Card>
      )}

      {/* ISS Facts */}
      <Card>
        <CardHeader>
          <CardTitle>Sobre a ISS</CardTitle>
        </CardHeader>
        <CardContent>
          <div className="grid md:grid-cols-3 gap-6">
            <div className="text-center">
              <p className="text-4xl font-bold text-cosmic-400">420 km</p>
              <p className="text-gray-400">Altitude média</p>
            </div>
            <div className="text-center">
              <p className="text-4xl font-bold text-nebula-400">92 min</p>
              <p className="text-gray-400">Período orbital</p>
            </div>
            <div className="text-center">
              <p className="text-4xl font-bold text-solar-400">1998</p>
              <p className="text-gray-400">Ano de lançamento</p>
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Last Update */}
      {position?.timestamp && (
        <p className="text-center text-sm text-gray-500">
          Última atualização: {formatTime(position.timestamp)}
        </p>
      )}
    </div>
  );
}
