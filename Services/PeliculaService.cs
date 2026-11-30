using PeliculaBasicaApi.Models;

namespace PeliculaBasicaApi.Services
{
    public class PeliculaService
    {
        private readonly List<Pelicula> peliculas = new()
        {
            new Pelicula { Id = 1, Titulo = "Náufrago", Director = "Robert Zemeckis", Disponible = true },
            new Pelicula { Id = 2, Titulo = "127 horas", Director = "Danny Boyle", Disponible = false },
            new Pelicula { Id = 3, Titulo = "Hasta el último hombre", Director = "Mel Gibson", Disponible = true }
        };

        public List<Pelicula> ObtenerTodos()
        {
            return peliculas;
        }

        public Pelicula? ObtenerPorId(int id)
        {
            return peliculas.FirstOrDefault(p => p.Id == id);
        }

        public Pelicula Agregar(Pelicula nuevaPelicula)
        {
            nuevaPelicula.Id = peliculas.Count > 0
                ? peliculas.Max(p => p.Id) + 1
                : 1;

            peliculas.Add(nuevaPelicula);

            return nuevaPelicula;
        }
    }
}
