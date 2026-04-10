using System;
using Practice2.Views;
using ReactiveUI;

namespace Practice2.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private ViewModelBase _contentViewModel;

        public MainWindowViewModel()
        {
            _contentViewModel = new LoginViewModel(this);
        }

        public ViewModelBase ContentViewModel
        {
            get => _contentViewModel;
            private set => this.RaiseAndSetIfChanged(ref _contentViewModel, value);
        }

        private void DisposeDBService()
        {
            if(ContentViewModel is IDisposable)
            {
                ((IDisposable)ContentViewModel).Dispose();
            }
        }

        public void OpenLoginView()
        {
            DisposeDBService();
            ContentViewModel = new LoginViewModel(this);
        }

        public void OpenRegistrationView()
        {
            DisposeDBService();
            ContentViewModel = new RegistrationViewModel(this);
        }

        public void LoginSuccessful(Entities.User user) // Явно указываем пространство имен
        {
            ContentViewModel = new ProductListViewModel(user, this);
        }

        public void Logout()
        {
            ContentViewModel = new LoginViewModel(this);
        }
    }
}