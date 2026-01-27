"use client";

import { useQuery } from "@tanstack/react-query";
import { useState } from "react";
import { api } from "@/lib/api";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { LoadingPage } from "@/components/ui/loading";
import { formatDate } from "@/lib/utils";
import {
  Rocket,
  AlertTriangle,
  Calendar,
  Filter,
  ChevronLeft,
  ChevronRight,
  Ruler,
  MapPin,
} from "lucide-react";
import type { AsteroidSummary } from "@/types";

type FilterType = "all" | "hazardous" | "safe";

export default function AsteroidsPage() {
  const [days, setDays] = useState(7);
  const [filter, setFilter] = useState<FilterType>("all");
  const [page, setPage] = useState(1);
  const pageSize = 12;

  // Buscar asteroids com base no filtro
  const shouldFetchUpcoming = filter === "all" || filter === "safe";
  const shouldFetchHazardous = filter === "all" || filter === "hazardous";

  const { data: upcomingData, isLoading: loadingUpcoming } = useQuery({
    queryKey: ["asteroids", days, page, pageSize],
    queryFn: () => api.getUpcomingAsteroids(days, page, pageSize),
    enabled: shouldFetchUpcoming,
  });

  const { data: hazardousData, isLoading: loadingHazardous } = useQuery({
    queryKey: ["hazardous-asteroids", days, page, pageSize],
    queryFn: () => api.getHazardousAsteroids(days, page, pageSize),
    enabled:
      (shouldFetchHazardous && filter === "hazardous") || shouldFetchUpcoming,
  });

  // Determinar qual dataset usar baseado no filtro
  const currentData = filter === "hazardous" ? hazardousData : upcomingData;
  const isLoading = filter === "hazardous" ? loadingHazardous : loadingUpcoming;

  // Filtrar asteroids por tipo de segurança quando filtro é "all" ou "safe"
  const displayedAsteroids = currentData?.items?.filter((a) => {
    if (filter === "safe") return !a.isPotentiallyHazardous;
    return true;
  });

  // Reset page quando mudar filtro ou dias
  const handleFilterChange = (newFilter: FilterType) => {
    setFilter(newFilter);
    setPage(1);
  };

  const handleDaysChange = (newDays: number) => {
    setDays(newDays);
    setPage(1);
  };

  if (isLoading && !currentData) return <LoadingPage />;

  // Calcular estatísticas
  const totalCount = upcomingData?.totalCount || 0;
  const hazardousCount =
    hazardousData?.items?.filter((a) => a.isPotentiallyHazardous).length || 0;
  const safeCount = totalCount - hazardousCount;

  return (
    <div className="space-y-8">
      {/* Header */}
      <div className="text-center space-y-2">
        <h1 className="text-3xl md:text-4xl font-bold bg-linear-to-r from-solar-400 to-danger-500 bg-clip-text text-transparent flex items-center justify-center gap-3">
          <Rocket className="w-10 h-10 text-solar-400" />
          Rastreador de Asteroides
        </h1>
        <p className="text-gray-400">
          Near Earth Objects - Objetos Próximos à Terra
        </p>
      </div>

      {/* Stats Cards */}
      <div className="grid sm:grid-cols-3 gap-4">
        <Card>
          <CardContent className="pt-6 text-center">
            <p className="text-4xl font-bold text-cosmic-400">{totalCount}</p>
            <p className="text-gray-400">Total de Asteroides</p>
            <p className="text-sm text-gray-500">Próximos {days} dias</p>
          </CardContent>
        </Card>
        <Card className={hazardousCount > 0 ? "glow-danger" : ""}>
          <CardContent className="pt-6 text-center">
            <p className="text-4xl font-bold text-danger-500">
              {hazardousCount}
            </p>
            <p className="text-gray-400">Potencialmente Perigosos</p>
            <p className="text-sm text-gray-500">PHAs monitorados</p>
          </CardContent>
        </Card>
        <Card>
          <CardContent className="pt-6 text-center">
            <p className="text-4xl font-bold text-success-500">{safeCount}</p>
            <p className="text-gray-400">Seguros</p>
            <p className="text-sm text-gray-500">Sem risco</p>
          </CardContent>
        </Card>
      </div>

      {/* Filters */}
      <Card>
        <CardContent className="pt-6">
          <div className="flex flex-wrap gap-4 items-center justify-between">
            {/* Time Range */}
            <div className="flex items-center gap-2">
              <Calendar className="w-4 h-4 text-gray-400" />
              <span className="text-sm text-gray-400">Período:</span>
              <div className="flex gap-1">
                {[7, 14, 30].map((d) => (
                  <Button
                    key={d}
                    size="sm"
                    variant={days === d ? "primary" : "outline"}
                    onClick={() => handleDaysChange(d)}
                  >
                    {d} dias
                  </Button>
                ))}
              </div>
            </div>

            {/* Filter */}
            <div className="flex items-center gap-2">
              <Filter className="w-4 h-4 text-gray-400" />
              <span className="text-sm text-gray-400">Filtrar:</span>
              <div className="flex gap-1">
                {[
                  { value: "all", label: "Todos" },
                  { value: "hazardous", label: "Perigosos" },
                  { value: "safe", label: "Seguros" },
                ].map((f) => (
                  <Button
                    key={f.value}
                    size="sm"
                    variant={filter === f.value ? "primary" : "outline"}
                    onClick={() => handleFilterChange(f.value as FilterType)}
                  >
                    {f.label}
                  </Button>
                ))}
              </div>
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Asteroids Grid */}
      <div>
        <div className="flex items-center justify-between mb-4">
          <h2 className="text-xl font-bold">
            {filter === "hazardous"
              ? "Asteroides Perigosos"
              : filter === "safe"
                ? "Asteroides Seguros"
                : "Todos os Asteroides"}
          </h2>
          <span className="text-sm text-gray-400">
            {currentData?.totalCount || 0} asteroides encontrados
          </span>
        </div>

        {isLoading ? (
          <LoadingPage />
        ) : displayedAsteroids && displayedAsteroids.length > 0 ? (
          <>
            <div className="grid sm:grid-cols-2 lg:grid-cols-3 gap-4">
              {displayedAsteroids.map((asteroid) => (
                <Card
                  key={asteroid.id}
                  className={`card-hover ${asteroid.isPotentiallyHazardous ? "border-danger-500/30" : ""}`}
                >
                  <CardHeader className="pb-3">
                    <div className="flex items-start justify-between gap-2">
                      <h3 className="font-mono text-sm font-semibold line-clamp-2 flex-1">
                        {asteroid.name}
                      </h3>
                      {asteroid.isPotentiallyHazardous ? (
                        <Badge
                          variant="danger"
                          className="flex items-center gap-1 shrink-0"
                        >
                          <AlertTriangle className="w-3 h-3" />
                          PHA
                        </Badge>
                      ) : (
                        <Badge variant="success" className="shrink-0">
                          Seguro
                        </Badge>
                      )}
                    </div>
                  </CardHeader>
                  <CardContent className="space-y-3">
                    {/* Aproximação */}
                    <div className="flex items-start gap-2">
                      <Calendar className="w-4 h-4 text-cosmic-400 mt-0.5 shrink-0" />
                      <div className="flex-1 min-w-0">
                        <p className="text-xs text-gray-500">
                          Próxima aproximação
                        </p>
                        <p className="text-sm font-semibold">
                          {formatDate(asteroid.nextCloseApproachDate)}
                        </p>
                      </div>
                    </div>

                    {/* Distância */}
                    <div className="flex items-start gap-2">
                      <MapPin className="w-4 h-4 text-nebula-400 mt-0.5 shrink-0" />
                      <div className="flex-1 min-w-0">
                        <p className="text-xs text-gray-500">
                          Distância mínima
                        </p>
                        <p className="text-sm font-semibold">
                          {(
                            asteroid.nextCloseApproachDistanceKm / 384400
                          ).toFixed(2)}{" "}
                          LD
                        </p>
                        <p className="text-xs text-gray-600">
                          {asteroid.nextCloseApproachDistanceKm.toLocaleString(
                            "pt-BR",
                            { maximumFractionDigits: 0 },
                          )}{" "}
                          km
                        </p>
                      </div>
                    </div>

                    {/* Tamanho */}
                    <div className="flex items-start gap-2">
                      <Ruler className="w-4 h-4 text-solar-400 mt-0.5 shrink-0" />
                      <div className="flex-1 min-w-0">
                        <p className="text-xs text-gray-500">
                          Diâmetro estimado
                        </p>
                        <p className="text-sm font-semibold">
                          {asteroid.estimatedDiameterMinKm.toFixed(2)} -{" "}
                          {asteroid.estimatedDiameterMaxKm.toFixed(2)} km
                        </p>
                      </div>
                    </div>
                  </CardContent>
                </Card>
              ))}
            </div>

            {/* Pagination */}
            {currentData && currentData.totalPages > 1 && (
              <div className="flex items-center justify-center gap-4 mt-6">
                <Button
                  variant="outline"
                  size="sm"
                  onClick={() => setPage((p) => Math.max(1, p - 1))}
                  disabled={page === 1}
                >
                  <ChevronLeft className="w-4 h-4 mr-1" />
                  Anterior
                </Button>
                <span className="text-gray-400">
                  Página {page} de {currentData.totalPages}
                </span>
                <Button
                  variant="outline"
                  size="sm"
                  onClick={() => setPage((p) => p + 1)}
                  disabled={page >= currentData.totalPages}
                >
                  Próxima
                  <ChevronRight className="w-4 h-4 ml-1" />
                </Button>
              </div>
            )}
          </>
        ) : (
          <p className="text-center text-gray-400 py-8">
            Nenhum asteroide encontrado com os filtros selecionados.
          </p>
        )}
      </div>

      {/* Info */}
      <Card>
        <CardHeader>
          <CardTitle>O que são PHAs?</CardTitle>
        </CardHeader>
        <CardContent className="text-gray-300 space-y-4">
          <p>
            <strong className="text-danger-400">
              PHAs (Potentially Hazardous Asteroids)
            </strong>{" "}
            são asteroides classificados como potencialmente perigosos quando:
          </p>
          <ul className="list-disc list-inside space-y-2 text-gray-400">
            <li>Possuem diâmetro maior que 140 metros</li>
            <li>
              Passam a menos de 7,5 milhões de km da Terra (cerca de 19,5
              distâncias lunares)
            </li>
          </ul>
          <p className="text-sm text-gray-500">
            A NASA monitora continuamente estes objetos através do programa NEO
            (Near Earth Objects).
          </p>
        </CardContent>
      </Card>
    </div>
  );
}
