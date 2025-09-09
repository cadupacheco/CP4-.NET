# 📚 BibliotecaMongo

Aplicação **ASP.NET Core MVC** integrada com **MongoDB**, desenvolvida
para gerenciar livros e seus autores utilizando a técnica de **embedding
de documentos** (autores são armazenados diretamente dentro do documento
`Livro`).

------------------------------------------------------------------------

## 🚀 Funcionalidades

-   CRUD completo de Livros (Create, Read, Update, Delete).
-   Armazenamento de autores diretamente dentro do documento do livro
    (**embedding**).
-   Validação de dados com **DataAnnotations**.
-   Paginação e pesquisa de livros por título e autor.
-   API REST com suporte a **Swagger**.
-   Conexão com **MongoDB** local, em Docker ou na nuvem (MongoDB
    Atlas).

------------------------------------------------------------------------

## 🛠️ Tecnologias Utilizadas

-   **ASP.NET Core MVC** (.NET 6/7/8)
-   **MongoDB.Driver**
-   **Swashbuckle.AspNetCore** (Swagger/OpenAPI)
-   **C#**
-   **Razor Views**

------------------------------------------------------------------------

## 📂 Estrutura de Pastas

    BibliotecaMongo/
    ├── Controllers/        # Controladores MVC
    ├── Models/             # Classes Livro e Autor
    ├── Data/               # Configuração MongoDB
    ├── Services/           # Repositório de Livros
    ├── Views/Livros/       # Views Razor (CRUD)
    ├── appsettings.json    # Configuração do MongoDB
    ├── Program.cs          # Configuração da aplicação
    └── README.md           # Este arquivo

------------------------------------------------------------------------

## ⚙️ Requisitos

-   [.NET 6/7/8 SDK](https://dotnet.microsoft.com/en-us/download)
-   [MongoDB Community
    Server](https://www.mongodb.com/try/download/community) **ou**
    [Docker](https://www.docker.com/) **ou** [MongoDB
    Atlas](https://www.mongodb.com/atlas)

------------------------------------------------------------------------

## ▶️ Como Rodar o Projeto

### 1. Clonar o repositório

``` bash
git clone https://github.com/seu-usuario/BibliotecaMongo.git
cd BibliotecaMongo
```

### 2. Configurar o MongoDB

No arquivo `appsettings.json`, ajuste a string de conexão:

``` json
"MongoDb": {
  "ConnectionString": "mongodb://localhost:27017",
  "DatabaseName": "BibliotecaDb",
  "BooksCollectionName": "livros"
}
```

### 3. Restaurar pacotes e compilar

``` bash
dotnet restore
dotnet build
```

### 4. Rodar a aplicação

``` bash
dotnet run
```

Acesse: - **Interface MVC** → http://localhost:5000/Livros\
- **Swagger (API REST)** → http://localhost:5000/swagger

------------------------------------------------------------------------

## 🐳 Rodando com Docker (opcional)

### Subir MongoDB no Docker

``` bash
docker run -d -p 27017:27017 --name mongodb mongo:6.0
```

### Subir a aplicação com Dockerfile

Na raiz do projeto, crie um `Dockerfile`:

``` dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BibliotecaMongo.dll"]
```

Buildar e rodar:

``` bash
docker build -t biblioteca-mongo .
docker run -d -p 8080:8080 --name biblioteca-app biblioteca-mongo
```

------------------------------------------------------------------------

## 👨‍💻 Desenvolvedores

-   **Carlos Eduardo Rodrigues Coelho Pacheco** -- RM557323\
-   **Pedro Augusto Costa Ladeira** -- RM558514

------------------------------------------------------------------------
