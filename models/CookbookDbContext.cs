using CookbookSolution.models;
using CookbookSolution.Models;
using Microsoft.EntityFrameworkCore;

namespace CookbookSolution.Models
{
    public class CookbookDbContext : DbContext
    {
        public DbSet<Recipe> Рецепты { get; set; }
        public DbSet<Ingredient> Ингредиенты { get; set; }
        public DbSet<Unit> Единицы_измерения { get; set; }
        public DbSet<RecipeIngredient> Ингредиенты_в_рецептах { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // ЗАМЕНИ ПАРОЛЬ НА СВОЙ!
                string connectionString = "server=localhost;database=cookbook1_db;user=root;password=root1;";
                optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RecipeIngredient>()
                .HasOne(ri => ri.Recipe)
                .WithMany(r => r.RecipeIngredients)
                .HasForeignKey(ri => ri.RecipeId);

            modelBuilder.Entity<RecipeIngredient>()
                .HasOne(ri => ri.Ingredient)
                .WithMany(i => i.RecipeIngredients)
                .HasForeignKey(ri => ri.IngredientId);

            modelBuilder.Entity<RecipeIngredient>()
                .HasOne(ri => ri.Unit)
                .WithMany(u => u.RecipeIngredients)
                .HasForeignKey(ri => ri.UnitId);
        }
    }
}
