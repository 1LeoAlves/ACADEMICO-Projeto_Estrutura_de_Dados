namespace ConsoleApp.Models
{
    public class Conexao
    {
        public int Origem { get; set; }
        public int Destino { get; set; }
        public double Distancia { get; set; }

        public Conexao(
            int origem,
            int destino,
            double distancia)
        {
            Origem = origem;
            Destino = destino;
            Distancia = distancia;
        }
    }
}