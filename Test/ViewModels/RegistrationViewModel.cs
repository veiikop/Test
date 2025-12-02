using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Models;
using Test.Service;

namespace Test.ViewModels
{
    public partial class RegistrationViewModel : ObservableObject
    {
        private readonly IUserService _userService;

        public RegistrationViewModel() { }
        public RegistrationViewModel(IUserService userService)
        {
            _userService = userService;
        }
        

        [ObservableProperty]
        private string _name = String.Empty;
        [ObservableProperty]
        private string _email = String.Empty;
        [ObservableProperty]
        private string _password = String.Empty;
        [ObservableProperty]
        private bool _acceptTerms;
        [ObservableProperty]
        private bool _isBusy;
        [ObservableProperty]
        private string _statusMessage = String.Empty;

        [RelayCommand(CanExecute = nameof(CanRegister))]
        private async Task Register()
        {
            _isBusy = true;
            _statusMessage = "Регистрация...";

            try
            {
                await Task.Delay(1000);
                var user = new User(_name, _email, _password);
                _userService.RegisterAsync(user);
                _statusMessage = "Регистрация успешна";
                Shell.Current.GoToAsync("MainPage");
            }
            catch (Exception ex)
            {
                _statusMessage = $"Ошибка: {ex.Message}";
            }
            finally
            {
                _isBusy = false;
            }
        
        }

        private bool CanRegister => !_isBusy && _acceptTerms;
    }
}
