using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace GestionCursosYEstudiantes
{
    // 1) Clase abstracta Persona
    public abstract class Persona
    {
        public Guid Id { get; } = Guid.NewGuid(); // GUID autogenerado
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public decimal Promedio { get; set; } // Propiedad Promedio (decimal)

        protected Persona(string nombre, int edad, decimal promedio)
        {
            Nombre = nombre;
            Edad = edad;
            Promedio = promedio;
        }

        public abstract void MostrarInfo(); // Método abstracto
    }

    // 2) Clase Estudiante que hereda de Persona
    public class Estudiante : Persona
    {
        public Estudiante(string nombre, int edad, decimal promedio) : base(nombre, edad, promedio) { }

        // Implementación de MostrarInfo()
        public override void MostrarInfo()
        {
            Console.WriteLine($"Id: {Id}");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Edad: {Edad}");
            Console.WriteLine($"Promedio: {Promedio:F2}");
            Console.WriteLine(new string('-', 40));
        }
    }

    // 3) Clase Curso
    public class Curso
    {
        public string NombreCurso { get; set; }
        public List<Estudiante> ListaEstudiantes { get; } = new List<Estudiante>();

        public Curso(string nombreCurso)
        {
            NombreCurso = nombreCurso;
        }

        public void AgregarEstudiante(Estudiante estudiante)
        {
            if (estudiante == null)
                throw new ArgumentNullException(nameof(estudiante));

            ListaEstudiantes.Add(estudiante);
        }

        public void MostrarEstudiantes()
        {
            if (ListaEstudiantes.Count == 0)
            {
                Console.WriteLine("No hay estudiantes registrados aún.");
                return;
            }

            Console.WriteLine($"\n=== Estudiantes del curso \"{NombreCurso}\" ===");
            foreach (var e in ListaEstudiantes)
            {
                e.MostrarInfo();
            }
        }

        /// <summary>
        /// Devuelve una lista de estudiantes con promedio >= mínimo (default 8.0).
        /// </summary>
        public List<Estudiante> ObtenerMejoresEstudiantes(decimal minimo = 8.0m)
        {
            return ListaEstudiantes.Where(e => e.Promedio >= minimo).OrderByDescending(e => e.Promedio).ToList();
        }

        /// <summary>
        /// Devuelve una lista de estudiantes con promedio < mínimo (default 8.0).
        /// </summary>
        public List<Estudiante> ObtenerEstudiantesReprobados(decimal minimo = 8.0m)
        {
            return ListaEstudiantes.Where(e => e.Promedio < minimo).OrderBy(e => e.Promedio).ToList();
        }

        /// <summary>
        /// Devuelve el promedio del grupo y el listado de estudiantes con esa calificación o mayor.
        /// </summary>
        public (decimal PromedioGrupo, List<Estudiante> EstudiantesConPromedioOMayor) PromedioGrupo()
        {
            if (ListaEstudiantes.Count == 0)
                return (0m, new List<Estudiante>());

            var promedio = ListaEstudiantes.Average(e => e.Promedio);
            var mayores = ListaEstudiantes
                .Where(e => e.Promedio >= promedio)
                .OrderByDescending(e => e.Promedio)
                .ToList();

            return (Math.Round((decimal)promedio, 2), mayores);
        }
    }

    public static class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("===== Sistema de Gestión de Cursos y Estudiantes =====\n");

            // Crea un curso de ejemplo
            var curso = new Curso("Programación I");

            // Datos semilla opcionales (puedes comentar estas líneas si no quieres datos de ejemplo)
            curso.AgregarEstudiante(new Estudiante("Ana Pérez", 20, 9.1m));
            curso.AgregarEstudiante(new Estudiante("Luis Gómez", 22, 7.5m));
            curso.AgregarEstudiante(new Estudiante("María López", 19, 8.3m));
            curso.AgregarEstudiante(new Estudiante("Carlos Ruiz", 21, 6.9m));

            bool salir = false;
            while (!salir)
            {
                MostrarMenu(curso.NombreCurso);
                Console.Write("Elige una opción: ");
                var opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        AgregarEstudianteDesdeConsola(curso);
                        break;
                    case "2":
                        curso.MostrarEstudiantes();
                        break;
                    case "3":
                        MostrarMejores(curso);
                        break;
                    case "4":
                        MostrarReprobados(curso);
                        break;
                    case "5":
                        MostrarPromedioGrupo(curso);
                        break;
                    case "6":
                        Console.Write("¿Deseas cambiar el nombre del curso? (s/n): ");
                        var resp = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(resp) && resp.Trim().ToLower() == "s")
                        {
                            Console.Write("Nuevo nombre del curso: ");
                            var nuevo = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(nuevo))
                            {
                                curso.NombreCurso = nuevo.Trim();
                                Console.WriteLine("Nombre del curso actualizado.\n");
                            }
                            else
                            {
                                Console.WriteLine("Nombre inválido. No se realizaron cambios.\n");
                            }
                        }
                        break;
                    case "0":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intenta de nuevo.\n");
                        break;
                }
            }

            Console.WriteLine("\n¡Hasta luego!");
        }

        private static void MostrarMenu(string nombreCurso)
        {
            Console.WriteLine($"\n--- Curso actual: \"{nombreCurso}\" ---");
            Console.WriteLine("1) Agregar estudiante");
            Console.WriteLine("2) Mostrar estudiantes");
            Console.WriteLine("3) Obtener mejores estudiantes (≥ 8.0)");
            Console.WriteLine("4) Obtener estudiantes reprobados (< 8.0)");
            Console.WriteLine("5) Promedio del grupo y quienes lo alcanzan o superan");
            Console.WriteLine("6) Cambiar nombre del curso");
            Console.WriteLine("0) Salir");
        }

        private static void AgregarEstudianteDesdeConsola(Curso curso)
        {
            Console.WriteLine("\n=== Agregar estudiante ===");
            Console.Write("Nombre: ");
            var nombre = Console.ReadLine() ?? "";

            int edad = LeerEntero("Edad: ");
            decimal promedio = LeerDecimal("Promedio (usa punto o coma): ");

            try
            {
                var est = new Estudiante(nombre.Trim(), edad, promedio);
                curso.AgregarEstudiante(est);
                Console.WriteLine("Estudiante agregado correctamente.\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar estudiante: {ex.Message}\n");
            }
        }

        private static void MostrarMejores(Curso curso)
        {
            Console.WriteLine("\n=== Mejores estudiantes (≥ 8.0) ===");
            var mejores = curso.ObtenerMejoresEstudiantes();
            if (mejores.Count == 0)
            {
                Console.WriteLine("No hay estudiantes con promedio igual o superior a 8.0.");
                return;
            }

            foreach (var e in mejores)
            {
                Console.WriteLine($"{e.Nombre} | Edad: {e.Edad} | Promedio: {e.Promedio:F2} | Id: {e.Id}");
            }
        }

        private static void MostrarReprobados(Curso curso)
        {
            Console.WriteLine("\n=== Estudiantes reprobados (< 8.0) ===");
            var reprobados = curso.ObtenerEstudiantesReprobados();
            if (reprobados.Count == 0)
            {
                Console.WriteLine("No hay estudiantes reprobados.");
                return;
            }

            foreach (var e in reprobados)
            {
                Console.WriteLine($"{e.Nombre} | Edad: {e.Edad} | Promedio: {e.Promedio:F2} | Id: {e.Id}");
            }
        }

        private static void MostrarPromedioGrupo(Curso curso)
        {
            Console.WriteLine("\n=== Promedio del grupo ===");
            var (prom, arriba) = curso.PromedioGrupo();

            if (curso.ListaEstudiantes.Count == 0)
            {
                Console.WriteLine("No hay estudiantes en el curso.");
                return;
            }

            Console.WriteLine($"Promedio del grupo: {prom:F2}");
            Console.WriteLine("Estudiantes con promedio igual o mayor al promedio del grupo:");
            if (arriba.Count == 0)
            {
                Console.WriteLine("(Ninguno)");
                return;
            }

            foreach (var e in arriba)
            {
                Console.WriteLine($"{e.Nombre} | Promedio: {e.Promedio:F2}");
            }
        }

        // Helpers de lectura seguros

        private static int LeerEntero(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                var s = Console.ReadLine();
                if (int.TryParse(s, NumberStyles.Integer, CultureInfo.CurrentCulture, out var val))
                    return val;

                // Intenta con invariante
                if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out val))
                    return val;

                Console.WriteLine("Valor inválido. Intenta de nuevo.");
            }
        }

        private static decimal LeerDecimal(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                var s = (Console.ReadLine() ?? "").Trim();

                // Acepta coma o punto como separador decimal
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.CurrentCulture, out var d))
                    return d;

                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out d))
                    return d;

                // Reemplazo manual por si el usuario usa coma/punto distinto a la cultura actual
                var sSwap = s.Contains(',') ? s.Replace(',', '.') : s.Replace('.', ',');
                if (decimal.TryParse(sSwap, NumberStyles.Number, CultureInfo.CurrentCulture, out d))
                    return d;

                if (decimal.TryParse(sSwap, NumberStyles.Number, CultureInfo.InvariantCulture, out d))
                    return d;

                Console.WriteLine("Número inválido. Intenta de nuevo.");
            }
        }
    }
}
