# 📚 Gerenciador de Livraria 📖

API REST desenvolvida em ASP.NET Core para gerenciar um catálogo de livros. Ela permite consultar, cadastrar, atualizar e remover livros por meio de endpoints HTTP, com validações para preservar a consistência dos dados.

> **Nota:** neste estágio do projeto, os dados são mantidos somente em memória — o catálogo é iniciado vazio e todo o conteúdo é perdido ao reiniciar a aplicação. A adição de persistência está prevista como evolução futura.


## Índice

- [Objetivo e utilidade](#objetivo-e-utilidade)
- [Funcionalidades](#funcionalidades)
- [Tecnologias utilizadas](#tecnologias-utilizadas)
- [Estrutura do projeto](#estrutura-do-projeto)
- [Pré-requisitos](#pré-requisitos)
- [Instalação e execução](#instalação-e-execução)
- [Como usar a API](#como-usar-a-api)
- [Endpoints](#endpoints)
- [Gêneros aceitos](#gêneros-aceitos)
- [Exemplos com curl](#exemplos-com-curl)
- [Respostas de erro](#respostas-de-erro)
- [Próximas implementações](#próximas-implementações)
- [Como contribuir](#como-contribuir)

---

## Objetivo e utilidade

O projeto é uma implementação enxuta de um CRUD (*Create, Read, Update, Delete*) para um cenário de livraria. Ele resolve a necessidade de controlar informações essenciais de livros — identificação, título, autor, gêneros, preço e estoque — por uma interface de API.

Além de servir como base para integrar um front-end ou outro serviço, o projeto demonstra práticas importantes de APIs em .NET:

- organização em controllers, DTOs de comunicação, validações e tratamento de exceções;
- uso apropriado de códigos HTTP para sucesso e falhas;
- prevenção de IDs duplicados e de mais de um livro cadastrado para o mesmo autor;
- padronização de mensagens de erro;
- documentação interativa da API no ambiente de desenvolvimento.

---

## Funcionalidades

- Lista todos os livros cadastrados.
- Pesquisa um livro pelo seu ID.
- Cadastra um livro novo.
- Atualiza um livro existente pelo ID informado na URL.
- Exclui um livro pelo ID.
- Valida a estrutura do corpo da requisição com *Data Annotations*.
- Aceita um ou mais gêneros separados por vírgula, desde que todos pertençam à lista permitida.
- Padroniza automaticamente a escrita dos gêneros (primeira letra maiúscula, restante minúsculo) antes de validar e salvar.
- Retorna erros de validação e de recurso não encontrado com o status HTTP adequado.
- Registra e responde de forma padronizada a exceções não tratadas com `500 Internal Server Error`.

---

## Tecnologias utilizadas

- **C#** — linguagem da aplicação.
- **.NET 10** (`net10.0`) — plataforma e runtime alvo.
- **ASP.NET Core Web API** — criação dos controllers, roteamento, serialização JSON e pipeline HTTP.
- **Microsoft.AspNetCore.OpenApi** — geração do documento OpenAPI no ambiente de desenvolvimento.
- **Scalar.AspNetCore** — interface web interativa para explorar e testar a API.
- **Data Annotations** — validação básica das propriedades do livro.

---

## Estrutura do projeto

```text
GerenciadorDeLivraria/
├── Communication/
│   ├── BookJson.cs                 # Contrato JSON de um livro e regras de validação do modelo
│   └── ResponseJson.cs             # Contrato padronizado para mensagens de resposta
├── Controllers/
│   ├── Shared/
│   │   └── BaseApiController.cs    # Rota comum, lista em memória e conversão de validações em respostas HTTP
│   └── BookListController.cs       # Endpoints CRUD do catálogo de livros
├── Handlers/
│   └── GlobalExceptionHandler.cs   # Registro e resposta para exceções não tratadas
├── Properties/
│   └── launchSettings.json         # Perfis locais HTTP/HTTPS e URLs de desenvolvimento
├── Validations/
│   ├── BookValidator.cs            # Regras de negócio para cadastro, atualização, gêneros e lista
│   └── ValidationResult.cs          # Resultado interno das validações de negócio
├── ListGenres.cs                   # Enumeração dos gêneros aceitos
├── Program.cs                      # Configuração de serviços e do pipeline da aplicação
├── GerenciadorDeLivraria.csproj    # Projeto, framework alvo e dependências NuGet
├── GerenciadorDeLivraria.http      # Arquivo de requisições para clientes compatíveis (ex.: Visual Studio)
├── appsettings.json                # Configurações gerais, incluindo logging
└── appsettings.Development.json    # Ajustes de configuração para desenvolvimento
```

As pastas `bin/` e `obj/`, quando presentes, são geradas pelo processo de compilação e não fazem parte do código-fonte da aplicação.

---

## Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0) ou versão compatível com `net10.0`.
- Um terminal (PowerShell, Terminal, Bash ou similar).
- Opcionalmente, uma ferramenta para chamadas HTTP, como `curl`, Postman, Insomnia ou a interface Scalar incluída no projeto.

---

## Instalação e execução

Os mesmos comandos funcionam em Windows, macOS e Linux, desde que o .NET SDK esteja instalado e disponível no `PATH`.

1. Clone o repositório e entre na pasta do projeto:

   ```bash
   git clone <URL_DO_REPOSITORIO>
   cd GerenciadorDeLivraria
   ```

   Se você já possui os arquivos localmente, basta abrir um terminal nesta pasta.

2. Restaure as dependências:

   ```bash
   dotnet restore
   ```

3. Compile para verificar a instalação:

   ```bash
   dotnet build
   ```

4. Execute a API com o perfil HTTP:

   ```bash
   dotnet run --launch-profile http
   ```

   Por padrão, ela ficará disponível em `http://localhost:5198`.

   Para utilizar HTTPS em desenvolvimento, execute:

   ```bash
   dotnet run --launch-profile https
   ```

   Nesse perfil, a API usa `https://localhost:7123` e também expõe HTTP na porta `5198`. Caso seja a primeira execução HTTPS na máquina, talvez seja necessário confiar no certificado de desenvolvimento:

   ```bash
   dotnet dev-certs https --trust
   ```

5. Com o ambiente definido como `Development` — como nos perfis fornecidos — abra `http://localhost:5198/scalar` para consultar e testar a documentação interativa. O documento OpenAPI também é exposto em `http://localhost:5198/openapi/v1.json`.

---

## Como usar a API

A rota base é:

```text
/api/booklist
```

As URLs são convertidas para minúsculas pela configuração de roteamento. Todos os corpos de requisição devem ser enviados como JSON, com o cabeçalho `Content-Type: application/json`.

### Formato de livro válido

```json
{
  "id": 1,
  "title": "O Hobbit",
  "author": "J. R. R. Tolkien",
  "genre": "Fantasia, Aventura",
  "price": 59.9,
  "stock": 12
}
```

| Campo | Regra |
| --- | --- |
| `id` | inteiro maior que zero e único |
| `title` | obrigatório, entre 2 e 120 caracteres |
| `author` | obrigatório, entre 2 e 120 caracteres; só um livro por autor é permitido |
| `genre` | obrigatório, entre 2 e 100 caracteres; pode ter vários valores separados por vírgula |
| `price` | decimal maior que zero |
| `stock` | inteiro maior ou igual a zero |

Por que só um livro por autor? A regra existe para incentivar o leitor a concluir a leitura de um título antes de adicionar outro do mesmo autor à lista — evitando o efeito de acúmulo de livros não lidos. Tentar cadastrar um segundo livro de um autor já presente no catálogo retorna 409 Conflict.

### Gêneros aceitos

O campo `genre` aceita um ou mais valores separados por vírgula, desde que cada um corresponda a um dos gêneros abaixo:

- Ficção
- Romance
- Fantasia
- Terror
- Suspense
- Mistério
- Drama
- Aventura
- Distopia
- Biografia
- Filosofia
- Autoajuda
- Poesia

**Normalização automática:** antes de validar e salvar, cada gênero enviado é convertido para o formato "primeira letra maiúscula, restante minúsculo". Ou seja, `"ROMANCE"`, `"romance"` e `"RoManCe"` são todos salvos como `"Romance"` — a validação não é sensível a maiúsculas/minúsculas na prática.

**Exemplo de valor válido:**

```json
"genre": "Fantasia, Aventura"
```

### Endpoints

| Método | Endpoint | Descrição | Respostas principais |
| --- | --- | --- | --- |
| `GET` | `/api/booklist` | Lista todos os livros. | `200`, `404` se a lista estiver vazia |
| `GET` | `/api/booklist/{id}` | Obtém o livro com o ID informado. | `200`, `404` |
| `POST` | `/api/booklist` | Cadastra um livro. | `201`, `400`, `409` |
| `PUT` | `/api/booklist/{id}` | Atualiza o livro associado ao ID da URL. | `200`, `400`, `404`, `409` |
| `DELETE` | `/api/booklist/{id}` | Exclui o livro associado ao ID da URL. | `204`, `404` |


### Exemplos com `curl`

Liste os livros:

```bash
curl http://localhost:5198/api/booklist
```

Resposta esperada (200 OK):

```json
[
  {
    "id": 1,
    "title": "O Hobbit",
    "author": "J. R. R. Tolkien",
    "genre": "Fantasia, Aventura",
    "price": 59.9,
    "stock": 12
  }
]
```

Cadastre um livro:

```bash
curl -i -X POST http://localhost:5198/api/booklist \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "title": "O Hobbit",
    "author": "J. R. R. Tolkien",
    "genre": "Fantasia, Aventura",
    "price": 59.90,
    "stock": 12
  }'
```

Resposta esperada (`201 Created`):

```json
{
  "message": "Livro 'O Hobbit' adicionado com sucesso!"
}
```

Liste os livros:

```bash
curl http://localhost:5198/api/booklist
```

Busque um livro:

```bash
curl http://localhost:5198/api/booklist/1
```

Atualize o livro. O ID na URL identifica o registro; o JSON abaixo passa a ser o conteúdo armazenado:

```bash
curl -i -X PUT http://localhost:5198/api/booklist/1 \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "title": "O Hobbit: edição revisada",
    "author": "J. R. R. Tolkien",
    "genre": "Fantasia, Aventura",
    "price": 69.90,
    "stock": 8
  }'
```

Remova o livro:

```bash
curl -i -X DELETE http://localhost:5198/api/booklist/1
```

### Testando com o arquivo .http

O projeto inclui `GerenciadorDeLivraria.http` com requisições prontas para todos os endpoints.

- No Visual Studio: rode o projeto com `F5` ou `Ctrl+F5`, depois abra o arquivo e pressione `Ctrl+Alt+R` sobre a requisição desejada.
- No VS Code: instale a extensão [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client), suba a API com `dotnet run --launch-profile http` e clique em "Send Request" acima de cada bloco.

### Respostas de erro

As regras de negócio retornam um objeto de mensagem, por exemplo:

```json
{
  "message": "Livro não encontrado."
}
```

Situações como ID repetido ou autor já cadastrado retornam `409 Conflict`; gênero inválido retorna `400 Bad Request`; consultas de recursos inexistentes retornam `404 Not Found`. As validações automáticas do ASP.NET Core para campos obrigatórios, tamanhos e intervalos também podem produzir uma resposta de validação `400`.

Exceções não tratadas são registradas no log e recebem a resposta:

```json
{
  "message": "Erro interno no servidor."
}
```

com status `500 Internal Server Error`.

## Próximas implementações

O projeto está em evolução contínua como exercício de aprofundamento em backend. Os próximos passos planejados incluem:

- **Persistência em banco de dados** — substituir o armazenamento em memória por um banco relacional, mantendo os dados entre reinicializações.
- **Autenticação e autorização** — adicionar controle de acesso aos endpoints.
- **Paginação, filtros e busca textual** — melhorar a consulta do catálogo para volumes maiores de dados.
- **Suíte de testes automatizados** — cobrir os controllers e as regras de validação com testes unitários e de integração.

Atualmente, o catálogo é mantido somente em memória, então seu conteúdo é reiniciado a cada execução da aplicação, isso faz parte do escopo atual do projeto, com persistência prevista na lista acima.

## Como contribuir

1. Crie um *fork* do repositório e uma branch para sua alteração.
2. Implemente a melhoria mantendo a organização atual do projeto.
3. Execute `dotnet build` para confirmar que não há erros de compilação.
4. Descreva claramente a mudança em um *pull request*.

Contribuições úteis incluem a persistência em banco de dados, testes automatizados, paginação, autenticação e melhorias de documentação.