using ScreenSound.Modelos;

namespace ScreenSound.Menus;

internal class MenuSair : Menu
{
    public override void Apresentar(Dictionary<string, Banda> bandas)
    {
        Console.WriteLine("Saindo...");
        Console.WriteLine("Pressione qualquer tecla para finalizar.");
        Console.ReadKey();
    }
}