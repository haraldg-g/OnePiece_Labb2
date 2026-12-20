using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.Dialogs;
using OnePiece_Labb2.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace OnePiece_Labb2.ViewModels
{
    internal class CollectionViewModel
    {
        private readonly OnePieceContext _onePieceContext;
        private readonly MainWindowViewModel? _mainWindowViewModel;

        public ObservableCollection<CollectionCard> CollectionCards { get; set; } = new();

        public CollectionViewModel(MainWindowViewModel? mainWindowViewModel, OnePieceContext onePieceContext)
        {
            _mainWindowViewModel = mainWindowViewModel;
            _onePieceContext = onePieceContext;

        }

        public async Task OpenCollectionAsync(Collection collection)
        {
            _mainWindowViewModel?.SelectedCollection = collection;
            await LoadCollectionCardsAsync();
            _mainWindowViewModel.ChangeCurrentView(_mainWindowViewModel.CollectionViewModel);
        }

        public async Task OpenCreateCollection()
        {
            var viewModel = new CreateCollectionViewModel(_onePieceContext);
            var window = new CreateCollectionDialog(viewModel);

            window.Owner = System.Windows.Application.Current.MainWindow;
            bool? result = window.ShowDialog();

            if (result == true && viewModel.CreatedCollection != null)
            {
                await OpenCollectionAsync(viewModel.CreatedCollection);
            }

        }

        private async Task LoadCollectionCardsAsync()
        {
            CollectionCards.Clear();

            var collectionCards = await _onePieceContext.CollectionCards
                .Include(cc => cc.CardVersion)
                    .ThenInclude(cv => cv.Card)
                .Where(cc => cc.CollectionID == _mainWindowViewModel.SelectedCollection.CollectionID)
                .ToListAsync();

            foreach (var card in collectionCards)
            {
                CollectionCards.Add(card);
            }
        }
    }
}
