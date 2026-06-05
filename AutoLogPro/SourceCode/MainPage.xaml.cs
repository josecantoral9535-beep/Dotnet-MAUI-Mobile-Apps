namespace AutoLogPro
{
    public partial class MainPage : ContentPage
    {
        // Variable para controlar el estado del contador de clics
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        // Método que se dispara al presionar el botón (Manejo de Eventos)
        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            // Lógica para actualizar el texto del botón dinámicamente según el número de clics
            if (count == 1)
                CounterBtn.Text = $"Presionado {count} vez";
            else
                CounterBtn.Text = $"Presionado {count} veces";

            // Notificación al lector de pantalla para mejorar la accesibilidad de mi aplicación
            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }
}