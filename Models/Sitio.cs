using SQLite;

namespace PM2Examen.Models
{
    // Requisito de la rúbrica: "Clase sitios (Imagen, latitud, longitud, descripción)"
    public class Sitio
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Descripcion { get; set; }

        public double Latitud { get; set; }

        public double Longitud { get; set; }

        // La imagen se guarda como texto Base64 dentro de la misma fila de SQLite
        // (forma más simple/básica que guardar la ruta de un archivo aparte)
        public string ImagenBase64 { get; set; }
    }
}
