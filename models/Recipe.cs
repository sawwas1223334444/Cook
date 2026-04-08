using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CookbookSolution.models
{
    [Table("Рецепты")]
    public class Recipe
    {
        [Key]
        [Column("Код_рецепта")]
        public int RecipeId { get; set; }

        [Required]
        [Column("Название")]
        [MaxLength(255)]
        public string Title { get; set; }

        [Column("Описание")]
        public string? Description { get; set; }  

        [Required]
        [Column("Инструкция")]
        public string Instructions { get; set; }

        [Column("Время_приготовления")]
        public int? CookingTime { get; set; }

        [Column("Количество_порций")]
        public int? Servings { get; set; }

        [Column("Ссылка_на_фото")]
        [MaxLength(500)]
        public string? PhotoUrl { get; set; }  

        public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; }
    }
}
