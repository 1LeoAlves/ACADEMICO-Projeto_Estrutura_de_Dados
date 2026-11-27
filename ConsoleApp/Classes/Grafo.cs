
using ConsoleApp.Models;
using System.Diagnostics;

namespace ConsoleApp.Classes
{
    public class Grafo
    {
        public List<Lugar> Lugares { get; } = new();
        public List<Conexao> Conexoes { get; } = new();

        public bool Direcionado { get; set; } = false;

        private string NormalizarNome(string nome)
        {
            return string.Join(" ",
                nome.Trim().Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries));
        }

        public bool AdicionarLugar(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                return false;

            nome = NormalizarNome(nome);

            if (BuscarLugarPorNome(nome) != null)
                return false;

            int id = Lugares.Count == 0
                ? 1
                : Lugares.Max(l => l.Id) + 1;

            Lugares.Add(new Lugar(id, nome));
            return true;
        }

        public Lugar? BuscarLugar(int id)
        {
            return Lugares.FirstOrDefault(l => l.Id == id);
        }

        public Lugar? BuscarLugarPorNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                return null;

            nome = NormalizarNome(nome);

            return Lugares.FirstOrDefault(l =>
                string.Equals(
                    l.Nome,
                    nome,
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool RemoverLugar(int id)
        {
            Lugar? lugar = BuscarLugar(id);

            if (lugar == null)
                return false;

            Conexoes.RemoveAll(c =>
                c.Origem == id || c.Destino == id);

            Lugares.Remove(lugar);
            return true;
        }

        public bool RemoverLugarPorNome(string nome)
        {
            Lugar? lugar = BuscarLugarPorNome(nome);

            if (lugar == null)
                return false;

            return RemoverLugar(lugar.Id);
        }

        public void ListarLugares()
        {
            if (!Lugares.Any())
            {
                Console.WriteLine("Nenhum lugar cadastrado.");
                return;
            }

            foreach (var lugar in Lugares.OrderBy(l => l.Id))
                Console.WriteLine(lugar);
        }

        public bool AdicionarConexaoPorNome(
            string origem,
            string destino,
            double distancia)
        {
            if (string.IsNullOrWhiteSpace(origem) ||
                string.IsNullOrWhiteSpace(destino))
                return false;

            Lugar? lugarOrigem = BuscarLugarPorNome(origem);
            Lugar? lugarDestino = BuscarLugarPorNome(destino);

            if (lugarOrigem == null || lugarDestino == null)
                return false;

            return AdicionarConexao(
                lugarOrigem.Id,
                lugarDestino.Id,
                distancia);
        }

        public bool AdicionarConexao(
            int origem,
            int destino,
            double distancia)
        {
            if (BuscarLugar(origem) == null ||
                BuscarLugar(destino) == null)
                return false;

            if (origem == destino)
                return false;

            if (double.IsNaN(distancia) ||
                double.IsInfinity(distancia) ||
                distancia < 0)
                return false;

            if (ExisteConexao(origem, destino))
                return false;

            Conexoes.Add(new Conexao(origem, destino, distancia));
            return true;
        }

        public bool ExisteConexao(int origem, int destino)
        {
            return Conexoes.Any(c =>
                (c.Origem == origem && c.Destino == destino) ||
                (!Direcionado &&
                 c.Origem == destino && c.Destino == origem));
        }

        public bool RemoverConexao(int origem, int destino)
        {
            Conexao? conexao = Conexoes.FirstOrDefault(c =>
                (c.Origem == origem && c.Destino == destino) ||
                (!Direcionado &&
                 c.Origem == destino && c.Destino == origem));

            if (conexao == null)
                return false;

            Conexoes.Remove(conexao);
            return true;
        }

        public bool RemoverConexaoPorNome(
            string origem,
            string destino)
        {
            Lugar? lugarOrigem = BuscarLugarPorNome(origem);
            Lugar? lugarDestino = BuscarLugarPorNome(destino);

            if (lugarOrigem == null || lugarDestino == null)
                return false;

            return RemoverConexao(
                lugarOrigem.Id,
                lugarDestino.Id);
        }

        public void ListarConexoes()
        {
            if (!Conexoes.Any())
            {
                Console.WriteLine("Nenhuma conexão cadastrada.");
                return;
            }

            foreach (var conexao in Conexoes)
            {
                Lugar? origem = BuscarLugar(conexao.Origem);
                Lugar? destino = BuscarLugar(conexao.Destino);

                Console.WriteLine(
                    $"{origem?.Nome} -> {destino?.Nome} | " +
                    $"Distância: {conexao.Distancia:N2}");
            }
        }

        public Dictionary<int, List<(int Destino, double Peso)>>
            GerarListaAdjacencia()
        {
            var lista = Lugares.ToDictionary(
                l => l.Id,
                l => new List<(int Destino, double Peso)>());

            foreach (var conexao in Conexoes)
            {
                if (lista.ContainsKey(conexao.Origem) &&
                    lista.ContainsKey(conexao.Destino))
                {
                    lista[conexao.Origem].Add(
                        (conexao.Destino, conexao.Distancia));

                    if (!Direcionado)
                    {
                        lista[conexao.Destino].Add(
                            (conexao.Origem, conexao.Distancia));
                    }
                }
            }

            return lista;
        }

        public void ExibirListaAdjacencia()
        {
            if (!Lugares.Any())
            {
                Console.WriteLine("Grafo vazio.");
                return;
            }

            var lista = GerarListaAdjacencia();

            Console.WriteLine("\nLISTA DE ADJACÊNCIA");
            Console.WriteLine("--------------------");

            foreach (var lugar in Lugares.OrderBy(l => l.Id))
            {
                Console.Write($"{lugar.Nome}: ");

                foreach (var vizinho in lista[lugar.Id])
                {
                    string? nome = BuscarLugar(vizinho.Destino)?.Nome;
                    Console.Write($"{nome} ({vizinho.Peso:N2}) ");
                }

                Console.WriteLine();
            }
        }

        public double[,] GerarMatrizAdjacencia()
        {
            int tamanho = Lugares.Count;
            double[,] matriz = new double[tamanho, tamanho];

            foreach (var conexao in Conexoes)
            {
                int i = Lugares.FindIndex(l => l.Id == conexao.Origem);
                int j = Lugares.FindIndex(l => l.Id == conexao.Destino);

                if (i < 0 || j < 0)
                    continue;

                matriz[i, j] = conexao.Distancia;

                if (!Direcionado)
                    matriz[j, i] = conexao.Distancia;
            }

            return matriz;
        }

        public void ExibirMatrizAdjacencia()
        {
            if (!Lugares.Any())
            {
                Console.WriteLine("Grafo vazio.");
                return;
            }

            var matriz = GerarMatrizAdjacencia();

            Console.WriteLine("\nMATRIZ DE ADJACÊNCIA");
            Console.WriteLine("--------------------");

            Console.Write("       ");

            foreach (var lugar in Lugares)
                Console.Write($"{lugar.Id,8}");

            Console.WriteLine();

            for (int i = 0; i < Lugares.Count; i++)
            {
                Console.Write($"{Lugares[i].Id,7}");

                for (int j = 0; j < Lugares.Count; j++)
                    Console.Write($"{matriz[i, j],8:N1}");

                Console.WriteLine();
            }
        }

        public void MenorRota(int origem, int destino)
        {
            ResultadoRota resultado = CalcularMenorRota(origem, destino);

            if (!resultado.EncontrouRota)
            {
                Console.WriteLine(resultado.Mensagem);
                return;
            }

            Console.WriteLine("\nMENOR ROTA:");
            Console.WriteLine("--------------------");

            Console.WriteLine(string.Join(
                " -> ",
                resultado.Caminho.Select(l => l.Nome)));

            Console.WriteLine(
                $"Distância total: {resultado.DistanciaTotal:N2}");
        }

        public ResultadoRota CalcularMenorRota(
            int origem,
            int destino)
        {
            var resultado = new ResultadoRota();

            if (BuscarLugar(origem) == null ||
                BuscarLugar(destino) == null)
            {
                resultado.Mensagem =
                    "Origem ou destino inexistente.";
                return resultado;
            }

            if (origem == destino)
            {
                resultado.Caminho.Add(BuscarLugar(origem)!);
                resultado.DistanciaTotal = 0;
                resultado.EncontrouRota = true;
                resultado.Mensagem = "Rota encontrada.";
                return resultado;
            }

            var distancias = Lugares.ToDictionary(
                l => l.Id,
                l => double.PositiveInfinity);

            var anteriores = new Dictionary<int, int>();
            var visitados = new HashSet<int>();

            distancias[origem] = 0;

            while (visitados.Count < Lugares.Count)
            {
                int atual = -1;
                double menor = double.PositiveInfinity;

                foreach (var item in distancias)
                {
                    if (!visitados.Contains(item.Key) &&
                        item.Value < menor)
                    {
                        atual = item.Key;
                        menor = item.Value;
                    }
                }

                if (atual == -1 || atual == destino)
                    break;

                visitados.Add(atual);

                foreach (var conexao in Conexoes)
                {
                    int vizinho = -1;

                    if (conexao.Origem == atual)
                        vizinho = conexao.Destino;
                    else if (!Direcionado &&
                             conexao.Destino == atual)
                        vizinho = conexao.Origem;

                    if (vizinho == -1 ||
                        visitados.Contains(vizinho))
                        continue;

                    double novaDistancia =
                        distancias[atual] + conexao.Distancia;

                    if (novaDistancia < distancias[vizinho])
                    {
                        distancias[vizinho] = novaDistancia;
                        anteriores[vizinho] = atual;
                    }
                }
            }

            if (double.IsPositiveInfinity(distancias[destino]))
            {
                resultado.Mensagem =
                    "Não existe rota entre esses lugares.";
                return resultado;
            }

            var caminho = new List<int>();
            int cursor = destino;
            caminho.Add(cursor);

            while (anteriores.ContainsKey(cursor))
            {
                cursor = anteriores[cursor];
                caminho.Add(cursor);
            }

            caminho.Reverse();

            resultado.Caminho = caminho
                .Select(id => BuscarLugar(id)!)
                .ToList();

            resultado.DistanciaTotal = distancias[destino];
            resultado.EncontrouRota = true;
            resultado.Mensagem = "Rota encontrada.";

            return resultado;
        }

        public void CarregarDadosExemplo()
        {
            Lugares.Clear();
            Conexoes.Clear();

            AdicionarLugar("Lauro de Freitas");
            AdicionarLugar("Salvador");
            AdicionarLugar("Camaçari");
            AdicionarLugar("Simões Filho");
            AdicionarLugar("Dias d'Ávila");

            AdicionarConexaoPorNome("Lauro de Freitas", "Salvador", 20);
            AdicionarConexaoPorNome("Lauro de Freitas", "Camaçari", 30);
            AdicionarConexaoPorNome("Salvador", "Simões Filho", 25);
            AdicionarConexaoPorNome("Simões Filho", "Camaçari", 15);
            AdicionarConexaoPorNome("Camaçari", "Dias d'Ávila", 18);
            AdicionarConexaoPorNome("Simões Filho", "Dias d'Ávila", 12);
        }

        public void GerarGrafoAleatorio(int quantidadeLugares)
        {
            if (quantidadeLugares < 2)
                throw new ArgumentException(
                    "É necessário pelo menos 2 lugares.");

            Lugares.Clear();
            Conexoes.Clear();

            for (int i = 1; i <= quantidadeLugares; i++)
                AdicionarLugar($"Lugar {i}");

            Random random = new Random();

            for (int i = 1; i <= quantidadeLugares; i++)
            {
                for (int j = i + 1; j <= quantidadeLugares; j++)
                {
                    if (random.Next(100) < 40)
                    {
                        double distancia = random.Next(1, 101);
                        AdicionarConexao(i, j, distancia);
                    }
                }
            }
        }

        public void CompararEstruturas()
        {
            if (Lugares.Count == 0)
            {
                Console.WriteLine("Grafo vazio.");
                return;
            }

            Stopwatch sw = new Stopwatch();

            sw.Start();
            var lista = GerarListaAdjacencia();
            sw.Stop();
            long tempoLista = sw.ElapsedTicks;

            sw.Restart();
            var matriz = GerarMatrizAdjacencia();
            sw.Stop();
            long tempoMatriz = sw.ElapsedTicks;

            Console.WriteLine("\nCOMPARAÇÃO DE REPRESENTAÇÕES");
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Vértices: {Lugares.Count}");
            Console.WriteLine($"Arestas: {Conexoes.Count}");
            Console.WriteLine($"Lista: {tempoLista} ticks | Memória O(V + E)");
            Console.WriteLine($"Matriz: {tempoMatriz} ticks | Memória O(V²)");
            Console.WriteLine($"Matriz possui {matriz.Length} posições.");
            Console.WriteLine(
                $"Lista possui {lista.Sum(x => x.Value.Count)} relações.");
        }
    }
}
