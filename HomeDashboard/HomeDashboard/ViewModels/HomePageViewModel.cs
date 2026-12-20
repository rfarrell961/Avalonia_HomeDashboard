using HomeDashboard.Models.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeDashboard.ViewModels
{
    public class HomePageViewModel : ViewModelBase
    {
        public CalendarContext Calendar { get; }

        public HomePageViewModel(CalendarContext calendar)
        {
            Calendar = calendar;
        }
    }
}
