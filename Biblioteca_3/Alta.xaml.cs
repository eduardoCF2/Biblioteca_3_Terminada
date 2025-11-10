namespace Biblioteca_3;

public partial class Alta : ContentPage
{
    string rutaImagenPortada;

    public Alta()
    {
        InitializeComponent();
    }

    private async void Guardar_Clicked(object sender, EventArgs e)
    {
        string tituloLibro = titulo.Text?.Trim() ?? string.Empty;
        string autorLibro = autor.Text?.Trim() ?? string.Empty;
        string editorialLibro = editorial.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(tituloLibro) ||
            string.IsNullOrEmpty(autorLibro) ||
            string.IsNullOrEmpty(editorialLibro) ||
            rutaImagenPortada == null)
        {
            await DisplayAlert("Error", "Por favor, complete todos los campos.", "OK");
            return;
        }

        // Usa el nombre correcto: libros (minúscula)
        if (!Biblioteca.libros.ContainsKey(tituloLibro))
        {
            // Usa la clase anidada: Biblioteca.Libro
            Biblioteca.Libro nuevoLibro = new Biblioteca.Libro
            {
                Titulo = tituloLibro,
                Autor = autorLibro
                // Nota: tu clase Libro no tiene Editorial ni Portada
            };

            Biblioteca.libros.Add(tituloLibro, nuevoLibro);
            await DisplayAlert("Éxito", "Libro guardado correctamente.", "OK");
            Limpiar_Campos();
        }
        else
        {
            await DisplayAlert("Error", "El libro ya existe en la biblioteca.", "OK");
        }
    }

    private async void SeleccionarPortada_Clicked(object sender, EventArgs e)
    {
        try
        {
            var resultado = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Seleccione la imagen de la portada",
                FileTypes = FilePickerFileType.Images
            });
            if (resultado != null)
            {
                rutaImagenPortada = resultado.FullPath;
                var stream = await resultado.OpenReadAsync();
                portadaImage.Source = ImageSource.FromStream(() => stream);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo seleccionar la imagen: {ex.Message}", "OK");
        }
    }

    private void Limpiar_Clicked(object sender, EventArgs e)
    {
        Limpiar_Campos();
    }

    private void Limpiar_Campos()
    {
        titulo.Text = string.Empty;
        autor.Text = string.Empty;
        editorial.Text = string.Empty;
        portadaImage = null;
        rutaImagenPortada = null;
    }
}