using Smart_Marking.Infrastructure;
using Smart_Marking.Services;
using Smart_Marking.Models; // Убедись, что путь верный
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace Smart_Marking.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Product> Catalog { get; set; }
        public ObservableCollection<PrintTask> PrintQueue { get; set; } = new();

        private string _selectedCategory = "Все";
        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged();
                ApplyFilter();
            }
        }

        private Product _selectedProduct;
        public Product SelectedProduct
        {
            get => _selectedProduct;
            set { _selectedProduct = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> Categories { get; set; } = new();
       
        private List<Product> _allProducts = new();

        public string _currentPage = "Marking";
        public string CurrentPage
        {
            get => _currentPage;
            set { _currentPage = value; OnPropertyChanged("CurrentPage"); }
        }

        //Команды

        public ICommand AddToPlanCommand { get; }
        public ICommand ChangePageCommand { get; }
        public ICommand RemoveTaskCommand { get; }
        public ICommand PrintCommand { get; }
        public ICommand AddNewProductCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand SaveDatabaseCommand { get; }

        public MainViewModel()
        {

            LoadData();

            ChangePageCommand = new RelayCommand<string>(page => CurrentPage = page);
            AddToPlanCommand = new RelayCommand<Product>(product =>
            {
                if (product == null) return;

                var (start, expiry) = TimeService.GetMarkingDates(product.ShelfLifeHours);
                int qty = product.QuantityToPrepare > 0 ? product.QuantityToPrepare : 1;

                var existing = PrintQueue.FirstOrDefault(t => t.Name == product.Name && t.ExpiryDate == expiry);
                if (existing != null) existing.Quantity += qty;
                else PrintQueue.Add(new PrintTask { Name = product.Name, StartDate = start, ExpiryDate = expiry, Quantity = qty });

                product.QuantityToPrepare = 0;

                CommandManager.InvalidateRequerySuggested();

            });
            RemoveTaskCommand = new RelayCommand<PrintTask>(task => PrintQueue.Remove(task));
            PrintCommand = new RelayCommand<DataTemplate>(template =>
            {
                new PrintService().Print(PrintQueue, template);
                PrintQueue.Clear();
                CommandManager.InvalidateRequerySuggested();
            }, _ => PrintQueue.Count > 0);
            AddNewProductCommand = new RelayCommand<object>(_ =>
            {
                var newProduct = new Product
                {
                    Name = "Новый продукт",
                    Category = "Прочее",
                    ShelfLifeHours = 24
                };

                _allProducts.Add(newProduct);
                SelectedCategory = "Все";
            });
            DeleteProductCommand = new RelayCommand<Product>(product =>
            {
                if (product == null) return;
                if (MessageBox.Show($"Удалить {product.Name}?", "БД", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using var db = new MarkingDbContext();
                    db.Products.Remove(product);
                    db.SaveChanges();

                    Catalog.Remove(product);
                    _allProducts.Remove(product);
                }
            });
            SaveDatabaseCommand = new RelayCommand<object>(_ =>
            {
                using var db = new MarkingDbContext();
                foreach (var p in _allProducts)
                {
                    if (p.Id == 0) db.Products.Add(p);
                    else db.Products.Update(p);
                }
                db.SaveChanges();
                UpdateCategories();
                LoadData();
            });
        }

        private void LoadData()
        {
            using var db = new MarkingDbContext();
            db.Database.EnsureCreated();

            _allProducts = db.Products.ToList();
            Categories.Clear();
            Categories.Add("Все");
            foreach (var cat in _allProducts.Select(p => p.Category).Distinct())
            {
                Categories.Add(cat);
            }
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var filtered = _selectedCategory == "Все"
                ? _allProducts
                : _allProducts.Where(p => p.Category == _selectedCategory);

            Catalog = new ObservableCollection<Product>(filtered);
            OnPropertyChanged(nameof(Catalog));
        }
        private void UpdateCategories()
        {
            var current = SelectedCategory;
            Categories.Clear();
            Categories.Add("Все");

            var distinctCategories = _allProducts
                .Select(p => p.Category)
                .Distinct()
                .Where(c => !string.IsNullOrEmpty(c));

            foreach(var cat in distinctCategories)
            {
                Categories.Add(cat);
            }

            SelectedCategory = Categories.Contains(current) ? current : "Все";
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}