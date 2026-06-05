using SQLite;

namespace AutoLogPro.Models;

public class Vehiculo
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Marca { get; set; } = "";
    public string Modelo { get; set; } = "";
    public int Año { get; set; }
    public string Placas { get; set; } = "";

    public string? Foto { get; set; }

    public string Imagen
    {
        get
        {
            if (!string.IsNullOrEmpty(Foto))
                return Foto;

            return Marca.ToLower() + ".png";
        }
    }
}