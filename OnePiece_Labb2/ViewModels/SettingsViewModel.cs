using System;
using System.Collections.Generic;
using System.Text;

namespace OnePiece_Labb2.ViewModels
{
    class SettingsViewModel
    {

        private readonly MainWindowViewModel? _mainWindowViewModel;


        public SettingsViewModel(MainWindowViewModel? mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;
        }
    }
}
