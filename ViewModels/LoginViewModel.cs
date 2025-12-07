using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MAUI.Pages;

namespace MAUI.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        [ObservableProperty]
        private string email;
        [ObservableProperty]
        private string password;

        [RelayCommand]
        public async Task NavigateToRegisterPageAsync() =>
            await Shell.Current.GoToAsync(nameof(RegisterPage));  
    }
}
