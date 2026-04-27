content = """# 📚 BooksRegister API

Uma API simples em C# desenvolvida para gerenciar um catálogo de livros. Este projeto foi criado com fins de estudo sobre os fundamentos do **ASP.NET Core**, manipulação de dados em memória e validações.

## 🚀 Tecnologias Utilizadas
* **C#** (Linguagem principal)
* **ASP.NET Core Controllers** (Estrutura da API)
* **Data Annotations** (Validação de dados)
* **Enums** (Organização de gêneros)
* **In-Memory Storage** (Armazenamento volátil via listas estáticas)

## 🛠️ Funcionalidades
* **Cadastro de Livros:** Permite adicionar novos títulos validando campos obrigatórios e duplicidade.
* **Listagem:** Exibe todos os livros armazenados na memória.
* **Atualização:** Permite alterar informações de um livro existente via ID (`Guid`).
* **Remoção:** Exclui livros do catálogo.
* **Validações Inteligentes:** Impede preços negativos, estoque inválido e gêneros não cadastrados através de Data Annotations.

## 📖 Como Usar o Enum de Gêneros
Os livros podem ser cadastrados sob os seguintes gêneros definidos no `BooksEnum`:
* `0` - Romance
* `1` - Ação
* `2` - Aventura
* `3` - Mistério

## 📋 Exemplo de Request (POST)
Para criar um livro, envie um JSON para o endpoint `/Books`:

```json
{
  "title": "O Senhor dos Anéis",
  "author": "J.R.R. Tolkien",
  "genre": 2,
  "price": 59.90,
  "stock": 10
}