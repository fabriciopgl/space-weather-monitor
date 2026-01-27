"use client";

import { useEffect, useMemo, useRef } from "react";
import { Satellite } from "lucide-react";
import type { IssPosition } from "@/types";
import { feature } from "topojson-client";
import type { FeatureCollection, Geometry } from "geojson";
import land110m from "world-atlas/land-110m.json";
import { normalizeDegrees } from "@/utils/coordinates";

interface IssMapProps {
  position: IssPosition;
  trail?: IssPosition[];
}

function drawLand(
  ctx: CanvasRenderingContext2D,
  w: number,
  h: number,
  land: FeatureCollection<Geometry>,
) {
  // Estilo "moderno"
  ctx.save();
  ctx.fillStyle = "rgba(148, 163, 184, 0.07)"; // preenchimento suave
  ctx.strokeStyle = "rgba(148, 163, 184, 0.10)"; // contorno sutil
  ctx.lineWidth = 1;

  const toX = (lon: number) => ((lon + 180) / 360) * w;
  const toY = (lat: number) => ((90 - lat) / 180) * h;

  ctx.beginPath();

  // land.features são polígonos/multipolígonos em lon/lat
  for (const f of land.features) {
    const g = f.geometry;
    if (!g) continue;

    if (g.type === "Polygon") {
      for (const ring of g.coordinates) {
        for (let i = 0; i < ring.length; i++) {
          const [lon, lat] = ring[i];
          const x = toX(lon);
          const y = toY(lat);
          if (i === 0) ctx.moveTo(x, y);
          else ctx.lineTo(x, y);
        }
        ctx.closePath();
      }
    }

    if (g.type === "MultiPolygon") {
      for (const poly of g.coordinates) {
        for (const ring of poly) {
          for (let i = 0; i < ring.length; i++) {
            const [lon, lat] = ring[i];
            const x = toX(lon);
            const y = toY(lat);
            if (i === 0) ctx.moveTo(x, y);
            else ctx.lineTo(x, y);
          }
          ctx.closePath();
        }
      }
    }
  }

  ctx.fill();
  ctx.stroke();
  ctx.restore();
}

function isValidNumber(n: unknown): n is number {
  return typeof n === "number" && Number.isFinite(n);
}

export function IssMap({ position, trail = [] }: IssMapProps) {
  const canvasRef = useRef<HTMLCanvasElement>(null);
  const rafRef = useRef<number | null>(null);

  // refs com os dados mais recentes (pra animação não reiniciar a cada 2s)
  const positionRef = useRef<IssPosition | null>(null);
  const trailRef = useRef<IssPosition[]>([]);

  // normaliza dados vindos do backend (inclui o trail)
  const normalized = useMemo(() => {
    const safeTrail = (trail ?? [])
      .filter((p) => isValidNumber(p?.latitude) && isValidNumber(p?.longitude))
      .map((p) => {
        const { lat, lon } = normalizeDegrees(p.latitude, p.longitude);
        return { ...p, latitude: lat, longitude: lon };
      });

    const safePos =
      position &&
      isValidNumber(position.latitude) &&
      isValidNumber(position.longitude)
        ? (() => {
            const { lat, lon } = normalizeDegrees(
              position.latitude,
              position.longitude,
            );
            return { ...position, latitude: lat, longitude: lon };
          })()
        : null;

    return { safePos, safeTrail };
  }, [position, trail]);

  // mantém refs atualizados
  useEffect(() => {
    positionRef.current = normalized.safePos;
    trailRef.current = normalized.safeTrail;
  }, [normalized.safePos, normalized.safeTrail]);

  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas) return;

    const ctx = canvas.getContext("2d");
    if (!ctx) return;

    // Ajuste de DPR pra não ficar borrado e pra coordenadas baterem com o size real
    const resize = () => {
      const dpr = window.devicePixelRatio || 1;

      // size CSS real do canvas
      const rect = canvas.getBoundingClientRect();
      const cssW = Math.max(1, rect.width);
      const cssH = Math.max(1, rect.height);

      canvas.width = Math.round(cssW * dpr);
      canvas.height = Math.round(cssH * dpr);

      ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    };

    resize();
    window.addEventListener("resize", resize);

    const landGeo = feature(
      land110m as any,
      (land110m as any).objects.land,
    ) as unknown as FeatureCollection<Geometry>;

    let animationTime = 0;

    const toX = (lon: number, w: number) => ((lon + 180) / 360) * w;
    const toY = (lat: number, h: number) => ((90 - lat) / 180) * h;

    const draw = () => {
      animationTime += 0.02;

      // dimensões em CSS pixels (porque setTransform já cuida do DPR)
      const w = canvas.getBoundingClientRect().width;
      const h = canvas.getBoundingClientRect().height;

      ctx.clearRect(0, 0, w, h);

      drawLand(ctx, w, h, landGeo);

      // Grid
      ctx.strokeStyle = "rgba(96, 165, 250, 0.1)";
      ctx.lineWidth = 1;

      for (let lon = -180; lon <= 180; lon += 30) {
        const x = toX(lon, w);
        ctx.beginPath();
        ctx.moveTo(x, 0);
        ctx.lineTo(x, h);
        ctx.stroke();
      }

      for (let lat = -90; lat <= 90; lat += 30) {
        const y = toY(lat, h);
        ctx.beginPath();
        ctx.moveTo(0, y);
        ctx.lineTo(w, y);
        ctx.stroke();
      }

      // Equador + meridiano
      ctx.strokeStyle = "rgba(96, 165, 250, 0.2)";
      ctx.lineWidth = 2;

      const equatorY = toY(0, h);
      ctx.beginPath();
      ctx.moveTo(0, equatorY);
      ctx.lineTo(w, equatorY);
      ctx.stroke();

      const meridianX = toX(0, w);
      ctx.beginPath();
      ctx.moveTo(meridianX, 0);
      ctx.lineTo(meridianX, h);
      ctx.stroke();

      const pos = positionRef.current;
      const tr = trailRef.current;

      if (pos) {
        // TRAIL (com wrap)
        if (tr.length > 1) {
          for (let i = 1; i < tr.length; i++) {
            const a = tr[i - 1];
            const b = tr[i];

            const ax = toX(a.longitude, w);
            const ay = toY(a.latitude, h);
            const bx = toX(b.longitude, w);
            const by = toY(b.latitude, h);

            const alpha = (i / tr.length) * 0.5;
            ctx.strokeStyle = `rgba(139, 92, 246, ${alpha})`;
            ctx.lineWidth = 2;

            // Se cruzou a borda (wrap), desenha em 2 segmentos
            const dx = bx - ax;
            if (Math.abs(dx) <= w / 2) {
              ctx.beginPath();
              ctx.moveTo(ax, ay);
              ctx.lineTo(bx, by);
              ctx.stroke();
            } else {
              // vai pro lado mais curto
              if (dx > 0) {
                // saiu pela direita, entra pela esquerda
                ctx.beginPath();
                ctx.moveTo(ax, ay);
                ctx.lineTo(ax - w, ay + (by - ay)); // aproximação linear
                ctx.stroke();

                ctx.beginPath();
                ctx.moveTo(bx - w, by);
                ctx.lineTo(bx, by);
                ctx.stroke();
              } else {
                // saiu pela esquerda, entra pela direita
                ctx.beginPath();
                ctx.moveTo(ax, ay);
                ctx.lineTo(ax + w, ay + (by - ay));
                ctx.stroke();

                ctx.beginPath();
                ctx.moveTo(bx + w, by);
                ctx.lineTo(bx, by);
                ctx.stroke();
              }
            }

            if (i % 3 === 0) {
              const dotAlpha = (i / tr.length) * 0.4;
              ctx.fillStyle = `rgba(139, 92, 246, ${dotAlpha})`;
              ctx.beginPath();
              ctx.arc(bx, by, 2, 0, Math.PI * 2);
              ctx.fill();
            }
          }
        }

        // ISS position
        const x = toX(pos.longitude, w);
        const y = toY(pos.latitude, h);

        // Coverage pulse
        const coverageRadius = 40 + Math.sin(animationTime) * 5;
        const coverageGradient = ctx.createRadialGradient(
          x,
          y,
          0,
          x,
          y,
          coverageRadius,
        );
        coverageGradient.addColorStop(0, "rgba(96, 165, 250, 0)");
        coverageGradient.addColorStop(0.7, "rgba(96, 165, 250, 0.05)");
        coverageGradient.addColorStop(1, "rgba(96, 165, 250, 0.15)");
        ctx.fillStyle = coverageGradient;
        ctx.beginPath();
        ctx.arc(x, y, coverageRadius, 0, Math.PI * 2);
        ctx.fill();

        // Glow pulse
        const pulseSize = 25 + Math.sin(animationTime * 2) * 10;
        const glowGradient = ctx.createRadialGradient(x, y, 0, x, y, pulseSize);
        glowGradient.addColorStop(0, "rgba(96, 165, 250, 0.8)");
        glowGradient.addColorStop(0.4, "rgba(96, 165, 250, 0.4)");
        glowGradient.addColorStop(1, "rgba(96, 165, 250, 0)");
        ctx.fillStyle = glowGradient;
        ctx.fillRect(
          x - pulseSize,
          y - pulseSize,
          pulseSize * 2,
          pulseSize * 2,
        );

        // Ring
        const ringRadius = 15 + Math.sin(animationTime * 2 + 1) * 5;
        ctx.strokeStyle = `rgba(96, 165, 250, ${
          0.6 - Math.sin(animationTime * 2) * 0.3
        })`;
        ctx.lineWidth = 2;
        ctx.beginPath();
        ctx.arc(x, y, ringRadius, 0, Math.PI * 2);
        ctx.stroke();

        // Direction indicator
        if (tr.length > 1) {
          const last = tr[tr.length - 1];
          const prev = tr[tr.length - 2];

          const dx = last.longitude - prev.longitude;
          const dy = last.latitude - prev.latitude;
          const angle = Math.atan2(dy, dx);

          for (let i = 0; i < 3; i++) {
            const lineLength = 8 - i * 2;
            const lineDistance = 12 + i * 4;
            const lineAlpha = 0.4 - i * 0.15;

            ctx.strokeStyle = `rgba(96, 165, 250, ${lineAlpha})`;
            ctx.lineWidth = 2 - i * 0.5;
            ctx.beginPath();
            ctx.moveTo(
              x - Math.cos(angle) * lineDistance,
              y + Math.sin(angle) * lineDistance,
            );
            ctx.lineTo(
              x - Math.cos(angle) * (lineDistance + lineLength),
              y + Math.sin(angle) * (lineDistance + lineLength),
            );
            ctx.stroke();
          }
        }

        // Marker
        ctx.fillStyle = "#60a5fa";
        ctx.beginPath();
        ctx.arc(x, y, 7, 0, Math.PI * 2);
        ctx.fill();

        ctx.strokeStyle = "#ffffff";
        ctx.lineWidth = 2;
        ctx.beginPath();
        ctx.arc(x, y, 7, 0, Math.PI * 2);
        ctx.stroke();

        ctx.fillStyle = "#ffffff";
        ctx.beginPath();
        ctx.arc(x, y, 3, 0, Math.PI * 2);
        ctx.fill();
      } else {
        ctx.fillStyle = "rgba(96, 165, 250, 0.3)";
        ctx.font = "16px monospace";
        ctx.textAlign = "center";
        ctx.textBaseline = "middle";
        ctx.fillText("Aguardando dados da ISS...", w / 2, h / 2);
      }

      rafRef.current = requestAnimationFrame(draw);
    };

    rafRef.current = requestAnimationFrame(draw);

    return () => {
      window.removeEventListener("resize", resize);
      if (rafRef.current) cancelAnimationFrame(rafRef.current);
    };
  }, []);

  const posForUI = normalized.safePos;

  return (
    <div className="relative aspect-2/1 rounded-lg overflow-hidden bg-space-800 border border-space-700">
      <canvas ref={canvasRef} className="w-full h-full" />

      <div className="absolute bottom-2 left-2 right-2 flex justify-between text-xs text-gray-500">
        <span>-180° W</span>
        <span>180° E</span>
      </div>
      <div className="absolute top-2 bottom-2 right-2 flex flex-col justify-between text-xs text-gray-500">
        <span>90° N</span>
        <span>0°</span>
        <span>&nbsp;</span>
      </div>

      {posForUI ? (
        <div className="absolute top-2 left-2 bg-space-800/90 backdrop-blur-sm rounded-lg px-3 py-2 border border-space-600 shadow-lg">
          <div className="flex items-center gap-2 text-xs">
            <Satellite className="w-4 h-4 text-cosmic-400 animate-pulse" />
            <div>
              <span className="text-gray-400">Lat:</span>{" "}
              <span className="font-mono text-cosmic-400">
                {posForUI.latitude.toFixed(4)}°
              </span>{" "}
              <span className="text-gray-400">Lon:</span>{" "}
              <span className="font-mono text-cosmic-400">
                {posForUI.longitude.toFixed(4)}°
              </span>
            </div>
          </div>
        </div>
      ) : (
        <div className="absolute top-2 left-2 bg-space-800/90 backdrop-blur-sm rounded-lg px-3 py-2 border border-space-600 shadow-lg">
          <div className="flex items-center gap-2 text-xs text-gray-400">
            <Satellite className="w-4 h-4 animate-spin" />
            <span>Conectando ao WebSocket...</span>
          </div>
        </div>
      )}
    </div>
  );
}
