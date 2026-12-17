# Recipes API

Boas-vindas ao repositório `Recipes API`.

Para realizar o projeto, atente-se a cada passo descrito;

Aqui, você vai encontrar os detalhes de como estruturar o desenvolvimento do seu projeto a partir desse repositório, utilizando uma branch específica e um _Pull Request_ para colocar seus códigos.

## 🧑‍💻 O que deverá ser desenvolvido

Você irá desenvolver uma API para administração de receitas.

## Como Desenvolver

<details>
<summary><strong>🤷🏽‍♀️ Como corrigir automaticamente?</strong></summary>

Para corrigir o seu desenvolvimento através do avaliador automático, você deverá criar um _Pull Request_ neste repositório.

</details>
  
<details>
  <summary><strong>Habilidades a serem trabalhadas</strong></summary>

Neste projeto iremos sintetizar todos os apredizados da seção.

</details>

<details>
<summary>‼️ Antes de começar a desenvolver</summary>

1. Clone o repositório

   - Copie o endereço SSH do repositório e use-o para cloná-lo em sua máquina:
     - Por exemplo: `git clone git@github.com:tryber/xxxx.git`.

     <details><summary>🖼️ Local do endereço SSH na página inicial do repositório:</summary>

     ![endereço SSH do repositório](./images/github-ssh-repo.png)

     </details>
   - Entre no diretório do repositório que você acabou de clonar:
     - `cd <diretório-do-repo>`

2. Crie uma branch a partir da branch `main`

   - Verifique que você está na branch `main`
     - Exemplo: `git branch`
   - Se não estiver, mude para a branch `main`
     - Exemplo: `git checkout main`
   - Agora crie uma branch à qual você vai submeter os `commits` do seu desenvolvimento
     - Exemplo: `git checkout -B joãozinho-xxx`

3. Para cada etapa do desenvolvimento, adicione as mudanças ao _stage_ do Git e faça um `commit`

   - Verifique que as mudanças ainda não estão no _stage_
     - Exemplo: `git status` (devem aparecer listadas as alterações realizadas em vermelho)
   - Adicione o novo arquivo ao _stage_ do Git
     - Exemplo:
       - `git add .` (adicionando todas as mudanças - _que estavam em vermelho_ - ao stage do Git)
       - `git status` (devem aparecer listadas as alterações realizadas em verde)
   - Faça o `commit` inicial
     - Exemplo:
       - `git commit -m 'Iniciando o desenvolvimento X! #VQV 🚀'` (fazendo o primeiro commit)
       - `git status` (deve aparecer uma mensagem tipo _nothing to commit_ )

4. Adicione a sua branch com o novo `commit` ao repositório remoto

   - Usando o exemplo anterior: `git push -u origin joãozinho-sd-0x-project-x`

5. Crie um novo `Pull Request` _(PR)_

   - Vá até a página de _Pull Requests_ do repositório no GitHub.
      <details><summary>🖼️ Local da página de Pull Requests no repositório:</summary>

     ![endereço SSH do repositório](./images/github-pr-open.png)

     </details>
   - Clique no botão verde _"New pull request"_
   - Clique na caixa de seleção _"Compare"_ e escolha a sua branch **com atenção**
   - Clique no botão verde _"Create pull request"_
   - Adicione uma descrição para o _Pull Request_ e clique no botão verde _"Create pull request"_
   - **Não se preocupe em preencher mais nada por enquanto!**
   - Volte até a página de _Pull Requests_ do repositório e confira que o seu _Pull Request_ está criado

</details>

<details>
<summary>⌨️ Durante o desenvolvimento</summary>

- Faça `commits` das alterações que você fizer no código regularmente

- Lembre-se de sempre após um (ou alguns) `commits` atualizar o repositório remoto

- Os comandos que você utilizará com mais frequência são:
    1. `git status` _(para verificar o que está em vermelho - fora do stage - e o que está em verde - no stage)_
    2. `git add` _(para adicionar arquivos ao stage do Git)_
    3. `git commit` _(para criar um commit com os arquivos que estão no stage do Git)_
    4. `git push -u nome-da-branch` _(para enviar o commit para o repositório remoto na primeira vez que fizer o `push` de uma nova branch)_
    5. `git push` _(para enviar o commit para o repositório remoto após o passo anterior)_

</details>

## Orientações

<details>
  <summary><strong>🛠 Testes</strong></summary><br />

  O .NET já possui sua própria plataforma de testes.
  
  Este projeto já vem configurado e com suas dependências.

  ### Executando todos os testes

  Para executar os testes com o .NET, execute o comando dentro do diretório de testes do seu projeto `src/<project>.Test.Test`!

  ```
  dotnet test
  ```

  ### Executando um teste específico

  Para executar um teste expecífico, basta executar o comando `dotnet test --filter TestReqXX`, onde `XX` representa o número do requisito.

  Exemplo:

- Para testar o requisito 01

  `dotnet test --filter TestReq01`

- Para testar o requisito 07


  `dotnet test --filter TestReq07`

  :warning: **O avaliador automático não necessariamente avalia seu projeto na ordem em que os requisitos aparecem no readme. Isso acontece para deixar o processo de avaliação mais rápido. Então, não se assuste se isso acontecer, ok?**

</details>

## Requisitos do projeto

### 1. Desenvolva o endpoint GET `/recipe`

<details>
  <summary><strong>Mais informações:</strong></summary>

- O endpoint deve ser acessível através do URL `/recipe`;
- O corpo da requisição é vazio.
- Os dados são manipulados através da service `/Services/RecipeService.cs` já criada.
- A estrutura de recipe são instâncias da classe `Recipe.cs`

* **O que será testado:**

  - Se a requisição for feita com sucesso o resultado retornado deverá ser conforme exibido abaixo, com um status http `200`:
    ```json
    [
	    {
		    "name": "Bolo de cenoura",
		    "recipeType": 1,
        "preparationTime": 0.4,
		    "ingredients": [
  			  "1/2 xícara (chá) de óleo", "..."
        ],
        "directions": "Em um liquidificador, ...",
        "rating": 10
	    },

      /*...*/
    ]
    ```

</details>

### 2. Desenvolva o endpoint GET `/recipe/:name`

<details>
  <summary><strong>Mais informações:</strong></summary>

- O endpoint deve ser acessível através do URL `/recipe/:name`;
- O endpoint irá buscar apenas uma receita consultando pelo `name` da receita
- O corpo da requisição é vazio.
- Os dados são manipulados através da service `/Services/RecipeService.cs` já criada.
- A estrutura de recipe são instâncias da classe `Recipe.cs`

* **O que será testado:**

  - Se a requisição for feita com sucesso o resultado retornado deverá ser conforme exibido abaixo, com um status http `200`:
    ```json
	  {
		  "name": "Bolo de cenoura",
		  "recipeType": 1,
      "preparationTime": 0.4,
		  "ingredients": [
  	    "1/2 xícara (chá) de óleo", "..."
      ],
      "directions": "Em um liquidificador, ...",
      "rating": 10
	  },
    ```

  - Se a requisição não encontrar nenhuma receita que atenda o filtro de nome, o resultado retornado deverá ter um status http `404`:
  - O retorno em json poderá ser o padrão do ASP.NET

</details>

### 3. Desenvolva o endpoint POST `/recipe`

<details>
  <summary><strong>Mais informações:</strong></summary>

- O endpoint deve ser acessível através do URL `/recipe`;
- Os dados são manipulados através da service `/Services/RecipeService.cs` já criada.
- A estrutura de recipe são instâncias da classe `Recipe.cs`
- O corpo da requisição deverá seguir o formato abaixo:
  ```json
  {
	  "Name": "Mousse de maracuja",
	  "RecipeType": 0,
	  "PreparationTime": "0.2",
	  "Ingredients": [
  		"1 lata de leite condensado",
	  ],
	  "Directions": "Em um liquidificador, ...",
	  "Rating": "9"
  }
  ```
* **O que será testado:**

  - Se a requisição for feita com sucesso o resultado retornado deverá ser conforme exibido abaixo, com um status http `201`:
    ```json
    {
  	  "Name": "Mousse de maracuja",
	    "RecipeType": 0,
	    "PreparationTime": "0.2",
	    "Ingredients": [
    		"1 lata de leite condensado",
	    ],
	    "Directions": "Em um liquidificador, ...",
	    "Rating": "9"
    }
    ```
</details>

### 4. Desenvolva o endpoint PUT `/recipe`

<details>
  <summary><strong>Mais informações:</strong></summary>

- O endpoint deve ser acessível através do URL `/recipe`;
- Os dados são manipulados através da service `/Services/RecipeService.cs` já criada.
- A estrutura de recipe são instâncias da classe `Recipe.cs`
- O dado de referência (chave primária) da receita será o `Name`
- O corpo da requisição deverá seguir o formato abaixo:
  ```json
  {
	  "Name": "Mousse de maracuja",
	  "RecipeType": 0,
	  "PreparationTime": "0.2",
	  "Ingredients": [
  		"1 lata de leite condensado",
	  ],
	  "Directions": "Em um liquidificador, ...",
	  "Rating": "9"
  }
  ```
* **O que será testado:**

  - Se a requisição for feita com sucesso o resultado retornado deverá ser um status http `204` sem conteúdo:
  - Se a requisição for feita com erro o resultado retornado deverá ser um status http `400`.

</details>

### 5. Desenvolva o endpoint DEL `/recipe/:name`

<details>
  <summary><strong>Mais informações:</strong></summary>

- O endpoint deve ser acessível através do URL `/recipe/:name`;
- O endpoint irá buscar apenas uma receita consultando pelo `name` da receita
- O corpo da requisição é vazio.
- Os dados são manipulados através da service `/Services/RecipeService.cs` já criada.
- A estrutura de recipe são instâncias da classe `Recipe.cs`

* **O que será testado:**

  - Se a requisição for feita com sucesso o resultado retornado deverá ser um status http `204` sem conteúdo:
  - Se a requisição não encontrar nenhuma receita que atenda o filtro de nome, o resultado retornado deverá ter um status http `404`:
  - O retorno em json poderá ser o padrão do ASP.NET

</details>

### 6. Desenvolva o endpoint GET `/user/:email`

<details>
  <summary><strong>Mais informações:</strong></summary>

- O endpoint deve ser acessível através do URL `/user/:email`;
- O endpoint irá buscar apenas uma pessoa usuária consultando pelo `email` da pessoa
- O corpo da requisição é vazio.
- Os dados são manipulados através da service `/Services/UserService.cs` já criada.
- A estrutura de user são instâncias da classe `User.cs`

* **O que será testado:**

  - Se a requisição for feita com sucesso o resultado retornado deverá ser conforme exibido abaixo, com um status http `200`:
    ```json
	  {
  	  "email": "pessoa@betrybe.com",
	    "name": "Pessoa tryber",
	    "password": "senhaTryber"
    }
    ```
  - Se a requisição não encontrar nenhuma pessoa usuária que atenda o filtro de e-mail, o resultado retornado deverá ter um status http `404`:
  - O retorno em json poderá ser o padrão do ASP.NET

</details>

### 7. Desenvolva o endpoint POST `/user`

<details>
  <summary><strong>Mais informações:</strong></summary>

- O endpoint deve ser acessível através do URL `/user`;
- Os dados são manipulados através da service `/Services/UserService.cs` já criada.
- A estrutura de user são instâncias da classe `User.cs`
- O corpo da requisição deverá seguir o formato abaixo:
  ```json
  {
  	"email": "pessoa.nova@betrybe.com",
  	"name": "Pessoa Nova",
  	"password": "senhaDaPessoaNova"
  }
  ```
* **O que será testado:**

  - Se a requisição for feita com sucesso o resultado retornado deverá ser conforme exibido abaixo, com um status http `201`:
    ```json
    {
  	  "email": "pessoa.nova@betrybe.com",
  	  "name": "Pessoa Nova",
  	  "password": "senhaDaPessoaNova"
    }
    ```
</details>

### 8. Desenvolva o endpoint PUT `/user/:email`

<details>
  <summary><strong>Mais informações:</strong></summary>

- O endpoint deve ser acessível através do URL `/user/:email`;
- Os dados são manipulados através da service `/Services/UserService.cs` já criada.
- A estrutura de user são instâncias da classe `User.cs`
- O dado de referência (chave primária) da pessoa usuária será o `Email`
- O corpo da requisição deverá seguir o formato abaixo:

  ```json
  {
  	"email": "pessoa@betrybe.com",
  	"name": "Pessoa Nova",
  	"password": "senhaDaPessoaNova"
  }
  ```

* **O que será testado:**

  - Se a requisição for feita com sucesso o resultado retornado deverá ser conforme exibido abaixo, com um status http `200`:

    ```json
    {
  	  "email": "pessoa.nova@betrybe.com",
  	  "name": "Pessoa Nova",
  	  "password": "senhaDaPessoaNova"
    }
    ```

    - Se a requisição não encontrar nenhuma pessoa usuária que atenda o filtro de e-mail, o resultado retornado deverá ter um status http `404`:
    - Se a requisição tentar atualizar o e-mail pessoa usuária, o resultado retornado deverá ter um status http `400`:
    - O retorno em json poderá ser o padrão do ASP.NET

</details>

### 9. Desenvolva o endpoint DEL `/user/:email`

<details>
  <summary><strong>Mais informações:</strong></summary>

- O endpoint deve ser acessível através do URL `/recipe/:email`;
- O endpoint irá buscar apenas uma pessoa usuária consultando pelo `email`.
- O corpo da requisição é vazio.
- Os dados são manipulados através da service `/Services/UserService.cs` já criada.
- A estrutura de pessoas usuárias são instâncias da classe `User.cs`

* **O que será testado:**
    - Se a requisição for feita com sucesso o resultado retornado deverá ser um status http `204` sem conteúdo:
    - Se a requisição não encontrar nenhuma pessoa usuária que atenda o filtro de e-mail, o resultado retornado deverá ter um status http `404`:
    - O retorno em json poderá ser o padrão do ASP.NET

</details>

### 10. Desenvolva o endpoint POST `/comment`

<details>
  <summary><strong>Mais informações:</strong></summary>

- O endpoint deve ser acessível através do URL `/comment`;
- Os dados são manipulados através da service `/Services/CommentService.cs` já criada.
- A estrutura de comentários são instâncias da classe `Comment.cs`
- O corpo da requisição deverá seguir o formato abaixo:
  ```json
  {
  	"Email": "pessoa@betrybe.com",
  	"RecipeName": "Coxinha",
  	"CommentText": "Fiz a receita de Coxinha na minha casa. Fiz o passo a passo e funcionou."
  } 
  ```

* **O que será testado:**

    - Se a requisição for feita com sucesso o resultado retornado deverá ser conforme exibido abaixo, com um status http `201`:
    
    ```json
    {
  	  "Email": "pessoa@betrybe.com",
  	  "RecipeName": "Coxinha",
  	  "CommentText": "Fiz a receita de Coxinha na minha casa. Fiz o passo a passo e funcionou."
    } 
    ```
</details>

### 11. Desenvolva o endpoint GET `/comment/:recipeName`

<details>
  <summary><strong>Mais informações:</strong></summary>

- O endpoint deve ser acessível através do URL `/comment/:recipeName`;
- O endpoint irá buscar apenas os comentários consultando pelo `Name` da receita
- O corpo da requisição é vazio.
- Os dados são manipulados através da service `/Services/CommentService.cs` já criada.
- A estrutura de comentários são instâncias da classe `Comment.cs`

* **O que será testado:**
    - Se a requisição for feita com sucesso o resultado retornado deverá ser conforme exibido abaixo, com um status http `200`:
    ```json
	  [
	    {
		    "email": "pessoa@betrybe.com",
		    "recipeName": "Coxinha",
		    "commentText": "Fiz a receita de Coxinha na minha casa. Fiz o passo a passo e saiu certinho."
	    },

      /* ... */
    ]
    ```

</details>
