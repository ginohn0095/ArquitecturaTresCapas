using ArquitecturaTresCapas.Datos;
using ArquitecturaTresCapas.Models;
using System;
using System.Collections.Generic;

namespace ArquitecturaTresCapas.Negocio
{
    public class AlumnoService
    {
        private readonly IAlumnoRepository _repository;

        public AlumnoService(IAlumnoRepository repository)
        {
            _repository = repository;
        }

        public void CrearAlumno(Alumno alumno)
        {
            if (string.IsNullOrWhiteSpace(alumno.Nombre))
                throw new Exception("El nombre es obligatorio");

            _repository.Crear(alumno);
        }

        public List<Alumno> ObtenerAlumnos()
        {
            return _repository.Leer();
        }

        public Alumno BuscarAlumno(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public void ActualizarAlumno(Alumno alumno)
        {
            _repository.Actualizar(alumno);
        }

        public void EliminarAlumno(int id)
        {
            _repository.Eliminar(id);
        }
    }



}

