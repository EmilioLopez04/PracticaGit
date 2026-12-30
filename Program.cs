internal class Program
{

    private static async Task Main(string[] args)
    {
        try
        {
            List<Campeones> campeones = await CargarCampeones();

            foreach(Campeones campeon in campeones)
            {
                campeon.Atacar();
            }
            foreach(IHabilidad campeon in campeones)
            {
                campeon.UsarHabilidad();
            }
            
            var mostrar = campeones.Where(x => x.Dmg >= 60)
                .OrderByDescending(x => x.Dmg);
            foreach (Campeones busqueda in mostrar)
            {
                Console.WriteLine($"Nombre: {busqueda.Nombre} - Vida: {busqueda.Vida} - Dano: {busqueda.Dmg}");
            }

            var promedioV = campeones.Average(x => x.Vida);
            Console.WriteLine($"Promedio de vida de los campeones: {promedioV}");

            Console.WriteLine("Que campeon deseas buscar: ");
            string filtro = Console.ReadLine();

            var Busqueda = campeones.FirstOrDefault(x => x.Nombre == filtro);
            if (Busqueda != null)
            {
                Console.WriteLine($"{Busqueda.Nombre} - {Busqueda.Vida} - {Busqueda.Dmg}");
            }
            else
            {
                Console.WriteLine("Campeon no encontrado");
            }
            
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }

    static async Task<List<Campeones>> CargarCampeones()
    {
        Console.WriteLine("Cargando campeones...");
        await Task.Delay(3000);

        List<Campeones> campeones = new List<Campeones>();

        campeones.Add(new Guerrero("Yasuo", 650, 75, 35));
        campeones.Add(new Guerrero("Darius", 700, 85, 45));
        campeones.Add(new Mago("Veigar", 550, 45, 40));
        campeones.Add(new Mago("Lux", 580, 50, 40));

        return campeones;
    }
}

abstract class Campeones
{
    private string nombre;
    private int vida;
    private int dmg;
    public string Nombre
    {
        get { return nombre; }
        set { nombre = value; }
    }
    public int Vida
    {
        get { return vida; }
        set
        {
            if (value < 0)
            {
                throw new Exception("La vida no puede ser inferior a cero");
            }
            else
            {
                vida = value;
            }
        }
    }
    public int Dmg
    {
        get { return dmg; }
        set
        {
            if (value < 0)
            {
                throw new Exception("El dano no puede ser inferior a cero");
            }
            else
            {
                dmg = value;
            }
        }
    }
    public Campeones(string _nombre, int _vida, int _dmg)
    {
        Vida = _vida;
        Dmg = _dmg;
        nombre = _nombre;
    }

    public abstract void Atacar();
}

class Guerrero : Campeones, IHabilidad
{
    private int armadura;
    public int Armadura
    {
        get { return armadura; }
        set
        {
            if (value < 0)
            {
                throw new Exception("La armadura no puede ser inferior a cero");
            }
            else
            {
                armadura = value;
            }
        }
    }
    public Guerrero(string _nombre, int _vida, int _dmg, int _armadura) : base(_nombre, _vida, _dmg)
    {
        Armadura = _armadura;
    }
    public override void Atacar()
    {
        Console.WriteLine("El guerrero empezo atacar");
    }
    public void UsarHabilidad()
    {
        Console.WriteLine("El guerrero ataca con su espada");
    }
}

class Mago : Campeones, IHabilidad
{
    private int ap;
    public int AP
    {
        get { return ap; }
        set
        {
            if (value < 0)
            {
                throw new Exception("El poder magico no puede ser inferior a cero");
            }
            else
            {
                ap = value;
            }
        }
    }
    public Mago(string _nombre, int _vida, int _dmg, int _ap) : base(_nombre, _vida, _dmg)
    {
        AP = _ap;
    }
    public override void Atacar()
    {
        Console.WriteLine(" El mago empezo atacar");
    }
    public void UsarHabilidad()
    {
        Console.WriteLine("El mago lanzo un laser");
    }
}
interface IHabilidad
{
    void UsarHabilidad();
}