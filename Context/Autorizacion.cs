using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PracticaAPI_03.Context
{
    public class Autorizacion
    {
        [Key]
        public int id { get; set; }

        [Required]
        [StringLength(200)]
        public string nombreAfiliado { get; set; }

        [Required]
        [StringLength(15)]
        public string documentoAfiliado { get; set; }

        [Required]
        [Column(TypeName = "INT")]
        public int idServicioAutorizado{ get; set; }

        [Required]
        public bool estado { get; set; }

        public DateTime? created_at { get; set; } = DateTime.Now;

        public DateTime? updated_at { get; set; }
    }
}
