using CommunityToolkit.Mvvm.ComponentModel;
using HomeDashboard.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeDashboard.Models.Contexts
{
    public partial class SessionContext : ObservableObject
    {
        [ObservableProperty]
        public partial ViewModelBase? CurrentViewModel { get; set; }

        public SessionContext()
        {

        }
    }
}
