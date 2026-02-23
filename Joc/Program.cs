using Heirloom;
using Heirloom.Desktop;
using System.Collections.Generic;


namespace X;

internal class Program
{
    private static Contador contador = null!;

    private static Window _finestra = null!;

    private const int AmpladaPantalla = 800;
    private const int AlturaPantalla = 600;
    private const int Fps = 60;
    
    private static Inspector inspector = null!;
    private static Inspector inspector2 = null!;
    private static Inspector inspector3 = null!;

    private static Elon elon= null!;

    private static List<Dinero> dineros = null!;


    private static Image fons = null!;


    private static Random rnd = new Random();

    public static Vector VectorRnd()
    {
        float x = rnd.Next(0, AmpladaPantalla - 50);
        float y = rnd.Next(100, AlturaPantalla - 50);
        return new Vector(x, y);
    }

    
   
    private static void Main()
    {
        Application.Run(() =>
        {
            _finestra = new Window("Nom del joc", (AmpladaPantalla, AlturaPantalla)) { IsResizable = false };

            _finestra.MoveToCenter();
            fons = new Image("imatges/fons.png");
            inspector = new Inspector(new Vector(0,0), new Image("imatges/inspector.png"));
            inspector2 = new Inspector(new Vector(300,0), new Image("imatges/inspector.png"));
            inspector3 = new Inspector(new Vector(500,0), new Image("imatges/inspector.png"));
            elon = new Elon(new Vector(0,300), new Image("imatges/elon.png"));
            dineros = new List<Dinero>();
            contador = new Contador(new Vector(10, 10));


            for (int i = 0; i < 5; i++)
            {
                dineros.Add(new Dinero(VectorRnd(), new Image("imatges/bitllet.png")));
            }


            var loop = GameLoop.Create(_finestra.Graphics, OnUpdate, Fps);
            loop.Start();
        });
    }

    private static void OnUpdate(GraphicsContext gfx, float dt)
    {
        

        var direccioelon = 0;
        if (Input.CheckKey(Key.Left, ButtonState.Down)) direccioelon = Elon.Esquerra;
        if (Input.CheckKey(Key.Right, ButtonState.Down)) direccioelon = Elon.Dreta;
        if (Input.CheckKey(Key.Up, ButtonState.Down)) direccioelon = Elon.Amunt;
        if (Input.CheckKey(Key.Down, ButtonState.Down)) direccioelon = Elon.Avall;
        elon.Mou(direccioelon);
        
        foreach (var d in dineros)
        {
            d.Update(dt);

            if (!d.EstaRecogido && elon.PosicioElon().Overlaps(d.PosicioDinero()))
            {
                d.Recoger();
                contador.Sumar();
            }
        }

        OnDraw(gfx, dt);
    }

    private static void OnDraw(GraphicsContext gfx, float dt)
    {
        gfx.PushState(true);
        {
            gfx.DrawImage(fons, new Rectangle(0, 0, AmpladaPantalla, AlturaPantalla));
            inspector.Pinta(gfx);
            inspector2.Pinta(gfx);
            elon.Pinta(gfx);
            contador.Pinta(gfx);

            foreach (var d in dineros)
            {
                d.Pinta(gfx);
            }
           
            foreach (var d in dineros)
            {
                if (!d.EstaRecogido && elon.PosicioElon().Overlaps(d.PosicioDinero()))
                {
                    d.Recoger();
                    contador.Sumar();
                }
            }



            if (elon.PosicioElon().Overlaps(inspector.PosicioInspector()) || elon.PosicioElon().Overlaps(inspector2.PosicioInspector()))
            {
                elon.Mort();
            }

        }
        gfx.PopState();
            
    }

}