using CookbookSolution.models;
using CookbookSolution.Models; // ОСТАВЬ ТОЛЬКО ЭТОТ
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CookbookSolution
{
    public partial class MainWindow : Window
    {
        private CookbookDbContext _context;

        public MainWindow()
        {
            InitializeComponent();
            _context = new CookbookDbContext();
            LoadAllRecipes();
        }

        // Обработчики для placeholder в поиске
        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox.Text == "Поиск рецептов...")
            {
                SearchTextBox.Text = "";
                SearchTextBox.Foreground = SystemColors.WindowTextBrush;
            }
        }

        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                SearchTextBox.Text = "Поиск рецептов...";
                SearchTextBox.Foreground = Brushes.Gray;
            }
        }

        // 1. Показать все рецепты
        private void ShowAllRecipes_Click(object sender, RoutedEventArgs e)
        {
            LoadAllRecipes();
            StatusText.Text = "Загружены все рецепты";
        }

        // 2. Поиск рецептов
        private void SearchRecipes_Click(object sender, RoutedEventArgs e)
        {
            var searchTerm = SearchTextBox.Text.Trim();

            if (searchTerm == "Поиск рецептов..." || string.IsNullOrWhiteSpace(searchTerm))
            {
                LoadAllRecipes();
                return;
            }

            try
            {
                var recipes = _context.Рецепты
                    .Where(r => r.Title.Contains(searchTerm) ||
                               (r.Description != null && r.Description.Contains(searchTerm)) ||
                               r.Instructions.Contains(searchTerm))
                    .Include(r => r.RecipeIngredients)
                        .ThenInclude(ri => ri.Ingredient)
                    .Include(r => r.RecipeIngredients)
                        .ThenInclude(ri => ri.Unit)
                    .ToList();

                RecipesListBox.ItemsSource = recipes;
                StatusText.Text = $"Найдено рецептов: {recipes.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка");
            }
        }

        // 3. Загрузить все рецепты
        private void LoadAllRecipes()
        {
            try
            {
                var recipes = _context.Рецепты
                    .Include(r => r.RecipeIngredients)
                        .ThenInclude(ri => ri.Ingredient)
                    .Include(r => r.RecipeIngredients)
                        .ThenInclude(ri => ri.Unit)
                    .ToList();

                RecipesListBox.ItemsSource = recipes;
                StatusText.Text = $"Всего рецептов: {recipes.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки рецептов: {ex.Message}", "Ошибка");
                StatusText.Text = "Ошибка загрузки данных";
            }
        }

        // 4. Показать детали рецепта
        private void RecipesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RecipesListBox.SelectedItem is Recipe selectedRecipe)
            {
                ShowRecipeDetails(selectedRecipe);
            }
        }

        private void ShowRecipeDetails(Recipe recipe)
        {
            RecipeDetailsPanel.Visibility = Visibility.Visible;

            RecipeTitle.Text = recipe.Title;
            RecipeDescription.Text = recipe.Description ?? "Описание отсутствует";
            RecipeCookingTime.Text = recipe.CookingTime?.ToString() ?? "не указано";
            RecipeServings.Text = recipe.Servings?.ToString() ?? "не указано";
            RecipeInstructions.Text = recipe.Instructions;

            IngredientsList.ItemsSource = recipe.RecipeIngredients;
        }

        // 5. Добавить рецепт - УБРАЛ ЗАГЛУШКУ!
        private void AddRecipe_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditRecipeWindow(_context);
            if (addWindow.ShowDialog() == true)
            {
                LoadAllRecipes();
                StatusText.Text = "Рецепт успешно добавлен";
            }
        }

        // 6. Редактировать рецепт - УБРАЛ ЗАГЛУШКУ!
        private void EditRecipe_Click(object sender, RoutedEventArgs e)
        {
            if (RecipesListBox.SelectedItem is Recipe selectedRecipe)
            {
                // Перезагружаем рецепт с ингредиентами из базы
                var freshRecipe = _context.Рецепты
                    .Include(r => r.RecipeIngredients)
                        .ThenInclude(ri => ri.Ingredient)
                    .Include(r => r.RecipeIngredients)
                        .ThenInclude(ri => ri.Unit)
                    .FirstOrDefault(r => r.RecipeId == selectedRecipe.RecipeId);

                if (freshRecipe != null)
                {
                    var editWindow = new AddEditRecipeWindow(_context, freshRecipe);
                    if (editWindow.ShowDialog() == true)
                    {
                        LoadAllRecipes();
                        StatusText.Text = "Рецепт успешно обновлен";
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите рецепт для редактирования", "Внимание");
            }
        }

        // 7. Удалить рецепт - УЖЕ РАБОЧИЙ
        private void DeleteRecipe_Click(object sender, RoutedEventArgs e)
        {
            if (RecipesListBox.SelectedItem is Recipe selectedRecipe)
            {
                var result = MessageBox.Show($"Вы уверены что хотите удалить рецепт \"{selectedRecipe.Title}\"?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _context.Рецепты.Remove(selectedRecipe);
                        _context.SaveChanges();

                        LoadAllRecipes();
                        RecipeDetailsPanel.Visibility = Visibility.Collapsed;
                        StatusText.Text = "Рецепт успешно удален";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите рецепт для удаления", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            _context?.Dispose();
            base.OnClosed(e);
        }
    }
}