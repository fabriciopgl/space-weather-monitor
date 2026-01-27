import { useEffect, useState, useRef, useCallback } from "react";
import * as signalR from "@microsoft/signalr";
import type { IssPosition } from "@/types";
import { normalizeIssPosition } from "@/utils";

const API_URL = process.env.NEXT_PUBLIC_API_URL || "http://localhost:8080";
const HUB_URL = `${API_URL}/hubs/iss`;

export function useIssPosition() {
  const [position, setPosition] = useState<IssPosition | null>(null);
  const [isConnected, setIsConnected] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const connectionRef = useRef<signalR.HubConnection | null>(null);
  const reconnectTimeoutRef = useRef<NodeJS.Timeout | null>(null);

  const connect = useCallback(async () => {
    try {
      // Limpar timeout anterior se existir
      if (reconnectTimeoutRef.current) {
        clearTimeout(reconnectTimeoutRef.current);
        reconnectTimeoutRef.current = null;
      }

      // Se já existe uma conexão, desconectar primeiro
      if (connectionRef.current) {
        await connectionRef.current.stop();
      }

      // Criar nova conexão
      const connection = new signalR.HubConnectionBuilder()
        .withUrl(HUB_URL, {
          headers: {
            "ngrok-skip-browser-warning": "true",
          },
          withCredentials: false,
        })
        .withAutomaticReconnect({
          nextRetryDelayInMilliseconds: (retryContext) => {
            // Estratégia de backoff exponencial
            if (retryContext.previousRetryCount === 0) return 0;
            if (retryContext.previousRetryCount === 1) return 2000;
            if (retryContext.previousRetryCount === 2) return 5000;
            if (retryContext.previousRetryCount === 3) return 10000;
            return 30000; // Máximo de 30 segundos
          },
        })
        .configureLogging(signalR.LogLevel.Error)
        .build();

      // Event handlers
      connection.on("ReceiveIssPosition", (newPosition: IssPosition) => {
        setPosition(normalizeIssPosition(newPosition));
        setError(null);
      });

      connection.onclose((error) => {
        setIsConnected(false);
        if (error) {
          setError("Conexão perdida. Tentando reconectar...");
        }
      });

      connection.onreconnecting(() => {
        setIsConnected(false);
        setError("Reconectando...");
      });

      connection.onreconnected(() => {
        setIsConnected(true);
        setError(null);
      });

      // Iniciar conexão
      await connection.start();
      connectionRef.current = connection;
      setIsConnected(true);
      setError(null);
    } catch (err) {
      setError("Erro ao conectar. Tentando novamente...");
      setIsConnected(false);

      // Tentar reconectar após 5 segundos
      reconnectTimeoutRef.current = setTimeout(() => {
        connect();
      }, 5000);
    }
  }, []);

  useEffect(() => {
    // Conectar ao montar o componente
    connect();

    // Cleanup ao desmontar
    return () => {
      if (reconnectTimeoutRef.current) {
        clearTimeout(reconnectTimeoutRef.current);
      }
      if (connectionRef.current) {
        connectionRef.current.stop();
      }
    };
  }, [connect]);

  return {
    position,
    isConnected,
    error,
    reconnect: connect,
  };
}
