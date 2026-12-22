using Microsoft.EntityFrameworkCore;
using OnePiece_Labb2.Command;
using OnePiece_Labb2.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace OnePiece_Labb2.ViewModels
{
    internal class CreateCollectionViewModel : ViewModelBase
    {
        private string _collectionName = string.Empty;

        public ObservableCollection<Collection> Collections { get; }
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

        public CreateCollectionViewModel(ObservableCollection<Collection> collections)
        {

            CreateCollectionCommand = new RelayCommand(CreateCollection, CanCreateCollection);
            Collections = collections;


        }

        private async void CreateCollection(object? obj)
        {
            await using var context = new OnePieceContext();

            Collection collection = new()
            {
                CollectionName = CollectionName
            };

            context.Collections.Add(collection);

            await context.SaveChangesAsync();

            CreatedCollection = collection;
            CollectionCreated?.Invoke();

        }

        private bool CanCreateCollection(object? arg)
        {
            return !string.IsNullOrWhiteSpace(CollectionName) && CollectionName.Length <= 100;
        }

        
    }
}
