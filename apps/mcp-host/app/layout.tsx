import type { Metadata } from 'next';
import './globals.css';

export const metadata: Metadata = {
  title: 'Jeeves MCP',
  description: 'Jeeves Agent skill catalog and read-only chair ops',
  icons: { icon: [{ url: '/favicon.ico', type: 'image/x-icon' }] },
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="en">
      <body>{children}</body>
    </html>
  );
}