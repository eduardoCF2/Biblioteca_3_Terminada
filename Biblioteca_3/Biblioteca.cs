
public static class Biblioteca
{

    public class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Editorial { get; set; }   // ✅ añadida
        public ImageSource Portada { get; set; } // puedes dejarla pública
    }

    public static Dictionary<string, Libro> libros = new Dictionary<string, Libro>();

    static Biblioteca()
    {
        libros.Add("Fahrenheit 451", new Libro { Titulo = "Fahrenheit 451", Autor = "Ray Bradbury" });
        libros.Add("Un mundo feliz", new Libro { Titulo = "Un mundo feliz", Autor = "Aldous Huxley" });
        libros.Add("Rebelion en la granja", new Libro { Titulo = "Rebelión en la granja", Autor = "George Orwell" });
        libros.Add("Los cuentos de Canterbury", new Libro { Titulo = "Los cuentos de Canterbury", Autor = "Geoffrey Chaucer" });
    }

    public static string ObtenerLibro(string titulo)
    {
        if (libros.TryGetValue(titulo, out Libro libro))
            return $"Título: {libro.Titulo}, Autor: {libro.Autor}";
        else
            return "Libro no encontrado.";
    }

    public static List<string> ObtenerTodos()
    {
        List<string> lista = new List<string>();
        foreach (var libro in libros.Values)
        {
            lista.Add($"Título: {libro.Titulo}, Autor: {libro.Autor}");
        }
        return lista;
    }
}

