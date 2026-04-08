using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CookbookSolution.models
{
    [Table("Ингредиенты_в_рецептах")]
    public class RecipeIngredient
    {
        [Key]
        [Column("Код_связи")]
        public int LinkId { get; set; }

        [Column("Код_рецепта")]
        public int RecipeId { get; set; }

        [Column("Код_ингредиента")]
        public int IngredientId { get; set; }

        [Column("Количество")]
        public decimal? Quantity { get; set; }

        [Column("Код_единицы")]
        public int? UnitId { get; set; }

        [ForeignKey("RecipeId")]
        public virtual Recipe Recipe { get; set; }

        [ForeignKey("IngredientId")]
        public virtual Ingredient Ingredient { get; set; }

        [ForeignKey("UnitId")]
        public virtual Unit Unit { get; set; }
    }
}
