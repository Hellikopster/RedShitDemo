using System;
using System.Windows.Input;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.Input;
using Practice2.Entities;
using Practice2.Services;
using Practice2.ViewModels;
using ReactiveUI;

namespace Practice2.ViewModels
{
    public class RegistrationViewModel : ViewModelBase, IDisposable
    {
        private string _login = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoading = false;
        private string _passwordChar;
        private string _fullName;
        private int _selectedRoleIndex;
        private readonly MainWindowViewModel _mainWindowViewModel;
        private readonly DatabaseService _dbService;
        private Bitmap _eyeButtonIcon;
        private readonly Bitmap _openEyeIcon;
        private readonly Bitmap _closeEyeIcon;


        public RegistrationViewModel(MainWindowViewModel mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;
            _dbService = new DatabaseService();
            PasswordChar = "*";
            _openEyeIcon = new Bitmap("Assets/open_eye.png");
            _closeEyeIcon = new Bitmap("Assets/close_eye.png");
            EyeButtonIcon = _closeEyeIcon;

            TogglePasswordVisibility = new RelayCommand(() =>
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

            OpenLoginView = new RelayCommand(() =>
            {
               _mainWindowViewModel.OpenLoginView(); 
            });

            RegistrationCommand = new RelayCommand(async() =>
            {
                if(_login == string.Empty || _password == string.Empty || _fullName == string.Empty)
                {
                    ErrorMessage = "Поля не могут быть пустыми";
                }
                else if(await _dbService.UserLoginExists(Login))
                {
                    ErrorMessage = "Этот логин уже зарегистрирован";
                }
                else
                {
                    User user = new User {
                        FullName = FullName,
                        Login = Login,
                        Password = Password,
                        Role = RoleDisplayNames[_selectedRoleIndex]
                    };
                    if(!await _dbService.AddUser(user))
                    {
                        ErrorMessage = "Ошибка добавления пользователя";
                    }
                    else
                    {
                        _mainWindowViewModel.LoginSuccessful(user);
                    }
                }
            });
        }

        public string SelectedRole;

        public ICommand TogglePasswordVisibility { get; }
        public ICommand OpenLoginView { get; }
        public ICommand RegistrationCommand { get; }

        public string[] RoleDisplayNames => new[]
        {
            "Менеджер", "Авторизированный клиент"
        };

        public string RegistrationButtonText => IsLoading ? "Загрузка..." : "Зарегистрироваться";

        public int SelectedRoleIndex
        {
            get => _selectedRoleIndex;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedRoleIndex, value);
                SelectedRole = RoleDisplayNames[value];
            }
        }

        public Bitmap EyeButtonIcon
        {
            get => _eyeButtonIcon;
            set => this.RaiseAndSetIfChanged(ref _eyeButtonIcon, value);
        }

        public string FullName
        {
            get => _fullName;
            set => this.RaiseAndSetIfChanged(ref _fullName, value);
        }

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

        public void Dispose()
        {
            _dbService.Dispose();
        }
    }    
}

