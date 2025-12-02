using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Models;

namespace Test.ViewModels
{
    partial class UsersViewModel : ObservableObject
    {
        [ObservableProperty]
        ObservableCollection<User> _users = new ObservableCollection<User>
        {
            new User("ivanov", "ivanov124", "ivanov@gmail.com"),
            new User("petrov", "petrov124", "petrov@gmail.com"),
            new User("smirnova", "smirnova124", "smirnova@gmail.com", true)
        };

        [ObservableProperty]
        User _selectedUser;
    }
}
