using ArquitecturaTresCapas.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArquitecturaTresCapas.Datos
{


    public class AlumnoRepository : IAlumnoRepository
    {
        private List<Alumno> alumnos = new List<Alumno>();

        public void Crear(Alumno alumno)
        {
            alumnos.Add(alumno);
        }

        public List<Alumno> Leer()
        {
            return alumnos;
        }

        public Alumno ObtenerPorId(int id)
        {
            return alumnos.FirstOrDefault(a => a.IdAlumno == id);
        }

        public void Actualizar(Alumno alumno)
        {
            Alumno existente = ObtenerPorId(alumno.IdAlumno);
            if (existente != null)
            {
                existente.Nombre = alumno.Nombre;
                existente.Edad = alumno.Edad;
                existente.Carrera = alumno.Carrera;
            }
        }

        public void Eliminar(int id)
        {
            Alumno alumno = ObtenerPorId(id);
            if (alumno != null)
                alumnos.Remove(alumno);
        }
    }
}
    



