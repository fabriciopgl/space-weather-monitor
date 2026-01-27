# Space Weather Monitor

Aplicação fullstack para monitoramento de clima espacial, rastreamento de asteroides, posição da ISS e imagens astronômicas do dia.

## Estrutura do Projeto

```
space-weather-monitor/
├── backend/                    # API .NET 10
│   ├── src/
│   │   ├── SpaceMonitor.Core/
│   │   ├── SpaceMonitor.Application/
│   │   ├── SpaceMonitor.Infrastructure/
│   │   └── SpaceMonitor.WebApi/
│   ├── Dockerfile
│   └── SpaceMonitor.sln
│
├── frontend/                   # Web App React + Next.js
│   ├── src/
│   │   ├── app/
│   │   ├── components/
│   │   ├── lib/
│   │   └── types/
│   ├── Dockerfile
│   └── package.json
│
├── deploy/                     # Configurações de deploy
│   ├── docker-compose.prod.yml # Produção (com ngrok)
│   ├── docker-compose.dev.yml  # Desenvolvimento
│   ├── .env.prod.example       # Template de variáveis
│   └── README.md               # Instruções de deploy
│
└── README.md
```

## Stack Tecnológica

### Backend
| Tecnologia | Versão | Descrição |
|------------|--------|-----------|
| .NET | 10.0 | Runtime e SDK |
| ASP.NET Core | 10.0 | Framework web para APIs REST |
| Entity Framework Core | 10.0 | ORM para acesso a dados |
| PostgreSQL | 16 | Banco de dados relacional |
| Redis | 7 | Cache distribuído |
| SignalR | - | Comunicação real-time via WebSocket |
| MediatR | - | CQRS e Mediator Pattern |
| FluentValidation | - | Validação de requests |

### Frontend
| Tecnologia | Versão | Descrição |
|------------|--------|-----------|
| React | 19.0.0 | Biblioteca UI |
| Next.js | 15.1.4 | Framework React full-stack |
| TypeScript | 5.7+ | Tipagem estática |
| Tailwind CSS | 4.0 | Estilização utility-first |
| TanStack Query | 5.x | Data fetching e cache |
| Zustand | 5.x | Gerenciamento de estado |

## Features

- **Dashboard**: Visão geral de todos os dados espaciais
- **ISS Tracker**: Posição da Estação Espacial em tempo real
- **Galeria APOD**: Imagens astronômicas do dia (NASA)
- **Asteroides**: Lista de asteroides próximos da Terra
- **Clima Espacial**: Erupções solares e CMEs
- **Autenticação**: Login/registro com JWT

## Quick Start

### Desenvolvimento Local

```bash
# Clone o repositório
git clone https://github.com/fabriciopgl/space-weather-monitor-api.git
cd space-weather-monitor-api

# Navegue até a pasta de deploy
cd deploy

# Suba os containers (PostgreSQL + Redis + API)
docker-compose -f docker-compose.dev.yml up -d --build

# A API estará disponível em http://localhost:8080
```

### Produção (com ngrok)

```bash
# 1. Navegue até a pasta de deploy
cd deploy

# 2. Copie e configure o .env
cp .env.prod.example .env
# Edite o .env com suas configurações

# 3. Suba todos os serviços
docker-compose -f docker-compose.prod.yml up -d --build

# Serviços disponíveis:
# - API: https://seu-dominio.ngrok-free.dev (com Basic Auth)
# - Frontend: https://seu-dominio-frontend.ngrok-free.dev
# - ngrok Dashboard API: http://localhost:4040
# - ngrok Dashboard Frontend: http://localhost:4041
```

## Endpoints da API

### Públicos
| Método | Endpoint | Descrição |
|--------|----------|-----------|
| POST | `/api/auth/register` | Cadastrar usuário |
| POST | `/api/auth/login` | Login (retorna JWT) |
| GET | `/api/dashboard` | Resumo do dashboard |
| GET | `/api/apod` | Imagem astronômica do dia |
| GET | `/api/apod/range` | Imagens de um período |
| GET | `/api/asteroids` | Asteroides próximos |
| GET | `/api/asteroids/{id}` | Detalhes de um asteroide |
| GET | `/api/iss/position` | Posição atual da ISS |
| GET | `/api/space-weather/summary` | Resumo do clima espacial |
| GET | `/api/space-weather/flares` | Erupções solares |
| GET | `/api/space-weather/cmes` | Ejeções de massa coronal |

### Autenticados (JWT)
| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/users/me` | Perfil do usuário |
| GET | `/api/users/me/locations` | Locais salvos |
| POST | `/api/users/me/locations` | Adicionar local |
| DELETE | `/api/users/me/locations/{id}` | Remover local |

### Real-time (WebSocket)
| Tipo | Endpoint | Descrição |
|------|----------|-----------|
| SignalR | `/hubs/iss` | Posição da ISS em tempo real |

## Arquitetura

### Backend (Clean Architecture)
```
┌─────────────────────────────────────────────────────────────┐
│                      WebApi Layer                           │
│  Controllers, Middleware, Hubs, Configuration               │
├─────────────────────────────────────────────────────────────┤
│                   Infrastructure Layer                      │
│  EF Core, External Clients, Redis, Auth, Background Jobs    │
├─────────────────────────────────────────────────────────────┤
│                    Application Layer                        │
│  Features (CQRS), Behaviors, Integrations, DTOs             │
├─────────────────────────────────────────────────────────────┤
│                       Core Layer                            │
│  Abstractions, Result Pattern, Extensions, Primitives       │
└─────────────────────────────────────────────────────────────┘
```

### Deploy (Docker)
```
┌─────────────────────────────────────────────────────────────┐
│                         ngrok                               │
│            (Túneis para API e Frontend)                     │
├────────────────────────┬────────────────────────────────────┤
│      API (.NET)        │         Frontend (Next.js)         │
│      Port 8080         │           Port 3000                │
├────────────────────────┴────────────────────────────────────┤
│                   PostgreSQL + Redis                        │
│                  (Persistência e Cache)                     │
└─────────────────────────────────────────────────────────────┘
```

## Segurança

- **Basic Auth (ngrok)**: Primeira camada de proteção na API
- **JWT**: Autenticação de usuários
- **Rate Limiting**: 50 req/min (geral), 5 req/min (auth)
- **Security Headers**: CSP, X-Frame-Options, etc.
- **Request Validation**: Proteção contra SQL Injection, XSS

## Documentação

- [Deploy](./deploy/README.md) - Instruções detalhadas de deploy
- [Backend](./backend/README.md) - Documentação da API
- [Frontend](./frontend/README.md) - Documentação do frontend

## Licença

MIT
