using AutoLogPro.Models;

namespace AutoLogPro.Views;

public partial class MantenimientoPage : ContentPage
{
    // Variable local para mantener la referencia del vehículo al que se le asocia el mantenimiento
    Vehiculo vehiculoSeleccionado;

    // Constructor que recibe el objeto Vehiculo como parámetro para filtrar los registros
    public MantenimientoPage(Vehiculo vehiculo)
    {
        InitializeComponent();

        // Asigno el vehículo recibido a mi variable local
        vehiculoSeleccionado = vehiculo;

        // Llamo al método para listar los registros existentes tan pronto carga la página
        CargarMantenimientos();
    }

    // Método asíncrono para la operación "CREATE" del CRUD
    async void GuardarMantenimiento(object? sender, EventArgs e)
    {
        // Instancio un nuevo objeto de tipo Mantenimiento capturando los datos de la interfaz
        Mantenimiento mantenimiento = new Mantenimiento
        {
            // Vinculo el mantenimiento con el ID del vehículo actual (Llave foránea)
            VehiculoId = vehiculoSeleccionado.Id,
            Servicio = servicioEntry.Text!,
            // Convierto el texto de la entrada a tipo Double para el manejo de moneda
            Costo = Convert.ToDouble(costoEntry.Text),
            Fecha = DateTime.Now,
            Notas = notasEntry.Text!
        };

        // Persisto el objeto en la base de datos SQLite mediante el método AddMantenimiento
        await App.Database!.AddMantenimiento(mantenimiento);

        // Feedback visual para el usuario (Mejora la UX)
        await DisplayAlert("Éxito", "Mantenimiento guardado", "OK");

        // Limpieza de los campos (Entry) para permitir un nuevo registro
        servicioEntry.Text = "";
        costoEntry.Text = "";
        notasEntry.Text = "";

        // Refresco la lista para mostrar el nuevo registro inmediatamente
        CargarMantenimientos();
    }

    // Método para la operación "READ" del CRUD
    async void CargarMantenimientos()
    {
        // Consulto la base de datos filtrando solo los mantenimientos del vehículo seleccionado
        // El resultado se asigna directamente al ItemsSource del CollectionView/ListView
        mantenimientoList.ItemsSource =
            await App.Database!
            .GetMantenimientos(vehiculoSeleccionado.Id);
    }

    // Método para la operación "DELETE" del CRUD
    async void EliminarMantenimiento(object? sender, EventArgs e)
    {
        // Obtengo el botón que disparó el evento para extraer el objeto asociado
        Button boton = (Button)sender!;

        // Recupero el objeto Mantenimiento vinculado al CommandParameter del botón
        Mantenimiento mantenimiento = (Mantenimiento)boton.CommandParameter;

        // Ejecuto la eliminación física en la base de datos
        await App.Database!.DeleteMantenimiento(mantenimiento);

        // Actualizo la interfaz para reflejar el cambio
        CargarMantenimientos();
    }

    // Método para la operación "UPDATE" del CRUD
    async void EditarMantenimiento(object? sender, EventArgs e)
    {
        Button boton = (Button)sender!;

        // Recupero el registro que el usuario desea modificar
        Mantenimiento mantenimiento = (Mantenimiento)boton.CommandParameter;

        // Solicito el nuevo dato mediante un cuadro de diálogo emergente (Prompt)
        string nuevoServicio =
            await DisplayPromptAsync(
                "Editar",
                "Nuevo servicio:",
                initialValue: mantenimiento.Servicio);

        // Si el usuario cancela o deja vacío, detengo la ejecución
        if (nuevoServicio == null)
            return;

        // Actualizo el valor en el objeto y lo mando a la base de datos
        mantenimiento.Servicio = nuevoServicio;

        await App.Database!.UpdateMantenimiento(mantenimiento);

        // Refresco la lista con los datos actualizados
        CargarMantenimientos();
    }
}