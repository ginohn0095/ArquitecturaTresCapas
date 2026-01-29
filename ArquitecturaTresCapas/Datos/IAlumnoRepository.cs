using ArquitecturaTresCapas.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArquitecturaTresCapas.Datos
{
    public interface IAlumnoRepository
    {
        
        void Crear(Alumno alumno);
        List<Alumno> Leer();
        Alumno ObtenerPorId(int id);
        void Actualizar(Alumno alumno);
        void Eliminar(int id);
    }
}

