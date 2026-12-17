using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace OnePiece_Labb2.ViewModels
{
    internal class MainWindowViewModel : ViewModelBase
    {
        private object? _currentView;

        public CardLibraryViewModel? CardLibraryViewModel { get; }


        public object? CurrentView
        {
            get => _currentView;
            set
            {
                if (SetProperty(ref _currentView, value))
                {
                    RaisePropertyChanged();
                    RaisePropertyChanged();
                }
            }
        }

        public MainWindowViewModel()
        {
            CardLibraryViewModel = new CardLibraryViewModel(this);


            CurrentView = CardLibraryViewModel;  
            

        }
    }
}
