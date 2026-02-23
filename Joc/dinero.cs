using Heirloom;

namespace X;

class Dinero
{
    private Vector _posicio;
    private readonly Image _imatge;
    private bool _recogido = false;
    private float _tiempoParaRespawn = 0f;

    public Dinero(Vector posicion, Image image)
    {
        _posicio = posicion;
        _imatge = image;
    }

    public Rectangle PosicioDinero()
    {
        return new Rectangle(_posicio.X, _posicio.Y, _imatge.Width, _imatge.Height);
    }

    public bool EstaRecogido => _recogido;

    public void Recoger()
    {
        _recogido = true;
        _tiempoParaRespawn = 1f; 
    }

    public void Update(float dt)
    {
        if (_recogido)
        {
            _tiempoParaRespawn -= dt;
            if (_tiempoParaRespawn <= 0f)
            {
                _recogido = false;
                _posicio = Program.VectorRnd();
            }
        }
    }

    public void Pinta(GraphicsContext gfx)
    {
        if (!_recogido)
            gfx.DrawImage(_imatge, _posicio);
    }
}
