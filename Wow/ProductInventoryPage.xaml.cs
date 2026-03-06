using Microsoft.Maui.Controls;

namespace Wow;

public partial class ProductInventoryPage : ContentPage
{
	public ProductInventoryPage()
	{
		InitializeComponent();
	}

	// ─── Product Clicked ──────────────────────────────────

	private async void OnProductClicked(object sender, EventArgs e)
	{
		var frame = sender as Frame;
		var param = frame?.GestureRecognizers
						 .OfType<TapGestureRecognizer>()
						 .FirstOrDefault()?.CommandParameter as string;

		if (!string.IsNullOrEmpty(param))
			await DisplayAlert("Product", $"You tapped: {param}", "OK");
	}

	// ─── Search ───────────────────────────────────────────

	private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
	{
		// TODO: Filter products based on e.NewTextValue
	}

	// ─── Add Product ──────────────────────────────────────

	private async void OnAddProductClicked(object sender, EventArgs e)
	{
		// TODO: Navigate to Add Product page
		await DisplayAlert("Add Product", "Add product form - coming soon!", "OK");
	}
}