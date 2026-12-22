using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.Command;
using OnePiece_Labb2.Dialogs;
using OnePiece_Labb2.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace OnePiece_Labb2.ViewModels
{
    internal class CollectionViewModel : ViewModelBase
    {

        public RelayCommand OpenCreateCollectionCommand { get; }

        private readonly MainWindowViewModel? _mainWindowViewModel;

        public ObservableCollection<CollectionCard> CollectionCards { get; set; } = new();
        public ObservableCollection<Collection> Collections { get; set; } = new();


        public CollectionViewModel(MainWindowViewModel? mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;

            OpenCreateCollectionCommand = new RelayCommand(OpenCreateCollectionButton);
        }

        private async void OpenCreateCollectionButton(object? obj)
        {
            await OpenCreateCollection();
        }

        public async Task OpenCollectionAsync(Collection collection)
        {
            await LoadCollectionsAsync();
            _mainWindowViewModel.SelectedCollection = Collections.FirstOrDefault(c => c.CollectionID == collection.CollectionID);
            await LoadCollectionCardsAsync();
            _mainWindowViewModel.ChangeCurrentView(_mainWindowViewModel.CollectionViewModel);
        }

        public async Task OpenCreateCollection()
        {
            var viewModel = new CreateCollectionViewModel(Collections);
            var window = new CreateCollectionDialog(viewModel);

            window.Owner = System.Windows.Application.Current.MainWindow;
            bool? result = window.ShowDialog();

            if (result == true && viewModel.CreatedCollection != null)
            {
                await OpenCollectionAsync(viewModel.CreatedCollection);
            }

        }

        public async Task LoadCollectionCardsAsync()
        {
            await using var context = new OnePieceContext();

            CollectionCards.Clear();

            var selectedCollection = _mainWindowViewModel?.SelectedCollection;

            if (selectedCollection == null)
                return;

            var collectionCards = await context.CollectionCards
                .Include(cc => cc.CardVersion)
                    .ThenInclude(cv => cv.Card)
                .Where(cc => cc.CollectionID == selectedCollection.CollectionID)
                .ToListAsync();

            foreach (var card in collectionCards)
            {
                CollectionCards.Add(card);
            }

        }

        public async Task LoadCollectionsAsync()
        {
            await using var context = new OnePieceContext();
            var collections = await context.Collections.ToListAsync();

            Collections.Clear();

            foreach (var collection in collections)
            {
                Collections.Add(collection);
            }
        }


    }
}
