namespace AulaInicial.Models;

public struct Posicao2d
{
    public int X { get; set; }
    public int Y { get; set; }

    public Posicao2d(int x, int y)
    {
        this.X = x;
        this.Y = y;
    }
}