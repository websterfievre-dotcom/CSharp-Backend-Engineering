# Medical Center

Boas-vindas ao repositório `Medical Center`.

Para realizar o exercício, atente-se a cada passo descrito;

Aqui, você vai encontrar os detalhes de como estruturar o desenvolvimento do seu exercício a partir desse repositório, utilizando uma branch específica e um _Pull Request_ para colocar seus códigos.

## 🧑‍💻 O que deverá ser desenvolvido

Você irá desenvolver uma aplicação capaz de emitir relatórios sobre dados médicos.

## Como Desenvolver

<details>
<summary><strong>🤷🏽‍♀️ Como corrigir automaticamente?</strong></summary>

Para corrigir o seu desenvolvimento através do avaliador automático, você deverá criar um _Pull Request_ neste repositório.

</details> 
  
<details>
  <summary><strong>Habilidades a serem trabalhadas</strong></summary>

Neste exercício, verificamos se você é capaz de:

- Entender como realizar consultas LINQ envolvendo um DTO.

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

Você está trabalhando com o seu time em uma aplicação de um consultório médico. Atualmente, o software possui apenas uma aplicação console e está com os dados de pessoas pacientes, pessoas médicas e consultas agendadas em uma coleção. A você foi determinada a criação da funcionalidade de impressão de dois relatórios de consultas que deverão conter algumas informações das pessoas pacientes e pessoas doutoras associadas a essas consultas.

## 1. Crie o relatório de todas as consultas

<details>
  <summary><strong>Mais informações:</strong></summary>


- O programa deve ser capaz de imprimir o relatório básico de todas as consultas

- O código deve ser implementado no método `ViewAppointments` arquivo `/src/MedicalCenter/Presentation/Presentations.cs`.
- A classe `Presentations`, onde você irá construir a funcionalidade, recebe em seu construtor uma instância da classe `MedicalRepository` onde existem os dados.
- Os dados das pessoas médicas pode ser obtido pelo método `GetDoctors()` da classe `MedicalRepository`.
- Os dados das pessoas pacientes pode ser obtido pelo método `GetPatients()` da classe `MedicalRepository`.
- Os dados das consultas pode ser obtido pelo método `GetAppointments()` da classe `MedicalRepository`.
- Você pode visualizar a estrutura de dados de cada uma das coleções nas classe do diretório `/src/MedicalCenter/Domains`.
- Os dados são carregados pelos arquivos `json` localizados em `/src/MedicalCenter/data`. Essa funcionalidade já está implementada.
- O retorno do método implementado deve ser uma lista de objetos que respeitam o DTO `AppointmentDTO` implementado no arquivo `/src/MedicalCenter/DTO/AppointmentDTO.cs`.
- A consulta deve ser impressa em ordem decrescente de data de consulta.
- Você pode rodar a aplicação para visualizar o seu funcionamento atual.

</details>

## 2. Crie o relatório de consultas por status

<details>
  <summary><strong>Mais informações:</strong></summary>

- O programa deve ser capaz de imprimir o relatório completo de todas as consultas que atendem um status.

- O código deve ser implementado no método `ViewScheduledAppointments` arquivo `/src/MedicalCenter/Presentation/Presentations.cs`.
- A classe `Presentations`, onde você irá construir a funcionalidade, recebe em seu construtor uma instância da classe `MedicalRepository` onde existem os dados.
- Os dados das pessoas médicas pode ser obtido pelo método `GetDoctors()` da classe `MedicalRepository`.
- Os dados das pessoas pacientes pode ser obtido pelo método `GetPatients()` da classe `MedicalRepository`.
- Os dados das consultas pode ser obtido pelo método `GetAppointments()` da classe `MedicalRepository`.
- Você pode visualizar a estrutura de dados de cada uma das coleções nas classe do diretório `/src/MedicalCenter/Domains`.
- Os dados são carregados pelos arquivos `json` localizados em `/src/MedicalCenter/data`. Essa funcionalidade já está implementada.
- O retorno do método implementado deve ser uma lista de objetos que respeitam o DTO `AppointmentDetailedDTO` implementado no arquivo `/src/MedicalCenter/DTO/AppointmentDTO.cs`.
- A consulta deve ser impressa em ordem decrescente de data de consulta.
- Você pode rodar a aplicação para visualizar o seu funcionamento atual.

</details>
