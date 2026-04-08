using CookbookSolution.models;
using CookbookSolution.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;

namespace CookbookSolution
{
    public partial class AddEditRecipeWindow : Window
    {
        private CookbookDbContext _context;
        private Recipe _recipe;
        private bool _isEditMode;

        public AddEditRecipeWindow(CookbookDbContext context, Recipe recipe = null)
        {
            InitializeComponent();
            _context = context;

            if (recipe != null)
            {
                // Режим редактирования
                _recipe = recipe;
                _isEditMode = true;
                Title = "Редактирование рецепта";
            }
            else
            {
                // Режим добавления
                _recipe = new Recipe();
                _isEditMode = false;
                Title = "Добавление рецепта";
            }

            DataContext = _recipe;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(_recipe.Title))
                {
                    MessageBox.Show("Введите название рецепта", "Ошибка");
                    return;
                }

                if (string.IsNullOrWhiteSpace(_recipe.Instructions))
                {
                    MessageBox.Show("Введите инструкцию приготовления", "Ошибка");
                    return;
                }

                if (_isEditMode)
                {
                    // Обновление существующего рецепта
                    _context.Рецепты.Update(_recipe);
                }
                else
                {
                    // Добавление нового рецепта
                    _context.Рецепты.Add(_recipe);
                }

                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}