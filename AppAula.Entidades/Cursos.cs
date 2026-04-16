namespace AppAula.Entidades
{
    public class Cursos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public List<Estudiantes>? EstudianteList { get; set; }
    }
}
