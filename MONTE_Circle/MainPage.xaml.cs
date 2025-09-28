namespace MONTE_Circle
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void GetStartedClicked(object? sender, EventArgs e)
        {
            SemanticScreenReader.Announce(GetStartedBtn.Text);

            Navigation.PushAsync(new MainScreen());
        }
    }
}
