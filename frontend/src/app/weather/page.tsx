"use client";

import { useQuery } from "@tanstack/react-query";
import { useState } from "react";
import { api } from "@/lib/api";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { LoadingPage } from "@/components/ui/loading";
import { formatDate, formatDateTime, getFlareClass } from "@/lib/utils";
import { Sun, Zap, Wind, MapPin, Clock, Activity, ChevronLeft, ChevronRight } from "lucide-react";

export default function WeatherPage() {
  const [flareDays, setFlareDays] = useState(30);
  const [flarePage, setFlarePage] = useState(1);
  const [cmeDays, setCmeDays] = useState(30);
  const [cmePage, setCmePage] = useState(1);
  const pageSize = 12;

  const { data: summary, isLoading: loadingSummary } = useQuery({
    queryKey: ["space-weather-summary"],
    queryFn: () => api.getSpaceWeatherSummary(),
  });

  const { data: flares, isLoading: loadingFlares } = useQuery({
    queryKey: ["solar-flares", flareDays, flarePage, pageSize],
    queryFn: () => api.getRecentFlares(flareDays, flarePage, pageSize),
  });

  const { data: cmes, isLoading: loadingCMEs } = useQuery({
    queryKey: ["cmes", cmeDays, cmePage, pageSize],
    queryFn: () => api.getRecentCMEs(cmeDays, cmePage, pageSize),
  });

  if (loadingSummary && loadingFlares && loadingCMEs) return <LoadingPage />;

  const flareStats = flares?.items?.reduce(
    (acc, flare) => {
      const type = flare.classType.charAt(0).toUpperCase();
      acc[type] = (acc[type] || 0) + 1;
      return acc;
    },
    {} as Record<string, number>
  );

  return (
    <div className="space-y-8">
      {/* Header */}
      <div className="text-center space-y-2">
        <h1 className="text-3xl md:text-4xl font-bold bg-gradient-to-r from-solar-400 to-solar-500 bg-clip-text text-transparent flex items-center justify-center gap-3">
          <Sun className="w-10 h-10 text-solar-400 animate-pulse-slow" />
          Clima Espacial
        </h1>
        <p className="text-gray-400">
          Monitoramento de atividade solar em tempo real
        </p>
      </div>

      {/* Stats */}
      <div className="grid sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <Card className="glow-solar">
          <CardContent className="pt-6 text-center">
            <Zap className="w-8 h-8 text-solar-400 mx-auto mb-2" />
            <p className="text-3xl font-bold">{flares?.totalCount || 0}</p>
            <p className="text-gray-400">Erupções Solares</p>
            <p className="text-sm text-gray-500">Últimos {flareDays} dias</p>
          </CardContent>
        </Card>
        <Card>
          <CardContent className="pt-6 text-center">
            <Wind className="w-8 h-8 text-nebula-400 mx-auto mb-2" />
            <p className="text-3xl font-bold">{cmes?.totalCount || 0}</p>
            <p className="text-gray-400">CMEs</p>
            <p className="text-sm text-gray-500">Ejeções de Massa Coronal</p>
          </CardContent>
        </Card>
        <Card className={`${(flareStats?.X || 0) > 0 ? "glow-danger" : ""}`}>
          <CardContent className="pt-6 text-center">
            <Activity className="w-8 h-8 text-red-400 mx-auto mb-2" />
            <p className="text-3xl font-bold text-red-400">{flareStats?.X || 0}</p>
            <p className="text-gray-400">Classe X</p>
            <p className="text-sm text-gray-500">Erupções extremas</p>
          </CardContent>
        </Card>
        <Card className={`${(flareStats?.M || 0) > 0 ? "border-orange-500/50 shadow-lg shadow-orange-500/20" : ""}`}>
          <CardContent className="pt-6 text-center">
            <Activity className="w-8 h-8 text-orange-400 mx-auto mb-2" />
            <p className="text-3xl font-bold text-orange-400">{flareStats?.M || 0}</p>
            <p className="text-gray-400">Classe M</p>
            <p className="text-sm text-gray-500">Erupções maiores</p>
          </CardContent>
        </Card>
      </div>

      {/* Solar Flares */}
      <Card>
        <CardHeader>
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-2">
              <Zap className="w-5 h-5 text-solar-400" />
              <CardTitle>Erupções Solares Recentes</CardTitle>
            </div>
            <span className="text-sm text-gray-400">
              {flares?.totalCount || 0} erupções encontradas
            </span>
          </div>
        </CardHeader>
        <CardContent>
          {loadingFlares ? (
            <LoadingPage />
          ) : flares?.items && flares.items.length > 0 ? (
            <>
              <div className="grid sm:grid-cols-2 lg:grid-cols-3 gap-4">
                {flares.items.map((flare) => {
                  const flareInfo = getFlareClass(flare.classType);
                  return (
                    <div
                      key={flare.id}
                      className="p-4 rounded-lg bg-space-700/50 border border-space-600 hover:border-space-500 transition-colors"
                    >
                      <div className="flex items-center justify-between mb-3">
                        <span className={`font-bold text-2xl ${flareInfo.color}`}>
                          {flare.classType}
                        </span>
                        <Badge
                          variant={
                            flareInfo.severity === "extreme"
                              ? "danger"
                              : flareInfo.severity === "high"
                              ? "warning"
                              : "default"
                          }
                        >
                          {flareInfo.label}
                        </Badge>
                      </div>
                      <div className="space-y-2 text-sm">
                        <p className="flex items-center gap-2 text-gray-400">
                          <Clock className="w-4 h-4" />
                          Início: {formatDateTime(flare.beginTime)}
                        </p>
                        {flare.peakTime && (
                          <p className="flex items-center gap-2 text-gray-400">
                            <Activity className="w-4 h-4" />
                            Pico: {formatDateTime(flare.peakTime)}
                          </p>
                        )}
                        {flare.sourceLocation && (
                          <p className="flex items-center gap-2 text-gray-500">
                            <MapPin className="w-4 h-4" />
                            {flare.sourceLocation}
                          </p>
                        )}
                      </div>
                    </div>
                  );
                })}
              </div>

              {/* Pagination for Flares */}
              {flares && flares.totalPages > 1 && (
                <div className="flex items-center justify-center gap-4 mt-6">
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setFlarePage((p) => Math.max(1, p - 1))}
                    disabled={flarePage === 1}
                  >
                    <ChevronLeft className="w-4 h-4 mr-1" />
                    Anterior
                  </Button>
                  <span className="text-gray-400">
                    Página {flarePage} de {flares.totalPages}
                  </span>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setFlarePage((p) => p + 1)}
                    disabled={flarePage >= flares.totalPages}
                  >
                    Próxima
                    <ChevronRight className="w-4 h-4 ml-1" />
                  </Button>
                </div>
              )}
            </>
          ) : (
            <p className="text-center text-gray-400 py-8">
              Nenhuma erupção solar registrada nos últimos {flareDays} dias.
            </p>
          )}
        </CardContent>
      </Card>

      {/* CMEs */}
      <Card>
        <CardHeader>
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-2">
              <Wind className="w-5 h-5 text-nebula-400" />
              <CardTitle>Ejeções de Massa Coronal (CMEs)</CardTitle>
            </div>
            <span className="text-sm text-gray-400">
              {cmes?.totalCount || 0} CMEs encontradas
            </span>
          </div>
        </CardHeader>
        <CardContent>
          {loadingCMEs ? (
            <LoadingPage />
          ) : cmes?.items && cmes.items.length > 0 ? (
            <>
              <div className="overflow-x-auto">
                <table className="w-full text-sm">
                  <thead>
                    <tr className="border-b border-space-700">
                      <th className="text-left py-3 px-2">Data</th>
                      <th className="text-left py-3 px-2">Velocidade</th>
                      <th className="text-left py-3 px-2">Localização</th>
                      <th className="text-left py-3 px-2">Observações</th>
                    </tr>
                  </thead>
                  <tbody>
                    {cmes.items.map((cme) => (
                      <tr key={cme.id} className="border-b border-space-700/50">
                        <td className="py-3 px-2">{formatDateTime(cme.startTime)}</td>
                        <td className="py-3 px-2">
                          {cme.speed ? `${cme.speed.toFixed(0)} km/s` : "N/A"}
                        </td>
                        <td className="py-3 px-2">{cme.sourceLocation || "N/A"}</td>
                        <td className="py-3 px-2 max-w-xs truncate text-gray-400">
                          {cme.note || "-"}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>

              {/* Pagination for CMEs */}
              {cmes && cmes.totalPages > 1 && (
                <div className="flex items-center justify-center gap-4 mt-6">
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setCmePage((p) => Math.max(1, p - 1))}
                    disabled={cmePage === 1}
                  >
                    <ChevronLeft className="w-4 h-4 mr-1" />
                    Anterior
                  </Button>
                  <span className="text-gray-400">
                    Página {cmePage} de {cmes.totalPages}
                  </span>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setCmePage((p) => p + 1)}
                    disabled={cmePage >= cmes.totalPages}
                  >
                    Próxima
                    <ChevronRight className="w-4 h-4 ml-1" />
                  </Button>
                </div>
              )}
            </>
          ) : (
            <p className="text-center text-gray-400 py-8">
              Nenhuma CME registrada nos últimos {cmeDays} dias.
            </p>
          )}
        </CardContent>
      </Card>

      {/* Info Cards */}
      <div className="grid md:grid-cols-2 gap-6">
        <Card>
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Zap className="w-5 h-5 text-solar-400" />
              Classificação de Erupções
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-3">
            <div className="flex items-center justify-between p-2 rounded bg-space-700/50">
              <span className="font-bold text-red-500">Classe X</span>
              <span className="text-gray-400 text-sm">Mais intensas - podem causar blecautes de rádio</span>
            </div>
            <div className="flex items-center justify-between p-2 rounded bg-space-700/50">
              <span className="font-bold text-orange-500">Classe M</span>
              <span className="text-gray-400 text-sm">Moderadas - afetam regiões polares</span>
            </div>
            <div className="flex items-center justify-between p-2 rounded bg-space-700/50">
              <span className="font-bold text-yellow-500">Classe C</span>
              <span className="text-gray-400 text-sm">Pequenas - pouco impacto na Terra</span>
            </div>
            <div className="flex items-center justify-between p-2 rounded bg-space-700/50">
              <span className="font-bold text-green-500">Classe B/A</span>
              <span className="text-gray-400 text-sm">Muito fracas - sem efeitos perceptíveis</span>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Wind className="w-5 h-5 text-nebula-400" />
              O que são CMEs?
            </CardTitle>
          </CardHeader>
          <CardContent className="text-gray-300 space-y-4">
            <p>
              <strong className="text-nebula-400">Ejeções de Massa Coronal (CMEs)</strong> são
              liberações massivas de plasma e campo magnético do Sol.
            </p>
            <ul className="list-disc list-inside space-y-2 text-gray-400 text-sm">
              <li>Podem viajar a milhões de km/h</li>
              <li>Levam de 1 a 3 dias para chegar à Terra</li>
              <li>Causam auroras boreais/austrais</li>
              <li>Podem afetar satélites e redes elétricas</li>
            </ul>
          </CardContent>
        </Card>
      </div>

    </div>
  );
}
