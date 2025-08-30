using System.Text.Json.Serialization;

namespace WebEstudianteApi.Entities
{
    public class Estudiante
    {
        public string EstudianteID { get; set; }
        public string Nombre { get; set; }
        public string Carrera { get; set; }
    }
}
