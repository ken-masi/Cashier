namespace Wow;

public partial class SidebarView : ContentView
{
	// So each page can tell the sidebar which tab is active
	public string ActivePage
	{
		set => SetActivePage(value);
	}

	public SidebarView()
	{
		InitializeComponent();
	}

	private void SetActivePage(string page)
	{
		HomeTab.BackgroundColor = Colors.Transparent;
		OrdersTab.BackgroundColor = Colors.Transparent;
		PendingTab.BackgroundColor = Colors.Transparent;
		HistoryTab.BackgroundColor = Colors.Transparent;

		switch (page)
		{
			case "Home":
				HomeTab.BackgroundColor = Color.FromArgb("#F0FFF0");
				break;
			case "Orders":
				OrdersTab.BackgroundColor = Color.FromArgb("#FFF3E0");
				break;
			case "Pending":
				PendingTab.BackgroundColor = Color.FromArgb("#FFF3E0");
				break;
			case "History":
				HistoryTab.BackgroundColor = Color.FromArgb("#FFF3E0");
				break;
		}
	}

	private async void OnHomeClicked(object sender, EventArgs e)
	{
		if (Application.Current?.MainPage is NavigationPage nav)
			await nav.PushAsync(new ProductInventoryPage());
	}

	private async void OnOrdersClicked(object sender, EventArgs e)
	{
		if (Application.Current?.MainPage is NavigationPage nav)
			await nav.PushAsync(new OrderingPage());
	}

	private async void OnPendingClicked(object sender, EventArgs e)
	{
		if (Application.Current?.MainPage is NavigationPage nav)
			await nav.PushAsync(new PendingOrdersPage());
	}

	private async void OnHistoryClicked(object sender, EventArgs e)
	{
		if (Application.Current?.MainPage is NavigationPage nav)
			await nav.PushAsync(new HistoryPage());
	}

	private async void OnLogoutClicked(object sender, EventArgs e)
	{
		bool confirm = await Application.Current!.MainPage!
			.DisplayAlert("Logout", "Are you sure you want to logout?", "Yes", "No");
		if (confirm)
			Application.Current.MainPage = new NavigationPage(new LoginPage());
	}
}