using ScreenSound.Modelos;

namespace ScreenSound.Menus;

internal class MenuExibirBandas : Menu
{
    public override void Apresentar(Dictionary<string, Banda> bandas)
    {
        base.Apresentar(bandas);
        ExibirTitulo("Exibir bandas cadastradas");

        Console.WriteLine("As bandas cadastradas são:");

        ListarBandas(bandas);

        Console.WriteLine("Pressione qualquer tecla para voltar ao menu principal.");
        Console.ReadKey();
    }

}