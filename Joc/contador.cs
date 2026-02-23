using Heirloom;

namespace X;

public class Contador
{
    public int Puntos { get; private set; }
    private Vector _posicio;

    public Contador(Vector posicio)
    {
        _posicio = posicio;
        Puntos = 0;
    }

    public void Sumar()
    {
        Puntos++;
    }

public void Pinta(GraphicsContext gfx)
{

    string texto = $"Dinero: {Puntos}";


    var pos = _posicio;

    gfx.DrawText(texto, pos, Font.Default, 24, TextAlign.Left);
}

}
