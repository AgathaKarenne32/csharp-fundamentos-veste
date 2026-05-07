namespace AulaInicial;

using AulaInicial.Models;

public class Program
{
    public static void Main(string[] args)
    {
        var daphne = new Usuario("Daphne");
        var dog = new Usuario("Dog");

        Posicao2d posicao = new Posicao2d(1, 2);
        var x = posicao.X;
        var y = posicao.Y;
        
        Posicao2d posicao2 = posicao;
        // Copia por valor
        posicao.X = 20;
        
        // ----

        var dict = new Dictionary<string, List<Usuario>>();
        dict.Add("10", new List<Usuario>());
        // dict.Add("user", dog);
        
        var usuarios = new List<Usuario>();
        usuarios.Add(daphne);

        var setUsuarios = new HashSet<int>();
        setUsuarios.Add(100);
        setUsuarios.Add(99);
        setUsuarios.Add(4);
        
        var usuarios2 = new Usuario[5];
        
        Console.WriteLine("Hello World!");
    }
}