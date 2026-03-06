namespace Wow;

public partial class ReceiptPage : ContentPage
{
	public ReceiptPage(ReceiptData data)
	{
		InitializeComponent();
		LoadReceipt(data);
	}

	private void LoadReceipt(ReceiptData data)
	{
		// Fill in transaction info
		DateLabel.Text = data.Date;
		CustomerLabel.Text = data.CustomerName;
		StoreLabel.Text = data.StoreName;
		AddressLabel.Text = data.Address;
		PhoneLabel.Text = data.Phone;
		CashierLabel.Text = data.CashierName;
		PaymentLabel.Text = data.PaymentMethod;
		TotalLabel.Text = $"₱{data.Total:N2}";

		// Build items list dynamically
		ItemsContainer.Children.Clear();
		foreach (var item in data.Items)
		{
			// Item row - name + price
			var itemGrid = new Grid
			{
				ColumnDefinitions = new ColumnDefinitionCollection
				{
					new ColumnDefinition { Width = GridLength.Star },
					new ColumnDefinition { Width = GridLength.Auto }
				},
				Margin = new Thickness(0, 0, 0, 2)
			};

			var nameLbl = new Label
			{
				Text = item.Name,
				FontSize = 13,
				FontAttributes = FontAttributes.Bold,
				TextColor = Color.FromArgb("#1A1A2E"),
				VerticalOptions = LayoutOptions.Center
			};

			var priceLbl = new Label
			{
				Text = $"₱{item.Price:N0}",
				FontSize = 13,
				FontAttributes = FontAttributes.Bold,
				TextColor = Color.FromArgb("#1A1A2E"),
				HorizontalOptions = LayoutOptions.End,
				VerticalOptions = LayoutOptions.Center
			};

			Grid.SetColumn(nameLbl, 0);
			Grid.SetColumn(priceLbl, 1);
			itemGrid.Children.Add(nameLbl);
			itemGrid.Children.Add(priceLbl);

			// Qty row
			var qtyLbl = new Label
			{
				Text = $"{item.Qty} x ₱{item.UnitPrice:N0}",
				FontSize = 12,
				TextColor = Color.FromArgb("#7F8C8D"),
				Margin = new Thickness(0, 0, 0, 10)
			};

			ItemsContainer.Children.Add(itemGrid);
			ItemsContainer.Children.Add(qtyLbl);
		}
	}

	private async void OnPrintReceiptClicked(object sender, EventArgs e)
	{
		await DisplayAlert("Print Receipt",
			"Receipt is being sent to the printer.", "OK");
	}

	private async void OnBackClicked(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}
}

// ─── Data Models ──────────────────────────────────────

public class ReceiptData
{
	public string Date { get; set; } = string.Empty;
	public string CustomerName { get; set; } = string.Empty;
	public string StoreName { get; set; } = string.Empty;
	public string Address { get; set; } = string.Empty;
	public string Phone { get; set; } = string.Empty;
	public string CashierName { get; set; } = string.Empty;
	public string PaymentMethod { get; set; } = string.Empty;
	public decimal Total { get; set; }
	public List<ReceiptItem> Items { get; set; } = new();
}

public class ReceiptItem
{
	public string Name { get; set; } = string.Empty;
	public int Qty { get; set; }
	public decimal UnitPrice { get; set; }
	public decimal Price => Qty * UnitPrice;
}