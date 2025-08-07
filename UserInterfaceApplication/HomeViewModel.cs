using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;

namespace UserInterfaceApplication
{
    public class HomeViewModel : BindableObject
    {
        private ObservableCollection<Item> _items;
        public ObservableCollection<Item> Items
        {
            get => _items;
            set
            {
                _items = value;
                OnPropertyChanged();
            }
        }

        public HomeViewModel()
        {
            Items = new ObservableCollection<Item>
            {
                new Item { Name = "Item 1", Description = "This is the first item." },
                new Item { Name = "Item 2", Description = "This is the second item." },
                new Item { Name = "Item 3", Description = "This is the third item." }
            };
        }
    }

    public class Item
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
