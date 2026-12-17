# Dashboard API

Boas-vindas ao repositório `Dashboard API`.

Para realizar o projeto, atente-se a cada passo descrito;

Aqui, você vai encontrar os detalhes de como estruturar o desenvolvimento do seu projeto a partir desse repositório, utilizando uma branch específica e um _Pull Request_ para colocar seus códigos.

## 🧑‍💻 O que deverá ser desenvolvido

Você irá desenvolver uma API capaz de fornecer os dados para um dashboard.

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

Uma empresa responsável por um e-commerce de produtos de tecnologia precisa construir um dashboard para visualizar informações importantes sobre as vendas realizadas. Você tem a responsabilidade de iniciar a criação de uma API para fornecer os dados para este dashboard.

Os dados de vendas serão conectaddos a um banco de dados mas para acelerar o desenvolvimento, os dados do ano de 2023 foram disponibilizados em arquivos `json` e uma classe chamada `DataRepository` foi criada para ler os dados desses arquivos e criar uma coleção representando cada uma das tabelas que são importantes para a criação do dashboard.

Atualmente, os projetos estão disponibilizados dentro do diretório `src` com os seguintes comportamentos.

- `Dashboard.API`: Este é o projeto da API que será desenvolvida por você e que fornecerá os dados para o dashboard. Este projeto executa uma API na porta `5000`.
- `Dashboard.View`: Este projeto é o front-end do dashboard criado. Ele já está pronto e executa na porta `5100`. Você poderá rodar este projeto para ver o dashboard sendo preenchido conforme você cria a API. Ele estará funcional acessando o endereço `http://localhost:5100` do seu navegador.
- `Dashboard.Test.Test`: Este é o projeto de testes e você poderá testar o funcionamento dos requisitos nele.


##  🎲 Dados

Para o desenvolvimento, o time de produto disponibilizou um *Diagrama de Entidade-Relacionamento (DER)* para construir a modelagem do banco de dados das coleções. Com essa imagem você já consegue saber como os dados carregados nos arquivos `json` irão se comportar como coleções.

![banco de dados](img/der-dashboard.png)

  O diagrama infere 05 coleções:
  - ***Category***: uma coleção com as categorias de produtos cadastrados. 
  - ***Product***: uma coleção com os produtos cadastrados, cada um associado a uma categoria.
  - ***Customer***: uma coleção com as pessoas clientes que realizaram compra no site.
  - ***Invoice***: uma coleção com os pedidos de compra, ou seja, as vendas realizadas. Cada venda possui uma data, uma pessoa cliente e um método de pagamento dentre `BankTransfer`, `Credit` e `Debit`.
  - ***InvoiceItem***: uma coleção com os produtos comprados em cada pedido informando também a quantidade de cada produto.

  Acerca dos relacionamentos, pelo diagrama  temos:
  - Uma categoria está associada a vários produtos, sendo que cada produto tem uma categoria.
  - Uma pessoa cliente pode realizar mais de uma compra.
  - Cada compra possui vários produtos.
  - Para obter o valor de venda de uma `Invoice`, você deverá obter o valor do produto da coleção `Product` e verificar os produtos e a quantidade dos mesmos em cada pedido através da coleção `InvoiceItem`.

  Os dados estão localizados nos arquivos `json` no diretório `/src/Dashboard.API/data`.
  Os dados respeitam as classes da camada `model` no diretório `/src/Dashboard.API/Models`.
  Os dados são carregados do arquivo `json` pela classe `DataRepository` localizada em `/src/Dashboard.API/Repository/DataRepository.cs`.

  Para acessar as coleções carregadas, você deve usar os métodos da classe `DataRepository`.
  - `GetCategories()`: retorna a coleção de `Category`.
  - `GetProducts()`: retorna a coleção de `Product`.
  - `GetCustomers()`: retorna a coleção de `Customer`.
  - `GetInvoices()`: retorna a coleção de `Invoice`.
  - `GetInvoiceItems()`: retorna a coleção de `InvoiceItem`.

## Dashboard

Para visualizar o dashboard, basta rodar o projeto `Dashboard.View` em paralelo ao projeto da API. A visualização poderá ser feita no navegador pelo endereço `http://localhost:5100`. Ao final do projeto, com todas as funcionalidades implementadas, a visualização será parecida com a imagem abaixo.

![view](img/dashboard.png)

Para todos os requisitos do projeto, você deverá criar:
- Todas as rotas solicitadas no arquivo `DashboardController.cs`. Este arquivo já possui uma injeção de dependência com a camada `DataService`.
- Todas as funcionalidades no arquivo `DashService.cs`. Essas funcionalidades são referentes aos retornos solictados em cada rota, ou seja, a regra de negócio. Este arquivo já possui uma injeção de dependência com a camada `DataRepository`,  de onde você irá buscar as coleções.

Não será necessário a implementação ou refatoração da camada `DataRepository` ou sua interface. A alteração da camada irá indisponibilizar o funcionamento da sua aplicação e dos testes.

## 1. Crie a rota responsável pelos cards

<details>
  <summary><strong>Mais informações:</strong></summary>

- Este endpoint será responsável por retornar a quantidade total de `Invoices`, `Customers` e `Products`.
- Implemente a lógica da sua controller na classe `DashboardController` do arquivo `src/Dashboard.API/Controllers/DashboardController.cs`.
- Implemente a lógica de interação com as coleções na classe `DataService` do arquivo `src/Dashboard.API/Services/DataService.cs`.

- O endpoint deve ser acessível através da URL `/dashboard/info` e deve ser do tipo `GET`;
- O corpo da requisição é vazio.
- A resposta deve ser o status `200`.
- O corpo da resposta deve seguir o formato abaixo:

```json
{
	"invoiceQuant": 1000,
	"customerQuant": 1000,
	"productQuant": 1000
},
```

- O atributo `invoiceQuant` deverá retornar o número total de `Invoices`.
- O atributo `customerQuant` deverá retornar o número total de `Customers`.
- O atributo `productQuant` deverá retornar o número total de `Products`.
- Em caso de dúvidas, você pode verificar a seção de `Dados`.

**O que será testado:**

- Será testado que, quando solicitada a requisição, a mesma informe os dados correspondentes às coleções.
- Será testado que o status de retorno será `200`.
- Será testado que o corpo da resposta segue o padrão esperado.

</details>

## 2. Crie o relatório de vendas por método de pagamento

<details>
  <summary><strong>Mais informações:</strong></summary>

- Este endpoint será responsável por retornar o valor total de vendas por meios de pagamento.
- Implemente a lógica da sua controller na classe `DashboardController` do arquivo `src/Dashboard.API/Controllers/DashboardController.cs`.
- Implemente a lógica de interação com as coleções na classe `DataService` do arquivo `src/Dashboard.API/Services/DataService.cs`.

- O endpoint deve ser acessível através da URL `/dashboard/sales/payment` e deve ser do tipo `GET`;
- O corpo da requisição é vazio.
- A resposta deve ser o status `200`.
- O corpo da resposta deve seguir o formato abaixo:

```json
[
  {
  	"paymentType": "Debit",
  	"value": 1000
  },
  /*...*/
]
```

- Os dados retornados devem estar ordenados pelo atributo `paymentType`.
- O atributo `paymentType` deverá retornar o nome do tipo de pagamento
- O atributo `value` deverá retornar o valor total de vendas nesse tipo de pagamento.
- Em caso de dúvidas, você pode verificar a seção de `Dados`.

**O que será testado:**

- Será testado que, quando solicitada a requisição, a resposta informe os dados correspondentes às coleções.
- Será testado que o status de retorno será `200`.
- Será testado que o corpo da resposta segue o padrão esperado.

</details>

## 3. Crie o relatório de vendas por categoria

<details>
  <summary><strong>Mais informações:</strong></summary>

- Este endpoint será responsável por exibir o valor total de vendas por categoria de produtos.
- Implemente a lógica da sua controller na classe `DashboardController` do arquivo `src/Dashboard.API/Controllers/DashboardController.cs`.
- Implemente a lógica de interação com as coleções na classe `DataService` do arquivo `src/Dashboard.API/Services/DataService.cs`.

- O endpoint deve ser acessível através da URL `/dashboard/sales/category` e deve ser do tipo `GET`;
- O corpo da requisição é vazio.
- A resposta deve ser o status `200`.
- O corpo da resposta deve seguir o formato abaixo:

```json
[
  {
  	"category": "Electronics",
  	"value": 1000
  },
  /*...*/
]
```

- Os dados retornados devem estar ordenados pelo atributo `category`.
- O atributo `category` deverá retornar o nome da categoria de produto.
- O atributo `value` deverá retornar o valor total de vendas de produtos que estão nessa categoria.
- Em caso de dúvidas, você pode verificar a seção de `Dados`.

**O que será testado:**

- Será testado que, quando solicitada a requisição, os dados da resposta correspondam às coleções.
- Será testado que o status de retorno será `200`.
- Será testado que o corpo da resposta segue o padrão esperado.

</details>

## 4. Crie o relatório de vendas por mês

<details>
  <summary><strong>Mais informações:</strong></summary>

- Este endpoint será trará o valor total de vendas por mês e ano
- Implemente a lógica da sua controller na classe `DashboardController` do arquivo `src/Dashboard.API/Controllers/DashboardController.cs`.
- Implemente a lógica de interação com as coleções na classe `DataService` do arquivo `src/Dashboard.API/Services/DataService.cs`.

- O endpoint deve ser acessível através da URL `/dashboard/sales/month` e deve ser do tipo `GET`;
- O corpo da requisição é vazio.
- A resposta deve ser o status `200`.
- O corpo da resposta deve seguir o formato abaixo:

```json
[
  {
  	"month": "2023-01",
  	"value": 1000
  },
  {
  	"month": "2023-02",
  	"value": 1000
  },
  {
  	"month": "2023-03",
  	"value": 1000
  },
  /*...*/
]
```

- Os dados retornados devem estar ordenados pelo atributo `month`.
- O atributo `month` deverá retornar o ano e o mês associado àquelas vendas no formato `yyyy-mm`.
- O atributo `value` deverá retornar o valor total de vendas nesse período de mês e ano.
- Em caso de dúvidas, você pode verificar a seção de `Dados`.

**O que será testado:**

- Será testado que, quando solicitada a requisição, a resposta informe os dados correspondentes às coleções.
- Será testado que o status de retorno será `200`.
- Será testado que o corpo da resposta segue o padrão esperado.

</details>
