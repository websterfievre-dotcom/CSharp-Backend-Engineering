# Paint Shop

Boas-vindas ao repositório `Paint Shop`

Para realizar o exercício, atente-se a cada passo descrito;

Aqui, você vai encontrar os detalhes de como estruturar o desenvolvimento do seu exercício a partir desse repositório, utilizando uma branch específica e um _Pull Request_ para colocar seus códigos.

## 🧑‍💻 O que deverá ser desenvolvido

Você irá desenvolver uma aplicação console básica para realizar cálculos em uma loja de tintas.

## Como Desenvolver

<details>
<summary><strong>🤷🏽‍♀️ Como corrigir automaticamente?</strong></summary>

Para corrigir o seu desenvolvimento através do avaliador automático, você deverá criar um _Pull Request_ neste repositório.

</details>
  
<details>
  <summary><strong>Habilidades a serem trabalhadas</strong></summary>

Neste exercício, verificamos se você é capaz de:

- Entender a programação orientada a objetos
- Entender as estruturas de classes.
- Criar getters e setters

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

     ![endereço SSH do repositório](./public/github-pr-open.png)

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


## Requisitos:

## 1. Crie uma classe `Wall`

<details>
  <summary><strong>Mais informações:</strong></summary>
  
Essa classe será responsável por representar as paredes!

<details>
  <summary>A classe <code>Wall</code> <strong>não</strong> deve ser estática</summary><br />
  
  A paredes representam objetos distintos e instanciáveis

</details>

<details>
  <summary>A classe <code>Wall</code> deve possuir uma propriedade pública <code>Width</code> do tipo double com um <code>get</code> implícito e um <code>set</code> explícito</summary>

  A propriedade `Width` representa a largura da parede.

  O método `set` da propriedade `Width` deve armazenar o valor recebido caso o mesmo seja maior do que `0`. Se o valor for menor ou igual a `0`, o valor armazenado deverá ser `1`

</details>

<details>
  <summary>A classe <code>Wall</code> deve possuir uma propriedade pública <code>Height</code> do tipo double com um <code>get</code> implícito e um <code>set</code> explícito</summary>

  A propriedade `Height` representa a altura da parede.

  O método `set` da propriedade `Height` deve armazenar o valor recebido caso o mesmo seja maior do que `0`. Se o valor for menor ou igual a `0`, o valor armazenado deverá ser `1`

</details>

<details>
  <summary>A classe <code>Wall</code> deve possuir uma propriedade pública <code>ExcludedArea</code> do tipo double com um <code>get</code> e <code>set</code> implícitos</summary>

  A propriedade `ExcludedArea` representa a área da parede que não será pintada, onde podem haver portas, janelas, etc.

</details>

<details>
  <summary>A classe <code>Wall</code> deve possuir uma propriedade pública <code>PaintableArea</code> do tipo double sem um <code>set</code> e com um <code>get</code> explícito</summary>

  A propriedade `PaintableArea` representa a área da parede que deverá ser pintada.

  O método `get` da propriedade `PaintableArea` deve retornar a área da parede a ser pintada, ou seja, representa a área total da parede menos a área que não deverá ser pintada.

</details>

<details>
  <summary>A classe <code>Wall</code> deve possuir um construtor que receba um <code>width</code> como primeiro parâmetro e um <code>height</code> como segundo parâmetro</summary><br />

  Esses parâmetros deverão atribuir os valores às propriedades `Width` e `Height` da classe Wall.

  **O que será testado:**

  Será testado que o software possui a classe implementada possui todos os atributos, construtor e modificador de acesso implementados de acordo com o solicitado no requisito.

</details>

</details>



## 2. Crie uma classe `Room`

<details>
  <summary><strong>Mais informações:</strong></summary>
  
Já temos as paredes, agora precisamos representar os cômodos!

<details>
  <summary>A classe <code>Room</code> <strong>não</strong> deve ser estática</summary><br />

Como as paredes, os cômodos também representam ambientes distintos e instanciáveis.

</details>

<details>
  <summary>A classe <code>Room</code> deve possuir uma propriedade pública <code>walls</code> que seja um array de objetos do tipo <code>Wall</code> que criamos no requisito 2 (ou seja, um <code>Wall[]</code>). Essa propriedade não deve possuir um <code>set</code>.</summary><br />

Ao não atribuirmos um setter a essa propriedade, ela poderá ser atribuída apenas na inicialização, o que faz sentido, pois não deve ser possível alterar a quantidade de paredes de um cômodo sem que ele vire outro cômodo diferente.

</details>


<details>
  <summary>A classe <code>Room</code> deve possuir um construtor que receba um <code>Wall[]</code> e o atribua à propriedade <code>Walls</code></summary><br />

Ao criar um cômodo, iremos passar as de paredes que o irão compor e, a partir dessa informação, poderemos retornar o total da área a ser pintada para usar na classe de utilidades que criaremos a seguir.

> Dica: para essa classe, o ideal é utilizar a palavra-chave `params` no construtor, pois isso o permitirá receber um dos três inputs a seguir:
>
> - Uma sequência de argumentos do tipo `Wall` separados por vírgula, que será convertida em um `Wall[]` automaticamente sem que ele precise ser inicializado,
> - Um `Wall[]` inicializado previamente (o que seria o único comportamento aceito caso não se usasse o `params`).
> - Nenhum argumento. Nesse caso, teremos um `Wall[]` vazio sendo passado.
> 
> . Para saber mais, veja a documentação [aqui](https://docs.microsoft.com/pt-br/dotnet/csharp/language-reference/keywords/params).
  
</details>

<details>
  <summary>A classe <code>Room</code> deve possuir uma propriedade pública <code>TotalPaintableArea</code> do tipo <code>double</code> com um <code>get</code> explícito e sem um <code>set</code> que represente toda a superfície  a ser pintada</summary><br />

O método `get` da propriedade `TotalPaintableArea` deve calcular a soma de todas as áreas a serem pintadas de cada parede (`Wall`) contida no quarto (`Room`)
  

  **O que será testado:**

  Será testado que o software possui a classe implementada possui todos os atributos, construtor e modificador de acesso implementados de acordo com o solicitado no requisito.
  

</details>

</details>

## 3. Crie uma classe estática `PaintUtilities`

<details>
  <summary><strong>Mais informações:</strong></summary>
  
A classe `PaintUtilities` será nossa principal suite de métodos de utilidades!

<details>
  <summary>A classe <code>PaintUtilities</code> deve ser estática.</summary><br />

A classe não poderá ser instanciada em objetos, já que não representa uma abstração de um objeto real.  
</details>

<details>
  <summary>A classe <code>PaintUtilities</code> deve possuir uma propriedade pública <code>BucketSizeLiters</code> do tipo <code>int</code> com valor <code>20</code>. Essa propriedade armazena quantos litros de tinta possui um balde.</summary><br />

Lembre-se que todo membro da classe `PaintUtilities` deve ser estático. A atribuição do valor pode ser feita de forma direta ou por um construtor estático.
  
</details>

<details>
  <summary>A classe <code>PaintUtilities</code> deve possuir uma propriedade pública <code>SquareMetersPerLiter</code> do tipo <code>int</code> com valor <code>10</code>. Essa propriedade armazena quantos metros quadrados podem ser pintados por litro</summary><br />

Lembre-se que todo mebro da classe `PaintUtilities` deve ser estático. A atribuição do valor pode ser feita de forma direta ou por um construtor estático.
  
</details>

<details>
  <summary>A classe <code>PaintUtilities</code> deve possuir uma propriedade pública <code>SquareMetersPerBucket</code> do tipo <code>int</code> com um <code>get</code> explícito e sem um <code>set</code></summary><br />

O método `get` da propriedade `SquareMetersPerBucket` deve calcular a quantidade de metros quadrados que cada balde de tinta irá render utilizando os valores das propriedades BucketSizeLiters e SquareMetersPerLiter.
  
</details>

<details>
  <summary>A classe <code>PaintUtilities</code> deve possuir um método público <code>GetNeededPaintBuckets()</code> com três <code>overloads</code>: um que receba a área em m² com o tipo <code>double</code>, um que receba uma parede do tipo <code>Wall</code> e um que receba um cômodo do tipo <code>Room</code> e retorne a quantidade de tinta a ser usada em <strong>baldes</strong> como <code>int</code>.</summary><br />

O método `GetNeededPaintBuckets()` é o principal método da nossa classe de utilidades. Por isso, ele deve conseguir trabalhar tanto com o valor da área em si quanto com paredes e cômodos.

O valor deve ser retornado em baldes de tinta, não em litros. Para isso, *considere aceitável que ao final da pintura haja alguma sobra, contanto que essa sobra seja **menor que um balde inteiro***.

> Dica :pencil2::  um overload acontece quando declaramos o mesmo método mais de uma vez, mas com parâmetros diferentes em cada uma das declarações. Assim, podemos escolher que tipo de argumento queremos passar (ou se não queremos passar nenhum).
>
> Como a tipagem do C# é estática, o compilador irá saber qual das versões do método usar a partir da forma como o invocamos.
>
> Dica 2 :peincil2:: O método `Math.Ceiling()` do C# retorna o menor valor inteiro maior ou igual a um número com casas decimais. [Documentação](https://learn.microsoft.com/pt-br/dotnet/api/system.math.ceiling?view=net-6.0)
  
</details>

<details>
  <summary>A classe <code>PaintUtilities</code> deve possuir um método público <code>CalculateCost</code> com dois parâmetros. O preimeiro é o preço do balde de tinta, em formato <code>decimal</code>. O segundo será dividido em três <code>overloads</code> iguais ao do <code>GetNeededPaintBuckets()</code>: área (<code>double</code>), parede(<code>Wall</code>) ou cômodo (<code>Room</code>). Retorne o custo da tinta como <code>decimal</code>.</summary><br />

O método PaintUtilities deverá utilizar o método GetNeededPaintBuckets() para conseguir a quantidade de baldes a ser comprada e, com essa informação somada ao preço do balde passado no parâmetro, retornar o custo total da obra.

Utilize três overloads que façam uso dos três overloads de GetNeededPaintBuckets() que você criou anteriomente.

> Dica :pencil2::  um overload acontece quando declaramos o mesmo método mais de uma vez, mas com parâmetros diferentes em cada uma das declarações. Assim, podemos escolher que tipo de argumento queremos passar (ou se não queremos passar nenhum).
>
> Como a tipagem do C# é estática, o compilador irá saber qual das verões do método usar a partir da forma como invocamos o método.
  
  **O que será testado:**

  Será testado que o software possui a classe implementada possui todos os atributos, métodos construtor e modificadores de acesso implementados de acordo com o solicitado no requisito.
  

</details>
</details>
