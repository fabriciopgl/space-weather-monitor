# Space Weather Monitor - Backend

API REST para monitoramento de clima espacial, desenvolvida em .NET 10 seguindo Clean Architecture.

## Stack Tecnológica

| Tecnologia | Versão | Descrição |
|------------|--------|-----------|
| .NET | 10.0 | Runtime e SDK |
| ASP.NET Core | 10.0 | Framework web |
| Entity Framework Core | 10.0 | ORM |
| PostgreSQL | 16 | Banco de dados |
| Redis | 7 | Cache distribuído |
| MediatR | - | CQRS Pattern |
| FluentValidation | - | Validação |
| SignalR | - | WebSockets |
| Serilog | - | Logging estruturado |

## Estrutura do Projeto

```
backend/
├── src/
│   ├── SpaceMonitor.Core/           # Camada de domínio
│   │   ├── Abstractions/            # Interfaces base
│   │   ├── Extensions/              # Extension methods
│   │   ├── Primitives/              # Value objects
│   │   └── Result/                  # Result pattern
│   │
│   ├── SpaceMonitor.Application/    # Camada de aplicação
│   │   ├── Behaviors/               # Pipeline behaviors (MediatR)
│   │   ├── Common/                  # DTOs compartilhados
│   │   ├── Features/                # Features (CQRS)
│   │   │   ├── Asteroids/
│   │   │   ├── Auth/
│   │   │   ├── Dashboard/
│   │   │   ├── Gallery/
│   │   │   ├── Iss/
│   │   │   ├── SpaceWeather/
│   │   │   └── Users/
│   │   └── Integrations/            # Contratos de APIs externas
│   │
│   ├── SpaceMonitor.Infrastructure/ # Camada de infraestrutura
│   │   ├── Authentication/          # JWT
│   │   ├── BackgroundJobs/          # Hosted services
│   │   ├── Caching/                 # Redis
│   │   ├── Clients/                 # Clientes HTTP (NASA API)
│   │   └── Persistence/             # EF Core, DbContext
│   │
│   └── SpaceMonitor.WebApi/         # Camada de apresentação
│       ├── Configuration/           # Extensões de configuração
│       ├── Controllers/             # API Controllers
│       ├── Hubs/                    # SignalR Hubs
│       └── Middleware/              # Custom middleware
│
├── Dockerfile
└── SpaceMonitor.sln
```

## Desenvolvimento Local

### Pré-requisitos

- .NET 10 SDK
- Docker (para PostgreSQL e Redis)
- IDE (Visual Studio, Rider, ou VS Code)

### Executando

```bash
# 1. Suba as dependências (PostgreSQL + Redis)
cd ../deploy
docker-compose -f docker-compose.dev.yml up -d postgres redis

# 2. Configure as variáveis de ambiente ou appsettings
export ConnectionStrings__DefaultConnection="Host=localhost;Database=spacemonitor;Username=postgres;Password=postgres"
export ConnectionStrings__Redis="localhost:6379"

# 3. Execute a API
cd ../backend
dotnet run --project src/SpaceMonitor.WebApi

# A API estará em http://localhost:5000
```

### Com Docker

```bash
cd ../deploy
docker-compose -f docker-compose.dev.yml up -d --build
```

## Configuração

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=spacemonitor;Username=postgres;Password=postgres",
    "Redis": "localhost:6379"
  },
  "Jwt": {
    "Secret": "sua-chave-secreta-com-pelo-menos-32-caracteres",
    "Issuer": "SpaceMonitor",
    "Audience": "SpaceMonitorApp",
    "ExpirationMinutes": 60
  },
  "NasaApi": {
    "ApiKey": "DEMO_KEY",
    "BaseUrl": "https://api.nasa.gov"
  },
  "RateLimiting": {
    "PermitLimit": 50,
    "WindowSeconds": 60,
    "AuthPermitLimit": 5,
    "AuthWindowSeconds": 60
  }
}
```

### Variáveis de Ambiente

As configurações podem ser sobrescritas via variáveis de ambiente:

```bash
# Banco de dados
ConnectionStrings__DefaultConnection="Host=..."

# JWT
Jwt__Secret="..."

# NASA API
NasaApi__ApiKey="..."

# Rate Limiting
RateLimiting__PermitLimit=50
```

## API Endpoints

### Autenticação
```
POST /api/auth/register    # Cadastrar usuário
POST /api/auth/login       # Login (retorna JWT)
```

### Dashboard
```
GET /api/dashboard         # Resumo geral
```

### APOD (Astronomy Picture of the Day)
```
GET /api/apod              # Imagem do dia
GET /api/apod/range        # Imagens de um período (?startDate=&endDate=)
GET /api/apod/{date}       # Imagem de uma data específica
```

### Asteroides
```
GET /api/asteroids         # Lista de asteroides (?startDate=&endDate=)
GET /api/asteroids/{id}    # Detalhes de um asteroide
```

### ISS (Estação Espacial Internacional)
```
GET /api/iss/position      # Posição atual
```

### Clima Espacial
```
GET /api/space-weather/summary   # Resumo
GET /api/space-weather/flares    # Erupções solares (?days=30)
GET /api/space-weather/cmes      # CMEs (?days=30)
```

### Usuário (autenticado)
```
GET    /api/users/me                  # Perfil
GET    /api/users/me/locations        # Locais salvos
POST   /api/users/me/locations        # Adicionar local
DELETE /api/users/me/locations/{id}   # Remover local
```

### WebSocket (SignalR)
```
/hubs/iss    # Posição da ISS em tempo real
```

## Segurança

### Middleware de Segurança

1. **SecurityHeadersMiddleware**: Adiciona headers de segurança
   - X-Content-Type-Options: nosniff
   - X-Frame-Options: DENY
   - X-XSS-Protection: 1; mode=block
   - Content-Security-Policy

2. **RequestValidationMiddleware**: Bloqueia requests maliciosos
   - Path traversal (../)
   - SQL injection patterns
   - XSS patterns
   - User agents maliciosos

3. **Rate Limiting**
   - Global: 50 requests/minuto por IP
   - Auth: 5 requests/minuto por IP (anti brute-force)

### JWT

- Tokens expiram em 60 minutos (configurável)
- Chave secreta mínima de 32 caracteres
- Validação de issuer e audience

## Migrations

As migrations são aplicadas automaticamente na inicialização da aplicação.

Para criar uma nova migration manualmente:

```bash
cd src/SpaceMonitor.Infrastructure
dotnet ef migrations add NomeDaMigration --startup-project ../SpaceMonitor.WebApi
```

## Testes

```bash
dotnet test
```

## Build

```bash
# Build
dotnet build

# Publish (release)
dotnet publish -c Release -o ./publish
```

## Docker

```bash
# Build da imagem
docker build -t spacemonitor-api:latest .

# Executar
docker run -p 8080:8080 \
  -e ConnectionStrings__DefaultConnection="..." \
  -e Jwt__Secret="..." \
  spacemonitor-api:latest
```
