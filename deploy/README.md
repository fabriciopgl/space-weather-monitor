# Deploy - Space Weather Monitor

Esta pasta contém os arquivos de configuração para deploy da aplicação.

## Estrutura

```
deploy/
├── docker-compose.prod.yml   # Deploy de produção (com ngrok)
├── docker-compose.dev.yml    # Deploy de desenvolvimento (local)
├── .env.prod.example         # Template de variáveis de ambiente
└── README.md                 # Este arquivo
```

## Deploy de Produção (24/7 com ngrok)

### Pré-requisitos

1. Docker Desktop instalado e rodando
2. Conta no [ngrok](https://ngrok.com/) (gratuita)
3. Dois domínios dev gratuitos configurados no ngrok dashboard

### Configuração

1. **Copie o arquivo de exemplo para .env:**
   ```bash
   cd deploy
   cp .env.prod.example .env
   ```

2. **Configure as variáveis no .env:**
   - `NGROK_AUTHTOKEN` - Token de autenticação do ngrok
   - `NGROK_DOMAIN` - Domínio para a API (ex: `seu-dominio.ngrok-free.dev`)
   - `NGROK_FRONTEND_DOMAIN` - Domínio para o frontend
   - `NGROK_USER` e `NGROK_PASS` - Credenciais Basic Auth para API
   - `JWT_SECRET` - Chave secreta para JWT (mínimo 32 caracteres)
   - `NASA_API_KEY` - Chave da API da NASA (opcional, usa DEMO_KEY se não configurar)

### Subindo os serviços

```bash
# Navegue até a pasta deploy
cd deploy

# Suba todos os serviços
docker-compose -f docker-compose.prod.yml up -d --build

# Acompanhe os logs
docker-compose -f docker-compose.prod.yml logs -f
```

### Verificando status

```bash
cd deploy

# Ver status dos containers
docker-compose -f docker-compose.prod.yml ps

# Ver logs de um serviço específico
docker-compose -f docker-compose.prod.yml logs -f api
docker-compose -f docker-compose.prod.yml logs -f frontend
docker-compose -f docker-compose.prod.yml logs -f ngrok
```

### Parando os serviços

```bash
cd deploy

# Parar todos os serviços
docker-compose -f docker-compose.prod.yml down

# Parar e remover volumes (APAGA DADOS!)
docker-compose -f docker-compose.prod.yml down -v
```

### URLs de acesso

- **API**: `https://seu-dominio.ngrok-free.dev` (requer Basic Auth)
- **Frontend**: `https://seu-dominio-frontend.ngrok-free.dev`
- **ngrok Dashboard API**: http://localhost:4040
- **ngrok Dashboard Frontend**: http://localhost:4041

## Deploy de Desenvolvimento

Para desenvolvimento local sem ngrok:

```bash
cd deploy
docker-compose -f docker-compose.dev.yml up -d --build
```

A API estará disponível em http://localhost:8080

## Serviços

| Serviço | Porta | Descrição |
|---------|-------|-----------|
| postgres | 5432 | Banco de dados PostgreSQL |
| redis | 6379 | Cache Redis |
| api | 8080 | Backend .NET |
| frontend | 3000 | Frontend Next.js |
| ngrok | 4040 | Túnel para API |
| ngrok-frontend | 4041 | Túnel para Frontend |

## Troubleshooting

### Erro de build do frontend
```bash
# Limpe o cache do Docker e rebuild
docker-compose -f docker-compose.prod.yml build --no-cache frontend
```

### Database não conecta
```bash
# Verifique se o postgres está healthy
docker-compose -f docker-compose.prod.yml ps postgres

# Verifique os logs
docker-compose -f docker-compose.prod.yml logs postgres
```

### ngrok não conecta
```bash
# Verifique se o authtoken está correto
docker-compose -f docker-compose.prod.yml logs ngrok

# Verifique se o domínio está configurado no dashboard
```
