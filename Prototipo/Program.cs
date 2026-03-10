using System;
using System.Collections.Generic;

// ─────────────────────────────────────────────────────────────
//  INTERFAZ PROTOTIPO
// ─────────────────────────────────────────────────────────────
public interface Prototipo
{
    Prototipo Clone();
}

// ─────────────────────────────────────────────────────────────
//  CLASE BASE ABSTRACTA
// ─────────────────────────────────────────────────────────────
public abstract class Examen : Prototipo
{
    protected string Materia;
    protected string Asignatura;
    protected string docente;
    protected string salon;
    protected string semestre;
    protected string ParcialExamen;
    protected int duracion;
    protected int totalAciertos;
    protected double Calificacion;

    public string Grupo { get; set; }
    public string Fecha { get; set; }
    public string HoraInicio { get; set; }

    protected Examen(string claveMateria, string nombreAsignatura, string docente,
                     string salon, string semestre, string tipoExamen,
                     int duracion, int aciertos, double calificacion)
    {
        this.Materia = claveMateria;
        this.Asignatura = nombreAsignatura;
        this.docente = docente;
        this.salon = salon;
        this.semestre = semestre;
        this.ParcialExamen = tipoExamen;
        this.duracion = duracion;
        this.totalAciertos = aciertos;
        this.Calificacion = calificacion;
    }

    protected Examen(Examen original)
    {
        this.Materia = original.Materia;
        this.Asignatura = original.Asignatura;
        this.docente = original.docente;
        this.salon = original.salon;
        this.semestre = original.semestre;
        this.ParcialExamen = original.ParcialExamen;
        this.duracion = original.duracion;
        this.totalAciertos = original.totalAciertos;
        this.Calificacion = original.Calificacion;
        this.Grupo = original.Grupo;
        this.Fecha = original.Fecha;
        this.HoraInicio = original.HoraInicio;
    }

    public abstract Prototipo Clone();

    public virtual void MostrarInfo()
    {
        Console.WriteLine("┌─────────────────────────────────────────────────────┐");
        Console.WriteLine($"│  EXAMEN: {Asignatura}");
        Console.WriteLine("├─────────────────────────────────────────────────────┤");
        Console.WriteLine($"│  Clave materia  : {Materia}");
        Console.WriteLine($"│  Docente        : {docente}");
        Console.WriteLine($"│  Salon          : {salon}");
        Console.WriteLine($"│  Semestre       : {semestre}");
        Console.WriteLine($"│  Parcial/Examen : {ParcialExamen}");
        Console.WriteLine($"│  Grupo          : {Grupo}");
        Console.WriteLine($"│  Fecha          : {Fecha}   Hora: {HoraInicio}");
        Console.WriteLine($"│  Duracion       : {duracion} min");
        Console.WriteLine($"│  Total aciertos : {totalAciertos}");
        Console.WriteLine($"│  Calificacion   : {Calificacion}%");
    }
}

// ─────────────────────────────────────────────────────────────
//  CORRECCIÓN #1: Cada clase va AL MISMO NIVEL (no anidadas)
// ─────────────────────────────────────────────────────────────

public class ExamenPatrones : Examen
{
    public List<string> PatronesResultados { get; set; }

    public ExamenPatrones(string docente, string salon, string semestre, string tipoExamen)
        : base("SC-100", "Patrones de Diseño", docente, salon, semestre, tipoExamen, 70, 90, 88)
    {
        PatronesResultados = new List<string> { "Singleton", "Factory", "Prototype", "Observer" };
    }

    private ExamenPatrones(ExamenPatrones original) : base(original)
    {
        PatronesResultados = new List<string>(original.PatronesResultados);
    }

    public override Prototipo Clone() => new ExamenPatrones(this);

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"│  Patrones       : {string.Join(", ", PatronesResultados)}");
        Console.WriteLine("└─────────────────────────────────────────────────────┘");
    }
}

public class ExamenEcuaciones : Examen
{
    public bool PermiteCalculadora { get; set; }
    public bool TieneGraficas { get; set; }

    public ExamenEcuaciones(string docente, string salon, string semestre, string tipoExamen)
        : base("SC-101", "Ecuaciones Diferenciales", docente, salon, semestre, tipoExamen, 100, 30, 70)
    {
        PermiteCalculadora = true;
        TieneGraficas = true;
    }

    private ExamenEcuaciones(ExamenEcuaciones original) : base(original)
    {
        PermiteCalculadora = original.PermiteCalculadora;
        TieneGraficas = original.TieneGraficas;
    }

    public override Prototipo Clone() => new ExamenEcuaciones(this);

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"│  Calculadora    : {(PermiteCalculadora ? "Si esta permitida" : "No esta permitida")}");
        Console.WriteLine($"│  Graficas       : {(TieneGraficas ? "Si tiene graficas" : "No tiene graficas")}");
        Console.WriteLine("└─────────────────────────────────────────────────────┘");
    }
}

public class ExamenBaseDatos : Examen
{
    public string SGBD { get; set; }
    public bool PracticoyTeorico { get; set; }

    public ExamenBaseDatos(string docente, string salon, string semestre, string tipoExamen)
        : base("BD-366", "Base de Datos", docente, salon, semestre, tipoExamen, 95, 80, 69)
    {
        SGBD = "MySQL";
        PracticoyTeorico = true;
    }

    private ExamenBaseDatos(ExamenBaseDatos original) : base(original)
    {
        SGBD = original.SGBD;
        PracticoyTeorico = original.PracticoyTeorico;
    }

    public override Prototipo Clone() => new ExamenBaseDatos(this);

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"│  SGBD           : {SGBD}");
        Console.WriteLine($"│  Pract/Teorico  : {(PracticoyTeorico ? "Si" : "No")}");
        Console.WriteLine("└─────────────────────────────────────────────────────┘");
    }
}

public class ExamenMatematicasDiscretas : Examen
{
    public string Binarios { get; set; }
    public bool usodeCalculadora { get; set; }

    public ExamenMatematicasDiscretas(string docente, string salon, string semestre, string tipoExamen)
        : base("SC-001", "Matematicas Discretas", docente, salon, semestre, tipoExamen, 80, 50, 75)
    {
        Binarios = "Si hay preguntas de binarios";
        usodeCalculadora = false;
    }

    private ExamenMatematicasDiscretas(ExamenMatematicasDiscretas original) : base(original)
    {
        Binarios = original.Binarios;
        usodeCalculadora = original.usodeCalculadora;
    }

    public override Prototipo Clone() => new ExamenMatematicasDiscretas(this);

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"│  Binarios       : {Binarios}");
        Console.WriteLine($"│  Calculadora    : {(usodeCalculadora ? "Si se permite" : "No se permite")}");
        Console.WriteLine("└─────────────────────────────────────────────────────┘");
    }
}

public class ExamenPOO : Examen
{
    public string Lenguaje { get; set; }
    public bool UsodePC { get; set; }

    public ExamenPOO(string docente, string salon, string semestre, string tipoExamen)
        : base("SC-201", "Programacion Orientada a Objetos", docente, salon, semestre, tipoExamen, 79, 60, 80)
    {
        Lenguaje = "C#";
        UsodePC = true;
    }

    private ExamenPOO(ExamenPOO original) : base(original)
    {
        Lenguaje = original.Lenguaje;
        UsodePC = original.UsodePC;
    }

    public override Prototipo Clone() => new ExamenPOO(this);

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"│  Lenguaje       : {Lenguaje}");
        Console.WriteLine($"│  Uso de PC      : {(UsodePC ? "Si se permite" : "No se permite")}");
        Console.WriteLine("└─────────────────────────────────────────────────────┘");
    }
}

public class ExamenRedes : Examen
{
    public string ModeloEvaluar { get; set; }
    public bool IncluyeSimulacion { get; set; }

    public ExamenRedes(string docente, string salon, string semestre, string tipoExamen)
        : base("SC-300", "Redes Computadoras", docente, salon, semestre, tipoExamen, 85, 40, 30)
    {
        ModeloEvaluar = "OSI/TCP-IP";
        IncluyeSimulacion = true;
    }

    private ExamenRedes(ExamenRedes original) : base(original)
    {
        ModeloEvaluar = original.ModeloEvaluar;
        IncluyeSimulacion = original.IncluyeSimulacion;
    }

    public override Prototipo Clone() => new ExamenRedes(this);

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"│  Modelo         : {ModeloEvaluar}");
        Console.WriteLine($"│  Simulacion     : {(IncluyeSimulacion ? "Si incluye" : "No incluye")}");
        Console.WriteLine("└─────────────────────────────────────────────────────┘");
    }
}

public class ExamenFIS : Examen
{
    public string Metodologia { get; set; }
    public bool IncluyeUML { get; set; }

    public ExamenFIS(string docente, string salon, string semestre, string tipoExamen)
        : base("SC-301", "Fundamentos Ingenieria en Software", docente, salon, semestre, tipoExamen, 90, 35, 30)
    {
        Metodologia = "Agil";
        IncluyeUML = true;
    }

    private ExamenFIS(ExamenFIS original) : base(original)
    {
        Metodologia = original.Metodologia;
        IncluyeUML = original.IncluyeUML;
    }

    public override Prototipo Clone() => new ExamenFIS(this);

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"│  Metodologia    : {Metodologia}");
        Console.WriteLine($"│  UML            : {(IncluyeUML ? "Si incluye" : "No incluye")}");
        Console.WriteLine("└─────────────────────────────────────────────────────┘");
    }
}

public class ExamenProlog : Examen
{
    public string TipoPreguntas { get; set; }
    public bool HabraPracticas { get; set; }

    public ExamenProlog(string docente, string salon, string semestre, string tipoExamen)
        : base("SC-808", "Programacion Logica y Funcional", docente, salon, semestre, tipoExamen, 75, 50, 65)
    {
        TipoPreguntas = "Preguntas multiples";
        HabraPracticas = true;
    }

    private ExamenProlog(ExamenProlog original) : base(original)
    {
        TipoPreguntas = original.TipoPreguntas;
        HabraPracticas = original.HabraPracticas;
    }

    public override Prototipo Clone() => new ExamenProlog(this);

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"│  Tipo preguntas : {TipoPreguntas}");
        Console.WriteLine($"│  Practicas      : {(HabraPracticas ? "Si habra" : "No habra")}");
        Console.WriteLine("└─────────────────────────────────────────────────────┘");
    }
}

public class ExamenAlgebra : Examen
{
    public string TemasaEvaluar { get; set; }
    public bool PermiteFormulas { get; set; }

    public ExamenAlgebra(string docente, string salon, string semestre, string tipoExamen)
        : base("SC-205", "Algebra Lineal", docente, salon, semestre, tipoExamen, 80, 45, 60)
    {
        TemasaEvaluar = "Matrices, determinantes y Transformaciones";
        PermiteFormulas = false;
    }

    private ExamenAlgebra(ExamenAlgebra original) : base(original)
    {
        TemasaEvaluar = original.TemasaEvaluar;
        PermiteFormulas = original.PermiteFormulas;
    }

    public override Prototipo Clone() => new ExamenAlgebra(this);

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"Temas          : {TemasaEvaluar}");
        Console.WriteLine($"Formulas       : {(PermiteFormulas ? "Si permite" : "No permite")}");
        
    }
}

public class ExamenSistemasOP : Examen
{
    public string Sistemas { get; set; }
    public bool HabraPracticas { get; set; }

    public ExamenSistemasOP(string docente, string salon, string semestre, string tipoExamen)
        : base("SC-202", "Sistemas Operativos", docente, salon, semestre, tipoExamen, 80, 60, 60)
    {
        Sistemas = "Linux y Windows";
        HabraPracticas = true;
    }

    private ExamenSistemasOP(ExamenSistemasOP original) : base(original)
    {
        Sistemas = original.Sistemas;
        HabraPracticas = original.HabraPracticas;
    }

    public override Prototipo Clone() => new ExamenSistemasOP(this);

    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"Sistemas       : {Sistemas}");
        Console.WriteLine($"Practicas      : {(HabraPracticas ? "Si habra" : "No habra")}");
    }
}

public class RegistroExamenes
{
    private Dictionary<string, Prototipo> _catalogo = new Dictionary<string, Prototipo>();

    public void Registrar(string clave, Prototipo prototipo) =>
        _catalogo[clave] = prototipo;

    public Prototipo Clonar(string clave)
    {
        Prototipo proto;
        if (_catalogo.TryGetValue(clave, out proto))
            return proto.Clone();
        throw new KeyNotFoundException("No existe el prototipo con clave: " + clave);
    }
}
class program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Sistema de examenes - Patron Prototipo\n");

        var registro = new RegistroExamenes();


        registro.Registrar("patrones-Muriedas",
            new ExamenPatrones("Dr. Muriedas Torres", "A-301", "Ene-Jun 2025", "Parcial 1")
            { Grupo = "301A", Fecha = "2026-03-10", HoraInicio = "08:00" });

        registro.Registrar("Ecuaciones-Jaguar",
            new ExamenEcuaciones("Prof. Jaguar", "A-101", "Ene-Jun 2026", "Parcial 1")
            { Grupo = "101A", Fecha = "2026-03-10", HoraInicio = "09:00" });

        registro.Registrar("BaseDatos-Viviana",
            new ExamenBaseDatos("Profa. Viviana", "BD-366", "Ene-Jun 2026", "Parcial 1")
            { Grupo = "BD366", Fecha = "2026-03-10", HoraInicio = "10:00" });

        registro.Registrar("Discretas-Chavira",
            new ExamenMatematicasDiscretas("Profa. Chavira", "SC-001", "Ene-Jun 2026", "Parcial 1")
            { Grupo = "SC-001", Fecha = "2026-03-10", HoraInicio = "11:00" });

        registro.Registrar("POO-MarcoAntonio",
            new ExamenPOO("Profesor Marco Antonio", "SC-201", "Ene-Jun 2026", "Parcial 1")
            { Grupo = "SC-201", Fecha = "2026-03-10", HoraInicio = "12:00" });

        registro.Registrar("Redes-Contreras",
            new ExamenRedes("Profesor Sergio Contreras", "SC-300", "Ene-Jun 2026", "Parcial 1")
            { Grupo = "SC-300", Fecha = "2026-03-10", HoraInicio = "01:00 PM" });

        registro.Registrar("FIS-Orozco",
            new ExamenFIS("Profesor Humberto Orozco", "SC-301", "Ene-Jun 2026", "Parcial 1")
            { Grupo = "SC-301", Fecha = "2026-03-10", HoraInicio = "02:00 PM" });

        registro.Registrar("Prolog-Gaxiola",
            new ExamenProlog("Profesor Gaxiola", "SC-808", "Ene-Jun 2026", "Parcial 1")
            { Grupo = "SC-808", Fecha = "2026-03-10", HoraInicio = "03:00 PM" });

        registro.Registrar("Algebra-Bermudez",
            new ExamenAlgebra("Profesora Maria Eugenia Bermudez", "SC-205", "Ene-Jun 2026", "Parcial 1")
            { Grupo = "SC-205", Fecha = "2026-03-10", HoraInicio = "04:00 PM" });

        registro.Registrar("SistemasOP-Murillo",
            new ExamenSistemasOP("Prof. Abel Murillo", "SC-202", "Ene-Jun 2026", "Parcial 1")
            { Grupo = "SC-202", Fecha = "2026-03-10", HoraInicio = "05:00 PM" });

       
        Console.WriteLine(" Clonando Patrones de Diseño (Dr. Muriedas) => 3 grupos");


        string[] grupos = { "301A", "301B", "301C" };
        string[] fechas = { "2026-03-10", "2026-03-11", "2026-03-12" };
        string[] horas = { "08:00", "09:00", "10:00" };

        for (int i = 0; i < grupos.Length; i++)
        {
           
            var examen = (ExamenPatrones)registro.Clonar("patrones-Muriedas");
            examen.Grupo = grupos[i];
            examen.Fecha = fechas[i];
            examen.HoraInicio = horas[i];
            Console.WriteLine();
            examen.MostrarInfo();
        }

        

        Console.WriteLine(" Mismo docente Gaxiola, grupo diferente (Prolog)");


        var exGaxiola = (ExamenProlog)registro.Clonar("Prolog-Gaxiola");
        exGaxiola.Grupo = "SC-808B";
        exGaxiola.Fecha = "2026-03-11";
        exGaxiola.HoraInicio = "14:00";
        exGaxiola.MostrarInfo();

        Console.WriteLine(" Catalogo: un examen por materia");
        string[] claves =
        {
            "Ecuaciones-Jaguar",
            "BaseDatos-Viviana",
            "Discretas-Chavira",
            "POO-MarcoAntonio",
            "Redes-Contreras",
            "FIS-Orozco",
            "Prolog-Gaxiola",
            "Algebra-Bermudez",
            "SistemasOP-Murillo"
        };

        foreach (var clave in claves)
        {
            Console.WriteLine();
            var ex = (Examen)registro.Clonar(clave);
            ex.MostrarInfo();
        }

        Console.WriteLine(" Verificacion: los clones son objetos independientes");

        var original = (ExamenPatrones)registro.Clonar("patrones-Muriedas");
        var clon = (ExamenPatrones)original.Clone();

        clon.Grupo = "301B";
        clon.Fecha = "2026-03-11";
        clon.PatronesResultados.Add("Strategy");

        Console.WriteLine($"Original => Grupo: {original.Grupo} | Patrones: {original.PatronesResultados.Count}");
        Console.WriteLine($"Clon     => Grupo: {clon.Grupo}     | Patrones: {clon.PatronesResultados.Count}");
        Console.WriteLine("\n Modificar el clon NO afecta al original (clonacion profunda).");
        Console.WriteLine("\n[Fin del programa]");
    }
}