using Microsoft.Maui.Controls;

namespace Wow
{
	// ─────────────────────────────────────────────────
	//  MODELS
	// ─────────────────────────────────────────────────
	public class OrderItem
	{
		public string ProductName { get; set; } = "";
		public int Quantity { get; set; }
		public decimal Price { get; set; }
		public string Display => $"{ProductName} x {Quantity}";
		public string PriceDisplay => $"₱{Price:N0}";
	}

	public enum OrderStatus { Pending, Approved, OutForDelivery, Completed }
	public enum OrderSource { Online, WalkIn }

	public class Order
	{
		public string OrderNumber { get; set; } = "";
		public string CustomerName { get; set; } = "";
		public string Address { get; set; } = "";
		public decimal TotalAmount { get; set; }
		public DateTime OrderDate { get; set; }
		public OrderStatus Status { get; set; }
		public OrderSource Source { get; set; }
		public List<OrderItem> Items { get; set; } = new();
		public bool IsExpanded { get; set; } = false;
		public string DateDisplay => OrderDate.ToString("yyyy-MM-dd hh:mm tt");
	}

	// ─────────────────────────────────────────────────
	//  PAGE
	// ─────────────────────────────────────────────────
	public partial class PendingOrdersPage : ContentPage
	{
		private List<Order> _allOrders = new();
		private string _activeTab = "All";

		public PendingOrdersPage()
		{
			InitializeComponent();
			LoadSampleOrders();
			RenderOrders();
		}

		// ─────────────────────────────────────
		//  SAMPLE DATA
		// ─────────────────────────────────────
		private void LoadSampleOrders()
		{
			_allOrders = new List<Order>
			{
				new Order
				{
					OrderNumber = "1",
					CustomerName = "Ken Masilungan",
					Address = "123 Main St, Quezon City",
					TotalAmount = 960,
					OrderDate = new DateTime(2026, 5, 2, 10, 30, 0),
					Status = OrderStatus.Pending,
					Source = OrderSource.Online,
					Items = new List<OrderItem>
					{
						new OrderItem { ProductName = "Coca Cola 1.5L", Quantity = 12, Price = 540 },
						new OrderItem { ProductName = "Sprite 500ml", Quantity = 24, Price = 420 }
					}
				},
				new Order
				{
					OrderNumber = "2",
					CustomerName = "James Remoblas",
					Address = "456 Oak Ave, Manila",
					TotalAmount = 1000,
					OrderDate = new DateTime(2026, 5, 2, 11, 15, 0),
					Status = OrderStatus.Approved,
					Source = OrderSource.Online,
					Items = new List<OrderItem>
					{
						new OrderItem { ProductName = "Pepsi 1.5L", Quantity = 10, Price = 450 },
						new OrderItem { ProductName = "Royal 1.5L", Quantity = 10, Price = 450 }
					}
				},
				new Order
				{
					OrderNumber = "3",
					CustomerName = "Maria Santos",
					Address = "789 Pine Rd, Makati",
					TotalAmount = 675,
					OrderDate = new DateTime(2026, 5, 2, 9, 55, 0),
					Status = OrderStatus.OutForDelivery,
					Source = OrderSource.Online,
					Items = new List<OrderItem>
					{
						new OrderItem { ProductName = "Mountain Dew 1.5L", Quantity = 15, Price = 675 }
					}
				}
			};
		}

		// ─────────────────────────────────────
		//  TAB SWITCHING
		// ─────────────────────────────────────
		private void OnAllOrdersTab(object sender, EventArgs e) => SwitchTab("All");
		private void OnPendingTab(object sender, EventArgs e) => SwitchTab("Pending");
		private void OnApprovedTab(object sender, EventArgs e) => SwitchTab("Approved");
		private void OnOutForDeliveryTab(object sender, EventArgs e) => SwitchTab("OutForDelivery");
		private void OnCompletedTab(object sender, EventArgs e) => SwitchTab("Completed");

		private void SwitchTab(string tab)
		{
			_activeTab = tab;

			var tabs = new[] { AllOrdersTab, PendingTab, ApprovedTab, OutForDeliveryTab, CompletedTab };
			var labels = new[] { AllOrdersTabLabel, PendingTabLabel, ApprovedTabLabel, OutForDeliveryTabLabel, CompletedTabLabel };
			var names = new[] { "All", "Pending", "Approved", "OutForDelivery", "Completed" };

			for (int i = 0; i < tabs.Length; i++)
			{
				bool active = names[i] == tab;
				tabs[i].BackgroundColor = active ? Color.FromArgb("#1A1A2E") : Colors.White;
				tabs[i].BorderColor = active ? Colors.Transparent : Color.FromArgb("#E0E0E0");
				labels[i].TextColor = active ? Colors.White : Color.FromArgb("#7F8C8D");
				labels[i].FontAttributes = active ? FontAttributes.Bold : FontAttributes.None;
			}

			RenderOrders();
		}

		// ─────────────────────────────────────
		//  FILTER
		// ─────────────────────────────────────
		private IEnumerable<Order> GetFilteredOrders() => _activeTab switch
		{
			"Pending" => _allOrders.Where(o => o.Status == OrderStatus.Pending),
			"Approved" => _allOrders.Where(o => o.Status == OrderStatus.Approved),
			"OutForDelivery" => _allOrders.Where(o => o.Status == OrderStatus.OutForDelivery),
			"Completed" => _allOrders.Where(o => o.Status == OrderStatus.Completed),
			_ => _allOrders
		};

		// ─────────────────────────────────────
		//  RENDER
		// ─────────────────────────────────────
		private void RenderOrders()
		{
			OrdersContainer.Children.Clear();
			var orders = GetFilteredOrders().ToList();

			if (!orders.Any())
			{
				OrdersContainer.Children.Add(new Label
				{
					Text = "No orders found.",
					FontSize = 14,
					TextColor = Color.FromArgb("#7F8C8D"),
					HorizontalOptions = LayoutOptions.Center,
					Margin = new Thickness(0, 40)
				});
				return;
			}

			if (_activeTab == "All")
			{
				// 3-column grid
				var grid = new Grid
				{
					ColumnDefinitions =
					{
						new ColumnDefinition { Width = GridLength.Star },
						new ColumnDefinition { Width = GridLength.Star },
						new ColumnDefinition { Width = GridLength.Star }
					},
					ColumnSpacing = 14,
					RowSpacing = 14
				};

				int totalRows = (int)Math.Ceiling(orders.Count / 3.0);
				for (int r = 0; r < totalRows; r++)
					grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

				int row = 0, col = 0;
				foreach (var order in orders)
				{
					var card = BuildOrderCard(order);
					Grid.SetRow(card, row);
					Grid.SetColumn(card, col);
					grid.Children.Add(card);
					col++;
					if (col >= 3) { col = 0; row++; }
				}

				OrdersContainer.Children.Add(grid);
			}
			else
			{
				// Single column — but still wrap in a Grid so expanded card
				// stretches to about 1/3 width to match the screenshot
				var grid = new Grid
				{
					ColumnDefinitions =
					{
						new ColumnDefinition { Width = GridLength.Star },
						new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) }
					},
					ColumnSpacing = 0,
					RowSpacing = 14
				};

				int r = 0;
				foreach (var order in orders)
				{
					grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
					var card = BuildOrderCard(order);
					Grid.SetRow(card, r);
					Grid.SetColumn(card, 0);
					grid.Children.Add(card);
					r++;
				}

				OrdersContainer.Children.Add(grid);
			}
		}

		// ─────────────────────────────────────
		//  BUILD CARD
		// ─────────────────────────────────────
		private Frame BuildOrderCard(Order order)
		{
			var card = new Frame
			{
				BackgroundColor = Colors.White,
				CornerRadius = 12,
				HasShadow = true,
				BorderColor = Colors.Transparent,
				Padding = new Thickness(14)
			};

			var content = new VerticalStackLayout { Spacing = 0 };

			// ── Header row: Order # | Source badge | Status badge ──
			var headerGrid = new Grid
			{
				ColumnDefinitions =
				{
					new ColumnDefinition { Width = GridLength.Auto },
					new ColumnDefinition { Width = GridLength.Star },
					new ColumnDefinition { Width = GridLength.Auto }
				},
				Margin = new Thickness(0, 0, 0, 2)
			};

			headerGrid.Add(new Label
			{
				Text = $"Order #{order.OrderNumber}",
				FontSize = 13,
				FontAttributes = FontAttributes.Bold,
				TextColor = Color.FromArgb("#1A1A2E"),
				VerticalOptions = LayoutOptions.Center
			}, 0, 0);

			headerGrid.Add(BuildSourceBadge(order.Source), 1, 0);
			headerGrid.Add(BuildStatusBadge(order.Status), 2, 0);
			content.Add(headerGrid);

			// ── Date ──
			content.Add(new Label
			{
				Text = order.DateDisplay,
				FontSize = 10,
				TextColor = Color.FromArgb("#7F8C8D"),
				Margin = new Thickness(0, 2, 0, 10)
			});

			// ── Info rows ──
			content.Add(BuildInfoRow("👤", "Customer", order.CustomerName));
			content.Add(BuildInfoRow("📍", "Address", order.Address));
			content.Add(BuildInfoRow("💰", "Total Amount", $"₱{order.TotalAmount:N2}", isAmount: true));

			// ── View / Hide Items ──
			var toggleLabel = new Label
			{
				Text = order.IsExpanded ? "Hide Items" : "View Items",
				FontSize = 12,
				TextColor = Color.FromArgb("#1565C0"),
				Margin = new Thickness(0, 6, 0, 0)
			};
			var tap = new TapGestureRecognizer();
			tap.Tapped += (s, e) => { order.IsExpanded = !order.IsExpanded; RenderOrders(); };
			toggleLabel.GestureRecognizers.Add(tap);
			content.Add(toggleLabel);

			// ── Items list ──
			if (order.IsExpanded)
			{
				var itemsFrame = new Frame
				{
					BackgroundColor = Color.FromArgb("#F8F9FA"),
					CornerRadius = 6,
					BorderColor = Color.FromArgb("#E8E8E8"),
					HasShadow = false,
					Padding = new Thickness(0),
					Margin = new Thickness(0, 8, 0, 0)
				};
				var itemsStack = new VerticalStackLayout { Spacing = 0 };

				foreach (var item in order.Items)
				{
					var row = new Grid
					{
						ColumnDefinitions =
						{
							new ColumnDefinition { Width = GridLength.Star },
							new ColumnDefinition { Width = GridLength.Auto }
						},
						Padding = new Thickness(10, 9)
					};
					row.Add(new Label
					{
						Text = item.Display,
						FontSize = 12,
						TextColor = Color.FromArgb("#2D3E50")
					}, 0, 0);
					row.Add(new Label
					{
						Text = item.PriceDisplay,
						FontSize = 12,
						FontAttributes = FontAttributes.Bold,
						TextColor = Color.FromArgb("#2D3E50"),
						HorizontalOptions = LayoutOptions.End
					}, 1, 0);
					itemsStack.Add(row);
					itemsStack.Add(new BoxView
					{
						HeightRequest = 1,
						BackgroundColor = Color.FromArgb("#E8E8E8")
					});
				}

				itemsFrame.Content = itemsStack;
				content.Add(itemsFrame);
			}

			// ── Action buttons ──
			content.Add(BuildActionButtons(order));

			card.Content = content;
			return card;
		}

		// ─────────────────────────────────────
		//  SOURCE BADGE
		// ─────────────────────────────────────
		private View BuildSourceBadge(OrderSource source)
		{
			string text = source == OrderSource.Online ? "● Online" : "🏪 Walk-in";
			string color = source == OrderSource.Online ? "#2E7D32" : "#E65100";

			return new Label
			{
				Text = text,
				FontSize = 11,
				TextColor = Color.FromArgb(color),
				Margin = new Thickness(8, 0, 0, 0),
				VerticalOptions = LayoutOptions.Center
			};
		}

		// ─────────────────────────────────────
		//  STATUS BADGE
		// ─────────────────────────────────────
		private Frame BuildStatusBadge(OrderStatus status)
		{
			var (bg, fg, text) = status switch
			{
				OrderStatus.Pending => ("#FFF3E0", "#E65100", "🕐 Pending Payment"),
				OrderStatus.Approved => ("#E8F5E9", "#2E7D32", "✔ Approved"),
				OrderStatus.OutForDelivery => ("#E3F2FD", "#1565C0", "🚚 Out for Delivery"),
				OrderStatus.Completed => ("#F3E5F5", "#6A1B9A", "✅ Completed"),
				_ => ("#F5F5F5", "#7F8C8D", "Unknown")
			};

			return new Frame
			{
				BackgroundColor = Color.FromArgb(bg),
				BorderColor = Colors.Transparent,
				CornerRadius = 6,
				Padding = new Thickness(7, 3),
				HasShadow = false,
				Content = new Label
				{
					Text = text,
					FontSize = 10,
					TextColor = Color.FromArgb(fg)
				}
			};
		}

		// ─────────────────────────────────────
		//  INFO ROW
		// ─────────────────────────────────────
		private VerticalStackLayout BuildInfoRow(string icon, string label,
												  string value, bool isAmount = false)
		{
			return new VerticalStackLayout
			{
				Spacing = 1,
				Margin = new Thickness(0, 0, 0, 6),
				Children =
				{
					new Label
					{
						Text = label,
						FontSize = 10,
						TextColor = Color.FromArgb("#7F8C8D")
					},
					new HorizontalStackLayout
					{
						Spacing = 5,
						Children =
						{
							new Label
							{
								Text = icon,
								FontSize = 12,
								VerticalOptions = LayoutOptions.Center
							},
							new Label
							{
								Text = value,
								FontSize = 12,
								FontAttributes = FontAttributes.Bold,
								TextColor = isAmount
									? Color.FromArgb("#E53935")
									: Color.FromArgb("#1A1A2E"),
								VerticalOptions = LayoutOptions.Center
							}
						}
					}
				}
			};
		}

		// ─────────────────────────────────────
		//  ACTION BUTTONS
		// ─────────────────────────────────────
		private View BuildActionButtons(Order order)
		{
			var wrapper = new VerticalStackLayout
			{
				Margin = new Thickness(0, 10, 0, 0),
				Spacing = 0
			};

			switch (order.Status)
			{
				case OrderStatus.Pending:
					{
						var row = new Grid
						{
							ColumnDefinitions =
						{
							new ColumnDefinition { Width = GridLength.Star },
							new ColumnDefinition { Width = new GridLength(80) }
						},
							ColumnSpacing = 8
						};

						var approveBtn = BuildActionButton("Approve", "#2E7D32", "#1B5E20");
						approveBtn.GestureRecognizers.Add(MakeTap(async () =>
						{
							bool ok = await DisplayAlert("Approve",
								$"Approve Order #{order.OrderNumber}?", "Yes", "No");
							if (ok) { order.Status = OrderStatus.Approved; RenderOrders(); }
						}));

						var cancelBtn = BuildActionButton("Cancel", "#E53935", "#C62828");
						cancelBtn.GestureRecognizers.Add(MakeTap(async () =>
						{
							bool ok = await DisplayAlert("Cancel",
								$"Cancel Order #{order.OrderNumber}?", "Yes", "No");
							if (ok) { _allOrders.Remove(order); RenderOrders(); }
						}));

						row.Add(approveBtn, 0, 0);
						row.Add(cancelBtn, 1, 0);
						wrapper.Add(row);
						break;
					}

				case OrderStatus.Approved:
					{
						var btn = BuildActionButton("🚚 Out for Delivery", "#1565C0", "#0D47A1");
						btn.GestureRecognizers.Add(MakeTap(async () =>
						{
							bool ok = await DisplayAlert("Out for Delivery",
								$"Mark Order #{order.OrderNumber} as Out for Delivery?", "Yes", "No");
							if (ok) { order.Status = OrderStatus.OutForDelivery; RenderOrders(); }
						}));
						wrapper.Add(btn);
						break;
					}

				case OrderStatus.OutForDelivery:
					{
						var btn = BuildActionButton("✔ Mark as Complete", "#2E7D32", "#1B5E20");
						btn.GestureRecognizers.Add(MakeTap(async () =>
						{
							bool ok = await DisplayAlert("Complete",
								$"Mark Order #{order.OrderNumber} as Completed?", "Yes", "No");
							if (ok) { order.Status = OrderStatus.Completed; RenderOrders(); }
						}));
						wrapper.Add(btn);
						break;
					}

				case OrderStatus.Completed:
					wrapper.Add(new Label
					{
						Text = "✅ Order Completed",
						FontSize = 12,
						FontAttributes = FontAttributes.Bold,
						TextColor = Color.FromArgb("#2E7D32"),
						HorizontalOptions = LayoutOptions.Center,
						Margin = new Thickness(0, 6)
					});
					break;
			}

			return wrapper;
		}

		// ─────────────────────────────────────
		//  HELPERS
		// ─────────────────────────────────────
		private Frame BuildActionButton(string text, string startColor, string endColor)
		{
			var brush = new LinearGradientBrush
			{
				StartPoint = new Point(0, 0),
				EndPoint = new Point(1, 0)
			};
			brush.GradientStops.Add(new GradientStop
			{ Color = Color.FromArgb(startColor), Offset = 0 });
			brush.GradientStops.Add(new GradientStop
			{ Color = Color.FromArgb(endColor), Offset = 1 });

			return new Frame
			{
				Background = brush,
				CornerRadius = 8,
				BorderColor = Colors.Transparent,
				HasShadow = false,
				Padding = new Thickness(0),
				HeightRequest = 40,
				Content = new Label
				{
					Text = text,
					FontSize = 12,
					FontAttributes = FontAttributes.Bold,
					TextColor = Colors.White,
					HorizontalOptions = LayoutOptions.Center,
					VerticalOptions = LayoutOptions.Center
				}
			};
		}

		private TapGestureRecognizer MakeTap(Func<Task> action)
		{
			var t = new TapGestureRecognizer();
			t.Tapped += async (s, e) => await action();
			return t;
		}
	}
}