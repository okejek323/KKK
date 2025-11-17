namespace KKK;

public partial class CardPage : ContentPage
{
    public CardPage(string name, string age)
    {
        InitializeComponent();
        ahaNameLabel.Text = name;
        ahaAgeLabel.Text = age;
    }
    private async void ComeBack_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}