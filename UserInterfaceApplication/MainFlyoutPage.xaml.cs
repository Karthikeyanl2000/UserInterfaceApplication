using Microsoft.Maui.Controls;

namespace UserInterfaceApplication
{
    public partial class MainFlyoutPage : FlyoutPage
    {
        public MainFlyoutPage()
        {
            InitializeComponent();
        }

        private void OnHomeClicked(object sender, EventArgs e)
        {
            Detail = new NavigationPage(new HomePage());
            IsPresented = false;
        }

        private void OnAboutClicked(object sender, EventArgs e)
        {
            Detail = new NavigationPage(new ContentPage
            {
                Title = "About",
                Content = new StackLayout
                {
                    Children =
                    {
                        new Label { Text = "About this app.", VerticalOptions = LayoutOptions.CenterAndExpand, HorizontalOptions = LayoutOptions.CenterAndExpand }
                    }
                }
            });
            IsPresented = false;
        }
        private void OnTabsClicked(object sender, EventArgs e)
        {
            Detail = new NavigationPage(new MainTabbedPage());
            IsPresented = false;
        }
    }
}
