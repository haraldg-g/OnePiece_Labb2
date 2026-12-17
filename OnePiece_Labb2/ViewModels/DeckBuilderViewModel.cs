using System;
using System.Collections.Generic;
using System.Text;

namespace OnePiece_Labb2.ViewModels
{
    class DeckBuilderViewModel
    {
        private readonly MainWindowViewModel? _mainWindowViewModel;


        public DeckBuilderViewModel(MainWindowViewModel? mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;
        }
    }
}
