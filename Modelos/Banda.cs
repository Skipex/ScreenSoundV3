namespace ScreenSound.Modelos;
internal class Banda : IAvaliavel
{
    private List<Album> albums = new List<Album>();
    private List<Avaliacao> notas = new();
    public double Media
    {
        get
        {
            if (notas.Count == 0) return 0;
            return notas.Average(n => n.Nota);
        }
    }

    public Banda(string nome)
    {
        Nome = nome;
    }
    public string Nome { get; }

    public void AdicionarAlbum(Album album)
    {
        albums.Add(album);
    }

    public void ExibirDiscografia()
    {
        System.Console.WriteLine($"A discografia da Banda {Nome}: \n");
        foreach (var album in albums)
        {
            System.Console.WriteLine($"Álbum '{album.Nome}', com duração de {album.DuracaoTotal}, possui as seguintes músicas:\n");

            album.ExibirDadosDoAlbum();

        }
    }

    public void AdicionarNota(Avaliacao nota)
    {
        notas.Add(nota);
    }

    public List<Avaliacao> RetornaNotasBanda()
    {
        return notas;
    }

    public int RetornaQuantidadeDeAlbums()
    {
        return albums.Count;
    }

    public List<Album> RetornaAlbums()
    {
        return albums;
    }
}