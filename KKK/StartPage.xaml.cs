namespace KKK;

public partial class StartPage : ContentPage
{
    public StartPage()
    {
        InitializeComponent();
    }
    private async void DisplayCardButton_Clicked(object? sender, EventArgs e)
    {
        if (NameEntry.Text is not null && AgeEntry is not null && Convert.ToInt32(AgeEntry.Text) > 10)
        {
            await Navigation.PushAsync(new CardPage(NameEntry.Text, AgeEntry.Text));
        }
        else
        {
            await DisplayAlert("Blad", "Wprowadz poprawne dane!", "OK");
        }
    }
}