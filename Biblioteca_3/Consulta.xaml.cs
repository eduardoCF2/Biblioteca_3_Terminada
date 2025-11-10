namespace Biblioteca_3;

public partial class Consulta : ContentPage
{
    public Consulta()
    {
        InitializeComponent();
    }

    private void OnRadioButtonCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        var selectedRadioButton = sender as RadioButton;
        if (selectedRadioButton == null || !selectedRadioButton.IsChecked)
            return;

        // Limpiar listas e imagen
        lvTitulo.ItemsSource = null;
        lvAutorEditorial.ItemsSource = null;
        ImagenPortada.Source = null;

        string selectedOption = selectedRadioButton.Content.ToString();

        if (selectedOption == "Autor")
        {
            var autores = Biblioteca.libros.Values
                .Select(libro => libro.Autor)
                .Distinct()
                .ToList();

            lvAutorEditorial.ItemsSource = autores;
        }
        else if (selectedOption == "Editorial")
        {
            var editoriales = Biblioteca.libros.Values
                .Select(libro => libro.Editorial)
                .Distinct()
                .ToList();

            lvAutorEditorial.ItemsSource = editoriales;
        }
    }

    private void lvTitulos_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item == null)
            return;

        string tituloSeleccionado = e.Item.ToString();
        if (Biblioteca.libros.TryGetValue(tituloSeleccionado, out var libro))
        {
            ImagenPortada.Source = libro.Portada; // si Libro.Portada es ImageSource
        }

        ((ListView)sender).SelectedItem = null; // deseleccionar
    }

    private void lvAutores_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item == null)
            return;

        string valorSeleccionado = e.Item.ToString();

        var titulos = new List<string>();

        if (rbAutor.IsChecked)
        {
            titulos = Biblioteca.libros.Values
                .Where(l => l.Autor == valorSeleccionado)
                .Select(l => l.Titulo)
                .ToList();
        }
        else if (rbEditorial.IsChecked)
        {
            titulos = Biblioteca.libros.Values
                .Where(l => l.Editorial == valorSeleccionado)
                .Select(l => l.Titulo)
                .ToList();
        }

        lvTitulo.ItemsSource = titulos;
    }
}
