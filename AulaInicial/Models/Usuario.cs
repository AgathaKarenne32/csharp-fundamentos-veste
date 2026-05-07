namespace AulaInicial.Models;

public class Usuario
{
    // 1- Atributos e propriedades
    private string nome;

    public string Nome 
    {
        get
        {
            if (Tipo == TipoUsuario.Admin)
            {
                return "Administrador " + nome;
            }
            
            return nome;
        }
        set => nome = value;
    }
    
    public TipoUsuario Tipo { get; private set; }

    // Construtor 
    public Usuario(string nome = "Daphne")
    {
        this.nome = nome;
    }
    
    // 2- Métodos
    public void MostrarInfo()
    {
        Console.WriteLine($"Nome: { this.nome }, Tipo: { this.Tipo }");
    }
}