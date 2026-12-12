# LHPet — Aplicação Web ASP.NET Core MVC

Projeto web desenvolvido em **.NET 6 (ASP.NET Core MVC)** para a clínica veterinária **LH-Pet**, estruturado em camadas (**Model**, **View** e **Controller**) sem banco de dados nesta etapa inicial, pronto para futura migração de persistência.

- **Autor:** Ytalo Daniel
- **Tutor:** Tutor Senai

## Arquitetura Implementada

- **Models (`Models/`):**
  - `Cliente.cs`: propriedades `Id`, `Nome`, `Cpf`, `Email` e `Paciente`, com construtor parametrizado e construtor padrão.
  - `Fornecedor.cs`: propriedades `Id`, `Nome`, `Cnpj` e `Email`, com construtor parametrizado e construtor padrão.
- **Controller (`Controllers/HomeController.cs`):**
  - Instancia os 5 objetos `Cliente` e 5 objetos `Fornecedor` solicitados na atividade, armazena em `listaClientes` e `listaFornecedores` e envia à View via `ViewBag.listaClientes` e `ViewBag.listaFornecedores`.
  - Inclui ações `[HttpPost]` protegidas com `ValidateAntiForgeryToken` (`CadastrarCliente`, `RemoverCliente`, `CadastrarFornecedor`, `RemoverFornecedor`) para tornar o painel totalmente interativo em memória.
- **Views (`Views/Home/Index.cshtml` e `Views/Shared/_Layout.cshtml`):**
  - Utiliza o template Bootstrap fornecido pela equipe front-end com laços `@foreach` para exibir clientes e fornecedores, complementado por cards de resumo, busca em tempo real e modais funcionais de cadastro.

## Como Executar Localmente

1. Extraia a pasta `LHPet` e abra o terminal dentro dela.
2. Execute:
   ```bash
   dotnet run
   ```
3. Abra no navegador o endereço exibido no terminal (ex.: `https://localhost:7072` ou `http://localhost:5103`).
