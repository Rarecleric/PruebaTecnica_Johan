using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica_Johan.Modelo
{
    
    public class Producto
    {
        public int Id { get; set; }

        [Required]
        
        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        [Range(1, double.MaxValue)]

        public decimal Precio { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public bool Estado { get; set; }
    }

}
