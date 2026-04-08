using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CookbookSolution.models
{
    [Table("Ингредиенты")]
    public class Ingredient
    {
        [Key]
        [Column("Код_ингредиента")]
        public int IngredientId { get; set; }

        [Required]
        [Column("Название")]
        [MaxLength(255)]
        public string Name { get; set; }

        public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; }
    }
}
