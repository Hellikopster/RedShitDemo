using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.Input;
using Practice2.Services;
using ReactiveUI;
using System;
using System.IO;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Practice2.ViewModels
{
    public class LoginViewModel : ViewModelBase, IDisposable
    {
        private string _login = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoading = false;
        private readonly MainWindowViewModel _mainWindowViewModel;
        private readonly DatabaseService _dbService;
        private readonly Bitmap _openEyeIcon;
        private readonly Bitmap _closeEyeIcon;

        public LoginViewModel(MainWindowViewModel mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;
            _dbService = new DatabaseService();
            
            // var canLogin = this.WhenAnyValue(
            //     x => x.Login,
            //     x => x.Password,
            //     x => x.IsLoading,
            //     (login, password, isLoading) => 
            //         !string.IsNullOrWhiteSpace(login) && 
            //         !string.IsNullOrWhiteSpace(password) &&
            //         !isLoading
            // );
            // LoginCommand = ReactiveCommand.CreateFromTask(ExecuteLoginAsync);
            
            LoginCommand = new RelayCommand(ExecuteLoginAsync);

            PasswordChar = "*";
            _openEyeIcon = new Bitmap("Assets/open_eye.png");
            _closeEyeIcon = new Bitmap("Assets/close_eye.png");
            EyeButtonIcon = _closeEyeIcon;
            
            TogglePasswordVisibility = new RelayCommand(async () =>
            {
                if(PasswordChar == "*")
                {
                    EyeButtonIcon = _openEyeIcon;
                    PasswordChar = "";
                }
                else
                {
                    EyeButtonIcon = _closeEyeIcon;
                    PasswordChar = "*";
                }
            });
            OpenRegistrationView = new RelayCommand(() =>
            {
                _mainWindowViewModel.OpenRegistrationView();
            });
        }

        private Bitmap _eyeButtonIcon;
        public Bitmap EyeButtonIcon
        {
            get => _eyeButtonIcon;
            set => this.RaiseAndSetIfChanged(ref _eyeButtonIcon, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand TogglePasswordVisibility { get; }
        public ICommand OpenRegistrationView { get; }

        private string _passwordChar;
        public string PasswordChar
        {
            get => _passwordChar;
            set => this.RaiseAndSetIfChanged(ref _passwordChar, value);
        }

        public string Login 
        { 
            get => _login; 
            set => this.RaiseAndSetIfChanged(ref _login, value);
        }

        public string Password 
        { 
            get => _password; 
            set => this.RaiseAndSetIfChanged(ref _password, value);
        }

        public string ErrorMessage 
        { 
            get => _errorMessage; 
            set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => this.RaiseAndSetIfChanged(ref _isLoading, value);
        }

        // Свойство для текста кнопки
        public string LoginButtonText => IsLoading ? "Загрузка..." : "Войти";

        // public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> LoginCommand { get; }

        private async void ExecuteLoginAsync()
        {
            ErrorMessage = string.Empty;
            IsLoading = true;

            try
            {
                var user = await _dbService.AuthenticateUserAsync(Login, Password);

                if (user != null)
                {
                    _mainWindowViewModel.LoginSuccessful(user);
                }
                else
                {
                    ErrorMessage = "Ошибка: Неверный логин или пароль.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка подключения: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        public void Dispose()
        {
            _dbService.Dispose();
        }
    }
}