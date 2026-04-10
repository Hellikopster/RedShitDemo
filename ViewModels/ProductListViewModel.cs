using ReactiveUI;
using System.Collections.ObjectModel;
using System.Linq;
using System;
using System.Threading.Tasks;
using Practice2.Entities;
using Practice2.Services;
using Avalonia.Input;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

namespace Practice2.ViewModels
{
    public class ProductListViewModel : ViewModelBase
    {
        private MainWindowViewModel _mainWindowViewModel;
        private readonly User _currentUser;
        private readonly DatabaseService _dbService;
        private string _searchFilter = string.Empty;
        private string _selectedSort = "NAME_ASC";
        private ObservableCollection<Product> _products = new ObservableCollection<Product>();
        private int _selectedSortIndex;
        private bool _isLoading;
        private Product? _selectedProduct;

        public ProductListViewModel(User user, MainWindowViewModel mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;
            _currentUser = user;
            _dbService = new DatabaseService();
            
            // Загружаем товары асинхронно
            _ = LoadProductsAsync();
            _selectedSortIndex = 0;
            
            // LogoutCommand = ReactiveCommand.Create(() => { });
            LogoutCommand = new RelayCommand(_mainWindowViewModel.Logout);
            
            // Обновляем при изменении свойств
            this.WhenAnyValue(x => x.SearchFilter)
                .Subscribe(async _ => await UpdateProductsAsync());
                
            this.WhenAnyValue(x => x.SelectedSort)
                .Subscribe(async _ => await UpdateProductsAsync());

            // Команда удаления товара
            DeleteProductCommand = new RelayCommand(async () =>
            {
                if(_selectedProduct != null)
                {

                    if(await _dbService.DeleteProductAsync(_selectedProduct.ProductArticle))
                    {
                        _products.Remove(_selectedProduct);
                    }
                }
            });
        }

        public ICommand DeleteProductCommand { get; }

        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set => this.RaiseAndSetIfChanged(ref _selectedProduct, value);
        }

        public ObservableCollection<Product> Products
        {
            get => _products;
            private set => this.RaiseAndSetIfChanged(ref _products, value);
        }

        public string SearchFilter
        {
            get => _searchFilter;
            set => this.RaiseAndSetIfChanged(ref _searchFilter, value);
        }

        public string SelectedSort
        {
            get => _selectedSort;
            set => this.RaiseAndSetIfChanged(ref _selectedSort, value);
        }

        public int SelectedSortIndex
        {
            get => _selectedSortIndex;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedSortIndex, value);
                SelectedSort = value switch
                {
                    0 => "NAME_ASC",
                    1 => "NAME_DESC",
                    2 => "PRICE_ASC",
                    3 => "PRICE_DESC",
                    4 => "STOCK_ASC",
                    5 => "STOCK_DESC",
                    _ => "NAME_ASC"
                };
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => this.RaiseAndSetIfChanged(ref _isLoading, value);
        }

        public string[] SortOptions => new[]
        {
            "NAME_ASC", "NAME_DESC", "PRICE_ASC", "PRICE_DESC", "STOCK_ASC", "STOCK_DESC"
        };

        public string[] SortDisplayNames => new[]
        {
            "По имени (А-Я)", "По имени (Я-А)", "По цене (↑)", "По цене (↓)", "По остатку (↑)", "По остатку (↓)"
        };

        public bool IsAdmin => _currentUser.Role == "Администратор";
        public string WelcomeText => $"Добро пожаловать, {_currentUser.FullName} ({_currentUser.Role})";

        // public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> LogoutCommand { get; }
        public ICommand LogoutCommand { get; }

        private async Task LoadProductsAsync()
        {
            IsLoading = true;
            try
            {
                Products = await _dbService.GetProductsAsync("", SelectedSort);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки товаров: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task UpdateProductsAsync()
        {
            if (IsAdmin)
            {
                Products = await _dbService.GetProductsAsync(SearchFilter, SelectedSort);
            }
            else
            {
                Products = await _dbService.GetProductsAsync("", "NAME_ASC");
            }
        }
    }
}