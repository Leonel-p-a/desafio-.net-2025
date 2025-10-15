# Projeto Cadastro de Produtos - ASP.NET MVC

## Visão Geral

Este projeto é um sistema de cadastro de produtos desenvolvido utilizando **ASP.NET MVC**. O objetivo principal é permitir o gerenciamento completo de produtos, incluindo funcionalidades de listagem, criação, edição, exclusão e visualização detalhada de produtos.

O projeto segue a arquitetura **MVC (Model-View-Controller)**, que promove a separação de responsabilidades, facilitando a manutenção, escalabilidade e testabilidade do sistema.

---

## Arquitetura do Projeto

### MVC (Model-View-Controller)

O projeto está estruturado de acordo com o padrão MVC:

- **Model (ViewModels):**
  Representa os dados da aplicação e as regras de negócio. Aqui são definidos os objetos utilizados para comunicação com as Views (ViewModels).

- **View (Views Razor):**
  Responsável pela interface com o usuário. Utiliza arquivos `.cshtml` que combinam HTML e Razor Syntax para renderizar dados dinâmicos provenientes do Controller.

- **Controller (Controllers):**
  Atua como intermediário entre Model e View. Recebe requisições do usuário, processa dados através dos ViewModels e retorna respostas adequadas através das Views.

---

## Estrutura de Pastas

```
/Cadastro
│
├── /Controllers
│   └── ProductsController.cs       # Controlador responsável pelas ações de produtos
│
├── /ViewModels
│   └── ProductViewModel.cs         # ViewModel para interação com as Views
│
├── /Interfaces
│   └── IProductViewModelService.cs # Interface para serviço de produtos e clientes
│
├── /Services
│   └── ProductViewModelService.cs  # Implementação do serviço de produtos
│
├── /Views
│   ├── /Products
│   │   ├── Index.cshtml            # Lista de produtos
│   │   ├── Create.cshtml           # Formulário de criação
│   │   ├── Edit.cshtml             # Formulário de edição
│   │   ├── Delete.cshtml           # Confirmação de exclusão
│   │   └── Details.cshtml          # Visualização detalhada de um produto
│   └── /Shared
│       ├── _Layout.cshtml          # Layout principal do sistema
│       └── _ValidationScriptsPartial.cshtml # Scripts de validação
│
├── /wwwroot
│   └── CSS, JS, imagens            # Arquivos estáticos
│
├── appsettings.json                # Configurações gerais do projeto
└── Program.cs                      # Ponto de entrada da aplicação
```

---

## Funcionalidades do Sistema

- **Listar Produtos:** Visualizar todos os produtos cadastrados em uma tabela dinâmica.
- **Adicionar Produto:** Criar um novo produto através de um formulário com validações.
- **Editar Produto:** Alterar informações de um produto existente.
- **Excluir Produto:** Remover um produto do sistema com confirmação.
- **Detalhes do Produto:** Visualizar informações detalhadas de um produto específico.

---

## Camada de Serviço (Service Layer)

O projeto utiliza uma camada de serviço (`ProductViewModelService`) responsável por:

- Implementar regras de negócio específicas.
- Gerenciar operações de CRUD utilizando ViewModels.
- Garantir que as operações de persistência e validação estejam centralizadas.

A interface `IProductViewModelService` define os métodos disponíveis, promovendo **inversão de dependência**, facilitando testes unitários e manutenção futura.

---

## Fluxo de Dados

1. O **usuário** interage com a **View** (ex.: clicar em "Adicionar Produto").
2. A **View** envia a requisição para o **Controller** (`ProductsController`).
3. O **Controller** chama o **Service** (`ProductViewModelService`) para processar os dados.
4. O **Service** atualiza o **Model** (ou consulta os dados existentes).
5. O **Controller** retorna a **View** apropriada com os dados processados.

---

## Convenções e Boas Práticas

- **ViewModels:** Utilizados para separar a camada de apresentação da camada de dados.
- **Validações:** Implementadas tanto no lado servidor (DataAnnotations) quanto no lado cliente (JavaScript/Razor).
- **Organização de pastas:** Estrutura clara, seguindo o padrão MVC.
- **Dependência e injeção de serviços:** Usando interfaces para desacoplar lógica de negócio do controller.

---

## Requisitos do Sistema

- .NET 6 ou superior
- Visual Studio 2022 ou VS Code com extensão C#
- SQL Server (ou outro banco de dados compatível, configurável via `appsettings.json`)

---

## Como Rodar o Projeto

1. Clone o repositório:
```bash
git clone <url-do-repositorio>
```

2. Abra a solução no Visual Studio.

3. Restaure os pacotes NuGet:
```bash
dotnet restore
```

4. Configure a string de conexão no `appsettings.json`.

5. Rode a aplicação:
```bash
dotnet run
```

6. Acesse via navegador:
```
https://localhost:5001
```

---

## Considerações Finais

Este projeto é uma base sólida para aplicações ASP.NET MVC de pequeno e médio porte. Seguindo o padrão MVC, a separação de responsabilidades, ViewModels e camada de serviço, o código se mantém limpo, testável e escalável.

Futuras melhorias podem incluir:

- Implementação de autenticação e autorização.
- Paginação e filtros avançados na listagem de produtos.
- Testes unitários e integração.
- Integração com uma API externa para produtos.