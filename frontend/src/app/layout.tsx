import type { Metadata } from "next";
import { Inter } from "next/font/google";
import "./globals.css";
import { Navbar } from "@/components/layout/navbar";
import { QueryProvider } from "@/components/providers/query-provider";

const inter = Inter({ subsets: ["latin"] });

export const metadata: Metadata = {
  title: "Space Monitor - Track Space Events",
  description: "Monitor ISS, asteroids, solar flares, and explore the cosmos",
};

export default function RootLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <html lang="pt-BR" className="dark" suppressHydrationWarning>
      <body
        className={`${inter.className} bg-space-900 text-gray-100 min-h-screen`}
      >
        <QueryProvider>
          {/* Starfield background */}
          <div className="starfield" aria-hidden="true" />

          <Navbar />

          <main className="pt-24 md:pt-20 pb-12 px-4 sm:px-6 lg:px-8 max-w-7xl mx-auto">
            {children}
          </main>
        </QueryProvider>
      </body>
    </html>
  );
}
