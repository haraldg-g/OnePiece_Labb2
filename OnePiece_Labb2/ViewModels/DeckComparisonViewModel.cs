using System;
using System.Collections.Generic;
using System.Text;

namespace OnePiece_Labb2.ViewModels
{
    class DeckComparisonViewModel
    {

        private readonly MainWindowViewModel? _mainWindowViewModel;
        public DeckComparisonViewModel(MainWindowViewModel? mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;
        }
    }
}
