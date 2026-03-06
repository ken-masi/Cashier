using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace Wow
{
	public partial class PaymentPage : ContentPage
	{
		private decimal _orderTotal = 0;

		public PaymentPage(decimal orderTotal = 0)
		{
			InitializeComponent();
			_orderTotal = orderTotal;
			UpdateTotalDisplay();

			// Default state: GCash + Existing Customer selected
			SetPaymentMethod(isGCash: true);
			SetCustomerType(isExisting: true);
		}

		// ─────────────────────────────────────
		//  PAYMENT METHOD TOGGLE
		// ─────────────────────────────────────
		private void OnCashSelected(object sender, EventArgs e)
			=> SetPaymentMethod(isGCash: false);

		private void OnGCashSelected(object sender, EventArgs e)
			=> SetPaymentMethod(isGCash: true);

		private void SetPaymentMethod(bool isGCash)
		{
			// GCash button highlight
			GCashBtn.BorderColor = isGCash
				? Color.FromArgb("#1565C0") : Color.FromArgb("#E0E0E0");
			GCashLabel.TextColor = isGCash
				? Color.FromArgb("#1565C0") : Color.FromArgb("#7F8C8D");
			GCashLabel.FontAttributes = isGCash
				? FontAttributes.Bold : FontAttributes.None;

			// Cash button highlight
			CashBtn.BorderColor = !isGCash
				? Color.FromArgb("#1565C0") : Color.FromArgb("#E0E0E0");
			CashLabel.TextColor = !isGCash
				? Color.FromArgb("#1565C0") : Color.FromArgb("#7F8C8D");
			CashLabel.FontAttributes = !isGCash
				? FontAttributes.Bold : FontAttributes.None;

			// Show/hide GCash fields
			GCashFieldsPanel.IsVisible = isGCash;
		}

		// ─────────────────────────────────────
		//  CUSTOMER TYPE TOGGLE
		// ─────────────────────────────────────
		private void OnNewCustomerSelected(object sender, EventArgs e)
			=> SetCustomerType(isExisting: false);

		private void OnExistingCustomerSelected(object sender, EventArgs e)
			=> SetCustomerType(isExisting: true);

		private void SetCustomerType(bool isExisting)
		{
			// Existing button highlight
			ExistingCustomerBtn.BorderColor = isExisting
				? Color.FromArgb("#2E7D32") : Color.FromArgb("#E0E0E0");
			ExistingCustomerLabel.TextColor = isExisting
				? Color.FromArgb("#2E7D32") : Color.FromArgb("#7F8C8D");
			ExistingCustomerLabel.FontAttributes = isExisting
				? FontAttributes.Bold : FontAttributes.None;

			// New button highlight
			NewCustomerBtn.BorderColor = !isExisting
				? Color.FromArgb("#2E7D32") : Color.FromArgb("#E0E0E0");
			NewCustomerLabel.TextColor = !isExisting
				? Color.FromArgb("#2E7D32") : Color.FromArgb("#7F8C8D");
			NewCustomerLabel.FontAttributes = !isExisting
				? FontAttributes.Bold : FontAttributes.None;

			// Show correct panel
			ExistingCustomerPanel.IsVisible = isExisting;
			NewCustomerPanel.IsVisible = !isExisting;
		}

		// ─────────────────────────────────────
		//  RECEIPT IMAGE UPLOAD
		// ─────────────────────────────────────
		private async void OnUploadReceiptTapped(object sender, EventArgs e)
		{
			try
			{
				var result = await FilePicker.Default.PickAsync(new PickOptions
				{
					PickerTitle = "Select GCash Receipt",
					FileTypes = FilePickerFileType.Images
				});

				if (result != null)
				{
					var stream = await result.OpenReadAsync();
					ReceiptImagePreview.Source = ImageSource.FromStream(() => stream);
					ReceiptImagePreview.IsVisible = true;
					ReceiptPlaceholder.IsVisible = false;
				}
			}
			catch (Exception ex)
			{
				await DisplayAlert("Error", $"Could not load image: {ex.Message}", "OK");
			}
		}

		// ─────────────────────────────────────
		//  BOTTOM ACTIONS
		// ─────────────────────────────────────
		private async void OnOrderMoreClicked(object sender, EventArgs e)
			=> await Navigation.PopAsync();

		private async void OnBackMoreClicked(object sender, EventArgs e)
			=> await Navigation.PopAsync();

		private async void OnCompleteOrderClicked(object sender, EventArgs e)
			=> await CompleteOrder();

		private async void OnCompleteOrderTapped(object sender, EventArgs e)
			=> await CompleteOrder();

		private async Task CompleteOrder()
		{
			// Get name based on active panel
			bool isExisting = ExistingCustomerPanel.IsVisible;
			string name = isExisting
				? ExistingNameEntry.Text
				: NewNameEntry.Text;

			if (string.IsNullOrWhiteSpace(name))
			{
				await DisplayAlert("Missing Info", "Please enter the customer name.", "OK");
				return;
			}

			if (GCashFieldsPanel.IsVisible && string.IsNullOrWhiteSpace(GCashRefEntry.Text))
			{
				await DisplayAlert("Missing Info", "Please enter the GCash reference number.", "OK");
				return;
			}

			bool confirm = await DisplayAlert("Complete Order",
				$"Confirm order for {name}?\nTotal: ₱{_orderTotal:N2}",
				"Confirm", "Cancel");

			if (confirm)
				await DisplayAlert("Success", "Order completed successfully!", "OK");
		}

		// ─────────────────────────────────────
		//  HELPERS
		// ─────────────────────────────────────
		private void UpdateTotalDisplay()
		{
			TotalLabel.Text = $"₱{_orderTotal:N2}";
			SubTotalLabel.Text = $"₱{_orderTotal:N2}";
		}
	}
}