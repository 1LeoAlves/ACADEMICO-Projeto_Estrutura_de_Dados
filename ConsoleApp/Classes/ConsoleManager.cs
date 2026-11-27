
using ConsoleApp.Models;
using ConsoleApp.Structs;
using System.Globalization;

namespace ConsoleApp.Classes
{
    public class ConsoleManager
    {
        private bool _stop;
        private Option _option = new();

        private readonly Grafo _grafo = new();

        private int _representacao = 1;

        public async Task CallMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine(@"                                BEM-VINDO AO                                ");
                WriteTitle();

                Console.WriteLine(
                    @"------------------------- SELECIONE UMA OPÇÃO EX: 1 ------------------------");

                WriteOptions();

                Console.Write("opt: ");
                _option.opt = Console.ReadLine();

                Console.WriteLine(HandleOption(ref _option));

                await Task.Delay(_option.delay);

                Console.ResetColor();
                Console.Clear();

                if (_stop)
                    break;
            }
        }

        private void WriteTitle()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(@" //////      ////    //    //  ///////    ////    //          ////    //////");
            Console.WriteLine(@" \\    \\  \\    \\  \\    \\    \\\    \\    \\  \\        \\    \\  \\    \\");
            Console.WriteLine(@" //////    //    //  //    //    ///    ////////  //        ////////  //////");
            Console.WriteLine(@" \\  \\    \\    \\  \\    \\    \\\    \\    \\  \\        \\    \\  \\    \\");
            Console.WriteLine(@" //    //    ////      ////      ///    //    //  ////////  //    //  //////");

            Console.ResetColor();
            Console.WriteLine();
        }

        private void WriteOptions()
        {
            Console.WriteLine("1.  Cadastrar Lugares");
            Console.WriteLine("2.  Cadastrar Conexões");
            Console.WriteLine("3.  Remover Lugares");
            Console.WriteLine("4.  Remover Conexões");
            Console.WriteLine("5.  Listar Lugares");
            Console.WriteLine("6.  Listar Conexões");
            Console.WriteLine("7.  Buscar Menor Rota");
            Console.WriteLine("8.  Exibir Mapa");
            Console.WriteLine("9.  Escolher Representação do Grafo");
            Console.WriteLine("10. Carregar Dados de Exemplo");
            Console.WriteLine("11. Gerar Grafo Aleatório");
            Console.WriteLine("12. Comparar Estruturas");
            Console.WriteLine("0.  Sair");
        }

        private string HandleOption(ref Option option)
        {
            if (string.IsNullOrWhiteSpace(option.opt))
            {
                option.delay = 1500;
                return "Opção inválida.";
            }

            string resultMessage = string.Empty;
            option.delay = 1000;

            switch (option.opt.Trim())
            {
                case "0":
                    Console.ForegroundColor = ConsoleColor.Cyan;

                    resultMessage =
                        "---------------------- OBRIGADO POR TESTAR O ROUTALAB! ---------------------";

                    option.delay = 2200;
                    Quit();
                    break;

                case "1":
                    CadastrarLugar();
                    break;

                case "2":
                    CadastrarConexao();
                    break;

                case "3":
                    RemoverLugar();
                    break;

                case "4":
                    RemoverConexao();
                    break;

                case "5":
                    _grafo.ListarLugares();
                    break;

                case "6":
                    _grafo.ListarConexoes();
                    option.delay = 5000;
                    break;

                case "7":
                    BuscarMenorRota();
                    option.delay = 5000;

                    break;

                case "8":
                    ExibirMapa();
                    option.delay = 5000;
                    break;

                case "9":
                    EscolherRepresentacao();
                    option.delay = 2000;
                    break;

                case "10":
                    _grafo.CarregarDadosExemplo();

                    Console.ForegroundColor = ConsoleColor.Green;
                    resultMessage = "Dados de exemplo carregados!";
                    option.delay = 2000;
                    break;

                case "11":
                    GerarGrafoAleatorio();
                    option.delay = 5000;
                    break;

                case "12":
                    _grafo.CompararEstruturas();
                    option.delay = 5000;
                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    resultMessage = "Opção inválida.";
                    option.delay = 1800;
                    break;
            }

            return resultMessage;
        }

        // ===================================
        // OPÇÃO 1 - CADASTRAR LUGAR
        // ===================================

        private void CadastrarLugar()
        {
            Console.WriteLine("\nCADASTRAR LUGAR");

            string nome = LerTexto("Nome: ");

            try
            {
                _grafo.AdicionarLugar(nome);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Lugar cadastrado com sucesso!");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
            }
        }

        // ===================================
        // OPÇÃO 2 - CADASTRAR CONEXÃO
        // ===================================
        private void CadastrarConexao()
        {
            Console.WriteLine("\nCADASTRAR CONEXÃO");

            _grafo.ListarLugares();

            string origem = LerTexto("Lugar de origem: ");
            string destino = LerTexto("Lugar de destino: ");
            double distancia = LerDouble("Distância: ");

            bool sucesso = _grafo.AdicionarConexaoPorNome(
                origem,
                destino,
                distancia);

            if (sucesso)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Conexão cadastrada com sucesso!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(
                    "Erro: lugar inexistente, conexão duplicada ou distância inválida.");
            }
        }

        // ===================================
        // OPÇÃO 3 - REMOVER LUGAR
        // ===================================
        private void RemoverLugar()
        {
            Console.WriteLine("\nREMOVER LUGAR");

            _grafo.ListarLugares();

            string nome = LerTexto("Nome do lugar: ");

            Lugar? lugar = _grafo.BuscarLugarPorNome(nome);

            if (lugar == null)
            {
                Console.WriteLine("Lugar não encontrado.");
                return;
            }

            if (_grafo.RemoverLugar(lugar.Id))
                Console.WriteLine("Lugar removido com sucesso!");
        }

        // ===================================
        // OPÇÃO 4 - REMOVER CONEXÃO
        // ===================================
        private void RemoverConexao()
        {
            Console.WriteLine("\nREMOVER CONEXÃO");

            _grafo.ListarConexoes();

            int origem = LerInteiro("ID da origem: ");
            int destino = LerInteiro("ID do destino: ");

            if (_grafo.RemoverConexao(origem, destino))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Conexão removida!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Conexão não encontrada.");
            }
        }

        // ===================================
        // OPÇÃO 7 - MENOR ROTA
        // ===================================
        private void BuscarMenorRota()
        {
            Console.WriteLine("\nBUSCAR MENOR ROTA");

            _grafo.ListarLugares();

            int origem = LerInteiro("ID de origem: ");
            int destino = LerInteiro("ID de destino: ");

            _grafo.MenorRota(origem, destino);
        }

        // ===================================
        // OPÇÃO 8 - EXIBIR MAPA
        // ===================================
        private void ExibirMapa()
        {
            Console.WriteLine("\nEXIBIR MAPA");

            if (_representacao == 1)
            {
                Console.WriteLine("\nLISTA DE ADJACÊNCIA");
                _grafo.ExibirListaAdjacencia();
            }
            else
            {
                Console.WriteLine("\nMATRIZ DE ADJACÊNCIA");
                _grafo.ExibirMatrizAdjacencia();
            }
        }
        // ===================================
        // OPÇÃO 9 - REPRESENTAÇÃO
        // ===================================
        private void EscolherRepresentacao()
        {
            Console.WriteLine("\nREPRESENTAÇÃO DO GRAFO");
            Console.WriteLine("1. Lista de adjacência");
            Console.WriteLine("2. Matriz de adjacência");

            int escolha = LerInteiro("Escolha: ");

            if (escolha == 1 || escolha == 2)
            {
                _representacao = escolha;

                Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine(
                    escolha == 1
                        ? "Lista de adjacência selecionada."
                        : "Matriz de adjacência selecionada.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Representação inválida.");
            }
        }

        // ===================================
        // OPÇÃO 11 - GRAFO ALEATÓRIO
        // ===================================
        private void GerarGrafoAleatorio()
        {
            Console.WriteLine("\nGERAR GRAFO ALEATÓRIO");

            int quantidade = LerInteiro(
                "Quantidade de lugares: ");

            try
            {
                _grafo.GerarGrafoAleatorio(quantidade);

                Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine("Grafo gerado com sucesso!");
                Console.WriteLine(
                    $"Lugares: {_grafo.Lugares.Count}");
                Console.WriteLine(
                    $"Conexões: {_grafo.Conexoes.Count}");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
            }
        }

        // ===================================
        // LEITURA DE DADOS
        // ===================================

        private string LerTexto(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);

                string? valor = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(valor))
                    return valor.Trim();

                Console.WriteLine("Valor obrigatório.");
            }
        }

        private int LerInteiro(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);

                if (int.TryParse(Console.ReadLine(), out int valor))
                    return valor;

                Console.WriteLine("Digite um número inteiro válido.");
            }
        }

        private double LerDouble(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);

                string? entrada = Console.ReadLine();

                if (double.TryParse(
                    entrada,
                    NumberStyles.Any,
                    CultureInfo.CurrentCulture,
                    out double valor) && valor >= 0)
                {
                    return valor;
                }

                // Permite que o usuário use ponto mesmo
                // quando a cultura local espera vírgula.
                if (double.TryParse(
                    entrada,
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out valor) && valor >= 0)
                {
                    return valor;
                }

                Console.WriteLine(
                    "Digite uma distância válida maior ou igual a zero.");
            }
        }

        private void Quit() => _stop = true;
    }
}
