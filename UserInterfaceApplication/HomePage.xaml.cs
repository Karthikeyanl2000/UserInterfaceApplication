using Microsoft.Maui.Controls;
using System;
using UserInterfaceApplication;

namespace UserInterfaceApplication
{
    public partial class HomePage : ContentPage
    {
        public HomeViewModel ViewModel { get; set; }

        public HomePage()
        {
            InitializeComponent();
            ViewModel = new HomeViewModel();
            BindingContext = ViewModel;
            ItemsView.ItemsSource = ViewModel.Items;
        }

        private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count > 0 && e.CurrentSelection[0] is Item selectedItem)
            {
                await DisplayAlert("Item Selected", $"Name: {selectedItem.Name}\nDescription: {selectedItem.Description}", "OK");
                ((CollectionView)sender).SelectedItem = null;
            }
        }
    }
}
