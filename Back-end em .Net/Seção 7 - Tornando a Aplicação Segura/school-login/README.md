# School Login
Boas-vindas ao repositório `School Login` 

Para realizar o exercício, atente-se a cada passo descrito;

Aqui, você vai encontrar os detalhes de como estruturar o desenvolvimento do seu exercício a partir desse repositório, utilizando uma branch específica e um _Pull Request_ para colocar seus códigos.

## 🧑‍💻 O que deverá ser desenvolvido

Você irá desenvolver os princípios de segurança de uma aplicação criando um token e a segurança de uma rota.
## Como Desenvolver

<details>
<summary><strong>🤷🏽‍♀️ Como corrigir automaticamente?</strong></summary>

Para corrigir o seu desenvolvimento através do avaliador automático, você deverá criar um _Pull Request_ neste repositório.

</details>
  
<details>
  <summary><strong>Habilidades a serem trabalhadas</strong></summary>

Neste exercício, verificamos se você é capaz de:

- Criar um Token JWT
- Criar uma controller com a funcionalidade de realizar login
- Proteger uma rota pela presença do token JWT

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

Olá, Tryber! Estamos precisando de um sistema de login em um de nossos projetos aqui na Trybe. Para a criação desse em específico, contamos com a sua ajuda!

Deve ser aplicado o conceito de autenticação para pessoas estudantea. Ao realizar o Login, caso essa pessoa estudante esteja disponível em uma base de dados, deve ser gerado um Token, utilizando o método `JWT`. 

## Utilize o modelo para as pessoas estudantes

<details>
  <summary>Utilize da classe de Modelo em `Student.cs`</summary><br />

Duas propriedades estão incluídas. Sendo elas: e-mail e senha. Ambas com o tipo `string`.

</details>

## Não se preocupe com a base de dados

<details>
  <summary>Uma outra equipe já lidou com os dados!</summary><br />

O seu objetivo principal será validar os dados consumindo um serviço já existente, e gerar o Token após essa validação. 

Para consumir o serviço que verifica se uma pessoa estudante será valida, utilize uma instância da classe `StudentRepository` chamando o método `StudentExists()`. Este método espera como argumento um objeto de `Student` e retorna um valor booleano, indicando se a pessoa estudante existe ou não.

A lista das pessoas estudantes válidas:

```csharp
{ Email = "tulio.olivieri@betrybe.com", Password = "Tulio123"}
{ Email = "marina.novais@betrybe.com", Password = "Marina123"}
{ Email = "jaqueline.milsted@betrybe.com", Password = "Jack123"}
{ Email = "arthur.procopio@betrybe.com", Password = "Arthur123"}
```

</details>

## 1. Crie o serviço gerador de Token

<details>
  <summary><strong>Mais informações:</strong></summary>
  
- Não se esqueça de adicionar as referências dos pacotes ao projeto

Relembrando🧠: Adicione os pacotes `Microsoft.AspNetCore.Authentication` e `Microsoft.AspNetCore.Authentication.JwtBearer` ao projeto.

Crie o serviço gerador de Token na pasta `Services`, com uma classe de responsabilidade única denominada `TokenGenerator.cs`.

Crie a função `Generate()`, que deve gerar um Token `JWT` e retornar um valor do tipo `string`, o Token.

Crie o Token com uma `Claim` do tipo `Country` e o valor `Brazil`.

Relembrando🧠: Não esqueça de inserir o valor de `Secret` (Utilize a classe `TokenConstants.cs` e altere a constante `Secret` para sua chave) na aplicação para geração do Token. E utilize de objetos como `JwtSecurityTokenHandler` e `SecurityTokenDescriptor` para gerar o Token.

</details>


## 2. Construa o endpoint com ação de Login na API

<details>
  <summary><strong>Mais informações:</strong></summary>
  
Utilize da classe LoginController.cs

Realize a construção da ação de `Login()`, que deve receber um objeto de `Student` do *Client* que solicitar a aplicação, e retornar uma `ActionResult<string>`. 

Utilize o bloco `try-catch` para capturar exceções. 

Caso a pessoa usuária não exista. Retorne uma ação de `NotFound()`.

E no bloco catch, utilize um objeto `Exception` para retornar `BadRequest()` passando a mensagem da exceção como argumento, caso no processo seja capturada uma exceção.

Retorne o Token dentro de um objeto `Ok()` se tudo der certo!

Exemplo:

`return Ok(token);`

</details>


## 3. Construa endpoint que necessita de autorização

<details>
  <summary><strong>Mais informações:</strong></summary>
  
Utilize a classe HomeController.cs

Crie a função `Private()` com um atributo `[Authorize]`. Dessa forma, para que o `client` consiga acessar tal função, será necessário passar um Token válido no `Header` da requisição.

Para essa função, retorne o _status code_ `200` com o corpo de resposta com uma simples `string` contendo o valor:

`"Authorized Route"`.

</details>

