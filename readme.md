# RoutaLab — Gerenciador de Rotas

Aplicação desktop desenvolvida em **C# com Windows Forms** para representar lugares e conexões usando a estrutura de dados **Grafo**, visualizar sua representação e encontrar a menor rota entre dois lugares utilizando o algoritmo de **Dijkstra**.

O projeto foi desenvolvido com foco na aplicação prática dos conceitos de Estrutura de Dados.

---

## Objetivo

Representar um conjunto de lugares conectados por caminhos com distâncias, permitindo:

- Cadastrar e remover lugares;
- Cadastrar conexões entre lugares e definir suas distâncias;
- Visualizar graficamente os vértices e as arestas;
- Encontrar a menor rota entre dois lugares;
- Visualizar as representações do grafo;
- Comparar a construção das representações de lista e matriz de adjacência;
- Gerar dados de exemplo e grafos aleatórios para testes.

---

## Tecnologias

- **C#**
- **.NET 10**
- **Windows Forms**
- **Visual Studio**
- Estrutura de dados **Grafo**
- Algoritmo **Dijkstra**

---

## Conceitos utilizados

### Grafo

O grafo é formado por:

- **Vértices:** representam os lugares;
- **Arestas:** representam as conexões entre os lugares;
- **Pesos:** representam as distâncias das conexões.

O RoutaLab utiliza, por padrão, um **grafo não direcionado**, ou seja, uma conexão entre dois lugares pode ser percorrida nos dois sentidos.

### Lista de adjacência

Representa cada vértice e seus vizinhos, armazenando também o peso de cada conexão.

Complexidade espacial típica:

`O(V + E)`

Essa representação é especialmente eficiente quando o grafo possui relativamente poucas conexões.

### Matriz de adjacência

Representa as conexões por meio de uma matriz em que as linhas e colunas correspondem aos vértices. Os valores representam os pesos das conexões existentes.

Complexidade espacial:

`O(V²)`

A matriz permite consultar diretamente a posição correspondente a um par de vértices.

### Algoritmo de Dijkstra

O algoritmo de Dijkstra calcula a menor distância acumulada entre um vértice de origem e os demais vértices alcançáveis, considerando pesos não negativos.

O algoritmo mantém as menores distâncias conhecidas e atualiza essas distâncias quando encontra um caminho melhor. Também registra os predecessores para reconstruir o caminho encontrado.

> O algoritmo considera os pesos das conexões. Portanto, a menor rota não é necessariamente aquela com o menor número de conexões.

---

## Funcionalidades

### Gerar dados de exemplo

Carrega um grafo de demonstração com lugares e conexões predefinidos.

### Gerar grafo aleatório

Permite definir a quantidade de lugares e gerar automaticamente vértices, conexões e pesos para realizar testes.

### Cadastrar lugar

Adiciona um novo lugar ao grafo.

### Cadastrar conexão

Cria uma conexão entre dois lugares existentes, definindo a distância.

### Remover lugar

Remove um lugar do grafo e suas conexões associadas, conforme a implementação da classe `Grafo`.

### Listar lugares

Exibe os lugares cadastrados e seus identificadores.

### Listar conexões

Exibe as conexões, seus lugares de origem e destino e suas distâncias.

### Lista de adjacência

Exibe os vizinhos de cada lugar e os pesos das conexões.

### Matriz de adjacência

Exibe a representação matricial do grafo.

### Buscar menor rota

Permite selecionar origem e destino. O sistema calcula a menor rota, exibe o percurso e a distância total, e destaca visualmente o caminho encontrado no grafo.

### Comparar estruturas

Realiza uma medição do tempo de construção da lista e da matriz de adjacência, apresentando informações para comparação.

---

## Exemplo

O grafo de demonstração contém os seguintes lugares:

| ID | Lugar |
|---:|---|
| 1 | Lauro de Freitas |
| 2 | Salvador |
| 3 | Camaçari |
| 4 | Simões Filho |
| 5 | Dias d'Ávila |

Conexões:

| Origem | Destino | Distância |
|---|---|---:|
| Lauro de Freitas | Salvador | 20 |
| Lauro de Freitas | Camaçari | 30 |
| Salvador | Simões Filho | 25 |
| Simões Filho | Camaçari | 15 |
| Camaçari | Dias d'Ávila | 18 |
| Simões Filho | Dias d'Ávila | 12 |

### Teste de menor rota

**Origem:** Lauro de Freitas  
**Destino:** Dias d'Ávila

Uma das rotas possíveis é:

`Lauro de Freitas → Salvador → Simões Filho → Dias d'Ávila`

Distância: `20 + 25 + 12 = 57`

A menor rota encontrada é:

`Lauro de Freitas → Camaçari → Dias d'Ávila`

Distância total:

`30 + 18 = 48`

**Resultado: 48 unidades de distância.**

---

## Estrutura do projeto

Organização lógica das classes:

```text
ConsoleApp
├── Classes
│   └── Grafo.cs
├── Models
│   ├── Lugar.cs
│   ├── Conexao.cs
│   └── ResultadoRota.cs
├── Forms
│   └── MainForm.cs
└── Program.cs
```

> A estrutura acima representa a organização lógica esperada dos principais arquivos. Os nomes ou a localização de arquivos adicionais podem variar conforme a versão do projeto.

### Responsabilidades

- **Grafo:** mantém os lugares e conexões, disponibiliza operações sobre o grafo, gera suas representações e calcula a menor rota.
- **Lugar:** representa um vértice e seus dados.
- **Conexao:** representa uma aresta, seus vértices de origem/destino e seu peso.
- **ResultadoRota:** encapsula o resultado da busca, incluindo se foi encontrada uma rota, o caminho, a distância e uma mensagem.
- **MainForm:** interface gráfica, entrada de dados, atualização dos controles e visualização do grafo.
- **Program:** inicialização da aplicação Windows Forms.

---

## Como executar

### Requisitos

- Windows;
- Visual Studio com suporte a desenvolvimento desktop com .NET;
- SDK do .NET 10;
- Projeto com o target `net10.0-windows`.

### Executar pelo Visual Studio

1. Clone ou baixe o repositório.
2. Abra o arquivo da solução (`.sln`), se disponível, ou o arquivo do projeto (`.csproj`) no Visual Studio.
3. Aguarde a restauração dos pacotes e recursos do projeto.
4. Compile o projeto.
5. Execute com `F5` ou `Ctrl + F5`.

---

## Como utilizar

1. Inicie a aplicação.
2. Clique em **Gerar dados de exemplo** para carregar o grafo demonstrativo, ou em **Gerar grafo aleatório** para criar um grafo de teste.
3. Utilize os controles para cadastrar ou remover lugares e conexões.
4. Selecione um lugar de origem e um destino no painel de busca.
5. Clique em **Encontrar menor rota**.
6. Visualize o percurso, a distância total e o destaque da rota na representação gráfica.
7. Utilize as opções de lista e matriz de adjacência para analisar o grafo.
8. Clique em **Comparar estruturas** para visualizar a medição realizada pelo sistema.

---

## Limitações e observações

- O sistema é uma aplicação acadêmica/demonstrativa, não um serviço real de navegação.
- As distâncias são valores cadastrados ou gerados para fins de teste; não são obtidas de mapas ou serviços geográficos.
- O algoritmo de Dijkstra exige pesos não negativos.
- Grafos aleatórios podem não ser totalmente conectados. Nesse caso, pode não existir caminho entre determinados lugares.
- O posicionamento dos vértices na interface é apenas visual e não representa coordenadas geográficas.
- Os tempos de comparação podem variar conforme o computador, o tamanho do grafo e as condições de execução. Uma única medição não deve ser considerada um benchmark definitivo.

---

## Autores

Projeto acadêmico desenvolvido para estudo e aplicação prática dos conceitos de **Estrutura de Dados**, com foco em grafos, suas representações e algoritmos de caminho mínimo.

---

## Licença

A licença do projeto não foi definida. Caso o repositório seja disponibilizado publicamente para reutilização, recomenda-se escolher e adicionar uma licença apropriada.
