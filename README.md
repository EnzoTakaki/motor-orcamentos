# Motor de Orçamento

Calculadora de projetos de software com **API em C# + Entity Framework** e **banco de dados** (SQLite) para salvar clientes e orçamentos.

```
motor-orcamento/
├── api/MotorOrcamento.Api   API ASP.NET Core 10 + EF Core 10 + SQLite
└── web/                     Site Next.js 15 (calculadora, dashboard e clientes)
```

## Como rodar no seu computador

Você precisa do **.NET SDK 10** (dotnet.microsoft.com) e do **Node.js LTS** (nodejs.org).

**1. API** (terminal 1)

```bash
cd api/MotorOrcamento.Api
dotnet run
```

A API sobe em http://localhost:5080 e abre o **Swagger**. Na primeira execução ela cria o banco `motor-orcamento.db` sozinha (aplica as migrations).

**2. Site** (terminal 2)

```bash
cd web
npm install
npm run dev
```

Abra http://localhost:3000. O endereço da API vem de `NEXT_PUBLIC_API_URL` (veja `web/.env.example`; o padrão é `http://localhost:5080`).

## Banco de dados

Três tabelas, com dois relacionamentos **1 para muitos**:

```
Clientes 1 ──── N Orcamentos 1 ──── N OrcamentoModulos
```

| Tabela | Conteúdo |
| --- | --- |
| `Clientes` | Nome, CPF/CNPJ (único), e-mail, porte, data de cadastro |
| `Orcamentos` | Parâmetros da calculadora + valores calculados (preço, impostos, horas, prazo...) e `ClienteId` |
| `OrcamentoModulos` | Módulos escolhidos em cada orçamento (cópia de nome, horas e PF do catálogo) |

Excluir um cliente apaga os orçamentos dele, e excluir um orçamento apaga os módulos dele (cascade).

## Arquitetura da API

```
Controller → Service → Repository → AppDbContext (EF Core) → SQLite
```

| Pasta | Responsabilidade |
| --- | --- |
| `Controllers/` | Endpoints HTTP (`ClientesController`, `OrcamentosController`, `CatalogoController`) |
| `Services/` | Regras de negócio e a **calculadora de preço** (`CalculadoraOrcamento`): o preço salvo é calculado pela API, não pelo navegador |
| `Repositories/` | Interfaces de acesso a dados + `IUnitOfWork` |
| `Data/` | `AppDbContext` (mapeamento e relacionamentos) e as implementações com EF |
| `Models/` | Entidades `Cliente`, `Orcamento`, `OrcamentoModulo` |
| `Dtos/` | Objetos de entrada e saída da API (não expõem as entidades) |
| `Infra/` | Tratador global de erros (respostas `ProblemDetails`: 400 regra de negócio, 404 não encontrado) |
| `Migrations/` | Criação das tabelas |

## Endpoints

| Método | Rota | O que faz |
| --- | --- | --- |
| GET | `/api/clientes?busca=` | Lista clientes com quantidade e total orçado |
| GET | `/api/clientes/{id}` | Cliente com todos os orçamentos |
| POST | `/api/clientes` | Cadastra cliente |
| PATCH | `/api/clientes/{id}` | Atualiza só os campos enviados |
| DELETE | `/api/clientes/{id}` | Exclui cliente e orçamentos (cascade) |
| GET | `/api/orcamentos?clienteId=&de=&ate=&porte=` | Lista orçamentos |
| GET | `/api/orcamentos/{id}` | Um orçamento |
| POST | `/api/orcamentos` | Calcula e salva (cria o cliente pelo nome se não existir) |
| POST | `/api/orcamentos/simular` | Calcula sem salvar |
| DELETE | `/api/orcamentos/{id}` | Exclui orçamento |
| GET | `/api/catalogo/modulos` | Módulos disponíveis |

Exemplos prontos em `api/MotorOrcamento.Api/MotorOrcamento.Api.http`.

## Comandos úteis do Entity Framework

```bash
cd api/MotorOrcamento.Api
dotnet tool restore                          # instala o dotnet-ef (versão fixada em dotnet-tools.json)
dotnet ef migrations add NomeDaMudanca       # depois de alterar um Model
dotnet ef database update                    # aplica no banco (a API também aplica ao iniciar)
```

## Hospedagem gratuita

| Parte | Onde | Banco |
| --- | --- | --- |
| Site (`web/`) | **Vercel** (Root Directory = `web`) | — |
| API (`api/MotorOrcamento.Api`) | **Render** (Docker, plano Free) | **Neon** (PostgreSQL, plano Free) |

A API escolhe o banco pela configuração:
- **Sem** `DATABASE_URL`: SQLite em arquivo (uso local).
- **Com** `DATABASE_URL`: PostgreSQL. Aceita o formato URL do Neon (`postgresql://usuario:senha@host/banco?sslmode=require`).

Ao iniciar, a API aplica as migrations do banco escolhido (`Migrations/` para SQLite, `Migrations/Postgres/` para PostgreSQL).

Variáveis de ambiente da API no Render:

| Variável | Valor |
| --- | --- |
| `DATABASE_URL` | Connection string do Neon |
| `Cors__Origens__0` | Endereço do site na Vercel (ex.: `https://motor-orcamento.vercel.app`) |

Variável do site na Vercel:

| Variável | Valor |
| --- | --- |
| `NEXT_PUBLIC_API_URL` | Endereço da API no Render (ex.: `https://motor-orcamento-api.onrender.com`) |

Depois de mudar `NEXT_PUBLIC_API_URL`, faça um **Redeploy** na Vercel (o valor é gravado no build).

Para gerar uma migration nova depois de alterar um Model, gere para os dois bancos:

```bash
dotnet ef migrations add NomeDaMudanca --context AppDbContext
dotnet ef migrations add NomeDaMudanca --context PostgresDbContext --output-dir Migrations/Postgres
```
