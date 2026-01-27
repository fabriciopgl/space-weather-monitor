import { cn } from "@/lib/utils";
import type { ReactNode } from "react";

interface BadgeProps {
  children: ReactNode;
  variant?: "default" | "success" | "warning" | "danger" | "cosmic";
  className?: string;
}

export function Badge({ children, variant = "default", className }: BadgeProps) {
  const variants = {
    default: "bg-space-600 text-gray-300",
    success: "bg-success-500/20 text-success-400 border border-success-500/30",
    warning: "bg-warning-500/20 text-warning-400 border border-warning-500/30",
    danger: "bg-danger-500/20 text-danger-400 border border-danger-500/30",
    cosmic: "bg-cosmic-500/20 text-cosmic-400 border border-cosmic-500/30",
  };

  return (
    <span
      className={cn(
        "inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium",
        variants[variant],
        className
      )}
    >
      {children}
    </span>
  );
}
