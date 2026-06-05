using SQLite;
using AutoLogPro.Models;

namespace AutoLogPro.Data
{
    public class Database
    {
        // Definición del objeto de conexión asíncrona para no bloquear la interfaz de usuario
        SQLiteAsyncConnection db;

        // El constructor recibe la ruta del archivo .db configurada en App.xaml.cs
        public Database(string path)
        {
            // Inicializo la conexión con la ruta proporcionada
            db = new SQLiteAsyncConnection(path);

            // Creación automática de las tablas basadas en mis clases de Modelo (POCOs)
            // Uso .Wait() para asegurar que las tablas existan antes de cualquier operación
            db.CreateTableAsync<Vehiculo>().Wait();
            db.CreateTableAsync<Mantenimiento>().Wait();
        }

        // ============================================================
        // MÓDULO DE VEHÍCULOS (Operaciones CRUD)
        // ============================================================

        // Create: Inserta un nuevo objeto Vehiculo en la tabla correspondiente
        public Task<int> AddVehiculo(Vehiculo vehiculo)
        {
            return db.InsertAsync(vehiculo);
        }

        // Read: Obtengo la lista completa de vehículos almacenados
        public Task<List<Vehiculo>> GetVehiculos()
        {
            return db.Table<Vehiculo>().ToListAsync();
        }

        // Delete: Elimina un registro específico basándose en su Primary Key (Id)
        public Task<int> DeleteVehiculo(Vehiculo vehiculo)
        {
            return db.DeleteAsync(vehiculo);
        }

        // Update: Actualiza los campos de un vehículo existente
        public Task<int> UpdateVehiculo(Vehiculo vehiculo)
        {
            return db.UpdateAsync(vehiculo);
        }

        // ============================================================
        // MÓDULO DE MANTENIMIENTOS (Relación de Tablas)
        // ============================================================

        // Create: Registro de un nuevo servicio preventivo o correctivo
        public Task<int> AddMantenimiento(Mantenimiento mantenimiento)
        {
            return db.InsertAsync(mantenimiento);
        }

        // Read (Filtrado): Aquí implementé lógica de filtrado mediante expresiones Lambda
        // Solo recupero los mantenimientos que pertenecen a un vehículo específico (Llave Foránea)
        public Task<List<Mantenimiento>> GetMantenimientos(int vehiculoId)
        {
            return db.Table<Mantenimiento>()
                .Where(x => x.VehiculoId == vehiculoId)
                .ToListAsync();
        }

        // Delete: Remueve el registro de mantenimiento seleccionado
        public Task<int> DeleteMantenimiento(Mantenimiento mantenimiento)
        {
            return db.DeleteAsync(mantenimiento);
        }

        // Update: Modifica datos de un servicio ya registrado (ej. corregir el costo)
        public Task<int> UpdateMantenimiento(Mantenimiento mantenimiento)
        {
            return db.UpdateAsync(mantenimiento);
        }
    }
}