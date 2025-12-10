using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace ShoesShop
{
    public partial class EditProductPage : Page
    {
        private Product selected;
        private bool isNewProduct;

        public EditProductPage(Product selected)
        {
            InitializeComponent();
            this.selected = selected;
            this.isNewProduct = false;
            InitializePage();
        }

        public EditProductPage()
        {
            InitializeComponent();
            this.selected = new Product();
            this.isNewProduct = true;
            InitializePage();
        }

        private void InitializePage()
        {
            LoadData();
            this.DataContext = selected;
        }

        private void LoadData()
        {
            var db = ShoesShopDBEntities.GetInstance();
            ComboBox_Category.ItemsSource = db.ProductCategory.ToList();
            ComboBox_Manufacturer.ItemsSource = db.ProductManufacturer.ToList();
            ComboBox_Supplier.ItemsSource = db.ProductSupplier.ToList();
        }

        private void Button_SelectPhotoPath_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Изображения (*.png;*.jpg)|*.png;*.jpg"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    BitmapImage img = new BitmapImage(new Uri(dialog.FileName));
                    if (img.PixelWidth > 300 || img.PixelHeight > 200)
                    {
                        MessageBox.Show("Разрешение изображения слишком большое! Максимум: 300x200 пикселей.",
                                        "Ошибка размера", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    selected.ProductPhotoPath = dialog.FileName;
                    BindingOperations.GetBindingExpression(Image_Icon, Image.SourceProperty)?.UpdateTarget();
                }
                catch (Exception)
                {
                    MessageBox.Show("Не удалось загрузить изображение.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Button_Save_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(selected.ProductName))
                errors.AppendLine("Наименование не может быть пустым!");

            if (string.IsNullOrWhiteSpace(selected.ProductArticle))
                errors.AppendLine("Артикул не может быть пустым!");

            if (selected.ProductCategory == null)
                errors.AppendLine("Выберите категорию!");

            if (string.IsNullOrWhiteSpace(selected.ProductDescription))
                errors.AppendLine("Описание не может быть пустым!");

            if (selected.ProductManufacturer == null)
                errors.AppendLine("Выберите производителя!");

            if (selected.ProductSupplier == null)
                errors.AppendLine("Выберите поставщика!");

            if (selected.ProductPrice < 0)
                errors.AppendLine("Цена не может быть отрицательной!");

            if (string.IsNullOrWhiteSpace(selected.ProductUnit))
                errors.AppendLine("Укажите единицу измерения!");

            if (selected.ProductInStock < 0)
                errors.AppendLine("Количество на складе не может быть отрицательным!");

            if (selected.ProductDiscount < 0 || selected.ProductDiscount > 100)
                errors.AppendLine("Скидка должна быть в диапазоне от 0 до 100!");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Логика сохранения изображения
            if (!string.IsNullOrEmpty(selected.ProductPhotoPath) && selected.ProductPhotoPath.Contains(":\\"))
            {
                try
                {
                    string fileName = System.IO.Path.GetFileName(selected.ProductPhotoPath);
                    string destPath = System.IO.Path.Combine(Environment.CurrentDirectory, fileName);

                    if (File.Exists(selected.ProductPhotoPath))
                    {
                        if (!File.Exists(destPath))
                        {
                            File.Copy(selected.ProductPhotoPath, destPath, true);
                        }
                        else
                        {
                            // Если файл с таким именем уже есть, но это не тот же самый файл
                            if (selected.ProductPhotoPath != destPath)
                            {
                                MessageBox.Show("Изображение с таким именем уже существует в папке приложения. Будет использовано существующее.",
                                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                        }
                        selected.ProductPhotoPath = fileName;
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Ошибка при копировании изображения в папку приложения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            try
            {
                if (isNewProduct)
                {
                    ShoesShopDBEntities.GetInstance().Product.Add(selected);
                }

                ShoesShopDBEntities.GetInstance().SaveChanges();
                MessageBox.Show("Информация успешно сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении в базу данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
