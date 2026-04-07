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

3. Execute a configuração de Desenvolvedor:
```bash
$Env:ASPNETCORE_ENVIRONMENT = "Development"
```

4. Execute a aplicação:
```bash
dotnet run
```

Acesse `http://localhost:5000/swagger` para testar os endpoints.

<img width="1460" height="756" alt="image" src="https://github.com/user-attachments/assets/24e22d54-6ffc-4ed1-8971-95c8c78f944d" />


--- 
## 📦 Entrega

- Repositório GitHub com:  
  - Código fonte da API
  - README com instruções para rodar (via Swagger)
  
---
