using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppAula.Entidades
{
    public class Estudiantes
    {
        public int Id { get; set; }
        public string Apellidos { get; set; }
        public string Nombres { get; set; }
        public string? Direccion { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public double Promedio { get; set; }
        public int CursoId { get; set; }    // FK
        public Cursos? Curso { get; set; }   // Relació }
    }
}