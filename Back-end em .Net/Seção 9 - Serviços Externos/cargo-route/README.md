# Cargo Route

Boas-vindas ao repositório `Cargo Route`

Para realizar o exercício, atente-se a cada passo descrito;

Aqui, você vai encontrar os detalhes de como estruturar o desenvolvimento do seu exercício a partir desse repositório, utilizando uma branch específica e um _Pull Request_ para colocar seus códigos.

## 🧑‍💻 O que deverá ser desenvolvido

Você irá desenvolver uma aplicação capaz de calcular a distância para uma sequência de rotas a serem executadas em um processo logístico.

## Como Desenvolver

<details>
<summary><strong>🤷🏽‍♀️ Como corrigir automaticamente?</strong></summary>

Para corrigir o seu desenvolvimento através do avaliador automático, você deverá criar um _Pull Request_ neste repositório.

</details>
  
<details>
  <summary><strong>Habilidades a serem trabalhadas</strong></summary>

Neste exercício, verificamos se você é capaz de:

- Realizar requisições a serviços externos.
- Construir lógicas complexas.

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

Devido aos seus conhecimentos em C#, você recebeu a tarefa de criar um serviço capaz de calcular a distância para uma sequência de rotas a serem executadas em um processo logístico. A regra de negócio da empresa solicita que para uma rota de entregas, sempre haverá um endereço de origem e um conjunto de destinos. O serviço deve realizar duas funções:

1. Ordenar os destinos do mais próximo para o mais distante em relação à origem.
2. Calcular a distância de cada destino partindo da origem, e de cada destino partindo da rota anterior.

Devido às complexidades dos cálculos de rotas e à possibilidade de entrega por vários meios de transporte, a empresa apenas solicita o cálculo das distâncias em linha reta, como se fosse performada por alguma aeronave. Vamos a um exemplo:

![mapa](img/map.png)

Neste exemplo, nós temos um ponto de origem e 04 pontos de destinos: A, B, C e D. O mapa também mostra a distância entre cada um dos 04 pontos de destino e o ponto de origem e a distância entre alguns pontos de destino.

Considerando a lógica da aplicação e sabendo que a rota logística deve sair do ponto de origem e passar pelos pontos de destino com a ordem de entrega do ponto mais próximo da origem para o ponto mais distante, temos que a ordem de entregas deverá ser: C, D, A e B.

Para a lógica de funcionamento da aplicação, todos os endereços de origem e destinos serão determinados por duas informações: o CEP do endereço e o número do edifício no logradouro. Portanto, você deverá construir a lógica fazendo requisição em 02 APIs externas:


<details>
  <summary><strong>API de CEPs</strong></summary><br />

  Para descobrir as informações de logradouro, bairro, cidade e estado de um CEP, você deve utilizar a API [Via CEP](https://viacep.com.br/)

  <b>Request</b>

  `GET` `http://viacep.com.br/ws/{cep}/json/`

  Exemplo:
  `GET` `http://viacep.com.br/ws/01001000/json/`
  Neste exemplo, você obterá os dados do cep 01001000

  <b>Response</b>

 ```json

 {
	"cep": "01001-000",
	"logradouro": "Praça da Sé", //informação importante
	"complemento": "lado ímpar",
	"bairro": "Sé", //informação importante
	"localidade": "São Paulo", //informação importante
	"uf": "SP", //informação importante
	"ibge": "3550308",
	"gia": "1004",
	"ddd": "11",
	"siafi": "7107"
}
```

⚠️ Para fazer uma requisição externa, você deverá adicionar os HEADERS de `User-Agent` com qualquer valor e `Accept` com o valor `application/json`.

Exemplo em C#:

```csharp
requestMessage.Headers.Add("Accept", "application/json");
requestMessage.Headers.Add("User-Agent", "aspnet-user-agent");
```

</details>



<details>
  <summary><strong>API de Geolocalização</strong></summary><br />

  Para descobrir as informações de localização de um determinado endereço, você deverá utilizar a API [Nominatin](https://nominatim.org/release-docs/latest/api/Overview/).
  
  

  <b>Request</b>

  `GET` `https://nominatim.openstreetmap.org/search?street={rua, número}city={cidade}&country={pais}&state={estado}&format=json&limit=1`

  Exemplo:
  `GET` `https://nominatim.openstreetmap.org/search?street=Praça da Sé,1000,Sé&city=São Paulo&country=Brazil&state=SP&format=json&limit=1`
  Neste exemplo, você obterá os dados do endereço Praça da Sé, 1000, no bairro Sé da cidade São Paulo - SP no Brasil.

⚠️ Você deverá utilizar as informações de logradouro obtidas na API de CEPs para fazer a requisição na API de geolocalização

  <b>Response</b>

 ```json
[
	{
		"place_id": 7565790,
		"licence": "Data © OpenStreetMap contributors, ODbL 1.0. http://osm.org/copyright",
		"osm_type": "way",
		"osm_id": 204071641,
		"lat": "-23.5494387", // informação importante
		"lon": "-46.6331864", // informação importante
		"class": "highway",
		"type": "pedestrian",
		"place_rank": 26,
		"importance": 0.10000999999999993,
		"addresstype": "road",
		"name": "Praça da Sé",
		"display_name": "Praça da Sé, Glicério, Sé, São Paulo, Região Imediata de São Paulo, Região Metropolitana de São Paulo, Região Geográfica Intermediária de São Paulo, São Paulo, Região Sudeste, 01016-010, Brasil",
		"boundingbox": [
			"-23.5499042",
			"-23.5494387",
			"-46.6333409",
			"-46.6331864"
		]
	}
]
```

⚠️ Para fazer uma requisição externa, você deverá adicionar os HEADERS de `User-Agent` com qualquer valor e `Accept` com o valor `application/json`.

Exemplo em C#:

```csharp
requestMessage.Headers.Add("Accept", "application/json");
requestMessage.Headers.Add("User-Agent", "aspnet-user-agent");
```

</details>

## 1. Crie a funcionalidade de calcular distâncias

<details>
  <summary><strong>Mais informações:</strong></summary>
	
- Crie uma funcionalidade para receber uma série de endereços de origem e destinos e calcule a distância entre eles.

`Requisição`

- A requisição deverá ter o método `POST`.
- A rota será `/cargo/distance`.
- A controller já está implementada no arquivo `/src/CargoRoute/Controllers/CargoController.cs`.

- O corpo de requisição seguirá o exemplo abaixo:

```json
{
	"Origin": {
		"Cep": "01310200",
		"Number": "1578"
	},
	"Destinations": [
		{
			"Cep": "20081240",
			"Number": "1"
		},
		{
			"Cep": "31365450",
			"Number": "16585"
		},
		{
			"Cep": "29010001",
			"Number": "631"
		},
		{
			"Cep": "40080004",
			"Number": "2340"
		}
	]
}
```

- O corpo de resposta seguirá o exemplo abaixo:

```json
{
	"origin": {
		"cep": "01310200",
		"number": "1578"
	},
	"destinations": [
		{
			"distanceFromOrigin": 363,
			"distanceFromPreviousPoint": 363,
			"cep": "20081240",
			"number": "1"
		},
		{
			"distanceFromOrigin": 495,
			"distanceFromPreviousPoint": 349,
			"cep": "31365450",
			"number": "16585"
		},
		{
			"distanceFromOrigin": 745,
			"distanceFromPreviousPoint": 386,
			"cep": "29010001",
			"number": "631"
		},
		{
			"distanceFromOrigin": 1454,
			"distanceFromPreviousPoint": 837,
			"cep": "40080004",
			"number": "2340"
		}
	]
}
```
O exemplo demonstrado apresenta o endereço de alguns museus no Brasil.

- O corpo de requisição seguirá o DTO `DistanceRequest` implementado em `/src/CargoRoute/DTOs/DistanceDTO.cs`.
- O corpo de resposta seguirá o DTO `DistanceResponse` implementado em `/src/CargoRoute/DTOs/DistanceDTO.cs`.
- Você deverá implementar a sua lógica no caso de uso `CalculateDistance` criado no arquivo `/src/CargoRoute/UseCase/CalculateDistance.cs`.
- Este caso de uso recebe por injeção de dependëncias o `HttpClient client` que será utilizado para realizar requisições externas.

<b>Funcionamento da aplicação</b>

- O corpo de requisição receberá um atributo chamado `Origin` com a origem do frete.
- O corpo de requisição também receberá um atributo chamado `Destinations` com uma coleção de destinos.
- Tanto a origem como os destinos seguem o DTO `Pointer`. Este DTO possui um atributo chamado `Cep` onde será informado o CEP da posição de origem ou destino e um atributo chamado `Number` com o número do edifício ou residência no logradouro correspondente ao CEP.
- O corpo de resposta deverá ter o `Origin` igual ao corpo da requisição mais o `Destinations` informando os destinos com suas distâncias.
- Os destinos informados na resposta deverão ter dois atributos a mais em relação ao corpo de requisição:
    - `distanceFromOrigin`: distância entre o ponto de destino e a origem.
    - `distanceFromPreviousPoint`: distância entre o ponto de destino e o ponto anterior na rota.

- Todos os destinos deverão ser ordenados do ponto mais próximo do ponto de origem para o mais distante.
- A partir dessa ordem, o atributo `distanceFromPreviousPoint` poderá ser calculado. Note que para o ponto de destino mais próximo, os atributos `distanceFromOrigin` e `distanceFromPreviousPoint` serão iguais.

<b>Como calcular as distâncias entre os pontos</b>

- Você deverá fazer uma requisição na API de CEPs para encontrar o logradouro, bairro, cidade e estado de um CEP.
- Com essa informação mais o número do logradouro, você deverá fazer uma requisição na API de Geolocalização para encontrar a latitude e longitude de um ponto.
- Você poderá fazer uso do método privado `CalculateDistanceFromCoordinates` para obter a distancia entre duas coordenadas (latitude e longitude).
- Você poderá desenvolver outros métodos dentro do caso de uso para te auxiliar.
- Você poderá desenvolver outros DTOs no projeto para te auxiliar.


</details>
