using ConsoleApp.Structs;

namespace ConsoleApp.Classes
{
    public class ConsoleManager
    {
        private bool _stop;
        private Option _option = new();
        public async Task CallMenu()
        {
            while (true) {
                Console.WriteLine();
                Console.WriteLine(@"                                BEM-VINDO AO                                ");
                WriteTitle();
                Console.WriteLine(@"------------------------- SELECIONE UMA OPÇÃO EX: 1 ------------------------");
                WriteOptions();
                Console.Write("opt: ");
                _option.opt = Console.ReadLine();
                Console.WriteLine(HandleOption(ref _option));
                await Task.Delay(_option.delay);
                Console.ResetColor();
                Console.Clear();
                if (_stop) break;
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
            if (string.IsNullOrEmpty(option.opt)) return "Opção Inválida";
            string resultMessage = String.Empty;

            switch (option.opt.Trim())
            {
                case "0":
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    resultMessage = "---------------------- OBRIGADO POR TESTAR O ROUTALAB! ---------------------";
                    option.delay = 2200;
                    Quit();
                    break;

                case "1":
                    break;
                case "2":
                    break;
                case "3":
                    break;
                case "4":
                    break;
                case "5":
                    break;
                case "6":
                    break;
                case "7":
                    break;
                case "8":
                    break;
                case "9":
                    break;
                case "10":
                    break;
                case "11":
                    break;
                case "12":
                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    resultMessage = "Opção Inválida";
                    option.delay = 2200;
                    break;
            }
            return resultMessage;
        }

        private void Quit() => _stop = true;
    }
}
