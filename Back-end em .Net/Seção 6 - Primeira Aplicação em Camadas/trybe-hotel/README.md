# Trybe Hotel

Boas-vindas ao repositório  `Trybe Hotel`.

Para realizar o projeto, atente-se a cada passo descrito;

Aqui, você vai encontrar os detalhes de como estruturar o desenvolvimento do seu projeto a partir desse repositório, utilizando uma branch específica e um _Pull Request_ para colocar seus códigos.

## 🧑‍💻 O que deverá ser desenvolvido

Você irá desenvolver uma API com acesso e persistência de dados de uma rede de hotéis.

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

# Requisitos do projeto

Você está iniciando o desenvolvimento de uma API que será utilizada em uma aplicação de _booking_ de várias redes de hotéis.

Para iniciar o desenvolvimento, você desenvolverá algumas rotas das entidades acerca das cidades, hotéis e quartos que servirão para, no futuro, realizar o _booking_ de pessoas clientes.

No intuito de auxiliar o desenvolvimento, o time de produto já disponibilizou o diagrama de entidade-relacionamento e o time de _DevOps_ disponibilizou um _container_ na qual você poderá utilizar um banco de dados.


<details id='der'>
  <summary><strong>🎲 Banco de Dados</strong></summary>
  <br/>

  Para o desenvolvimento, o time de produto disponibilizou um **Diagrama de Entidade-Relacionamento (DER)** para construir a modelagem do banco de dados. Com essa imagem você já consegue saber:
  - Como nomear suas tabelas e colunas;
  - Quais são os tipos de suas colunas;
  - Relações entre tabelas.

    ![banco de dados](img/der.png)

  O diagrama infere 03 tabelas:
  - ***Cities***: tabela que armazenará um conjunto de cidades nas quais os hotéis estão localizados.
  - ***Hotels***: tabela que armazenará os hotéis da nossa aplicação. Note que informamos o `CityId`, atributo que armazenará o id da cidade.
  - ***Rooms***: tabela que armazenará os quartos de cada hotel da nossa aplicação. Note que informamos o `HotelId`, atributo que armazenará o id do hotel.

  Acerca dos relacionamentos, pelo diagrama de entidade-relacionamento temos:
  - Uma cidade pode ter vários hotéis.
  - Um hotel pode ter vários quartos.

  ⚠️ **Você poderá criar migrations para visualizar o banco de dados**

</details>

<details>
<summary><strong>🐳 Docker</strong></summary><br />

Para auxiliar no desenvolvimento, este projeto possui um arquivo do `docker compose` para subir um serviço do banco de dados `Azure Data Studio`. Este banco de dados possui a mesma arquitetura do `SQL Server`.

Para subir o serviço, utilize o comando:

```shell
docker-compose up -d --build
```

Para conectar ao seu sistema de gerenciamento de banco de dados, utilize as seguintes credenciais:

- `Server`: localhost
- `User`: sa
- `Password`: TrybeHotel12!
- `Database`: TrybeHotel
- `Trust server certificate`: true

Para criar o contexto do banco de dados na sua aplicação, utilize como connection string:

```csharp
var connectionString = "Server=localhost;Database=TrybeHotel;User=SA;Password=TrybeHotel12!;TrustServerCertificate=True";
```

⚠️ **Essa connection string poderá ser utilizada no requisito 1**

</details>

⚠️ Desenvolva todas as _models_ antes de iniciar o desenvolvimento da API

### 1. Desenvolva o endpoint GET /city

<details>
  <summary><strong>Mais informações:</strong></summary>

- Este endpoint será responsável por listar todas as cidades;
- O endpoint deve ser acessível através da URL `/city` e deve ser do tipo `GET`;
- O corpo da requisição é vazio;
- A resposta deve ser o status `200`;
- O corpo da resposta deve seguir o formato abaixo:

```json
[
    {
	    "cityId": 1,
	    "name": "Rio Branco"
    },

  /*...*/
]
```

**O que será testado:**

- Será testado que, quando solicitada a requisição, ela informe os dados correspondentes do banco de dados;
- Será testado que o status de retorno será `200`;
- Será testado que o corpo da resposta segue o padrão esperado.

</details>

### 2. Desenvolva o endpoint POST /city

<details>
  <summary><strong>Mais informações:</strong></summary>

- Este endpoint será responsável por inserir uma nova cidade;
- O endpoint deve ser acessível através da URL `/city` e deve ser do tipo `POST`;
- O corpo da requisição deve seguir o padrão abaixo;

```json
{
	"Name": "Rio de Janeiro"
}
```

- A resposta deve ser o status `201`;
- O corpo da resposta deve seguir o formato abaixo:

```json

{
	  "cityId": 2,
	  "name": "Rio de Janeiro"
},
```

**O que será testado:**

- Será testado que, quando solicitada a requisição, a aplicação insira no banco de dados e retorne de acordo com o modelo;
- Será testado que o status de retorno será `201`;
- Será testado que o corpo da resposta segue o padrão esperado.

</details>

### 3. Desenvolva o endpoint GET /hotel

<details>
  <summary><strong>Mais informações:</strong></summary>

- Este endpoint será responsável por listar todos os hotéis;
- O endpoint deve ser acessível através da URL `/hotel` e deve ser do tipo `GET`;
- O corpo da requisição é vazio;
- A resposta deve ser o status `200`;
- O corpo da resposta deve seguir o formato abaixo:

```json
[
    {
		  "hotelId": 1,
		  "name": "Trybe Hotel SP",
		  "address": "Avenida Paulista, 1400",
		  "cityId": 1,
		  "cityName": "São Paulo"
	  },

  /*...*/
]
```

**O que será testado:**

- Será testado que, quando solicitada a requisição, a resposta informe os dados correspondentes do banco de dados;
- Será testado que o status de retorno será `200`;
- Será testado que o corpo da resposta segue o padrão esperado.

</details>

### 4. Desenvolva o endpoint POST /hotel

<details>
  <summary><strong>Mais informações:</strong></summary>

- Este endpoint será responsável por inserir um novo hotel;
- O endpoint deve ser acessível através da URL `/hotel` e deve ser do tipo `POST`;
- O corpo da requisição deve seguir o padrão abaixo:

```json
{
	"Name": "Trybe Hotel RJ",
	"Address": "Avenida Atlântica, 1400",
	"CityId": 2
}
```
- A resposta deve ser o status `201`;
- O corpo da resposta deve seguir o formato abaixo:

```json
{
	"hotelId": 2,
	"name": "Trybe Hotel RJ",
	"address": "Avenida Atlântica, 1400",
	"cityId": 2,
	"cityName": "Rio de Janeiro"
}
```

**O que será testado:**

- Será testado que, quando solicitada a requisição, a resposta insira no banco de dados e retorne de acordo com o modelo;
- Será testado que o status de retorno será `201`;
- Será testado que o corpo da resposta segue o padrão esperado.

</details>


### 5. Desenvolva o endpoint GET /room/:hotelId

<details>
  <summary><strong>Mais informações:</strong></summary>

- Este endpoint será responsável por listar todos os quartos de um determinado hotel;
- O endpoint deve ser acessível através da URL `/room/:hotelId` e deve ser do tipo `GET`;
- O corpo da requisição é vazio;
- A resposta deve ser o status `200`;
- O corpo da resposta deve seguir o formato abaixo:

```json
[
    {
		  "roomId": 1,
		  "name": "Suite básica",
		  "capacity": 2,
		  "image": "image suite",
		  "hotel": {
  			"hotelId": 1,
			  "name": "Trybe Hotel SP",
			  "address": "Avenida Paulista, 1400",
			  "cityId": 1,
			  "cityName": "São Paulo"
		  }
	  },

  /*...*/
]
```

**O que será testado:**

- Será testado que, quando solicitada a requisição, a mesma informe os dados correspondentes do banco de dados;
- Será testado que o status de retorno será `200`;
- Será testado que o corpo da resposta segue o padrão esperado.

</details>

### 6. Desenvolva o endpoint POST /room


<details>
  <summary><strong>Mais informações:</strong></summary>

- Este endpoint será responsável por inserir um novo quarto a um hotel;
- O endpoint deve ser acessível através da URL `/room` e deve ser do tipo `POST`;
- O corpo da requisição deve seguir o padrão abaixo:

```json
{
	"Name":"Suite básica",
	"Capacity":2,
	"Image":"image suite",
	"HotelId": 1
}
```

- A resposta deve ser o status `201`;
- O corpo da resposta deve seguir o formato abaixo:

```json
{
	"roomId": 1,
	"name": "Suite básica",
	"capacity": 2,
	"image": "image suite",
	"hotel": {
		"hotelId": 1,
		"name": "Trybe Hotel SP",
		"address": "Avenida Paulista, 1400",
		"cityId": 1,
		"cityName": "São Paulo"
	}
}
```

**O que será testado:**

- Será testado que, quando solicitada a requisição, a resposta insira no banco de dados e retorne de acordo com o modelo;
- Será testado que o status de retorno será `201`;
- Será testado que o corpo da resposta segue o padrão esperado.
</details>

### 7. Desenvolva o endpoint DELETE /room/:roomId

<details>
  <summary><strong>Mais informações:</strong></summary>

- Este endpoint será responsável por deletar um determinado quarto;
- O endpoint deve ser acessível através da URL `/room/:roomId` e deve ser do tipo `DELETE`;
- O corpo da requisição é vazio;
- A resposta deve ser o status `204`.

**O que será testado:**

- Será testado que, quando solicitada a requisição, a mesma faça a exclusão solicitada no banco de dados;
- Será testado que o status de retorno será `204`.

</details>

