using System;
using System.Collections.Generic;
using System.Text;

namespace OnePiece_Labb2.ViewModels
{
    internal class CardLibraryViewModel
    {
        private readonly MainWindowViewModel? _mainWindowViewModel;


        public CardLibraryViewModel(MainWindowViewModel? mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;
        }
    }
}
