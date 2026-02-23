using Heirloom;

namespace X;

public class Inspector
{
    private Vector _posicio;
    private readonly Image _imatge;

    private bool _viu = true;
    

    public Inspector(Vector posicion, Image image)
    {
        _posicio = posicion;
        _imatge = image;
    }

    public void Mort()
    {
        _viu = false;
    }
    
    public Rectangle PosicioInspector()
    {
        return new Rectangle(_posicio.X, _posicio.Y, _imatge.Width, _imatge.Height);
    }

    

    public void Pinta(GraphicsContext gfx)
    {
        if (_viu) gfx.DrawImage(_imatge, _posicio);
    }

}