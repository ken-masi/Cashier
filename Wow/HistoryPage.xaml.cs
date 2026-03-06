namespace Wow;

public partial class HistoryPage : ContentPage
{
	public HistoryPage()
	{
		InitializeComponent();
	}

	// ─── Tab Switching ────────────────────────────────────

	private void OnTransactionsTabClicked(object sender, EventArgs e)
	{
		// Highlight Transactions tab
		TransactionsTabBtn.BackgroundColor = Color.FromArgb("#1565C0");
		TransactionsTabBtn.BorderColor = Colors.Transparent;
		SalesReportsTabBtn.BackgroundColor = Colors.White;
		SalesReportsTabBtn.BorderColor = Color.FromArgb("#E0E0E0");

		// Show Transactions, hide Sales Reports
		TransactionsPanel.IsVisible = true;
		SalesReportsPanel.IsVisible = false;
	}

	private void OnSalesReportsTabClicked(object sender, EventArgs e)
	{
		// Highlight Sales Reports tab
		SalesReportsTabBtn.BackgroundColor = Color.FromArgb("#1565C0");
		SalesReportsTabBtn.BorderColor = Colors.Transparent;
		TransactionsTabBtn.BackgroundColor = Colors.White;
		TransactionsTabBtn.BorderColor = Color.FromArgb("#E0E0E0");

		// Show Sales Reports, hide Transactions
		TransactionsPanel.IsVisible = false;
		SalesReportsPanel.IsVisible = true;
	}

	// ─── Period Filter ────────────────────────────────────

	private void OnDailyClicked(object sender, EventArgs e)
	{
		SetActivePeriod("Daily");
		SummaryTitleLabel.Text = "Sales Summary (daily)";
	}

	private void OnWeeklyClicked(object sender, EventArgs e)
	{
		SetActivePeriod("Weekly");
		SummaryTitleLabel.Text = "Sales Summary (weekly)";
	}

	private void OnMonthlyClicked(object sender, EventArgs e)
	{
		SetActivePeriod("Monthly");
		SummaryTitleLabel.Text = "Sales Summary (monthly)";
	}

	private void SetActivePeriod(string period)
	{
		DailyBtn.BackgroundColor = Colors.White;
		WeeklyBtn.BackgroundColor = Colors.White;
		MonthlyBtn.BackgroundColor = Colors.White;

		switch (period)
		{
			case "Daily": DailyBtn.BackgroundColor = Color.FromArgb("#00C853"); break;
			case "Weekly": WeeklyBtn.BackgroundColor = Color.FromArgb("#1565C0"); break;
			case "Monthly": MonthlyBtn.BackgroundColor = Color.FromArgb("#1565C0"); break;
		}
	}

	// ─── View Details → Navigate to ReceiptPage ───────────

	private async void OnViewDetailsClicked(object sender, EventArgs e)
	{
		var receipt = new ReceiptData
		{
			Date = DateTime.Now.ToString("M/d/yyyy, h:mm:ss tt"),
			CustomerName = "Ken Masilungan",
			StoreName = "Ken Sari-Sari Store",
			Address = "123 Main St, Quezon City",
			Phone = "09171234567",
			CashierName = "Rjay Salina",
			PaymentMethod = "Cash",
			Total = 115.00m,
			Items = new List<ReceiptItem>
			{
				new ReceiptItem { Name = "Coca Cola 1.5L", Qty = 1, UnitPrice = 45 },
				new ReceiptItem { Name = "Coca Cola 500ml", Qty = 1, UnitPrice = 25 },
				new ReceiptItem { Name = "Pepsi 1.5L", Qty = 1, UnitPrice = 45 },
			}
		};

		await Navigation.PushAsync(new ReceiptPage(receipt));
	}
	// ─── Export ───────────────────────────────────────────

	private async void OnExportClicked(object sender, EventArgs e)
	{
		await DisplayAlert("Export PDF",
			"Sales report PDF is being generated and will be saved to your Downloads folder.",
			"OK");
	}
}