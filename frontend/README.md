# Space Weather Monitor - Frontend

Interface web para monitoramento de clima espacial, desenvolvida com React 19 e Next.js 15.

## Stack Tecnológica

| Tecnologia | Versão | Descrição |
|------------|--------|-----------|
| React | 19.0.0 | Biblioteca UI |
| Next.js | 15.1.4 | Framework React |
| TypeScript | 5.7+ | Tipagem estática |
| Tailwind CSS | 4.0 | Estilização |
| TanStack Query | 5.x | Data fetching e cache |
| Zustand | 5.x | Gerenciamento de estado |
| Lucide React | - | Ícones |

## Estrutura do Projeto

```
frontend/
├── src/
│   ├── app/                    # App Router (Next.js 15)
│   │   ├── layout.tsx          # Layout principal
│   │   ├── page.tsx            # Dashboard
│   │   ├── asteroids/          # Página de asteroides
│   │   ├── gallery/            # Galeria APOD
│   │   ├── iss/                # ISS Tracker
│   │   ├── weather/            # Clima espacial
│   │   ├── login/              # Login
│   │   └── register/           # Registro
│   │
│   ├── components/
│   │   ├── layout/             # Navbar, Starfield
│   │   ├── providers/          # React Query Provider
│   │   └── ui/                 # Componentes reutilizáveis
│   │
│   ├── lib/
│   │   ├── api.ts              # Cliente da API
│   │   ├── auth.ts             # Store de autenticação (Zustand)
│   │   └── utils.ts            # Funções utilitárias
│   │
│   └── types/
│       └── index.ts            # TypeScript interfaces
│
├── public/                     # Arquivos estáticos
├── Dockerfile
├── package.json
├── next.config.ts
├── postcss.config.mjs
└── tsconfig.json
```

## Features

- **Dashboard**: Visão geral com dados da ISS, APOD, asteroides e clima espacial
- **ISS Tracker**: Posição da Estação Espacial em tempo real
- **Galeria**: Imagens astronômicas do dia (APOD da NASA)
- **Asteroides**: Lista de asteroides próximos com filtros
- **Clima Espacial**: Erupções solares e CMEs
- **Autenticação**: Login e registro com JWT

## Design

- Tema escuro espacial com fundo de estrelas animadas
- Efeitos de vidro (glassmorphism)
- Paleta de cores: indigo, roxo, azul
- Totalmente responsivo (mobile-first)

## Desenvolvimento Local

### Pré-requisitos

- Node.js 20+
- npm ou yarn
- API backend rodando

### Instalação

```bash
# Instalar dependências
npm install

# Criar arquivo de ambiente
echo "NEXT_PUBLIC_API_URL=http://localhost:8080" > .env.local

# Iniciar servidor de desenvolvimento
npm run dev

# Acesse http://localhost:3000
```

### Scripts Disponíveis

```bash
npm run dev      # Desenvolvimento (com Turbopack)
npm run build    # Build de produção
npm run start    # Iniciar servidor de produção
npm run lint     # Verificar código
```

## Variáveis de Ambiente

| Variável | Descrição | Exemplo |
|----------|-----------|---------|
| `NEXT_PUBLIC_API_URL` | URL da API backend | `https://api.ngrok-free.dev` |

### Desenvolvimento
```env
NEXT_PUBLIC_API_URL=http://localhost:8080
```

### Produção
```env
NEXT_PUBLIC_API_URL=https://seu-dominio.ngrok-free.dev
```

## Componentes UI

### Button
```tsx
<Button variant="primary" size="md">Clique aqui</Button>
<Button variant="secondary" size="sm">Secundário</Button>
<Button variant="danger" disabled>Desabilitado</Button>
```

### Card
```tsx
<Card className="glow-cosmic">
  <CardHeader>
    <CardTitle>Título</CardTitle>
  </CardHeader>
  <CardContent>
    Conteúdo do card
  </CardContent>
</Card>
```

### Badge
```tsx
<Badge variant="success">Ativo</Badge>
<Badge variant="danger">Perigoso</Badge>
<Badge variant="warning">Alerta</Badge>
```

### Input
```tsx
<Input
  type="email"
  placeholder="seu@email.com"
  className="pl-10"
/>
```

## API Client

O cliente da API está em `src/lib/api.ts`:

```typescript
import { api } from "@/lib/api";

// Dashboard
const dashboard = await api.getDashboard();

// Asteroides
const asteroids = await api.getAsteroids(startDate, endDate);

// ISS
const position = await api.getIssPosition();

// Autenticação
const auth = await api.login({ email, password });
```

## Estado (Zustand)

```typescript
import { useAuthStore } from "@/lib/auth";

// No componente
const { isAuthenticated, user, setAuth, logout } = useAuthStore();
```

## Docker

### Build
```bash
docker build -t spacemonitor-frontend:latest \
  --build-arg NEXT_PUBLIC_API_URL=https://api.example.com .
```

### Executar
```bash
docker run -p 3000:3000 spacemonitor-frontend:latest
```

## Deploy com Docker Compose

O frontend é deployado junto com o backend via docker-compose:

```bash
cd ../deploy
docker-compose -f docker-compose.prod.yml up -d --build frontend
```

## Estrutura de Páginas

| Rota | Página | Descrição |
|------|--------|-----------|
| `/` | Dashboard | Visão geral |
| `/iss` | ISS Tracker | Posição da ISS |
| `/gallery` | Galeria | Imagens APOD |
| `/asteroids` | Asteroides | Lista de NEOs |
| `/weather` | Clima Espacial | Flares e CMEs |
| `/login` | Login | Autenticação |
| `/register` | Registro | Criar conta |

## Performance

- **Turbopack**: Bundler otimizado para desenvolvimento
- **Standalone output**: Build otimizado para Docker
- **React Query**: Cache e revalidação automática
- **Code splitting**: Carregamento por rota

## Customização do Tema

As cores e estilos estão definidos em `src/app/globals.css`:

```css
/* Cores principais */
--cosmic-400: #818cf8;  /* Indigo */
--nebula-400: #c084fc;  /* Roxo */
--solar-400: #fbbf24;   /* Amarelo */

/* Efeito de vidro */
.glass {
  background: rgba(18, 18, 26, 0.8);
  backdrop-filter: blur(12px);
}
```
