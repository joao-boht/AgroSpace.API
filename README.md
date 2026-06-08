# AgroSpace API

> API REST em .NET 10 para monitoramento agrícola por satélite — parte da Global Solution FIAP 2026/1 (tema: Indústria Espacial).

---

## Integrante

| Nome | RM |
|------|----|
| João Boht | 558690 |

---

## Motivação e Conexão com o Tema

O **AgroSpace** é uma plataforma que usa dados de satélite (NASA POWER) para ajudar pequenos produtores rurais brasileiros a anteciparem riscos climáticos e evitarem perdas de safra.

Esta API é o **núcleo backend** da plataforma: gerencia produtores, fazendas e alertas climáticos, aplicando regras agronômicas específicas por cultura (soja, milho, café) para classificar o risco de cada propriedade.

### Conexão com a Indústria Espacial
A solução consome **dados de observação da Terra gerados por satélites** (NASA POWER) e os transforma em informação acionável para o agronegócio — um exemplo concreto de como a economia espacial gera valor na Terra.

### Conexão com os ODS da ONU
- **ODS 2** — Fome Zero e Agricultura Sustentável
- **ODS 13** — Ação Contra a Mudança Climática

---

## Tecnologias Utilizadas

| Categoria | Tecnologia |
|-----------|-----------|
| Linguagem | C# |
| Framework | .NET 10 (ASP.NET Core Web API) |
| Banco de Dados | SQLite (via Entity Framework Core) |
| ORM | Entity Framework Core |
| Autenticação | JWT (JSON Web Token) |
| Hash de senha | BCrypt |
| Documentação | Swagger / OpenAPI |

> **Sobre o banco de dados:** o projeto usa **SQLite** através do Entity Framework Core. O banco é um arquivo local (`agrospace.db`) criado automaticamente na primeira execução, sem necessidade de instalar servidor. Isso atende ao requisito de "conexão com banco de dados" e facilita a execução em qualquer máquina.

---

## Conceitos de POO Aplicados

| Conceito | Onde está |
|----------|-----------|
| **Herança** | `EquipamentoEspacial` (classe-base abstrata)  `Satelite`, `EstacaoTerrestre` |
| **Classe abstrata** | `EquipamentoEspacial`, `Cultura` |
| **Polimorfismo** | `Cultura.CalcularRisco()` sobrescrito em `Soja`, `Milho`, `Cafe` |
| **Encapsulamento** | Propriedades privadas e métodos públicos coesos |
| **Interfaces** | `IRepository<T>`, `IProdutorRepository`, `IFazendaRepository`, `IAlertaRepository` |
| **Classe estática** | `CulturaFactory` (fábrica de culturas) |

---

## Estrutura do Projeto

```
AgroSpace.API/
├── Auth/                  # Geração de tokens JWT
├── Controllers/           # Endpoints da API (Auth, Fazenda, Alerta, Equipamento)
├── Data/                  # DbContext do Entity Framework (SQLite)
├── Exceptions/            # Exceções customizadas do domínio
├── Middleware/            # Tratamento global de exceções
├── Models/                # Entidades de domínio
│   ├── Base/              # Classe abstrata EquipamentoEspacial
│   ├── Culturas/          # Cultura (abstrata) + Soja, Milho, Cafe
│   ├── Equipamentos/      # Satelite, EstacaoTerrestre
│   └── DTOs/              # Objetos de transferência de dados
├── Repositories/          # Interfaces + implementações (EF Core)
├── Services/              # Lógica de negócio (geração de alertas)
├── evidencias/            # Prints da API em execução
├── Program.cs             # Configuração e inicialização
└── appsettings.json       # Configurações
```

---

## Instruções de Execução

### Pré-requisitos
- .NET 10 SDK (ou .NET 8+, conforme exigido pelo briefing: "NET 8 LTS ou superior")
- Visual Studio 2022/2026 ou VS Code

### Passos
```bash
# 1. Clonar o repositório
git clone <url-do-repositorio>

# 2. Entrar na pasta
cd AgroSpace.API

# 3. Restaurar dependências
dotnet restore

# 4. Rodar a API
dotnet run
```

Ou, no **Visual Studio**: abra o arquivo `AgroSpace.API.csproj` e clique no botão de play.

> O banco SQLite e os dados de exemplo são criados automaticamente na primeira execução. Não é preciso configurar nada.

### Acessar a documentação (Swagger)
Após rodar, acesse no navegador:
```
http://localhost:5000/swagger
```

### Usuário de demonstração (já cadastrado)
```
Email: [email protected]
Senha: 123456
```

---

## Principais Endpoints

| Método | Rota | Descrição | Autenticação |
|--------|------|-----------|--------------|
| POST | `/api/auth/cadastro` | Cadastra um produtor | Não |
| POST | `/api/auth/login` | Faz login e retorna o token JWT | Não |
| GET | `/api/fazendas` | Lista as fazendas | Sim (JWT) |
| POST | `/api/fazendas` | Cadastra uma fazenda | Sim (JWT) |
| GET | `/api/alertas/fazenda/{id}` | Lista alertas de uma fazenda | Sim (JWT) |
| POST | `/api/alertas/simular` | Simula a geração de um alerta | Sim (JWT) |
| GET | `/api/equipamentos` | Lista equipamentos espaciais | Sim (JWT) |

> Para acessar endpoints protegidos no Swagger: faça login, copie o token, clique em **"Authorize"** e cole `Bearer SEU_TOKEN`.

---

## Tratamento de Exceções

A API possui um **middleware global** (`ExceptionHandlingMiddleware`) que captura exceções e retorna respostas JSON padronizadas, garantindo que a aplicação nunca quebre abruptamente. Captura exceções específicas:
- `RecursoNaoEncontradoException`, `ValidacaoException`, `AutenticacaoException`, `ConflitoException`
- `DbUpdateException` (erros de banco)
- `FormatException`, `TimeoutException`

---

## Diagrama de Fluxo

```mermaid
flowchart TD
    A[App Mobile] -->|REST + JWT| B[API .NET 10]
    B --> C[Controllers]
    C --> D[Repositories - EF Core]
    D --> E[(SQLite agrospace.db)]
    C --> F[Services - Geração de Alertas]
    F --> G[Culturas: Soja/Milho/Café<br/>calculam risco]
```

---

## Evidências de Execução

Os prints da API em execução estão na pasta **`evidencias/`**:
- Login retornando token JWT
- Endpoint protegido bloqueando acesso sem token (401)
- Endpoint retornando dados com token válido (200)
- Documentação Swagger com todos os endpoints

---

João Boht — RM 558690 — Global Solution FIAP 2026/1
