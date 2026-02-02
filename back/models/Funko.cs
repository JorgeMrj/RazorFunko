using back.Models;

namespace back.models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


[Table("funkos")]
public class Funko 
{
    private const string IMG_DEFAULT = "default.png";
        
    [Key] 
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
    public int Id { get; set; }
        

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres")]
    [Column("nombre", TypeName = "varchar(100)")] 
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 10000, ErrorMessage = "El precio debe estar entre 0.01 y 10000")]
    [Column("precio", TypeName = "decimal(18,2)")]
    public double Precio { get; set; }
        
    public int CategoriaId { get; set; }

    public Categoria? Categoria { get; set; }
        
    public string Imagen { get; set; } = IMG_DEFAULT;

    public bool IsDeleted { get; set; } 
        
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; init; } = DateTime.UtcNow;


}
