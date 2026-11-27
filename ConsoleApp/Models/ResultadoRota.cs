
namespace ConsoleApp.Models
{
    public class ResultadoRota
    {
        public bool EncontrouRota { get; set; }

        public List<Lugar> Caminho { get; set; } = new();

        public double DistanciaTotal { get; set; }

        public string Mensagem { get; set; } = string.Empty;
    }
}
