"use client";

import { useEffect, useRef } from "react";
import type { IssPosition } from "@/types";
import { isValidIssPosition, formatIssTimestamp } from "@/utils/iss";

interface IssPositionConsoleProps {
  positions: IssPosition[];
}

export function IssPositionConsole({ positions }: IssPositionConsoleProps) {
  const containerRef = useRef<HTMLDivElement>(null);

  // Auto-scroll para a última posição
  useEffect(() => {
    if (containerRef.current) {
      containerRef.current.scrollTop = containerRef.current.scrollHeight;
    }
  }, [positions]);

  return (
    <div
      ref={containerRef}
      className="bg-space-900 rounded-lg p-4 font-mono text-xs h-64 overflow-y-auto border border-space-700"
    >
      {positions.length === 0 ? (
        <p className="text-gray-500">Aguardando dados...</p>
      ) : (
        <div className="space-y-1">
          {positions.filter(isValidIssPosition).map((position, index) => (
            <div
              key={`${position.timestamp}-${index}`}
              className="text-gray-300 hover:bg-space-800 px-2 py-1 rounded transition-colors"
            >
              <span className="text-cosmic-400">
                [
                {formatIssTimestamp(position.timestamp, {
                  includeSeconds: true,
                })}
                ]
              </span>{" "}
              <span className="text-success-400">LAT:</span>{" "}
              <span className="text-white">
                {position.latitude.toFixed(4)}°
              </span>{" "}
              <span className="text-nebula-400">LON:</span>{" "}
              <span className="text-white">
                {position.longitude.toFixed(4)}°
              </span>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
