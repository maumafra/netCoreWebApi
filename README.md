## 🧪 Desafio Técnico - Desenvolvedor .NET Core
📝 Descrição

Crie uma pequena aplicação web com API em ASP.NET Core e, opcionalmente, uma interface simples em React ou Postman para testar os endpoints.

## ▶️ Como rodar o projeto

### 🔙 Backend (.NET Core)

1. Restaure os pacotes:
```bash
dotnet restore
```

2. Execute as migrações e crie o banco:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

3. Execute a aplicação:
```bash
dotnet run
```

Acesse `http://localhost:5000/swagger` para testar os endpoints.

--- 
## 📦 Entrega

- Repositório GitHub com:  
  - Código fonte da API
  - README com instruções para rodar (via Swagger)
  
---