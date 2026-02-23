using Heirloom;

namespace X;

public class Elon
{
    private Vector _posicio;
    private readonly Image _imatge;
    private readonly int _velocitat = 5;

    private bool _viu = true;
    

    public Elon(Vector posicion, Image image)
    {
        _posicio = posicion;
        _imatge = image;
    }

    public void Mort()
    {
        _viu = false;
    }
    
    public Rectangle PosicioElon()
    {
        return new Rectangle(_posicio.X, _posicio.Y, _imatge.Width, _imatge.Height);
    }

    public static int Dreta = 6;
    public static int Esquerra = 4;
    public static int Amunt = 8;
    public static int Avall = 2;
    public void Mou(int direccio)
    {
        if (direccio == Esquerra)
        {
            if (_posicio.X - _velocitat > 0)
            {
                _posicio.X -= _velocitat;
            }
            else
            {
                _posicio.X = 0;
            }
        }
        
        if (direccio == Dreta)
        {
            if (_posicio.X + _velocitat < 800 - _imatge.Width)
            {
                _posicio.X += _velocitat;
            }
            else
            {
                _posicio.X = 800 - _imatge.Width;
            }
        }
        
        if (direccio == Amunt)
        {
            if (_posicio.Y - _velocitat > 0)
            {
                _posicio.Y -= _velocitat;
            }
            else
            {
                _posicio.Y = 0;
            }
        }
        
        if (direccio == Avall)
        {
            if (_posicio.Y + _velocitat < 600 - _imatge.Height)
            {
                _posicio.Y += _velocitat;
            }
            else
            {
                _posicio.Y = 600 - _imatge.Height;
            }
        }
    }

    public void Pinta(GraphicsContext gfx)
    {
        if (_viu) gfx.DrawImage(_imatge, _posicio);
    }

}