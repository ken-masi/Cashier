namespace Wow;

public partial class OrderingPage : ContentPage
{
	// ─── Cart ─────────────────────────────────────────────
	private decimal _cartTotal = 0;
	private int _cartItemCount = 0;

	// ─── Current Product Popup ────────────────────────────
	private decimal _currentPrice = 0;
	private string _currentProduct = string.Empty;
	private string _currentEmoji = string.Empty;
	private int _currentStock = 0;
	private int _quantity = 1;

	// ─── Cart Items ───────────────────────────────────────
	private Dictionary<string, (decimal Price, int Qty)> _cart = new();

	public OrderingPage()
	{
		InitializeComponent();
	}

	// ─── Product Clicked ──────────────────────────────────

	private void OnProductClicked(object sender, EventArgs e)
	{
		var frame = sender as Frame;
		var param = frame?.GestureRecognizers
						 .OfType<TapGestureRecognizer>()
						 .FirstOrDefault()?.CommandParameter as string;

		if (string.IsNullOrEmpty(param)) return;

		var parts = param.Split('|');
		if (parts.Length < 2) return;

		_currentProduct = parts[0];
		_currentPrice = decimal.Parse(parts[1]);
		_currentEmoji = parts.Length > 2 ? parts[2] : "🥤";
		_currentStock = parts.Length > 3 ? int.Parse(parts[3]) : 99;
		_quantity = 1;

		// Fill popup labels
		PopupProductName.Text = _currentProduct;
		PopupProductPrice.Text = $"₱{_currentPrice:N2}";
		PopupProductStock.Text = _currentStock.ToString();
		ProductEmoji.Text = _currentEmoji;
		QuantityLabel.Text = "1";

		// Show popup with fade animation
		ProductOverlay.IsVisible = true;
		ProductOverlay.Opacity = 0;
		ProductOverlay.FadeTo(1, 200);
	}

	// ─── Quantity Controls ────────────────────────────────

	private void OnMinusClicked(object sender, EventArgs e)
	{
		if (_quantity > 1)
		{
			_quantity--;
			QuantityLabel.Text = _quantity.ToString();
		}
	}

	private void OnPlusClicked(object sender, EventArgs e)
	{
		if (_quantity < _currentStock)
		{
			_quantity++;
			QuantityLabel.Text = _quantity.ToString();
		}
		else
		{
			DisplayAlert("Out of Stock",
				$"Only {_currentStock} units available.", "OK");
		}
	}

	// ─── Add to Cart ──────────────────────────────────────

	private async void OnAddToCartClicked(object sender, EventArgs e)
	{
		if (_cart.ContainsKey(_currentProduct))
		{
			var existing = _cart[_currentProduct];
			_cart[_currentProduct] = (existing.Price, existing.Qty + _quantity);
		}
		else
		{
			_cart[_currentProduct] = (_currentPrice, _quantity);
		}

		// Update totals
		_cartTotal = _cart.Sum(x => x.Value.Price * x.Value.Qty);
		_cartItemCount = _cart.Sum(x => x.Value.Qty);
		CartTotalLabel.Text = $"₱{_cartTotal:F2}";

		await CloseProductPopup();
		await DisplayAlert("Added to Cart",
			$"{_quantity}x {_currentProduct} added to cart!", "OK");
	}

	// ─── Close Popup ──────────────────────────────────────

	private async Task CloseProductPopup()
	{
		await ProductOverlay.FadeTo(0, 200);
		ProductOverlay.IsVisible = false;
	}

	private async void OnProductCancelClicked(object sender, EventArgs e)
		=> await CloseProductPopup();

	private async void OnProductOverlayTapped(object sender, EventArgs e)
		=> await CloseProductPopup();

	private void OnProductCardTapped(object sender, EventArgs e) { }

	// ─── Bottom Bar Actions ───────────────────────────────

	private async void OnClearCartClicked(object sender, EventArgs e)
	{
		if (_cartItemCount == 0)
		{
			await DisplayAlert("Cart Empty", "There are no items to clear.", "OK");
			return;
		}

		bool confirm = await DisplayAlert("Clear Cart",
			"Are you sure you want to clear the cart?", "Yes", "No");
		if (!confirm) return;

		_cart.Clear();
		_cartTotal = 0;
		_cartItemCount = 0;
		CartTotalLabel.Text = "₱0.00";
	}

	private async void OnCheckoutClicked(object sender, EventArgs e)
	{
		if (_cartItemCount == 0)
		{
			await DisplayAlert("Cart Empty",
				"Please add items to your cart first.", "OK");
			return;
		}

		var summary = string.Join("\n",
			_cart.Select(x =>
				$"{x.Value.Qty}x {x.Key} = ₱{x.Value.Price * x.Value.Qty:N2}"));

		bool confirm = await DisplayAlert("Checkout",
			$"{summary}\n\nTotal: ₱{_cartTotal:N2}\n\nProceed to payment?",
			"Yes", "No");

		if (!confirm) return;

		decimal total = _cartTotal;

		_cart.Clear();
		_cartTotal = 0;
		_cartItemCount = 0;
		CartTotalLabel.Text = "₱0.00";

		await Navigation.PushAsync(new PaymentPage(total));
	}
}