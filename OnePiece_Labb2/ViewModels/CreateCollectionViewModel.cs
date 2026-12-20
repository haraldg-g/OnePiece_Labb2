using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.Command;
using OnePiece_Labb2.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnePiece_Labb2.ViewModels
{
    internal class CreateCollectionViewModel : ViewModelBase
    {
        private string _collectionName = string.Empty;
        private readonly OnePieceContext _onePieceContext;

        public event Action? CollectionCreated;
        public Collection? CreatedCollection { get; set; }
        public RelayCommand CreateCollectionCommand { get; }

        public string CollectionName
        {
            get => _collectionName;
            set
            {
                if (SetProperty(ref _collectionName, value))
                {
                    CreateCollectionCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public CreateCollectionViewModel(OnePieceContext onePieceContext)
        {

            _onePieceContext = onePieceContext;
            CreateCollectionCommand = new RelayCommand(CreateCollection, CanCreateCollection);

        }

        private async void CreateCollection(object? obj)
        {
            Collection collection = new()
            {
                CollectionName = CollectionName
            };

            CreatedCollection = collection;

            _onePieceContext.Collections.Add(collection);

            await _onePieceContext.SaveChangesAsync();

            CollectionCreated?.Invoke();



        }

        private bool CanCreateCollection(object? arg)
        {
            return !string.IsNullOrWhiteSpace(CollectionName) && CollectionName.Length <= 100;
        }


    }
}
