# User API

Boas-vindas ao repositório `User API`

Para realizar o exercício, atente-se a cada passo descrito;

Aqui, você vai encontrar os detalhes de como estruturar o desenvolvimento do seu exercício a partir desse repositório, utilizando uma branch específica e um _Pull Request_ para colocar seus códigos.

## 🧑‍💻 O que deverá ser desenvolvido

Você irá desenvolver regras e tratar o corpo de requisição de uma rota em uma API.

## Como Desenvolver

<details>
<summary><strong>🤷🏽‍♀️ Como corrigir automaticamente?</strong></summary>

Para corrigir o seu desenvolvimento através do avaliador automático, você deverá criar um _Pull Request_ neste repositório.

</details>
  
<details>
  <summary><strong>Habilidades a serem trabalhadas</strong></summary>

Neste exercício, verificamos se você é capaz de:

- Criar um filtro de exceção.
- Criar um filtro de ação.
- Criar validações em modelos.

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

Devido aos seus conhecimentos em C#, você recebeu a demanda de planejar e criar os filtros e _middlewares_ de exceção e validação de _model_ de um sistema. Atualmente, este sistema possui apenas uma model responsável pelo cadastro de pessoas usuárias. Como o time responsável pelas outras camadas ainda está desenvolvendo a conexão com o banco de dados, a camada `Repository` fornecida possui apenas um método para adicionar uma nova pessoa usuária dentro de uma coleção. Entretanto, a camada com a regra de negócio, `UseCase` está pronta e realizando as validações necessárias, mas atualmente está lançando apenas exceções convencionais.

O seu objetivo é construir filtros e validações para emitir respostas adequadas na requisição quando ocorrer exceções na camada de caso de uso e validações inadequadas no corpo de requisição.

A requisição será feita na rota `POST /user` e tem o seguinte corpo de requisição ideal:

```json
{
  "Email": "jessica@betrybe.com",
  "Password": "Abc12345",
  "ConfirmPassword": "Abc12345",
  "FirstName": "Jessica",
  "LastName": "Soares",
  "BirthDate": "1993-01-23",
  "MaritalStatus": "married",
  "Phone": "+825511912345678",
  "AlternatePhone": "+5511909876543",
  "Passport": "123456789",
  "Document": "123456789"
}
```

⚠️ Os testes desse projeto conferem as validações de exceção bem como os casos de sucesso. Portanto, ao iniciar o projeto, para cada teste de requisito, alguns testes já estarão passando. Isso serve para verificar se durante a criação dos filtros e model state, os casos de sucesso não serão influenciados.

## 1. Crie o tratamento sobre a duplicidade de e-mails

<details>
  <summary><strong>Mais informações:</strong></summary>
  
- Emita a resposta de requisição correta quando um e-mail já cadastrado solicitar inserção.

- A validação ocorrerá sobre o atributo `Email` do corpo de requisição.
- Atualmente, apenas um e-mail já está cadastrado quando o sistema iniciar: `danilo@betrybe.com`. Você poderá usá-lo para testar.
- Essa validação já existe no caso de uso no arquivo `/src/User.API/UseCases/Users/Create/CreateUser.cs`.
- Crie um filtro de exceção e alguma classe personalizada para lidar com essa questão.
- Caso essa exceção seja lançada, a _response_ deve ser um _status_ `409` com o seguinte corpo de resposta:

```json
{
    "message": "E-mail already exists"
}
```

</details>

## 2. Crie o tratamento sobre o estado civil

<details>
  <summary><strong>Mais informações:</strong></summary>
  
- Emita a resposta de requisição correta quando o estado civil não for correto.

- A validação ocorrerá sobre o atributo `MaritalStatus` do corpo de requisição.
- Atualmente, apenas os estados `single` e `married` são permitidos.
- Essa validação já existe no caso de uso no arquivo `/src/User.API/UseCases/Users/Create/CreateUser.cs`.
- Crie um filtro de exceção e uma classe personalizada para lidar com essa questão.
- Caso essa exceção seja lançada, a response deve ser um status `400` com o seguinte corpo de resposta.

```json
{
    "message": "Marital status must be single or married"
}
```

</details>

## 3. Crie o tratamento sobre um serviço inoperante

<details>
  <summary><strong>Mais informações:</strong></summary>

- Emita a resposta de requisição correta quando algum telefone for de Hong Kong.
- A validação ocorrerá sobre os atributos `Phone` e `AlternatePhone` do corpo de requisição.
- Atualmente, quando o telefone for de Hong Kong, o sistema emitirá um erro. Esses telefones são os que iniciam com o código `+852`.
- Essa validação já existe no caso de uso no arquivo `/src/User.API/UseCases/Users/Create/CreateUser.cs`.
- Crie um filtro de exceção e uma classe personalizada para lidar com essa questão.
- Caso essa exceção seja lançada, a response deve ser um status `503` com o seguinte corpo de resposta:

```json
{
    "message": "Service Unavailable for Hong Kong phone numbers"
}
```

</details>


## 4. Crie o tratamento sobre obrigatoriedade de atributos

<details>
  <summary><strong>Mais informações:</strong></summary>
  
- Emita a resposta de requisição correta quando algum atributo do corpo de requisição estiver faltando.
- Crie obrigatoriedade de preenchimento sobre todos os atributos no corpo de requisição com exceção do atributo `Id`.
- Para qualquer falta de preenchimento, o sistema emitirá uma resposta com um status `400` e o seguinte corpo de resposta:

```json
{
    "message": "[Attribute] is required"
}
```

- Para cada atributo faltante, a mensagem no retorno corresponderá a esse atributo. Siga as instruções abaixo:

<table>
    <tr><td>Email</td><td>E-mail is required</td></tr>
    <tr><td>Password</td><td>Password is required</td></tr>
    <tr><td>ConfirmPassword</td><td>Confirm password is required</td></tr>
    <tr><td>FirstName</td><td>First name is required</td></tr>
    <tr><td>LastName</td><td>Last name is required</td></tr>
    <tr><td>BirthDate</td><td>Birth date is required</td></tr>
    <tr><td>MaritalStatus</td><td>Marital status is required</td></tr>
    <tr><td>Phone</td><td>Phone is required</td></tr>
    <tr><td>AlternatePhone</td><td>Alternate phone is required</td></tr>
    <tr><td>Passport</td><td>Passport is required</td></tr>
    <tr><td>Document</td><td>Document is required</td></tr>
</table>

</details>

## 5. Crie o tratamento sobre tamanho de atributos

<details>
  <summary><strong>Mais informações:</strong></summary>

- Emita a resposta de requisição correta quando algum atributo estiver com o tamanho incorreto.
- Crie a validação do tamanho do texto preenchido em alguns atributos.
- Para qualquer falta de preenchimento, o sistema emitirá uma resposta com um status `400` e o seguinte corpo de resposta:

```json
{
    "message": "[Message]"
}
```

- Para validação errada, a mensagem no retorno corresponderá ao valor da tabela. Siga as instruções abaixo:

<table>
    <tr><th>Atributo</th><th>Tamanho correto</th><th>Mensagem de erro</th></tr>
    <tr><td>Password</td><td>Entre 5 e 20 caracteres</td><td>Password must be between 5 and 20 characters</td></tr>
    <tr><td>Phone</td><td>Entre 5 e 25 caracteres</td><td>Phone must be between 5 and 25 characters</td></tr>
    <tr><td>AlternatePhone</td><td>Entre 5 e 25 caracteres</td><td>Alternate phone must be between 5 and 25 characters</td></tr>
    <tr><td>Passport</td><td>Exatamente 9 caracteres</td><td>Passport must be 9 characters long</td></tr>
    <tr><td>Document</td><td>Entre 9 e 14 caracteres</td><td>Document must be between 9 and 14 characters</td></tr>
</table>

</details>

## 6. Crie o tratamento sobre atributos de login

<details>
  <summary><strong>Mais informações:</strong></summary>

- Emita a resposta de requisição correta quando algum atributo de login não estiver na política correta.
- Crie a validação de política dos atributos `Email`, `Password` e `ConfirmPassword`.
- Para qualquer erro, o sistema emitirá uma resposta com um status `400` e o seguinte corpo de resposta:

```json
{
    "message": "[Message]"
}
```

- Para validação errada, a mensagem no retorno corresponderá ao valor da tabela. Siga as instruções abaixo:

<table>
    <tr><th>Atributo</th><th>Regra</th><th>Mensagem de erro</th></tr>
    <tr><td>Email</td><td>Deve ser um e-mail válido</td><td>Invalid e-mail address</td></tr>
    <tr><td>Password</td><td>Deve conter ao menos uma letra maiúscula, uma letra minúscula e um número</td><td>Password must contain uppercase letter, lowercase letter and a number</td></tr>
    <tr><td>ConfirmPassword</td><td>Deve ser ser igual ao Password</td><td>Passwords don't match</td></tr>
</table>

</details>
