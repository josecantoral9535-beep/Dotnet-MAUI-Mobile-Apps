using AutoLogPro.Data;

namespace AutoLogPro;

public partial class App : Application
{
    // Declaro la base de datos como estática para poder consultarla desde cualquier página de la app
    public static Database? Database;

    public App()
    {
        InitializeComponent();

        // Determino la ruta local del dispositivo donde se creará el archivo de SQLite
        // Uso FileSystem.AppDataDirectory para que funcione tanto en Android como en Windows
        string dbPath = Path.Combine(
            FileSystem.AppDataDirectory,
            "autolog.db");

        // Instancio mi clase de base de datos pasando la ruta del archivo
        Database = new Database(dbPath);

        // Establezco AppShell como la página principal para habilitar la navegación por menú lateral
        MainPage = new AppShell();
    }
}