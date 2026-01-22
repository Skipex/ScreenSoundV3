namespace ScreenSound.Modelos;
internal class Musica
{
    public Musica(Banda artista, string nome)
    {
        Artista = artista;
        Nome = nome;
    }
    public string Nome { get; }
    public Banda Artista { get; }
    public int Duracao { get; set; }
    public bool Disponivel { get; set; }
    public string DescricaoResumida => $"A música {Nome} pertence ao {Artista}.";

    public void ExibirFichaTecnica()
    {
        System.Console.WriteLine($"Música: {Nome}");
        System.Console.WriteLine($"Artista: {Artista.Nome}");
        System.Console.WriteLine($"Duração: {Duracao}seg");

        if (Disponivel)
        {
            System.Console.WriteLine("Está disponível no seu plano.");
        }
        else
        {
            System.Console.WriteLine("Não está disponível no seu plano.");
        }
    }

}