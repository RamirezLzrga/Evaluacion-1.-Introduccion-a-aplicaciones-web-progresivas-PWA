using System;
using System.Collections.Generic;
using System.Linq;

// Clase abstracta Persona - Define la estructura base para todas las personas del sistema
public abstract class Persona
{
    public string Nombre { get; set; } // Nombre de la persona
    public int Edad { get; set; } // Edad de la persona

    // Método abstracto que debe ser implementado por las clases derivadas
    public abstract void MostrarInfo();
}

// Clase Estudiante que hereda de Persona - Representa a un estudiante del sistema
public class Estudiante : Persona
{
    public decimal Promedio { get; set; } // Promedio académico del estudiante (0-10)
    public string CursoInscrito { get; set; } // Nombre del curso en el que está inscrito

    // Implementación del método abstracto para mostrar información del estudiante
    public override void MostrarInfo()
    {
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Edad: {Edad}");
        Console.WriteLine($"Promedio: {Promedio:F2}"); // Formato con 2 decimales
        Console.WriteLine($"Curso: {CursoInscrito}");
        Console.WriteLine("----------------------------");
    }
}

// Clase Curso - Representa un curso académico con sus estudiantes
public class Curso
{
    public string NombreCurso { get; set; } // Nombre del curso
    public List<Estudiante> ListaEstudiantes { get; private set; } // Lista de estudiantes inscritos

    // Constructor que inicializa el curso con un nombre y una lista vacía de estudiantes
    public Curso(string nombreCurso)
    {
        NombreCurso = nombreCurso;
        ListaEstudiantes = new List<Estudiante>();
    }

    // Agrega un estudiante al curso y le asigna el nombre del curso
    public void AgregarEstudiante(Estudiante estudiante)
    {
        estudiante.CursoInscrito = this.NombreCurso;
        ListaEstudiantes.Add(estudiante);
        Console.WriteLine($"Estudiante {estudiante.Nombre} agregado al curso {NombreCurso}");
    }

    // Muestra todos los estudiantes inscritos en el curso
    public void MostrarEstudiantes()
    {
        Console.WriteLine($"\n--- Estudiantes del curso: {NombreCurso} ---");
        if (ListaEstudiantes.Count == 0)
        {
            Console.WriteLine("No hay estudiantes inscritos en este curso.");
            return;
        }

        foreach (var estudiante in ListaEstudiantes)
        {
            estudiante.MostrarInfo();
        }
    }

    // Obtiene los estudiantes con promedio mayor o igual a 8.0, ordenados descendentemente
    public List<Estudiante> ObtenerMejoresEstudiantes()
    {
        const decimal promedioMinimo = 8.0m; // Constante para el promedio mínimo de excelencia
        return ListaEstudiantes
            .Where(e => e.Promedio >= promedioMinimo) // Filtra estudiantes con buen promedio
            .OrderByDescending(e => e.Promedio) // Ordena de mayor a menor promedio
            .ToList();
    }

    // Obtiene los estudiantes con promedio menor a 8.0, ordenados ascendentemente
    public List<Estudiante> ObtenerEstudiantesReprobados()
    {
        const decimal promedioMinimo = 8.0m; // Mismo criterio que arriba para consistencia
        return ListaEstudiantes
            .Where(e => e.Promedio < promedioMinimo) // Filtra estudiantes con bajo promedio
            .OrderBy(e => e.Promedio) // Ordena de menor a mayor promedio
            .ToList();
    }

    // Calcula el promedio del grupo y devuelve estudiantes con promedio igual o superior al grupal
    public (decimal promedioGrupo, List<Estudiante> estudiantes) PromedioGrupo()
    {
        if (ListaEstudiantes.Count == 0)
        {
            return (0, new List<Estudiante>()); // Retorno por defecto si no hay estudiantes
        }

        // Calcula el promedio general del curso
        decimal promedioGrupo = ListaEstudiantes.Average(e => e.Promedio);
        
        // Filtra estudiantes con promedio igual o mayor al promedio del grupo
        var estudiantesPromedioAlto = ListaEstudiantes
            .Where(e => e.Promedio >= promedioGrupo)
            .OrderByDescending(e => e.Promedio)
            .ToList();

        return (promedioGrupo, estudiantesPromedioAlto); // Retorna tupla con ambos valores
    }
}

// Clase para administrar múltiples cursos - Funciona como contenedor de cursos
public class AdministradorCursos
{
    public List<Curso> Cursos { get; private set; } // Lista de todos los cursos disponibles

    // Constructor que inicializa el administrador con cursos por defecto
    public AdministradorCursos()
    {
        Cursos = new List<Curso>();
        // Inicializar con algunos cursos por defecto
        Cursos.Add(new Curso("Matemáticas Avanzadas"));
        Cursos.Add(new Curso("Programación en C#"));
        Cursos.Add(new Curso("Base de Datos"));
        Cursos.Add(new Curso("Inglés Técnico"));
    }

    // Muestra todos los cursos disponibles numerados
    public void MostrarCursos()
    {
        Console.WriteLine("\n--- CURSOS DISPONIBLES ---");
        for (int i = 0; i < Cursos.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {Cursos[i].NombreCurso}");
        }
    }

    // Permite al usuario seleccionar un curso de la lista
    public Curso SeleccionarCurso()
    {
        MostrarCursos();
        Console.Write("\nSeleccione el número del curso: ");

        if (int.TryParse(Console.ReadLine(), out int opcion) && opcion >= 1 && opcion <= Cursos.Count)
        {
            return Cursos[opcion - 1]; // Retorna el curso seleccionado (ajusta índice)
        }
        else
        {
            Console.WriteLine("Opción no válida. Se asignará el primer curso por defecto.");
            return Cursos[0]; // Curso por defecto en caso de error
        }
    }
}

// Programa principal - Contiene el punto de entrada y la lógica de la interfaz de usuario
class Program
{
    static AdministradorCursos administradorCursos = new AdministradorCursos(); // Instancia global del administrador

    // Método principal - Punto de entrada de la aplicación
    static void Main(string[] args)
    {
        Console.WriteLine("=== SISTEMA DE ADMINISTRACIÓN DE CURSOS Y ESTUDIANTES ===\n");

        bool continuar = true;
        while (continuar) // Bucle principal del menú
        {
            Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
            Console.WriteLine("1. Agregar estudiante a un curso");
            Console.WriteLine("2. Mostrar todos los estudiantes de un curso");
            Console.WriteLine("3. Mostrar mejores estudiantes de un curso");
            Console.WriteLine("4. Mostrar estudiantes reprobados de un curso");
            Console.WriteLine("5. Mostrar promedio del grupo de un curso");
            Console.WriteLine("6. Mostrar todos los cursos");
            Console.WriteLine("7. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            // Switch para manejar las opciones del menú
            switch (opcion)
            {
                case "1":
                    AgregarEstudianteACurso(); // Agrega nuevo estudiante
                    break;

                case "2":
                    MostrarEstudiantesDeCurso(); // Muestra estudiantes de un curso
                    break;

                case "3":
                    MostrarMejoresEstudiantesDeCurso(); // Muestra estudiantes destacados
                    break;

                case "4":
                    MostrarEstudiantesReprobadosDeCurso(); // Muestra estudiantes con bajo rendimiento
                    break;

                case "5":
                    MostrarPromedioGrupoDeCurso(); // Muestra estadísticas del grupo
                    break;

                case "6":
                    administradorCursos.MostrarCursos(); // Lista todos los cursos
                    break;

                case "7":
                    continuar = false; // Termina el programa
                    Console.WriteLine("¡Hasta luego!");
                    break;

                default:
                    Console.WriteLine("Opción no válida. Intente nuevamente.");
                    break;
            }
        }
    }

    // Método para agregar un nuevo estudiante a un curso seleccionado
    static void AgregarEstudianteACurso()
    {
        Console.WriteLine("\n--- AGREGAR NUEVO ESTUDIANTE ---");

        try // Manejo de excepciones para entrada de datos
        {
            Console.Write("Nombre del estudiante: ");
            string nombre = Console.ReadLine();

            Console.Write("Edad: ");
            int edad = int.Parse(Console.ReadLine());

            Console.Write("Promedio (0.0 - 10.0): ");
            decimal promedio = decimal.Parse(Console.ReadLine());

            // Validación del rango del promedio
            if (promedio < 0 || promedio > 10)
            {
                Console.WriteLine("Error: El promedio debe estar entre 0.0 y 10.0");
                return;
            }

            Console.WriteLine("\nSeleccione el curso para inscribir al estudiante:");
            Curso cursoSeleccionado = administradorCursos.SeleccionarCurso();

            // Creación del nuevo estudiante
            Estudiante nuevoEstudiante = new Estudiante
            {
                Nombre = nombre,
                Edad = edad,
                Promedio = promedio
            };

            cursoSeleccionado.AgregarEstudiante(nuevoEstudiante);
        }
        catch (FormatException) // Captura errores de formato numérico
        {
            Console.WriteLine("Error: Formato incorrecto. Asegúrese de ingresar números válidos.");
        }
        catch (Exception ex) // Captura cualquier otro error
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    // Método auxiliar para seleccionar curso (reutilizable)
    static Curso SeleccionarCursoParaOperacion()
    {
        Console.WriteLine("\nSeleccione el curso:");
        return administradorCursos.SeleccionarCurso();
    }

    // Método para mostrar estudiantes de un curso seleccionado
    static void MostrarEstudiantesDeCurso()
    {
        Curso curso = SeleccionarCursoParaOperacion();
        curso.MostrarEstudiantes();
    }

    // Método para mostrar los mejores estudiantes de un curso
    static void MostrarMejoresEstudiantesDeCurso()
    {
        Curso curso = SeleccionarCursoParaOperacion();
        Console.WriteLine($"\n--- MEJORES ESTUDIANTES DE {curso.NombreCurso.ToUpper()} (PROMEDIO >= 8.0) ---");
        var mejoresEstudiantes = curso.ObtenerMejoresEstudiantes();

        if (mejoresEstudiantes.Count == 0)
        {
            Console.WriteLine("No hay estudiantes con promedio mayor o igual a 8.0");
            return;
        }

        foreach (var estudiante in mejoresEstudiantes)
        {
            estudiante.MostrarInfo();
        }
    }

    // Método para mostrar estudiantes reprobados de un curso
    static void MostrarEstudiantesReprobadosDeCurso()
    {
        Curso curso = SeleccionarCursoParaOperacion();
        Console.WriteLine($"\n--- ESTUDIANTES REPROBADOS DE {curso.NombreCurso.ToUpper()} (PROMEDIO < 8.0) ---");
        var reprobados = curso.ObtenerEstudiantesReprobados();

        if (reprobados.Count == 0)
        {
            Console.WriteLine("No hay estudiantes reprobados.");
            return;
        }

        foreach (var estudiante in reprobados)
        {
            estudiante.MostrarInfo();
        }
    }

    // Método para mostrar el promedio del grupo y estudiantes destacados
    static void MostrarPromedioGrupoDeCurso()
    {
        Curso curso = SeleccionarCursoParaOperacion();
        Console.WriteLine($"\n--- PROMEDIO DEL GRUPO - {curso.NombreCurso} ---");
        var (promedioGrupo, estudiantesDestacados) = curso.PromedioGrupo();

        if (curso.ListaEstudiantes.Count == 0)
        {
            Console.WriteLine("No hay estudiantes en el curso.");
            return;
        }

        Console.WriteLine($"Promedio del grupo: {promedioGrupo:F2}");
        Console.WriteLine($"\nEstudiantes con promedio igual o mayor al promedio del grupo:");

        if (estudiantesDestacados.Count == 0)
        {
            Console.WriteLine("No hay estudiantes que cumplan con el criterio.");
            return;
        }

        foreach (var estudiante in estudiantesDestacados)
        {
            estudiante.MostrarInfo();
        }
    }
}using System;
using System.Collections.Generic;
using System.Linq;

// Clase abstracta Persona - Define la estructura base para todas las personas del sistema
public abstract class Persona
{
    public string Nombre { get; set; } // Nombre de la persona
    public int Edad { get; set; } // Edad de la persona

    // Método abstracto que debe ser implementado por las clases derivadas
    public abstract void MostrarInfo();
}

// Clase Estudiante que hereda de Persona - Representa a un estudiante del sistema
public class Estudiante : Persona
{
    public decimal Promedio { get; set; } // Promedio académico del estudiante (0-10)
    public string CursoInscrito { get; set; } // Nombre del curso en el que está inscrito

    // Implementación del método abstracto para mostrar información del estudiante
    public override void MostrarInfo()
    {
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Edad: {Edad}");
        Console.WriteLine($"Promedio: {Promedio:F2}"); // Formato con 2 decimales
        Console.WriteLine($"Curso: {CursoInscrito}");
        Console.WriteLine("----------------------------");
    }
}

// Clase Curso - Representa un curso académico con sus estudiantes
public class Curso
{
    public string NombreCurso { get; set; } // Nombre del curso
    public List<Estudiante> ListaEstudiantes { get; private set; } // Lista de estudiantes inscritos

    // Constructor que inicializa el curso con un nombre y una lista vacía de estudiantes
    public Curso(string nombreCurso)
    {
        NombreCurso = nombreCurso;
        ListaEstudiantes = new List<Estudiante>();
    }

    // Agrega un estudiante al curso y le asigna el nombre del curso
    public void AgregarEstudiante(Estudiante estudiante)
    {
        estudiante.CursoInscrito = this.NombreCurso;
        ListaEstudiantes.Add(estudiante);
        Console.WriteLine($"Estudiante {estudiante.Nombre} agregado al curso {NombreCurso}");
    }

    // Muestra todos los estudiantes inscritos en el curso
    public void MostrarEstudiantes()
    {
        Console.WriteLine($"\n--- Estudiantes del curso: {NombreCurso} ---");
        if (ListaEstudiantes.Count == 0)
        {
            Console.WriteLine("No hay estudiantes inscritos en este curso.");
            return;
        }

        foreach (var estudiante in ListaEstudiantes)
        {
            estudiante.MostrarInfo();
        }
    }

    // Obtiene los estudiantes con promedio mayor o igual a 8.0, ordenados descendentemente
    public List<Estudiante> ObtenerMejoresEstudiantes()
    {
        const decimal promedioMinimo = 8.0m; // Constante para el promedio mínimo de excelencia
        return ListaEstudiantes
            .Where(e => e.Promedio >= promedioMinimo) // Filtra estudiantes con buen promedio
            .OrderByDescending(e => e.Promedio) // Ordena de mayor a menor promedio
            .ToList();
    }

    // Obtiene los estudiantes con promedio menor a 8.0, ordenados ascendentemente
    public List<Estudiante> ObtenerEstudiantesReprobados()
    {
        const decimal promedioMinimo = 8.0m; // Mismo criterio que arriba para consistencia
        return ListaEstudiantes
            .Where(e => e.Promedio < promedioMinimo) // Filtra estudiantes con bajo promedio
            .OrderBy(e => e.Promedio) // Ordena de menor a mayor promedio
            .ToList();
    }

    // Calcula el promedio del grupo y devuelve estudiantes con promedio igual o superior al grupal
    public (decimal promedioGrupo, List<Estudiante> estudiantes) PromedioGrupo()
    {
        if (ListaEstudiantes.Count == 0)
        {
            return (0, new List<Estudiante>()); // Retorno por defecto si no hay estudiantes
        }

        // Calcula el promedio general del curso
        decimal promedioGrupo = ListaEstudiantes.Average(e => e.Promedio);
        
        // Filtra estudiantes con promedio igual o mayor al promedio del grupo
        var estudiantesPromedioAlto = ListaEstudiantes
            .Where(e => e.Promedio >= promedioGrupo)
            .OrderByDescending(e => e.Promedio)
            .ToList();

        return (promedioGrupo, estudiantesPromedioAlto); // Retorna tupla con ambos valores
    }
}

// Clase para administrar múltiples cursos - Funciona como contenedor de cursos
public class AdministradorCursos
{
    public List<Curso> Cursos { get; private set; } // Lista de todos los cursos disponibles

    // Constructor que inicializa el administrador con cursos por defecto
    public AdministradorCursos()
    {
        Cursos = new List<Curso>();
        // Inicializar con algunos cursos por defecto
        Cursos.Add(new Curso("Matemáticas Avanzadas"));
        Cursos.Add(new Curso("Programación en C#"));
        Cursos.Add(new Curso("Base de Datos"));
        Cursos.Add(new Curso("Inglés Técnico"));
    }

    // Muestra todos los cursos disponibles numerados
    public void MostrarCursos()
    {
        Console.WriteLine("\n--- CURSOS DISPONIBLES ---");
        for (int i = 0; i < Cursos.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {Cursos[i].NombreCurso}");
        }
    }

    // Permite al usuario seleccionar un curso de la lista
    public Curso SeleccionarCurso()
    {
        MostrarCursos();
        Console.Write("\nSeleccione el número del curso: ");

        if (int.TryParse(Console.ReadLine(), out int opcion) && opcion >= 1 && opcion <= Cursos.Count)
        {
            return Cursos[opcion - 1]; // Retorna el curso seleccionado (ajusta índice)
        }
        else
        {
            Console.WriteLine("Opción no válida. Se asignará el primer curso por defecto.");
            return Cursos[0]; // Curso por defecto en caso de error
        }
    }
}

// Programa principal - Contiene el punto de entrada y la lógica de la interfaz de usuario
class Program
{
    static AdministradorCursos administradorCursos = new AdministradorCursos(); // Instancia global del administrador

    // Método principal - Punto de entrada de la aplicación
    static void Main(string[] args)
    {
        Console.WriteLine("=== SISTEMA DE ADMINISTRACIÓN DE CURSOS Y ESTUDIANTES ===\n");

        bool continuar = true;
        while (continuar) // Bucle principal del menú
        {
            Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
            Console.WriteLine("1. Agregar estudiante a un curso");
            Console.WriteLine("2. Mostrar todos los estudiantes de un curso");
            Console.WriteLine("3. Mostrar mejores estudiantes de un curso");
            Console.WriteLine("4. Mostrar estudiantes reprobados de un curso");
            Console.WriteLine("5. Mostrar promedio del grupo de un curso");
            Console.WriteLine("6. Mostrar todos los cursos");
            Console.WriteLine("7. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            // Switch para manejar las opciones del menú
            switch (opcion)
            {
                case "1":
                    AgregarEstudianteACurso(); // Agrega nuevo estudiante
                    break;

                case "2":
                    MostrarEstudiantesDeCurso(); // Muestra estudiantes de un curso
                    break;

                case "3":
                    MostrarMejoresEstudiantesDeCurso(); // Muestra estudiantes destacados
                    break;

                case "4":
                    MostrarEstudiantesReprobadosDeCurso(); // Muestra estudiantes con bajo rendimiento
                    break;

                case "5":
                    MostrarPromedioGrupoDeCurso(); // Muestra estadísticas del grupo
                    break;

                case "6":
                    administradorCursos.MostrarCursos(); // Lista todos los cursos
                    break;

                case "7":
                    continuar = false; // Termina el programa
                    Console.WriteLine("¡Hasta luego!");
                    break;

                default:
                    Console.WriteLine("Opción no válida. Intente nuevamente.");
                    break;
            }
        }
    }

    // Método para agregar un nuevo estudiante a un curso seleccionado
    static void AgregarEstudianteACurso()
    {
        Console.WriteLine("\n--- AGREGAR NUEVO ESTUDIANTE ---");

        try // Manejo de excepciones para entrada de datos
        {
            Console.Write("Nombre del estudiante: ");
            string nombre = Console.ReadLine();

            Console.Write("Edad: ");
            int edad = int.Parse(Console.ReadLine());

            Console.Write("Promedio (0.0 - 10.0): ");
            decimal promedio = decimal.Parse(Console.ReadLine());

            // Validación del rango del promedio
            if (promedio < 0 || promedio > 10)
            {
                Console.WriteLine("Error: El promedio debe estar entre 0.0 y 10.0");
                return;
            }

            Console.WriteLine("\nSeleccione el curso para inscribir al estudiante:");
            Curso cursoSeleccionado = administradorCursos.SeleccionarCurso();

            // Creación del nuevo estudiante
            Estudiante nuevoEstudiante = new Estudiante
            {
                Nombre = nombre,
                Edad = edad,
                Promedio = promedio
            };

            cursoSeleccionado.AgregarEstudiante(nuevoEstudiante);
        }
        catch (FormatException) // Captura errores de formato numérico
        {
            Console.WriteLine("Error: Formato incorrecto. Asegúrese de ingresar números válidos.");
        }
        catch (Exception ex) // Captura cualquier otro error
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    // Método auxiliar para seleccionar curso (reutilizable)
    static Curso SeleccionarCursoParaOperacion()
    {
        Console.WriteLine("\nSeleccione el curso:");
        return administradorCursos.SeleccionarCurso();
    }

    // Método para mostrar estudiantes de un curso seleccionado
    static void MostrarEstudiantesDeCurso()
    {
        Curso curso = SeleccionarCursoParaOperacion();
        curso.MostrarEstudiantes();
    }

    // Método para mostrar los mejores estudiantes de un curso
    static void MostrarMejoresEstudiantesDeCurso()
    {
        Curso curso = SeleccionarCursoParaOperacion();
        Console.WriteLine($"\n--- MEJORES ESTUDIANTES DE {curso.NombreCurso.ToUpper()} (PROMEDIO >= 8.0) ---");
        var mejoresEstudiantes = curso.ObtenerMejoresEstudiantes();

        if (mejoresEstudiantes.Count == 0)
        {
            Console.WriteLine("No hay estudiantes con promedio mayor o igual a 8.0");
            return;
        }

        foreach (var estudiante in mejoresEstudiantes)
        {
            estudiante.MostrarInfo();
        }
    }

    // Método para mostrar estudiantes reprobados de un curso
    static void MostrarEstudiantesReprobadosDeCurso()
    {
        Curso curso = SeleccionarCursoParaOperacion();
        Console.WriteLine($"\n--- ESTUDIANTES REPROBADOS DE {curso.NombreCurso.ToUpper()} (PROMEDIO < 8.0) ---");
        var reprobados = curso.ObtenerEstudiantesReprobados();

        if (reprobados.Count == 0)
        {
            Console.WriteLine("No hay estudiantes reprobados.");
            return;
        }

        foreach (var estudiante in reprobados)
        {
            estudiante.MostrarInfo();
        }
    }

    // Método para mostrar el promedio del grupo y estudiantes destacados
    static void MostrarPromedioGrupoDeCurso()
    {
        Curso curso = SeleccionarCursoParaOperacion();
        Console.WriteLine($"\n--- PROMEDIO DEL GRUPO - {curso.NombreCurso} ---");
        var (promedioGrupo, estudiantesDestacados) = curso.PromedioGrupo();

        if (curso.ListaEstudiantes.Count == 0)
        {
            Console.WriteLine("No hay estudiantes en el curso.");
            return;
        }

        Console.WriteLine($"Promedio del grupo: {promedioGrupo:F2}");
        Console.WriteLine($"\nEstudiantes con promedio igual o mayor al promedio del grupo:");

        if (estudiantesDestacados.Count == 0)
        {
            Console.WriteLine("No hay estudiantes que cumplan con el criterio.");
            return;
        }

        foreach (var estudiante in estudiantesDestacados)
        {
            estudiante.MostrarInfo();
        }
    }
}