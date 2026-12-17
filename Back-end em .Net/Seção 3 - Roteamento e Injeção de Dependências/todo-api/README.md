# To Do API

Boas-vindas ao repositório `To Do API`

Para realizar o exercício, atente-se a cada passo descrito;

Aqui, você vai encontrar os detalhes de como estruturar o desenvolvimento do seu exercício a partir desse repositório, utilizando uma branch específica e um _Pull Request_ para colocar seus códigos.

## 🧑‍💻 O que deverá ser desenvolvido

Você irá dar manutenção a uma API já existente.

## Como Desenvolver

<details>
<summary><strong>🤷🏽‍♀️ Como corrigir automaticamente?</strong></summary>

Para corrigir o seu desenvolvimento através do avaliador automático, você deverá criar um _Pull Request_ neste repositório.

</details>
  
<details>
  <summary><strong>Habilidades a serem trabalhadas</strong></summary>

Neste exercício, verificamos se você é capaz de:

- Refatorar APIs.
- Desenvolver testes.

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
  <summary><strong>Antes de começar a desenvolver</strong></summary><br />

  1. Clone o repositório
  2. Crie uma branch a partir da branch `main`.

  3. Instale as dependências com o comando abaixo dentro do diretório `/src`.

  - `dotnet restore`.
  
  4. Desenvolva o que é pedido no exercício. (Lembre-se de dividir seu trabalho em commits).

  5. Envie o que você desenvolveu para o repositório remoto.

  6. Crie um novo Pull Request.

  7. Verifique a correção do avalaidor automático na página do seu Pull request.
</details>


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

<details>

<summary> Definições gerais
</summary>

Os testes deste projeto foram projetados para utilizar **Testes de integração**. Você irá encontrar a configuração de um teste de integração já implementada no construtor da classe `TestTodoItemsController` em `src/TodoApi.Test/TodoItemsControllerTest.cs`.

Utilize o atributo `_client` da classe `TestTodoItemsController` para fazer requisições aos endpoints da sua aplicação e, assim, conseguir testá-los. É muito importante que você utilize os dados recebidos por parâmetros em seus testes, pois eles serão usados para validar a funcionalidade dos testes.
> O banco de dados inicial usado nos testes será o retorno do método `GetTodoTestList`. Modifique os dados de entrada conforme achar necessidade, alterando o retorno desse método.
</details>

### 1. Corrija as rotas de buscar Tarefas

<details>

<summary><strong>Mais informações:</strong></summary>

Cria sua lógica em src/TodoApi/Controllers/TodoItemsController.cs

A rota GET <code>/api/todoItems</code> deve retornar uma lista de tarefas

A rota GET <code>/api/todoItems/{id}</code> deve retornar a tarefa refente ao id

Implemente os testes da rota GET

**O que será testado:**

- A rota <code>/api/todoItems</code> deve retornar um `JSON` contendo a lista de tarefas e um status code de sucesso `Ok`.

- A rota <code>/api/todoItems/{id}</code> deve retornar um `JSON` com os dados da tarefa associada ao `id` informado como parâmetro e um status code de sucesso `Ok`. 
  - Ou um status code not found caso o `id` informado não exista no banco de dados.

- Implemente os testes de integração em `src/TodoApi.Test/TestTodoItemsController.cs` no método `TestGetRoutesStatusCode`.
  - Este teste recebe uma rota e um status code como parâmetro e deve fazer uma request do tipo `GET` para o endpoint recebido e verificar se o retorno contém o `StatusCode` adequado recebido como parâmetro.

</details>

### 2. Corrija a rota de deletar tarefas

<details>

<summary><strong>Mais informações:</strong></summary>

Cria sua lógica em src/TodoApi/Controllers/TodoItemsController.cs

A rota DELETE <code>/api/todoItems/{id}</code> deve deletar a tarefa referente ao id

Implemente os testes da rota DELETE

**O que será testado:**

- A rota <code>/api/todoItems/{id}</code> deve retornar um status code de sucesso `NoContent 204` caso o {id} seja encontrado e deletado com sucesso.
  - Ou um status code not found, caso o `id` informado não exista no banco de dados.

- Implemente os testes de integração em `src/TodoApi.Test/TestTodoItemsController.cs` no método `TestDeleteRouteStatusCode`.
  - Este teste recebe uma rota com id e um status code como parâmetro e deve fazer uma request do tipo `DELETE` para o endpoint recebido e verificar se o retorno contém o `StatusCode` adequado recebido como parâmetro.

  - O teste também deve verificar se a tarefa com o ID passado por parâmetro foi deletada adequadamente.

</details>

### 3. Corrija a rota de adicionar tarefas

<details>

<summary><strong>Mais informações:</strong></summary>

Cria sua lógica em src/TodoApi/Controllers/TodoItemsController.cs

A rota POST <code>/api/todoItems</code> deve inserir uma tarefa

Implemente os testes da rota POST

**O que será testado:**

- A rota <code>/api/todoItems</code> deve retornar um status code de sucesso `Created` `201`, caso o `JSON` de entrada seja inserido corretamente no banco de dados.
  - Essa rota deve retornar um status code `BadRequest` `400`, caso os dados de entrada não sejam válidos.

- Implemente os testes de integração em `src/TodoApi.Test/TestTodoItemsController.cs` no método `TestPostRouteStatusCode`.
  - Este teste recebe uma rota, uma tarefa e um status code como parâmetro e deve fazer uma request do tipo `POST` para o endpoint recebido e verificar se o retorno contém o `StatusCode` adequado recebido como parâmetro.

  - O teste também deve verificar se a tarefa passada como parâmetro foi adicionada com sucesso.

</details>


### 4. Corrija a rota de modificar tarefas

<details>

<summary><strong>Mais informações:</strong></summary>

Cria sua lógica em src/TodoApi/Controllers/TodoItemsController.cs

A rota PUT <code>/api/todoItems/{id}</code> deve modificar uma tarefa

Implemente os testes da rota PUT

**O que será testado:**

- A rota <code>/api/todoItems/{id}</code> deve retornar o status code `NotFound` `404`, caso o Id passado como parâmetro não exista no banco de dados.
  - Essa rota deve retornar `Ok` `200`, caso exista o Id passado como parâmetro e o `JSON` seja válido para modificar o atributo.
  - Essa rota deve retornar um status code `BadRequest` `400`, caso o Id passado como parâmetro seja válido e os dados de entrada não sejam válidos.

-  Implemente os testes de integração em `src/TodoApi.Test/TestTodoItemsController.cs` no método `TestPutRouteStatusCode`.
   -  Este teste recebe uma rota, uma tarefa e um status code como parâmetro e deve fazer uma request do tipo `PUT` para o endpoint recebido e verificar se o retorno contém o `StatusCode` adequado recebido como parâmetro.

   -  O teste também deve verificar se a tarefa passada como parâmetro foi modificada com sucesso.

</details>

