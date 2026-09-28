# RouteLab — Sistema de Roteirização

## 💡 Ideia do Projeto

Projeto acadêmico para a disciplina de **Estruturas de Dados — UniRuy Wyden**.

A proposta é desenvolver uma aplicação de **Console em C#** capaz de representar locais e conexões como um **grafo**, permitindo encontrar a melhor rota entre dois pontos.

A ideia é fugir de um projeto simples e utilizar a atividade para aprender conceitos que possam ser aplicados posteriormente em projetos reais.

## 🎯 Problema

Dado um conjunto de locais conectados por caminhos com diferentes distâncias ou custos, o sistema deverá encontrar uma rota entre um ponto de origem e um destino.

Exemplo:

´´´text
Universidade
     ↓ 2.8 km
Centro
     ↓ 3.2 km
Hospital
     ↓ 5.0 km
Aeroporto
´´´

O sistema deverá calcular a rota e sua distância total.

## 🧠 Estruturas de Dados

O projeto deverá comparar pelo menos três formas de representação do grafo:

1. **Matriz de Adjacência**
2. **Lista de Adjacência**
3. **Lista de Arestas**

Também poderá utilizar:

- `PriorityQueue`
- Grafos
- Algoritmo de Dijkstra
- Busca de caminhos
- Análise de complexidade

## 📊 Comparação

As estruturas serão comparadas considerando:

- Uso de memória;
- Inserção e remoção;
- Busca;
- Acesso;
- Percurso dos dados;
- Desempenho;
- Adequação ao problema.

Ao final, será escolhida a representação mais adequada para o problema, com justificativa técnica.

## 🖥️ Interface

A primeira versão será desenvolvida como uma **aplicação Console em C#**.

Possíveis funcionalidades:

´´´text
1. Cadastrar local
2. Cadastrar conexão
3. Listar locais
4. Listar conexões
5. Buscar menor rota
6. Exibir mapa
7. Comparar estruturas
8. Sair
´´´

## 🚀 Possível Evolução

Após a conclusão da atividade acadêmica, o projeto poderá evoluir para uma aplicação mais próxima de um sistema real:

´´´text
C# Console
    ↓
ASP.NET Core API
    ↓
Banco de Dados
    ↓
React
    ↓
Mapas e rotas reais
    ↓
Otimização de rotas
´´´

## 📌 Objetivo de Aprendizado

Utilizar o projeto para aprender, na prática:

- Grafos;
- Algoritmo de Dijkstra;
- `PriorityQueue`;
- Estruturas de Dados;
- Algoritmos de busca;
- Complexidade de algoritmos;
- Modelagem de problemas;
- Otimização de rotas.

> **Objetivo principal:** transformar uma atividade acadêmica em um projeto que gere conhecimento prático e possa futuramente evoluir para um projeto de portfólio.
