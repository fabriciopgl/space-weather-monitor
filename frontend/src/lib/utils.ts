import { clsx, type ClassValue } from "clsx";
import { twMerge } from "tailwind-merge";

export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs));
}

export function formatNumber(num: number, decimals: number = 2): string {
  return num.toLocaleString("en-US", {
    minimumFractionDigits: decimals,
    maximumFractionDigits: decimals,
  });
}

export function formatDistance(km: number): string {
  if (km >= 1000000) {
    return `${formatNumber(km / 1000000, 2)} million km`;
  }
  return `${formatNumber(km, 0)} km`;
}

export function formatVelocity(kmh: number): string {
  return `${formatNumber(kmh, 0)} km/h`;
}

export function formatDate(dateString: string): string {
  return new Date(dateString).toLocaleDateString("en-US", {
    year: "numeric",
    month: "long",
    day: "numeric",
  });
}

export function formatDateTime(dateString: string): string {
  return new Date(dateString).toLocaleString("en-US", {
    year: "numeric",
    month: "short",
    day: "numeric",
    hour: "2-digit",
    minute: "2-digit",
  });
}

export function formatTime(dateString: string): string {
  return new Date(dateString).toLocaleTimeString("en-US", {
    hour: "2-digit",
    minute: "2-digit",
    second: "2-digit",
  });
}

export function getFlareClass(classType: string): {
  color: string;
  label: string;
  severity: "low" | "medium" | "high" | "extreme";
} {
  const type = classType.charAt(0).toUpperCase();
  switch (type) {
    case "X":
      return { color: "text-red-500", label: "Extreme", severity: "extreme" };
    case "M":
      return { color: "text-orange-500", label: "Major", severity: "high" };
    case "C":
      return { color: "text-yellow-500", label: "Moderate", severity: "medium" };
    default:
      return { color: "text-green-500", label: "Minor", severity: "low" };
  }
}
