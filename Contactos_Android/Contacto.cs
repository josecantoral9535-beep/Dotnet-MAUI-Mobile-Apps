namespace Contactos_Android
{
    public class Contacto
    {
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; } // 1. Nuevo campo Dirección

        public Contacto(string nombre, string telefono, string correo, string direccion)
        {
            Nombre = nombre;
            Telefono = telefono;
            Correo = correo;
            Direccion = direccion;
        }
    }
}