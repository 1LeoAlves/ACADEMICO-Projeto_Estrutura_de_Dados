namespace ConsoleApp.Models
{
    public class Lugar
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        public Lugar(int id, string nome)
        {
            Id = id;
            Nome = nome;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Nome: {Nome}";
        }
    }
}