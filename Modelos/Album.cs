namespace ScreenSound.Modelos;
internal class Album : IAvaliavel
{
    private List<Musica> musicas = new List<Musica>();
    private List<Avaliacao> notas = new();
    private static int contador = 0;

    public Album(string nome)
    {
        Nome = nome;
        contador++;
    }

    public string Nome { get; }
    public int DuracaoTotal => musicas.Sum(m => m.Duracao);

    public double Media
    {
        get
        {
            if (notas.Count == 0) return 0;
            return notas.Average(n => n.Nota);
        }
    }

    public void AdicionarMusica(Musica musica)
    {
        musicas.Add(musica);
    }

    public void ExibirDadosDoAlbum()
    {
        System.Console.WriteLine($"O álbum {Nome} possui as seguintes músicas: \n");
        foreach (var musica in musicas)
        {
            System.Console.WriteLine($"Nome: {musica.Nome}");
        }
        System.Console.WriteLine($"\nO álbum tem duração de {DuracaoTotal} segundos.");
    }

    public static int RetornarQuantidadeDeAlbums()
    {
        return contador;
    }

    public void AdicionarNota(Avaliacao nota)
    {
        notas.Add(nota);
    }
}