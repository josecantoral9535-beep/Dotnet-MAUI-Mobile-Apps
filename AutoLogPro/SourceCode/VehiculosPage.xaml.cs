using AutoLogPro.Models;
using Microsoft.Maui.Graphics.Text;
using static System.Net.Mime.MediaTypeNames;

namespace AutoLogPro.Views;

public partial class VehiculosPage : ContentPage
{
    public VehiculosPage()
    {
        // Inicializo los componentes visuales de la página
        InitializeComponent();

        // Cargo la lista de vehículos desde la base de datos al iniciar la vista
        CargarVehiculos();
    }

    // Método para la operación "CREATE" del CRUD con validación de datos
    async void GuardarVehiculo(object? sender, EventArgs e)
    {
        // Implementé una validación básica para asegurar que no se guarden registros vacíos
        // Esto mejora la integridad de la base de datos y la UX del usuario
        if (string.IsNullOrWhiteSpace(marcaEntry.Text) ||
            string.IsNullOrWhiteSpace(modeloEntry.Text))
        {
            await DisplayAlert("Error", "Completa los campos", "OK");
            return;
        }

        // Mapeo los datos de los controles Entry a un nuevo objeto de tipo Vehiculo
        Vehiculo vehiculo = new Vehiculo
        {
            Marca = marcaEntry.Text,
            Modelo = modeloEntry.Text,
            Año = Convert.ToInt32(anioEntry.Text),
            Placas = placasEntry.Text
        };

        // Inserto el nuevo registro en la base de datos SQLite de forma asíncrona
        await App.Database!.AddVehiculo(vehiculo);

        await DisplayAlert("Éxito", "Vehículo guardado", "OK");

        // Limpio el formulario para facilitar la entrada de nuevos registros
        marcaEntry.Text = "";
        modeloEntry.Text = "";
        anioEntry.Text = "";
        placasEntry.Text = "";

        // Refresco la lista visual para mostrar el vehículo recién agregado
        CargarVehiculos();
    }

    // Método para la operación "READ" (Listado general)
    async void CargarVehiculos()
    {
        // Obtengo todos los vehículos de la base de datos y los enlazo al control de lista
        vehiculosList.ItemsSource = await App.Database!.GetVehiculos();
    }

    // Método para la operación "DELETE"
    async void EliminarVehiculo(object? sender, EventArgs e)
    {
        Button boton = (Button)sender!;
        // Recupero el objeto Vehiculo vinculado al botón mediante su CommandParameter
        Vehiculo vehiculo = (Vehiculo)boton.CommandParameter;

        // Elimino el registro de la base de datos
        await App.Database!.DeleteVehiculo(vehiculo);

        // Actualizo la interfaz
        CargarVehiculos();
    }

    // Implementación de Navegación Jerárquica (Push)
    async void AbrirMantenimientos(object? sender, EventArgs e)
    {
        Button boton = (Button)sender!;
        Vehiculo vehiculo = (Vehiculo)boton.CommandParameter;

        // Navego a la página de mantenimientos pasando el objeto seleccionado por constructor
        // Esto permite filtrar los servicios por cada vehículo específico
        await Navigation.PushAsync(new MantenimientoPage(vehiculo));
    }

    // Método para la operación "UPDATE" (Edición rápida)
    async void EditarVehiculo(object? sender, EventArgs e)
    {
        Button boton = (Button)sender!;
        Vehiculo vehiculo = (Vehiculo)boton.CommandParameter;

        // Utilizo cuadros de diálogo (DisplayPrompt) para editar datos sin cambiar de pantalla
        string nuevaMarca = await DisplayPromptAsync("Editar Vehículo", "Nueva marca:", initialValue: vehiculo.Marca);
        if (nuevaMarca == null) return;

        string nuevoModelo = await DisplayPromptAsync("Editar Vehículo", "Nuevo modelo:", initialValue: vehiculo.Modelo);
        if (nuevoModelo == null) return;

        // Actualizo los valores del objeto y guardo los cambios en SQLite
        vehiculo.Marca = nuevaMarca;
        vehiculo.Modelo = nuevoModelo;

        await App.Database!.UpdateVehiculo(vehiculo);
        CargarVehiculos();
    }

    // Manejo de Multimedia (Fotos) para personalizar cada vehículo
    async void SubirFoto(object? sender, EventArgs e)
    {
        try
        {
            // Utilizo el FilePicker de MAUI para seleccionar imágenes del sistema de archivos
            var foto = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Selecciona una foto"
            });

            if (foto == null) return;

            Button boton = (Button)sender!;
            Vehiculo vehiculo = (Vehiculo)boton.CommandParameter;

            // Guardo la ruta completa del archivo en el campo Foto del modelo
            vehiculo.Foto = foto.FullPath;

            await App.Database!.UpdateVehiculo(vehiculo);
            CargarVehiculos();
        }
        catch
        {
            await DisplayAlert("Error", "No se pudo cargar la foto", "OK");
        }
    }

    // Implementación de búsqueda dinámica (Manejo de eventos TextChanged)
    async void BuscarVehiculo(object? sender, TextChangedEventArgs e)
    {
        // Recupero la lista completa de la base de datos
        var lista = await App.Database!.GetVehiculos();

        // Filtro los resultados en tiempo real usando LINQ según el texto ingresado
        // Transformo a minúsculas (ToLower) para que la búsqueda no sea sensible a mayúsculas
        vehiculosList.ItemsSource = lista.Where(v =>
                v.Marca.ToLower().Contains(e.NewTextValue!.ToLower()));
    }
}