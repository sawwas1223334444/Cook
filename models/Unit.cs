using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CookbookSolution.models
{
    [Table("Единицы_измерения")]
    public class Unit
    {
        [Key]
        [Column("Код_единицы")]
        public int UnitId { get; set; }

        [Required]
        [Column("Название")]
        [MaxLength(50)]
        public string Name { get; set; }

        public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; }
    }
}
