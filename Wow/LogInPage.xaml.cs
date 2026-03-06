namespace Wow;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}

	private async void OnLoginClicked(object sender, EventArgs e)
	{
		// Get input values
		string username = UsernameEntry.Text?.Trim();
		string password = PasswordEntry.Text;

		// Basic validation
		if (string.IsNullOrWhiteSpace(username))
		{
			await DisplayAlert("Validation Error", "Please enter your username.", "OK");
			return;
		}

		if (string.IsNullOrWhiteSpace(password))
		{
			await DisplayAlert("Validation Error", "Please enter your password.", "OK");
			return;
		}

		// TODO: Replace with real database login check later
		// For now, navigate to the appropriate page
		// Example:
		// await Navigation.PushAsync(new HomePage());
		await Navigation.PushAsync(new ProductInventoryPage());	

		await DisplayAlert("Login", $"Welcome, {username}!", "OK");
	}
}