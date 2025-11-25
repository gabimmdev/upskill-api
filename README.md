# Upskill API

API para gerenciar usuários, habilidades e vagas de emprego.

## Integrantes
+ Gabriela Gomes Cezar - rm556941
+ Felipe de Santana Santos - rm558916
+  Emily Maria de Oliveira Macedo - rm554882

## Visão Geral do Projeto

Esta API fornece endpoints para criar, ler, e gerenciar usuários, habilidades e vagas de emprego. Ela é construída com ASP.NET Core e utiliza um banco de dados SQLite para persistência de dados.

## Primeiros Passos

Para executar este projeto localmente, siga estas etapas:

1. **Clone o repositório:**
   ```bash
   git clone https://github.com/seu-usuario/upskill-api.git
   cd upskill-api
   ```

2. **Execute a aplicação:**
   ```bash
   dotnet run --project upskill-api/upskill-api.csproj
   ```

A API estará disponível em `http://localhost:5067`.

## Endpoints da API

### Usuários (`/api/users`)

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/users` | Retorna uma lista paginada de usuários. |
| `GET` | `/api/users/{id}` | Retorna um usuário específico pelo seu ID. |
| `POST` | `/api/users` | Cria um novo usuário. |

**`GET /api/users`**

Retorna uma lista de usuários. Suporta paginação através de query parameters `page` e `pageSize`.

* **Exemplo de Requisição:**
  ```http
  GET http://localhost:5067/api/users?page=1&pageSize=5
  ```

* **Exemplo de Resposta:**
  ```json
  [
    {
      "id": 1,
      "name": "João da Silva",
      "email": "joao.silva@example.com",
      "profileSummary": "Desenvolvedor .NET Sênior com 10 anos de experiência.",
      "skillIds": [1, 2]
    }
  ]
  ```

**`GET /api/users/{id}`**

Retorna um usuário específico.

* **Exemplo de Requisição:**
  ```http
  GET http://localhost:5067/api/users/1
  ```

* **Exemplo de Resposta:**
  ```json
  {
    "id": 1,
    "name": "João da Silva",
    "email": "joao.silva@example.com",
    "profileSummary": "Desenvolvedor .NET Sênior com 10 anos de experiência.",
    "skillIds": [1, 2]
  }
  ```

**`POST /api/users`**

Cria um novo usuário.

* **Exemplo de Requisição:**
  ```http
  POST http://localhost:5067/api/users
  Content-Type: application/json

  {
    "name": "Maria Oliveira",
    "email": "maria.oliveira@example.com",
    "profileSummary": "Gerente de Projetos com certificação PMP.",
    "skillIds": [3]
  }
  ```

* **Exemplo de Resposta:**
  ```json
  {
    "id": 2,
    "name": "Maria Oliveira",
    "email": "maria.oliveira@example.com",
    "profileSummary": "Gerente de Projetos com certificação PMP.",
    "skillIds": [3]
  }
  ```

### Skills (`/api/skills`)

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/skills` | Retorna uma lista paginada de habilidades. |
| `POST` | `/api/skills` | Cria uma nova habilidade. |
| `GET` | `/api/skills/{id}` | Retorna uma habilidade específica pelo seu ID. |

**`GET /api/skills`**

Retorna uma lista de habilidades. Suporta paginação através de query parameters `page` e `pageSize`.

* **Exemplo de Requisição:**
  ```http
  GET http://localhost:5067/api/skills?page=1&pageSize=10
  ```

* **Exemplo de Resposta:**
  ```json
  [
    {
      "id": 1,
      "name": "C#"
    },
    {
      "id": 2,
      "name": ".NET"
    }
  ]
  ```

**`POST /api/skills`**

Cria uma nova habilidade.

* **Exemplo de Requisição:**
  ```http
  POST http://localhost:5067/api/skills
  Content-Type: application/json

  {
    "name": "SQL Server"
  }
  ```

* **Exemplo de Resposta:**
  ```json
  {
    "id": 3,
    "name": "SQL Server"
  }
  ```

**`GET /api/skills/{id}`**

Retorna uma habilidade específica.

* **Exemplo de Requisição:**
  ```http
  GET http://localhost:5067/api/skills/1
  ```

* **Exemplo de Resposta:**
  ```json
  {
    "id": 1,
    "name": "C#"
  }
  ```

### Jobs (`/api/jobs`)

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/jobs` | Retorna uma lista paginada de vagas. |
| `GET` | `/api/jobs/{id}` | Retorna uma vaga específica pelo seu ID. |
| `POST` | `/api/jobs` | Cria uma nova vaga. |
| `DELETE` | `/api/jobs/{id}` | Exclui uma vaga. |

**`GET /api/jobs`**

Retorna uma lista de vagas. Suporta paginação através de query parameters `page` e `pageSize`.

* **Exemplo de Requisição:**
  ```http
  GET http://localhost:5067/api/jobs?page=1&pageSize=5
  ```

* **Exemplo de Resposta:**
  ```json
  [
    {
      "id": 1,
      "title": "Desenvolvedor Backend .NET",
      "company": "Tech Solutions Inc.",
      "description": "Buscamos um desenvolvedor backend com experiência em .NET para se juntar à nossa equipe.",
      "requiredSkills": [
        {
          "id": 1,
          "name": "C#"
        },
        {
          "id": 2,
          "name": ".NET"
        }
      ]
    }
  ]
  ```

**`GET /api/jobs/{id}`**

Retorna uma vaga específica.

* **Exemplo de Requisição:**
  ```http
  GET http://localhost:5067/api/jobs/1
  ```

* **Exemplo de Resposta:**
  ```json
  {
    "id": 1,
    "title": "Desenvolvedor Backend .NET",
    "company": "Tech Solutions Inc.",
    "description": "Buscamos um desenvolvedor backend com experiência em .NET para se juntar à nossa equipe.",
    "requiredSkills": [
      {
        "id": 1,
        "name": "C#"
      },
      {
        "id": 2,
        "name": ".NET"
      }
    ]
  }
  ```

**`POST /api/jobs`**

Cria uma nova vaga.

* **Exemplo de Requisição:**
  ```http
  POST http://localhost:5067/api/jobs
  Content-Type: application/json

  {
    "title": "Engenheiro de DevOps",
    "company": "Cloud Services Ltda.",
    "description": "Procuramos um engenheiro de DevOps com experiência em Azure e Docker.",
    "requiredSkillIds": [4, 5]
  }
  ```

* **Exemplo de Resposta:**
  ```json
  {
    "id": 2,
    "title": "Engenheiro de DevOps",
    "company": "Cloud Services Ltda.",
    "description": "Procuramos um engenheiro de DevOps com experiência em Azure e Docker.",
    "requiredSkills": []
  }
  ```

**`DELETE /api/jobs/{id}`**

Exclui uma vaga.

* **Exemplo de Requisição:**
  ```http
  DELETE http://localhost:5067/api/jobs/1
  ```

* **Resposta:**
  `204 No Content`

## Testando os Endpoints

Para testar os endpoints, você pode usar o arquivo `tests.http` que se encontra na raiz do projeto. Este arquivo contém exemplos de requisições para todos os endpoints da API.

Você pode executar essas requisições usando a extensão [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) para Visual Studio Code ou uma ferramenta similar.

## Estrutura do Projeto

A estrutura do projeto segue o padrão de uma aplicação ASP.NET Core Web API:

```
.
├── Controllers/  # Controladores da API
├── Data/         # Contexto do banco de dados
├── DTOs/         # Data Transfer Objects
├── Helpers/      # Classes de ajuda
├── Models/       # Modelos de domínio
├── Properties/   # Configurações de inicialização
├── Repositories/ # Repositórios genéricos
├── Services/     # Serviços de negócio
├── appsettings.json # Configurações da aplicação
├── Program.cs    # Ponto de entrada da aplicação
└── upskill-api.csproj # Arquivo de projeto
```

## Contribuindo

Contribuições são bem-vindas! Sinta-se à vontade para abrir uma issue ou enviar um pull request.

## Banco de Dados

O projeto utiliza o **SQLite** como banco de dados, configurado no arquivo `appsettings.json`. O arquivo do banco de dados (`upskill.db`) será criado automaticamente na raiz do projeto na primeira vez que a aplicação for executada.

## Integração com Inteligência Artificial

O projeto possui um sistema de processamento em segundo plano que utiliza um serviço de IA para analisar perfis de usuários e descrições de vagas. Este processo é enfileirado e executado de forma assíncrona.

- **`IAQueue`**: Uma fila singleton que armazena as requisições de análise.
- **`IAWorkerService`**: Um serviço hospedado que consome a fila e delega o trabalho para um `IAIService`.

Existem duas implementações para o `IAIService`:

1.  **`MockAIService` (Padrão):** Uma implementação de mock que simula o processamento da IA. É usada por padrão se nenhuma chave de API for fornecida.
2.  **`HuggingFaceAIService`:** Uma implementação que se integra com a API da Hugging Face. Para usá-la, você deve configurar a sua chave de API como uma variável de ambiente ou no arquivo `appsettings.json`:

    ```json
    {
      "HUGGINGFACE_API_KEY": "sua_chave_de_api_aqui"
    }
    ```
