using SQLite;

namespace AutoLogPro.Models
{
    // Esta clase representa la tabla "Mantenimiento" en mi base de datos local
    public class Mantenimiento
    {
        // Atributo de SQLite para definir la llave primaria con incremento automático
        // Esto garantiza que cada registro de servicio tenga un identificador único
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // Esta propiedad actúa como mi llave foránea para relacionar el servicio con un coche
        // Es fundamental para cumplir con la lógica relacional del proyecto
        public int VehiculoId { get; set; }

        // Nombre del servicio realizado (ej: Cambio de aceite, Frenos)
        public string Servicio { get; set; } = "";

        // Uso el tipo double para permitir decimales en los costos de reparación
        public double Costo { get; set; }

        // Almaceno la fecha exacta en la que se realizó el mantenimiento
        public DateTime Fecha { get; set; }

        // Campo opcional para que el usuario agregue detalles adicionales sobre el trabajo
        public string Notas { get; set; } = "";
    }
}