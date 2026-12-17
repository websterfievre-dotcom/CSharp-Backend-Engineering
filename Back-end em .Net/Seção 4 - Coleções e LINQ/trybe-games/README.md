# Trybe Games

Boas-vindas ao repositório `Trybe Games`.

Para realizar o exercício, atente-se a cada passo descrito;

Aqui, você vai encontrar os detalhes de como estruturar o desenvolvimento do seu exercício a partir desse repositório, utilizando uma branch específica e um _Pull Request_ para colocar seus códigos.

## 🧑‍💻 O que deverá ser desenvolvido

Você irá desenvolver uma aplicação console básica que irá controlar um sistema de cadastro de jogos.

## Entregáveis

<details>
<summary><strong>🤷🏽‍♀️ Como entregar</strong></summary>

Para entregar o seu exercício, você deverá criar um _Pull Request_ neste repositório.

</details>
  
<details>
  <summary><strong>Habilidades a serem trabalhadas</strong></summary>

Neste exercício, verificamos se você é capaz de:

- Entender como realizar consultas LINQ e manipular coleções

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

A Trybe começou a desenvolver um sistema para gerenciar e armazenar dados de jogos jogados por Trybers, e você foi contratado para continuar esse desenvolvimento. 

Neste projeto você vai desenvolver a estrutura básica de consultas para que o sistema funcione corretamente. Algumas estruturas já estão desenvolvidas, e o seu trabalho será terminar de desenvolver algumas funcionalidades.

Este sistema está dividido em diretórios específicos, para que fique mais fácil de entender e separar as entidades.
 - `Contracts/` Estão armazenadas as `interfaces` que uma classe pode implementar.
 - `Controller/` Estão armazenados os controllers responsáveis por realizar alguma ação que interage com a pessoa usuária e o banco de dados. No nosso caso há apenas um _controller_.
 - `Database/` Está armazenada a classe que representa o banco de dados do sistema. Essa classe contém uma lista de cada um dos modelos presentes no sistema e alguns métodos que podem ser utilizados para fazer consultas a essas listas e a relações entre elas.
 - `Models/` Contém os Modelos do sistema, no caso três: `Game`, `Player`, `GameStudio`.

O arquivo `Program.cs` utiliza a classe `TrybeGamesController` para executar as ações com a pessoa usuária, então é possível ver o sistema em funcionamento ao executar o projeto em `src/TrybeGames` com o comando `dotnet test`. Porém algumas funcionalidades ainda não foram implementadas, e é para isso que você foi contratado.

Entretando, para entender melhor como todas essas classes se relacionam entre si, vamos utilizar um diagrama. Primeiro, vamos entender qual a relação entre os Models `Game`, `Player` e `GameStudio` no diagrama abaixo:

![diagrama apenas com os models](img/diagram-only-models.png)

Perceba que cada `Game` possui duas relações com `Player`:
 1. Um jogo `Game` pode ter várias pessoas jogadoras `Player` utilizando para isso o membro `Game.Players`, que é uma lista do tipo inteiro e armazena os Ids das pessoas jogadoras.
 2. Uma pessoa jogadora `Player` pode ter vários jogos `Game` comprados utilizando para isso o membro `Player.GamesOwned`, que é uma lista do tipo inteiro e armazena os Ids dos jogos comprados.

`GameStudio`, por sua vez, se relaciona apenas com `Game`. Cada `Game` é desenvolvido por um `GameStudio` e é utilizado o campo `Game.DeveloperStudio`, que é do tipo inteiro e armazena o Id do studio desenvolvedor do jogo.

`Player` também pode ter uma lista de estúdios favoritos. Para isso é utilizado o seu membro `Player.FavoriteGameStudios`, que é uma lista do tipo inteiro que armazena os Ids dos estúdios favoritos.

Esses Models, por sua vez, são utilizados na classe `TrybeGamesDatabse` para compor o nosso banco de dados. E `TrybeGamesDatabase` é utilizado em `TrybeGamesController` para realizar as consultas e operações requisitadas pela pessoa usuária. Veja no diagrama completo abaixo todas as relações entre cada entidade do sistema.

![diagrama completo](img/complete-diagram.png)

Não é necessário entender esse diagrama por completo para cumprir os requisitos do sistema. Para cumprir os requisitos, é importante entender como os Models se relacionam e onde os dados estão armazenados.

De olho na dica👀: Este projeto pode ser executado com `dotnet run` na pasta `src/TrybeGames/`,  várias funcionalidades de interação com a pessoa usuária já estão implementadas e, para as que não estão, será exibida uma mensagem. Utilize isso para guiar o seu desenvolvimento.


### 1. Crie a funcionalidde para adicionar uma nova pessoa jogadora ao banco de dados

<details>
<summary><strong>Mais informações:</strong></summary>

_Implemente o método `AddPlayer()` no arquivo `src/TrybeGames/TrybeGamesController.cs`_

 Este método deve utilizar as entradas da pessoa usuária pelo <code>Console</code> para criar uma nova pessoa jogadora e adicionar ao banco de dados

  Desenvolva uma lógica para receber da pessoa usuária o nome da nova pessoa jogadora pelo `Console` e assim criar uma nova instância de `Player` e inserir este no banco de dados `database`, que é um atributo da classe `TrybeGamesController`.

  > **🚨Importante:🚨** O atributo Id precisa ser incrementado a cada nova pessoa jogadora que entrar no banco de dados começando de **1**.

  **O que será testado:**

  - Será testado se o método implementado, ao ser chamado, adiciona uma nova pessoa jogadora no banco de dados existente na classe `TrybeGamesDatabase`, acessível pelo atributo `database` da classe `TrybeGamesController`.


</details>



### 2. Crie a funcionalidade de adicionar um novo estúdio de jogos ao banco de dados

<details>
<summary><strong>Mais informações:</strong></summary>
  
_Implemente o método `AddGameStudio()` no arquivo `src/TrybeGames/TrybeGamesController.cs`_

Este método deve utilizar as entradas da pessoa usuária pelo <code>Console</code> para criar um novo Estúdio de Jogos e adicionar ao banco de dados

  Desenvolva uma lógica para receber da pessoa usuária o nome do novo Estúdio de Jogos pelo `Console` e assim criar uma nova instância de `GameStudio` e inserir este no banco de dados `database`, que é um atributo da classe `TrybeGamesController`.

  > **🚨Importante:🚨** O atributo Id precisa ser incrementado a cada novo estúdio que entrar no banco de dados, começando de **1**.

  **O que será testado:**

  - Será testado se o método implementado, ao ser chamado, adiciona um novo estúdio de jogos no banco de dados existente na classe `TrybeGamesDatabase`, acessível pelo atributo `database` da classe `TrybeGamesController`.
  
</details>



### 3. Crie a funcionalidade de adicionar novo Jogo ao Banco de dados

<details>
<summary><strong>Mais informações:</strong></summary>
  
_Implemente o método `AddGame()` no arquivo `src/TrybeGames/TrybeGamesController.cs`_

Este método deve utilizar as entradas da pessoa usuária pelo <code>Console</code> para criar um novo Jogo e adicionar ao banco de dados

  Desenvolva uma lógica para receber da pessoa usuária os seguintes dados de um jogo:
   1. Nome (`Name`).
   2. Data de lançamento (`ReleaseDate`).
   3. Tipo de jogo (`GameType`).
  Lembre-se de que cada um desses atributos possui um tipo específico, e este método deve ser capaz de fazer as conversões necessárias para criar uma nova instância de `Game` corretamente e inseri-la no banco de dados `database`, que é um atributo da classe `TrybeGamesController`.

  > **🚨Importante:🚨** O atributo Id precisa ser incrementado a cada novo jogo que entrar no banco de dados começando de **1**.

  **O que será testado:**

  - Será testado se o método implementado, ao ser chamado, adiciona um novo jogo no banco de dados existente na classe `TrybeGamesDatabase`, acessível pelo atributo `database` da classe `TrybeGamesController`.

</details>



### 4. Crie a funcionalidade de buscar jogos desenvolvidos por um estúdio de jogos

<details>
<summary><strong>Mais informações:</strong></summary>
  
_Implemente o método `GetGamesDevelopedBy()` no arquivo `src/TrybeGames/Database/TrybeGamesDatabase.cs`_

Este método deve receber por parâmetro um estúdio de jogos e retornar todos os jogos que aquele estúdio desenvolveu

  Por se tratar de um método da classe `TrybeGamesDatabase`, este não lida com entradas e interações com a pessoa usuária. Porém ele será utilizado pelo método `QueryGamesFromStudio` para buscar os jogos desenvolvidos pelo estúdio selecionado neste método. Como o método `GetGamesDevelopedBy` sempre retorna uma lista vazia, essa funcionalidade está imcompleta.

  No método `GetGamesDevelopedBy`, utilize as listas de `Game`, `Player` e `GameStudio` presentes em `TrybeGamesDatabase` e suas relações para buscar e retornar uma lista de jogos `List<Game>`.

  De olho na dica👀: Consultas LINQ são uma ótima forma de realizar essa busca. Utilize o método `ToList()` para converter do tipo `IEnumerable` para `List`.

  **O que será testado:**

  - Será testado se o método implementado, ao ser chamado, retorna a lista do tipo `Game` com os dados solicitados.
  
</details>




### 5. Crie a funcionalidade de buscar jogos jogados por uma pessoa jogadora

<details>
<summary><strong>Mais informações:</strong></summary>
  
_Implemente o método `GetGamesPlayedBy()` no arquivo `src/TrybeGames/Database/TrybeGamesDatabase.cs`_

Este método deve receber por parâmetro uma pessoa jogadora e retornar todos os jogos jogados por aquela pessoa jogadora

  Por se tratar de um método da classe `TrybeGamesDatabase`, este não lida com entradas e interações com a pessoa usuária. Porém ele será utilizado pelo método `QueryGamesPlayedByPlayer` para buscar os jogos jogados pela pessoa jogadora selecionada neste método. Como o método `GetGamesPlayedBy` sempre retorna uma lista vazia, essa funcionalidade está imcompleta.

  No método `GetGamesPlayedBy`, utilize as listas de `Game`, `Player` e `GameStudio` presentes em `TrybeGamesDatabase` e suas relações para buscar e retornar uma lista de jogos `List<Game>`.

  De olho na dica👀: Consultas LINQ são uma ótima forma de realizar essa busca. Utilize o método `ToList()` para converter do tipo `IEnumerable` para `List`.

   **O que será testado:**

  - Será testado se o método implementado, ao ser chamado, retorna a lista do tipo `Game` com os dados solicitados.

</details>



### 6. Crie a funcionalidade de buscar jogos comprados por uma pessoa jogadora

<details>
<summary><strong>Mais informações:</strong></summary>
  
_Implemente o método `GetGamesOwnedBy()` no arquivo `src/TrybeGames/Database/TrybeGamesDatabase.cs`_

Este método deve receber por parâmetro uma pessoa jogadora e retornar todos os jogos que aquela pessoa jogadora possui

  Por se tratar de um método da classe `TrybeGamesDatabase`, este não lida com entradas e interações com a pessoa usuária. Porém ele será utilizado pelo método `QueryGamesBoughtByPlayer` para buscar os jogos comprados pela pessoa jogadora selecionada neste método. Como o método `GetGamesOwnedBy` sempre retorna uma lista vazia, essa funcionalidade está imcompleta.

  No método `GetGamesOwnedBy`, utilize as listas de `Game`, `Player` e `GameStudio` presentes em `TrybeGamesDatabase` e suas relações para buscar e retornar uma lista de jogos `List<Game>`.

  De olho na dica👀: Consultas LINQ são uma ótima forma de realizar essa busca. Utilize o método `ToList()` para converter do tipo `IEnumerable` para `List`.

   **O que será testado:**

  - Será testado se o método implementado, ao ser chamado, retorna a lista do tipo `Game` com os dados solicitados.

</details>



### 7. Crie a funcionalidade de buscar todos os jogos junto do nome do estúdio desenvolvedor

<details>
<summary><strong>Mais informações:</strong></summary>
  
_Implemente o método `GetGamesWithStudio()` no arquivo `src/TrybeGames/Database/TrybeGamesDatabase.cs`_

Este método não recebe parâmetros e deve retornar as informações de jogos e seus estúdios de acordo com o DTO GameWithStudio

  No método `GetGamesOwnedBy`, utilize as listas de `Game`, `Player` e `GameStudio` presentes em `TrybeGamesDatabase` e suas relações para buscar e retornar uma lista de jogos de acordo com o DTO `List<GameWithStudio>`.
  
  O DTO `GameWithStudio` está presente no arquivo `src/TrybeGames/DTO/GameWithStudio.cs` e segue a seguinte estrutura

  ```csharp
  public class GameWithStudio
  {
      public string? GameName { get; set; } // nome do jogo
      public string? StudioName { get; set; } // nome do estúdio que desenvolveu o jogo
      public int NumberOfPlayers { get; set; } // número de pessoas jogadoras do jogo
  }
  ```

  De olho na dica👀: Consultas LINQ são uma ótima forma de realizar essa busca. Utilize o método `ToList()` para converter do tipo `IEnumerable` para `List`.

  **O que será testado:**

  - Será testado se o método implementado, ao ser chamado, retorna a lista do tipo `GameWithStudio` com os dados solicitados.

</details>



### 8. Crie a funcionalidade de buscar todos os diferentes Tipos de jogos dentre os jogos cadastrados

<details>
<summary><strong>Mais informações:</strong></summary>
  
_Implemente o método `GetGameTypes()` no arquivo `src/TrybeGames/Database/TrybeGamesDatabase.cs`_

Este método não recebe parâmetros e deve retornar as informações dos tipos de jogos dentre os jogos cadastrados.

  No método `GetGameTypes()`, utilize a lista de `Game` presente em `TrybeGamesDatabase` para retornar uma lista de tipos de jogos `List<GameType>`.

  De olho na dica👀: Consultas LINQ são uma ótima forma de realizar essa busca. Utilize o método `ToList()` para converter do tipo `IEnumerable` para `List`.

   **O que será testado:**

  - Será testado se o método implementado, ao ser chamado, retorna a lista do tipo `GameType` com os dados solicitados.

</details>



### 9. Crie a funcionalidade de buscar todos os estúdios de jogos junto dos seus jogos desenvolvidos com suas pessoas jogadoras

<details>
<summary><strong>Mais informações:</strong></summary>
  
_Implemente o método `GetStudiosWithGamesAndPlayers()` no arquivo `src/TrybeGames/Database/TrybeGamesDatabase.cs`_

Este método não recebe parâmetros e deve retornar as informações dos estúdios de jogos, seus jogos e para cada jogo, suas pessoas jogadoras de acordo com os DTOs StudioGamesPlayers e GamePlayer.

  No método `GetStudiosWithGamesAndPlayers()`, utilize as listas de `Game`, `Player` e `GameStudio` presentes em `TrybeGamesDatabase` e suas relações para buscar e retornar uma lista de jogos de acordo com o DTO `List<StudioGamesPlayers>`.
  
  Os DTOs `StudioGamesPlayers` e `GamePlayer` estão presentes no arquivo `src/TrybeGames/DTO/StudioGamesPlayers.cs` e segue a seguinte estrutura

  ```csharp
  public class GamePlayer
  {
      public string GameName = ""; // nome do jogo
      public List<Player>? Players { get; set; } // lista das pessoas jogadoras que jogam este jogo.
  }
  public class StudioGamesPlayers
  {
      public string? GameStudioName { get; set; } // nome do estúdio de jogos
      public List<GamePlayer>? Games { get; set; } // lista das informações de jogos e pessoas jogadoras baseada no DTO GamePlayer
  }
  ```

  De olho na dica👀: Consultas LINQ são uma ótima forma de realizar essa busca. Utilize o método `ToList()` para converter do tipo `IEnumerable` para `List`.

  **O que será testado:**

  - Será testado se o método implementado, ao ser chamado, retorna a lista do tipo `StudioGamesPlayers` com os dados solicitados.

</details>
