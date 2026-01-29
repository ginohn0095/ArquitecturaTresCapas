using ArquitecturaTresCapas.Datos;
using ArquitecturaTresCapas.Models;
using ArquitecturaTresCapas.Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArquitecturaTresCapas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IAlumnoRepository repo = new AlumnoRepository();
            AlumnoService service = new AlumnoService(repo);

            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("=== CRUD ALUMNOS ===");
                Console.WriteLine("1. Crear");
                Console.WriteLine("2. Listar");
                Console.WriteLine("3. Buscar");
                Console.WriteLine("4. Actualizar");
                Console.WriteLine("5. Eliminar");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Alumno nuevo = new Alumno();
                        Console.Write("ID: ");
                        nuevo.IdAlumno = int.Parse(Console.ReadLine());
                        Console.Write("Nombre: ");
                        nuevo.Nombre = Console.ReadLine();
                        Console.Write("Edad: ");
                        nuevo.Edad = int.Parse(Console.ReadLine());
                        Console.Write("Carrera: ");
                        nuevo.Carrera = Console.ReadLine();
                        service.CrearAlumno(nuevo);
                        break;

                    case 2:
                        foreach (var a in service.ObtenerAlumnos())
                            Console.WriteLine($"{a.IdAlumno} - {a.Nombre}");
                        Console.ReadKey();
                        break;

                    case 3:
                        Console.Write("ID a buscar: ");
                        int idBuscar = int.Parse(Console.ReadLine());
                        var alumno = service.BuscarAlumno(idBuscar);
                        if (alumno != null)
                            Console.WriteLine(alumno.Nombre);
                        else
                            Console.WriteLine("No encontrado");
                        Console.ReadKey();
                        break;

                    case 4:
                        Alumno actualizar = new Alumno();
                        Console.Write("ID: ");
                        actualizar.IdAlumno = int.Parse(Console.ReadLine());
                        Console.Write("Nombre nuevo: ");
                        actualizar.Nombre = Console.ReadLine();
                        Console.Write("Edad nueva: ");
                        actualizar.Edad = int.Parse(Console.ReadLine());
                        Console.Write("Carrera nueva: ");
                        actualizar.Carrera = Console.ReadLine();
                        service.ActualizarAlumno(actualizar);
                        break;

                    case 5:
                        Console.Write("ID a eliminar: ");
                        int idEliminar = int.Parse(Console.ReadLine());
                        service.EliminarAlumno(idEliminar);
                        break;
                }

            } while (opcion != 0);
        }
    }
}
