using ScreenSound.Modelos;

namespace ScreenSound.Menus;
class Menu
{
    public static void ExibirLogo()
    {
        
        // Modelo retirado do site https://fsymbols.com/
        Console.WriteLine(@"
            
        ░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░░██████╗
        ██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗██╔════╝
        ╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║╚█████╗░
        ░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║░╚═══██╗
        ██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝██████╔╝
        ╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░╚═════╝░
        ");
        
    }
    public static void ExibirOpcoes()
    {
        Console.Clear();
        ExibirTitulo("Menu Principal");

        Console.WriteLine("Selecione uma das opções abaixo:");
        Console.WriteLine("1. Cadastrar banda");
        Console.WriteLine("2. Registrar álbum para uma banda");
        Console.WriteLine("3. Exibir bandas cadastradas");
        Console.WriteLine("4. Avaliar banda");
        Console.WriteLine("5. Avaliar álbum");
        Console.WriteLine("6. Exibir notas da banda");
        Console.WriteLine("0. Sair");
    }
    public static void ExibirTitulo(string titulo)
    {
        Console.WriteLine(string.Empty.PadLeft(titulo.Length, '*'));
        Console.WriteLine(titulo);
        Console.WriteLine(string.Empty.PadLeft(titulo.Length, '*'));
        Console.WriteLine("");
    }

    public static void ListarBandas(Dictionary<string, Banda> bandas)
    {
        int i = 0;
        foreach (string banda in bandas.Keys)
        {
            Console.WriteLine($"{i + 1}. {banda}");
            i++;
        }
    }

    public virtual void Apresentar(Dictionary<string, Banda> bandas)
    {
        Console.Clear();
    }
}