# CalculoCDB

Sistema de cálculo de investimentos em CDB (Certificado de Depósito Bancário) com cálculo automático de rendimento bruto, imposto de renda regressivo e valor líquido final.

O monorepo contém uma **API REST em .NET 10** e um **SPA Angular 21**, ambos containerizados com Docker.

---

## Arquitetura do Monorepo

```txt
CalculoCDB/
├── backend/
│   ├── src/
│   │   ├── CalculoCDB.Api/          # Web API — Minimal APIs, Wolverine, Serilog
│   │   └── CalculoCdb.Application/  # Camada de aplicação — Commands, Handlers, Validators, DTOs
│   ├── tests/
│   │   ├── CalculoCDB.Domain.Tests/ # Testes unitários (xUnit + Moq + Shouldly)
│   │   └── CalculoCDB.IntegrationTests/ # Testes de integração (WebApplicationFactory)
│   ├── Dockerfile
│   └── CalculoCDB.slnx
├── frontend/
│   ├── src/
│   │   ├── app/
│   │   │   ├── components/          # CdbForm, CdbResult, CdbError
│   │   │   ├── directives/          # CurrencyMaskDirective (iMask)
│   │   │   ├── models/              # Interfaces TypeScript
│   │   │   ├── pages/               # CdbCalculatorComponent (página principal)
│   │   │   ├── services/            # CdbCalculationService (HTTP)
│   │   │   ├── validators/          # Validadores de formulário
│   │   │   └── shared/
│   │   └── environments/            # environment.ts / environment.prod.ts / environment.docker.ts
│   ├── Dockerfile
│   ├── nginx.conf
│   └── package.json
├── docker-compose.yml               # Ambiente completo (API + Frontend)
├── docker-compose.sonar.yml         # SonarQube + PostgreSQL 16
└── sonar-scan.ps1                   # Script de análise de qualidade
```

### Responsabilidades

| Módulo | Responsabilidade |
|---|---|
| `CalculoCDB.Api` | Exposição de endpoints REST, middleware de erros, CORS, OpenAPI |
| `CalculoCdb.Application` | Lógica de negócio: cálculo de CDB, faixas de IR, validações, taxa CDI/TB |
| `CalculoCDB.Domain.Tests` | Testes unitários de handlers, validators e value objects |
| `CalculoCDB.IntegrationTests` | Testes de integração via WebApplicationFactory (sem servidor real) |
| `frontend` | Interface web Angular com formulário de cálculo e exibição de resultado |

### Padrões Arquiteturais

- **Backend:** Clean Architecture simplificada (API + Application layers). Sem repositório nem banco de dados — API é completamente stateless.
- **Mediator pattern:** [WolverineFx](https://wolverine.netlify.app/) (substituto performático do MediatR, com geração de código em runtime).
- **CQRS:** Separação explícita via `CalculateCdbCommand` + `CalculateCdbCommandHandler`.
- **Strategy pattern:** Cálculo de taxa mensal (`IMonthlyRateStrategy` / `CdbMonthlyRateStrategy`) e de impostos (`ITaxStrategy` / `IrTaxStrategy` / `AggregateTaxStrategy`) são abstraídos em estratégias injetáveis, permitindo adicionar novos impostos sem alterar o handler.
- **Validation pipeline:** FluentValidation integrado ao Wolverine — valida automaticamente antes de despachar o handler.
- **Frontend:** Angular 21 standalone components com Angular Signals para gerenciamento de estado reativo.

### Comunicação entre Serviços (Docker)

```
Browser → Frontend (nginx :80) → /api/* → proxy_pass → API (:8080)
                                → /* → index.html (SPA fallback)
```

Em Docker, o nginx do frontend faz proxy reverso de `/api` para `http://api:8080`, eliminando problemas de CORS em produção.

---

## Tecnologias Utilizadas

### Backend

| Tecnologia | Versão | Finalidade |
|---|---|---|
| .NET | 10.0 | Runtime e SDK |
| ASP.NET Core | 10.0 | Web API (Minimal APIs) |
| WolverineFx | 6.0.2 | Mediator / message bus |
| WolverineFx.FluentValidation | 6.0.2 | Validação integrada ao pipeline |
| Serilog | 10.0.0 | Logging estruturado |
| Serilog.Enrichers.CorrelationId | 3.0.1 | Correlação de requisições |
| Serilog.Exceptions | 8.4.0 | Detalhes de exceções no log |
| Microsoft.AspNetCore.OpenApi | 10.0.8 | Documentação OpenAPI |
| xUnit | 2.9.3 | Framework de testes |
| Moq | 4.20.72 | Mocking em testes unitários |
| Shouldly | 4.3.0 | Assertions expressivas |
| coverlet | 6.0.4 | Coleta de cobertura de código |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.8 | Testes de integração in-process |

### Frontend

| Tecnologia | Versão | Finalidade |
|---|---|---|
| Node.js | 22.x | Runtime |
| Angular | 21.2.x | Framework SPA |
| TypeScript | 5.9.x | Tipagem estática |
| TailwindCSS | 4.x | Estilização utilitária |
| iMask | 7.6.1 | Máscara de input de moeda |
| RxJS | 7.8.x | Programação reativa (HTTP) |
| Vitest | 4.x | Framework de testes (substitui Karma) |
| @vitest/coverage-v8 | 4.x | Cobertura de código (formato lcov) |
| Prettier | 3.8.1 | Formatação de código |
| nginx | alpine | Servidor web em produção/Docker |

### Infraestrutura

| Tecnologia | Versão | Finalidade |
|---|---|---|
| Docker | latest | Containers |
| Docker Compose | v2 | Orquestração local |
| SonarQube | community | Análise estática de qualidade |
| PostgreSQL | 16 | Backend do SonarQube |

---

## Pré-requisitos

### Para rodar com Docker (recomendado)

| Ferramenta | Versão mínima |
|---|---|
| Docker Desktop | 4.x |
| Docker Compose | v2 |

### Para rodar localmente (sem Docker)

| Ferramenta | Versão |
|---|---|
| .NET SDK | 10.0 |
| Node.js | 22.x |
| npm | 11.x |

### Para análise com SonarQube

| Ferramenta | Observação |
|---|---|
| .NET SDK | 10.0 |
| `dotnet-sonarscanner` | Instalar via `dotnet tool install --global dotnet-sonarscanner` |
| Docker Desktop | Para subir SonarQube local |
| PowerShell | Para executar `sonar-scan.ps1` |

---

## Configuração de Ambiente

### Variáveis da API (backend)

Não é necessário arquivo `.env`. As configurações são feitas via `appsettings.json` ou variáveis de ambiente.

**`appsettings.json` (valores padrão):**

```json
{
  "CdbRates": {
    "CdiPercentage": 0.9,
    "TbPercentage": 108
  },
  "Cors": {
    "AllowedOrigins": []
  }
}
```

| Configuração | Padrão | Descrição |
|---|---|---|
| `CdbRates:CdiPercentage` | `0.9` | Taxa CDI mensal (%) |
| `CdbRates:TbPercentage` | `108` | Percentual do CDI contratado (ex: 108% do CDI) |

**Via variáveis de ambiente (Docker):**

```env
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:8080
Cors__AllowedOrigins__0=http://localhost:3000
```

### Variáveis do Frontend

Controladas pelos arquivos de ambiente em `frontend/src/environments/`:

| Arquivo | Configuração utilizada |
|---|---|
| `environment.ts` | Desenvolvimento local (`ng serve`) — `apiBaseUrl: https://localhost:7253/api/investments` |
| `environment.prod.ts` | Build de produção — `apiBaseUrl: /api/investments` (relativo, sem CORS) |
| `environment.docker.ts` | Build Docker — `apiBaseUrl: /api/investments` (relativo via nginx proxy) |

---

## Como Rodar Sem Docker

### 1. Backend

```bash
cd backend

# Restaurar dependências
dotnet restore CalculoCDB.slnx

# Executar a API
dotnet run --project src/CalculoCDB.Api/CalculoCDB.Api.csproj
```

A API estará disponível em:
- `https://localhost:7253` (HTTPS com dev certificate)
- `http://localhost:5000` (HTTP)

> **OpenAPI:** Disponível apenas em Development em `https://localhost:7253/openapi/v1.json`

### 2. Frontend

```bash
cd frontend

# Instalar dependências
npm install

# Iniciar servidor de desenvolvimento
npm start
```

O frontend estará disponível em: `http://localhost:4200`

> O ambiente de desenvolvimento aponta a API para `https://localhost:7253`. Certifique-se de que o certificado de desenvolvimento .NET está confiável:
>
> ```bash
> dotnet dev-certs https --trust
> ```

### Ordem correta de inicialização

1. Backend (`dotnet run`)
2. Frontend (`npm start`)

---

## Como Rodar Com Docker

### Subir ambiente completo

```bash
docker compose up -d
```

### Serviços disponíveis

| Serviço | URL | Descrição |
|---|---|---|
| Frontend | `http://localhost:3000` | Aplicação Angular servida via nginx |
| API | `http://localhost:8080` | API ASP.NET Core |
| API (via proxy nginx) | `http://localhost:3000/api/...` | Proxy reverso para a API |

### Detalhes dos containers

| Container | Imagem base | Porta interna | Porta exposta |
|---|---|---|---|
| `api` | `mcr.microsoft.com/dotnet/aspnet:10.0` | 8080 | 8080 |
| `frontend` | `nginx:alpine` | 80 | 3000 |

### Parar o ambiente

```bash
docker compose down
```

### Rebuild dos containers

```bash
docker compose up -d --build
```

---

## Scripts Disponíveis

### Backend

| Comando | Descrição |
|---|---|
| `dotnet run --project backend/src/CalculoCDB.Api` | Executa a API em desenvolvimento |
| `dotnet build backend/CalculoCDB.slnx` | Compila a solução |
| `dotnet test backend/tests/CalculoCDB.Domain.Tests` | Executa testes unitários |
| `dotnet test backend/tests/CalculoCDB.IntegrationTests` | Executa testes de integração |

### Frontend

| Script | Comando | Descrição |
|---|---|---|
| `start` | `ng serve` | Servidor de desenvolvimento (porta 4200) |
| `build` | `ng build` | Build de produção |
| `watch` | `ng build --watch --configuration development` | Build incremental em desenvolvimento |
| `test` | `ng test --coverage --watch=false` | Testes com cobertura (Vitest, modo CI) |

### Docker

| Comando | Descrição |
|---|---|
| `docker compose up -d` | Sobe todos os serviços em background |
| `docker compose down` | Para e remove os containers |
| `docker compose up -d --build` | Reconstrói imagens e sobe os serviços |
| `docker compose -f docker-compose.sonar.yml up -d` | Sobe SonarQube + PostgreSQL |

---

## Build do Projeto

### Backend

```bash
dotnet publish backend/src/CalculoCDB.Api/CalculoCDB.Api.csproj -c Release -o ./publish
```

O artefato publicado fica em `./publish/`. O Dockerfile faz isso automaticamente em multi-stage build.

### Frontend

```bash
cd frontend
npm run build
```

Output em `frontend/dist/calculo-cdb/browser/`.

**Build para Docker:**

```bash
cd frontend
npm run build -- --configuration docker
```

Usa `environment.docker.ts` — `apiBaseUrl` relativo para proxy nginx funcionar corretamente.

---

## Testes

### Testes Unitários (Backend)

```bash
dotnet test backend/tests/CalculoCDB.Domain.Tests/CalculoCDB.UnitTests.csproj
```

Cobrem:
- `GlobalErrorHandlingMiddleware` — tratamento de `ValidationException`
- `CalculateCdbCommandHandler` — lógica de cálculo de CDB
- `CalculateCdbCommandValidator` — regras de validação do comando
- `TaxBracket` — value object de faixas de IR
- `IrTaxStrategy` — cálculo de IR regressivo por faixa de prazo
- `AggregateTaxStrategy` — composição e encadeamento de múltiplas estratégias de imposto

### Testes de Integração (Backend)

```bash
dotnet test backend/tests/CalculoCDB.IntegrationTests/CalculoCDB.IntegrationTests.csproj
```

Executam via `WebApplicationFactory<Program>` — sobem o stack completo in-process, sem servidor real. Cobrem cenários HTTP end-to-end do endpoint `/api/investments/cdb/calculate`.

### Testes com Cobertura (Backend)

```bash
dotnet test backend/tests/CalculoCDB.Domain.Tests/CalculoCDB.UnitTests.csproj \
  --collect:"XPlat Code Coverage" \
  -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=opencover

dotnet test backend/tests/CalculoCDB.IntegrationTests/CalculoCDB.IntegrationTests.csproj \
  --collect:"XPlat Code Coverage" \
  -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=opencover
```

Resultado em `**/TestResults/**/coverage.opencover.xml`.

### Testes (Frontend)

```bash
cd frontend
npm test
```

Usa Vitest com `@angular/build:unit-test`. Gera relatório lcov em `frontend/coverage/CalculoCdb/lcov.info`.

---

## Qualidade de Código

### Prettier (Frontend)

Configurado via `frontend/.prettierrc`. Para formatar:

```bash
cd frontend
npx prettier --write .
```

### SonarQube

O projeto possui análise configurada com SonarQube local. Ver seção [Cobertura de Código](#cobertura-de-código) para instruções completas.

---

## Cobertura de Código

### Relatório HTML (Backend)

Relatórios gerados estão disponíveis em `coverage-report/index.html`. Para regenerar, use o `sonar-scan.ps1` ou ferramentas como [ReportGenerator](https://github.com/danielpalme/ReportGenerator):

```bash
dotnet tool install --global dotnet-reportgenerator-globaltool

reportgenerator \
  -reports:"backend/**/coverage.opencover.xml" \
  -targetdir:"coverage-report" \
  -reporttypes:Html
```

### Cobertura Geral

![Cobertura Geral](./docs/images/coverage-overview.png)

---

### Cobertura Backend

![Cobertura Backend](./docs/images/coverage-backend.png)

---

### Cobertura Frontend

![Cobertura Frontend](./docs/images/coverage-frontend.png)

---

### Integração com SonarQube

#### 1. Subir o SonarQube local

```bash
docker compose -f docker-compose.sonar.yml up -d
```

Aguarde o SonarQube inicializar e acesse `http://localhost:9000`.
- Usuário padrão: `admin` / Senha padrão: `admin` (será solicitada troca no primeiro acesso)
- Crie um projeto com a chave `CalculateCdb` e gere um token de autenticação.

#### 2. Instalar o SonarScanner para .NET

```bash
dotnet tool install --global dotnet-sonarscanner
```

#### 3. Executar a análise completa

```powershell
.\sonar-scan.ps1 -Token "SEU_TOKEN_AQUI"
```

O script executa automaticamente:
1. `dotnet sonarscanner begin` — inicia a coleta de dados
2. `dotnet build` — compila o backend
3. `dotnet test` (unitários + integração) com coverage em formato opencover
4. `npm install && npm test` — instala deps e roda testes do frontend com lcov
5. `dotnet sonarscanner end` — envia os dados ao SonarQube

#### Arquivos de coverage utilizados

| Origem | Caminho | Formato |
|---|---|---|
| Backend | `backend/**/coverage.opencover.xml` | OpenCover |
| Frontend | `frontend/coverage/CalculoCdb/lcov.info` | LCOV |

#### Resultado

Acesse `http://localhost:9000` para visualizar métricas de qualidade, cobertura e issues.

---

## Domínio — Lógica de Negócio

### Fórmula de Cálculo

```
Taxa mensal = (CdiPercentage / 100) × (TbPercentage / 100)
Valor bruto  = Investimento × (1 + taxa_mensal)^meses
Lucro bruto  = Valor bruto - Investimento
Lucro líquido = Lucro bruto × (1 - alíquota_IR)
Valor líquido = Investimento + Lucro líquido
```

**Valores padrão:** CDI = 0,9% a.m., TB = 108% do CDI → taxa mensal ≈ 0,972% a.m.

### Tabela de IR Regressivo (Imposto de Renda)

| Prazo | Alíquota |
|---|---|
| Até 6 meses | 22,5% |
| De 7 a 12 meses | 20,0% |
| De 13 a 24 meses | 17,5% |
| Acima de 24 meses | 15,0% |

---

## Estrutura das Aplicações

### API (Backend)

- **Tecnologia:** ASP.NET Core 10 Minimal APIs
- **Porta local:** `https://localhost:7253` (HTTPS) / `http://localhost:5000` (HTTP)
- **Porta Docker:** `http://localhost:8080`
- **Endpoint principal:**

```
POST /api/investments/cdb/calculate
Content-Type: application/json

{
  "amount": 10000.00,
  "months": 12
}
```

**Resposta:**

```json
{
  "investedAmount": 10000.00,
  "months": 12,
  "appliedTaxes": [
    { "name": "IR", "rate": 20.0, "amount": 45.81... }
  ],
  "grossValue": 11229.08...,
  "netValue": 11183.27...,
  "grossProfit": 1229.08...,
  "netProfit": 1183.27...
}
```

**Validações:**
- `amount` deve ser maior que zero
- `months` deve ser maior que 1

**Erros de validação retornam HTTP 400:**

```json
{
  "type": "ValidationError",
  "errors": {
    "Amount": ["O valor deve ser maior que zero."]
  }
}
```

### Frontend (Angular)

- **Tecnologia:** Angular 21 (standalone components, signals)
- **Porta local:** `http://localhost:4200`
- **Porta Docker:** `http://localhost:3000`
- **Funcionalidade:** Formulário de cálculo de CDB com:
  - Máscara de moeda no campo de valor (iMask)
  - Validação client-side de formulário
  - Exibição de resultado (valor bruto, valor líquido, rendimento, alíquota de IR)
  - Tratamento de erros de API com feedback ao usuário

---

## Troubleshooting

### Certificado HTTPS não confiável (desenvolvimento local)

```bash
dotnet dev-certs https --trust
```

### Porta 8080 já em uso

```bash
# Windows
netstat -ano | findstr :8080
taskkill /PID <PID> /F

# Linux/Mac
lsof -ti:8080 | xargs kill
```

### Porta 3000 já em uso

Altere a porta no `docker-compose.yml`:

```yaml
frontend:
  ports:
    - "3001:80"
```

### Frontend Docker não conecta à API

Verifique que o nginx está fazendo proxy para o serviço `api`. Em Docker Compose, o hostname do serviço é resolvido automaticamente pela rede interna. Confirme em `frontend/nginx.conf`:

```nginx
proxy_pass http://api:8080;
```

### SonarQube não sobe (falta de memória virtual)

O SonarQube requer `vm.max_map_count >= 262144`. No Windows com WSL2:

```bash
wsl -d docker-desktop
sysctl -w vm.max_map_count=262144
```

### `dotnet sonarscanner` não encontrado

```bash
dotnet tool install --global dotnet-sonarscanner
# Confirme que ~/.dotnet/tools está no PATH
```

### Versão do Node incompatível

O projeto requer Node.js 22. Use [nvm](https://github.com/nvm-sh/nvm) ou [nvm-windows](https://github.com/coreybutler/nvm-windows):

```bash
nvm install 22
nvm use 22
```

### Erro `ENOENT package-lock.json` ao rodar `npm ci`

O `.gitignore` raiz lista `package-lock.json` como ignorado, mas o frontend tem seu próprio `package-lock.json`. Se o arquivo estiver ausente, use `npm install` no lugar de `npm ci`.

---

## Observações Arquiteturais

### Pontos positivos

- API stateless — escalabilidade horizontal sem complexidade de sessão
- Validação integrada ao pipeline do Wolverine — sem boilerplate de try/catch nos handlers
- Testes de integração in-process com `WebApplicationFactory` são rápidos e confiáveis
- Frontend usa Angular Signals para reatividade sem overhead de Zone.js
- Vitest substitui Karma, proporcionando testes muito mais rápidos no frontend
- Multi-stage Docker builds otimizados para imagens mínimas

### Riscos e débitos técnicos

| Item | Descrição |
|---|---|
| Sem health check | `/healthz` é filtrado no Serilog mas o endpoint não é mapeado explicitamente. |
| Sem CI/CD pipeline | Não há workflows de GitHub Actions ou pipeline equivalente configurado. |
| Sem Docker health checks | O `docker-compose.yml` não define `healthcheck` nos serviços, o que pode causar race conditions na inicialização. |
| Taxa CDI hardcoded | CDI e TB são configurações estáticas. Em produção real, deveriam ser obtidos de uma fonte dinâmica (API do Banco Central, por exemplo). |

---