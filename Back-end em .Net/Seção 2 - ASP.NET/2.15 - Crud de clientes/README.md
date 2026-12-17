# Customer Crud

Boas-vindas ao repositório `Customer Crud`

Para realizar o exercício, atente-se a cada passo descrito;

Aqui, você vai encontrar os detalhes de como estruturar o desenvolvimento do seu exercício a partir desse repositório, utilizando uma branch específica e um _Pull Request_ para colocar seus códigos.

## 🧑‍💻 O que deverá ser desenvolvido

Você irá desenvolver uma API com foco no controle de pessoas clientes.


## Como Desenvolver

<details>
<summary><strong>🤷🏽‍♀️ Como corrigir automaticamente?</strong></summary>

Para corrigir o seu desenvolvimento através do avaliador automático, você deverá criar um _Pull Request_ neste repositório.

</details>

<details>
  <summary><strong>Habilidades a serem trabalhadas</strong></summary>

Neste exercício, verificamos se você é capaz de:

- Entender o funcionamento de uma controller em ASP.NET
- Entender como funciona os decorators do ASP.NET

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


# Requisitos

Parte da aplicação já está configurada, especialmente:
- um banco de dados local em JSON, utilizando a biblioteca [`JsonFlatFileDataStore`](https://github.com/ttu/json-flatfile-datastore)
- Uma classe `CustomerRepository` e uma interface `ICustomerRepository`, que implementam o padrão de projeto _repository_ e que servem para facilitar o acesso à camada de acesso ao banco
- a classe `Program`, que já integra os serviços referentes ao banco e ao _repository_ na aplicação, tornando-os acessíveis no controller por meio da **injeção de dependência**

Como temos um repository já implementado, você pode utilizar os métodos da interface `ICustomerRepository` dentro do controller para fazer operações no banco de dados em JSON sem se preocupar com os detalhes de implementação!

<details>
  <summary> **Antes de tudo, vamos configurar o projeto:**</summary>
  
  ### Configurando o `CustomerController`
  <details>
    <summary>A classe <code>CustomerController</code> deve ser decorada com o atributo <code>ApiController</code></summary><br />

  Esse atributo irá permitir que o controller seja detectado como tal pela aplicação.

  </details>

  <details>
    <summary>A classe <code>CustomerController</code> deve utilizar o atributo <code>Route</code> para determinar uma rota base <code>"/customers"</code></summary><br />

  A rota definida no atributo Route será usada como base por todos os métodos do controller.

  </details>

  <details>
    <summary>A classe <code>CustomerController</code> deve herdar da classe <code>ControllerBase</code></summary><br />

  Essa classe define métodos úteis que retornarão objetos derivados de ActionResult e poderão ser usados nos métodos do controller para retornar respostas HTTP completas de forma simples.

  </details>

  <details>
    <summary>A classe <code>CustomerController</code> deve possuir um campo privado e somente leitura do tipo <code>ICustomerRepository</code></summary><br />

  Esse campo, que armazenará uma referência ao singleton do repositório, poderá ser utilizada para invocar os seus métodos e, através deles, ler e modificar informações armazenadas no banco.

  </details>

  <details>
    <summary>A classe <code>CustomerController</code> deve possuir um controller que receba um <code>ICustomerRepository</code> em seu construtor e o atribua ao campo criado anteriormente</summary><br />

  O serviço <code>CustomerRepository</code> será passado para o controller automaticamente, por injeção de dependência, pois trata-se de um dos serviços preconfigurados na classe <code>Program</code>.

  </details>
</details>

---

## 1. Crie o método `GetAll`

<details>
  <summary><strong>Mais informações:</strong></summary>

Cria sua lógica em src/CustomerCrud/Controllers/CustomerController.cs

Ao acessar a rota <code>"GET /customers"</code> devemos receber em resposta um array JSON contendo todos os objetos do tipo <code>Customer</code> salvos no banco.

Dica: O método <code>Ok()</code> do <code>ControllerBase</code> pode ser utilizado para facilitar esse retorno.

**O que será testado:**

 - O método <code>GetAll</code> deve ser acessível por uma requisição <code>GET</code> na rota <code>"/customers"</code>
   - Como a rota usada é a mesma que a rota base, apenas é necessário utilizar neste método o atributo que represente o verbo HTTP correto, sem nenhum parâmetro a mais.

 - O método <code>GetAll</code> deve responder com um <code>ActionResult</code> (ou derivado) contendo o status <code>200 (Ok)</code>, caso a leitura ocorra corretamente

 - A resposta do método <code>GetAll</code> deve retornar em seu corpo todas as entradas do banco

</details>

## 2. Crie o método `GetById`

<details>
  <summary><strong>Mais informações:</strong></summary>

Cria sua lógica em src/CustomerCrud/Controllers/CustomerController.cs

O método <code>GetById</code> deve retornar em seu corpo apenas a entrada com o <code>Id</code> indicado, caso a leitura ocorra corretamente
  - Ao usar essa rota devemos receber um objeto único em JSON, cujo <code>Id</code> corresponda ao valor passado na URL.

Dica: O método <code>Ok()</code> e <code>NotFound()</code> do <code>ControllerBase</code> pode ser utilizado para facilitar esse retorno.

**O que será testado:**

  - O método <code>GetById</code> deve ser acessível por uma requisição <code>GET</code> na rota <code>"/customers/{id}"</code>
    - Como a rota usada possui um <code>query parameter</code>, além do atributo que represente o verbo HTTP correto, é necessário indicar também o parâmetro recebido.

  - O método <code>GetById</code> deve responder com um <code>ActionResult</code> (ou derivado) contendo o status <code>200 (Ok)</code>, caso a leitura ocorra corretamente

  - O método <code>GetById</code> deve responder com um <code>ActionResult</code> (ou derivado) contendo o status <code>404 (Not Found)</code>, caso não haja um objeto com o <code>Id</code> passado

  - O método <code>GetById</code> deve retornar em seu corpo a mensagem <code>"Customer not found"</code>, caso não haja um objeto com o <code>Id</code> passado
    - Ao usar essa rota devemos receber apenas uma <code>string</code> indicando que não há nenhum objeto que possua o <code>Id</code> correspondente.

</details>

## 3. Crie o método `Create`

<details>
  <summary><strong>Mais informações:</strong></summary>

Cria sua lógica em src/CustomerCrud/Controllers/CustomerController.cs

O método <code>Create</code> deve retornar em seu corpo o objeto criado, contendo o <code>Id</code> e os timestamps de criação e update atribuídos
  - Ao usar essa rota, devemos receber um objeto único em JSON, cujo <code>Id</code> seja único e corretamente atribuído e cujos <code>CreatedAt</code> e <code>UpdatedAt</code> sejam criados praticamente no mesmo instante (é tolerável uma diferença de até 100 ms).

Dica: O método <code>CreatedAtAction()</code> do <code>ControllerBase</code> pode ser utilizado para facilitar esse retorno.

**O que será testado:**

  - O método <code>Create</code> deve ser acessível por uma requisição <code>POST</code> na rota <code>"/customers"</code>

  - O método <code>Create</code> deve responder com um <code>ActionResult</code> (ou derivado) contendo o status <code>201 (Created)</code>, caso a criação ocorra corretamente

  - O método <code>Create</code> deve ter um atributo <code>location</code> no header da resposta com a rota do <code>GetById</code> que pode acessar o objeto criado

</details>

## 4. Crie o método `Update`

<details>
  <summary><strong>Mais informações:</strong></summary>

Cria sua lógica em src/CustomerCrud/Controllers/CustomerController.cs

O método <code>Update</code> deve retornar em seu corpo apenas uma mensagem <code>"Customer {id} updated"</code> caso a atualização seja bem-sucedida
  - Ao usar essa rota, devemos receber um objeto único em JSON, cujo <code>Id</code> corresponda ao valor passado na URL.

Dica: O método <code>Ok()</code> e <code>NotFound()</code> do <code>ControllerBase</code> pode ser utilizado para facilitar esse retorno.

**O que será testado:**

  - O método <code>Update</code> deve ser acessível por uma requisição <code>PUT</code> na rota <code>"/customers/{id}"</code>
    - Como a rota usada possui um query parameter, além do atributo que represente o verbo HTTP correto, é necessário indicar também o parâmetro recebido.

  - O método <code>Update</code> deve responder com um <code>ActionResult</code> (ou derivado) contendo o status <code>200 (Ok)</code>, caso a atualização ocorra corretamente

  - O método <code>Update</code> deve responder com um <code>ActionResult</code> (ou derivado) contendo o status <code>404 (Not Found)</code>, caso não haja um objeto com o <code>Id</code> passado

  - O método <code>Update</code> deve retornar em seu corpo a mensagem <code>"Customer not found"</code>, caso não haja um objeto com o <code>Id</code> passado

</details>

## 5. Crie o método `Delete`

<details>
  <summary><strong>Mais informações:</strong></summary>

Cria sua lógica em src/CustomerCrud/Controllers/CustomerController.cs

O método <code>Delete</code> deve retornar em seu corpo a mensagem <code>"Customer not found"</code>, caso não haja um objeto com o <code>Id</code> passado

Dica: O método <code>NoContent()</code> do <code>ControllerBase</code> pode ser utilizado para facilitar esse retorno.

**O que será testado:**

  - O método <code>Delete</code> deve ser acessível por uma requisição <code>DELETE</code> na rota <code>"/customers/{id}"</code>
    - Como a rota usada possui um query parameter, além do atributo que represente o verbo HTTP correto, é necessário indicar também o parâmetro recebido.

  - O método <code>Delete</code> deve responder com um <code>ActionResult</code> (ou derivado) contendo o status <code>204 (No Content)</code>, caso a deleção ocorra corretamente

  - O método <code>Delete</code> deve responder com um <code>ActionResult</code> (ou derivado) contendo o status <code>404 (Not Found)</code>, caso não haja um objeto com o <code>Id</code> passado

  - O método <code>Delete</code> deve retornar em seu corpo a mensagem <code>"Customer not found"</code>, caso não haja um objeto com o <code>Id</code> passado

</details>

