# Code First

Boas-vindas ao repositório `Code First` 

Para realizar o exercício, atente-se a cada passo descrito;

Aqui, você vai encontrar os detalhes de como estruturar o desenvolvimento do seu exercício a partir desse repositório, utilizando uma branch específica e um _Pull Request_ para colocar seus códigos.

## 🧑‍💻 O que deverá ser desenvolvido

Nesse exercício, você irá mapear entidades e criar o contexto de banco em uma aplicação cujo banco de dados terá a criação sob a responsabilidade do código.

## Como Desenvolver

<details>
<summary><strong>🤷🏽‍♀️ Como corrigir automaticamente?</strong></summary>

Para corrigir o seu desenvolvimento através do avaliador automático, você deverá criar um _Pull Request_ neste repositório.

</details>
  
<details>
  <summary><strong>Habilidades a serem trabalhadas</strong></summary>

Neste exercício, verificamos se você é capaz de:

- Entender a de uma model
- Entender o contexto do banco de dados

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



## Requisitos

Dica: Você pode usar a extensão [SQLite](https://marketplace.visualstudio.com/items?itemName=alexcvzz.vscode-sqlite) no VsCode para abrir o Market.db de forma visual no explorador de arquivos.

### 1. Faça o mapeamento das entidades

<details>
  <summary><strong>Mais informações:</strong></summary>

Crie as entidades <code>Product</code> e <code>Category</code> de forma a mapear seus atributos a colunas no banco de dados

Utilize as convenções do Entity Framework Core para realizar este requisito.

`Product` e `Category` devem fazer parte do _namespace_ `code_first.Models`.

`Product` deve conter as seguintes propriedades:
- Uma chave primária.
- Uma propriedade de navegação para `Category` de nome `Category`.
- Uma propriedade `Name` do tipo `string`.
- Uma chave estrangeira para `Category` de nome `CategoryId`.

`Category` deve conter os seguintes atributos:
- Uma chave primária.
- Uma propriedade de navegação para `Product` de nome `Products`.
- Uma propriedade `Name` do tipo `string`.

**O que será testado:**

- Será testado que suas models foram criadas corretamente utilizando um context.

</details>



### 2 - Configure o Contexto

<details>
  <summary><strong>Mais informações:</strong></summary>
  
<code>MarketContext</code> deve ser capaz de criar as tabelas <code>Categories</code> e <code>Products</code>

Utilize os conhecimentos adquiridos durante a lição para mapear os models `Category` e `Products` para tabelas de nomes `Categories` e `Products`, respectivamente.

> De olho na dica👀: O `MarketContext` já está configurado para utilizar SQLite, que é um tipo de banco de dados simples em que não é preciso criar um servidor, basta um arquivo `.db`.
> O arquivo utilizado será o `market.db`, que será criado sempre que o banco de dados for executado.
> Para que o projeto seja avaliado corretamente, não modifique o método `OnConfiguring` de `MarketContext`.


**O que será testado:**

- Será testado que o contexto consegue identificar as models.

</details>

### 3 - Crie o banco de dados

<details>
  <summary><strong>Mais informações:</strong></summary>
  
Utilize os Models e o Context criados anteriormente para criar um banco de dados
  
No arquivo `Program.cs`, utilize o Context para criar um banco de dados SQLite no arquivo `market.db` e inserir um produto e uma categoria nas tabelas `Categories` e `Products`.

**O que será testado:**

- Será testado que as operações do banco de dados foram realizadas no seu método `main`.

</details>

