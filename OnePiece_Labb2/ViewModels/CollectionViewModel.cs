using System;
using System.Collections.Generic;
using System.Text;

namespace OnePiece_Labb2.ViewModels
{
    internal class CollectionViewModel
    {

        private readonly MainWindowViewModel? _mainWindowViewModel;

        public CollectionViewModel(MainWindowViewModel? mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;
        }
    }
}
