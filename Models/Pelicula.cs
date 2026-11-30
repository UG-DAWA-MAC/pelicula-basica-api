namespace PeliculaBasicaApi.Models
{
    public class Pelicula
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public bool Disponible { get; set; }
    }
}
