"use client";

import { useQuery } from "@tanstack/react-query";
import { useState } from "react";
import { api } from "@/lib/api";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { LoadingPage } from "@/components/ui/loading";
import { formatDate } from "@/lib/utils";
import { Image, Calendar, ChevronLeft, ChevronRight, ExternalLink, X } from "lucide-react";
import type { AstronomyPicture } from "@/types";

export default function GalleryPage() {
  const [selectedImage, setSelectedImage] = useState<AstronomyPicture | null>(null);
  const [page, setPage] = useState(1);

  const { data: todaysPicture, isLoading: loadingToday } = useQuery({
    queryKey: ["apod-today"],
    queryFn: () => api.getTodaysPicture(),
  });

  const { data: history, isLoading: loadingHistory } = useQuery({
    queryKey: ["apod-history", page],
    queryFn: () => api.getPictureHistory(page, 9),
  });

  if (loadingToday && loadingHistory) return <LoadingPage />;

  return (
    <div className="space-y-8">
      {/* Header */}
      <div className="text-center space-y-2">
        <h1 className="text-3xl md:text-4xl font-bold bg-gradient-to-r from-cosmic-400 to-nebula-400 bg-clip-text text-transparent flex items-center justify-center gap-3">
          <Image className="w-10 h-10 text-nebula-400" />
          Galeria Astronômica
        </h1>
        <p className="text-gray-400">
          Astronomy Picture of the Day - NASA
        </p>
      </div>

      {/* Today's Picture - Featured */}
      {todaysPicture && (
        <Card className="glow-cosmic overflow-hidden">
          <CardHeader className="flex flex-row items-center gap-2">
            <Calendar className="w-5 h-5 text-cosmic-400" />
            <CardTitle>Imagem do Dia</CardTitle>
            <Badge variant="cosmic" className="ml-auto">Hoje</Badge>
          </CardHeader>
          <CardContent>
            <div className="grid lg:grid-cols-2 gap-6">
              <div
                className="relative aspect-video rounded-lg overflow-hidden cursor-pointer group"
                onClick={() => setSelectedImage(todaysPicture)}
              >
                {todaysPicture.mediaType === "image" ? (
                  <img
                    src={todaysPicture.url}
                    alt={todaysPicture.title}
                    className="object-cover w-full h-full group-hover:scale-105 transition-transform duration-500"
                  />
                ) : (
                  <iframe
                    src={todaysPicture.url}
                    className="w-full h-full"
                    allowFullScreen
                  />
                )}
                <div className="absolute inset-0 bg-gradient-to-t from-black/60 to-transparent opacity-0 group-hover:opacity-100 transition-opacity" />
              </div>
              <div className="space-y-4">
                <h2 className="text-2xl font-bold">{todaysPicture.title}</h2>
                <p className="text-sm text-gray-400 flex items-center gap-2">
                  <Calendar className="w-4 h-4" />
                  {formatDate(todaysPicture.date)}
                </p>
                <p className="text-gray-300 leading-relaxed">
                  {todaysPicture.explanation}
                </p>
                {todaysPicture.copyright && (
                  <p className="text-sm text-gray-500">
                    © {todaysPicture.copyright}
                  </p>
                )}
                {todaysPicture.hdUrl && (
                  <a
                    href={todaysPicture.hdUrl}
                    target="_blank"
                    rel="noopener noreferrer"
                    className="inline-flex items-center gap-2 text-cosmic-400 hover:text-cosmic-300 transition-colors"
                  >
                    <ExternalLink className="w-4 h-4" />
                    Ver em alta resolução
                  </a>
                )}
              </div>
            </div>
          </CardContent>
        </Card>
      )}

      {/* History Grid */}
      <div>
        <h2 className="text-xl font-bold mb-4">Arquivo de Imagens</h2>

        {loadingHistory ? (
          <LoadingPage />
        ) : history?.items && history.items.length > 0 ? (
          <>
            <div className="grid sm:grid-cols-2 lg:grid-cols-3 gap-4">
              {history.items.map((picture) => (
                <Card
                  key={picture.id}
                  className="card-hover cursor-pointer overflow-hidden"
                  onClick={() => setSelectedImage(picture)}
                >
                  <div className="relative aspect-video">
                    {picture.mediaType === "image" ? (
                      <img
                        src={picture.url}
                        alt={picture.title}
                        className="object-cover w-full h-full"
                      />
                    ) : (
                      <div className="w-full h-full bg-space-700 flex items-center justify-center">
                        <Image className="w-8 h-8 text-gray-500" />
                      </div>
                    )}
                  </div>
                  <CardContent className="pt-4">
                    <h3 className="font-semibold line-clamp-1">{picture.title}</h3>
                    <p className="text-sm text-gray-400">{formatDate(picture.date)}</p>
                  </CardContent>
                </Card>
              ))}
            </div>

            {/* Pagination */}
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
                Página {page} de {history?.totalPages || 1}
              </span>
              <Button
                variant="outline"
                size="sm"
                onClick={() => setPage((p) => p + 1)}
                disabled={!history || page >= history.totalPages}
              >
                Próxima
                <ChevronRight className="w-4 h-4 ml-1" />
              </Button>
            </div>
          </>
        ) : (
          <p className="text-center text-gray-400 py-8">
            Nenhuma imagem encontrada no histórico.
          </p>
        )}
      </div>

      {/* Image Modal */}
      {selectedImage && (
        <div
          className="fixed inset-0 z-50 bg-black/90 flex items-center justify-center p-4"
          onClick={() => setSelectedImage(null)}
        >
          <div
            className="relative max-w-5xl w-full max-h-[90vh] overflow-auto glass rounded-xl"
            onClick={(e) => e.stopPropagation()}
          >
            <button
              onClick={() => setSelectedImage(null)}
              className="absolute top-4 right-4 z-10 p-2 rounded-full bg-space-800/80 hover:bg-space-700 transition-colors"
            >
              <X className="w-5 h-5" />
            </button>

            <div className="p-6">
              {selectedImage.mediaType === "image" ? (
                <img
                  src={selectedImage.hdUrl || selectedImage.url}
                  alt={selectedImage.title}
                  className="w-full rounded-lg max-h-[60vh] object-contain"
                />
              ) : (
                <div className="aspect-video">
                  <iframe
                    src={selectedImage.url}
                    className="w-full h-full rounded-lg"
                    allowFullScreen
                  />
                </div>
              )}

              <div className="mt-6 space-y-4">
                <h2 className="text-2xl font-bold">{selectedImage.title}</h2>
                <p className="text-sm text-gray-400">{formatDate(selectedImage.date)}</p>
                <p className="text-gray-300 leading-relaxed">{selectedImage.explanation}</p>
                {selectedImage.copyright && (
                  <p className="text-sm text-gray-500">© {selectedImage.copyright}</p>
                )}
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
