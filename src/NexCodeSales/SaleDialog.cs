using NexCodeSales.Data;
using NexCodeSales.Models;

namespace NexCodeSales;

internal sealed class SaleDialog : Form
{
    private readonly SalesRepository _repository;
    private readonly List<Product> _products;
    private readonly List<Customer> _customers;
    private readonly List<SaleLine> _lines = [];
    private readonly ComboBox _product = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 390 };
    private readonly ComboBox _customer = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 390 };
    private readonly NumericUpDown _quantity = new() { Minimum = 1, Maximum = 100000, Value = 1, Width = 100 };
    private readonly DataGridView _cart = new();
    private readonly Label _total = new() { AutoSize = true, Font = new Font("Segoe UI Semibold", 16), ForeColor = Color.FromArgb(25, 39, 61) };

    internal decimal Total { get; private set; }

    internal SaleDialog(SalesRepository repository, List<Product> products, List<Customer> customers)
    {
        _repository = repository;
        _products = products;
        _customers = customers;
        Text = "Nueva venta";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(920, 650);
        Size = new Size(1040, 720);
        BackColor = Color.FromArgb(245, 247, 251);
        Font = new Font("Segoe UI", 10);
        BuildLayout();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 1, RowCount = 5 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 116));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.Controls.Add(new Label
        {
            Text = "Nueva venta", Dock = DockStyle.Fill, Font = new Font("Segoe UI Semibold", 21),
            ForeColor = Color.FromArgb(25, 39, 61), TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        var fields = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2, BackColor = Color.White, Padding = new Padding(14) };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        fields.Controls.Add(new Label { Text = "Cliente", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        fields.Controls.Add(_customer, 1, 0);
        fields.Controls.Add(new Label { Text = "Producto", AutoSize = true, Anchor = AnchorStyles.Left }, 2, 0);
        fields.Controls.Add(_product, 3, 0);
        fields.Controls.Add(new Label { Text = "Cantidad", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        fields.Controls.Add(_quantity, 1, 1);
        var add = MakeButton("Agregar al detalle", Color.FromArgb(44, 106, 202), Color.White);
        add.Click += (_, _) => AddLine();
        fields.Controls.Add(add, 2, 1);
        fields.SetColumnSpan(add, 2);
        root.Controls.Add(fields, 0, 1);

        _customer.DataSource = _customers;
        _customer.DisplayMember = nameof(Customer.Name);
        _customer.ValueMember = nameof(Customer.Id);
        _product.DataSource = _products.Where(p => p.Stock > 0).ToList();

        _cart.Dock = DockStyle.Fill;
        _cart.ReadOnly = true;
        _cart.AllowUserToAddRows = false;
        _cart.AllowUserToDeleteRows = false;
        _cart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _cart.RowHeadersVisible = false;
        _cart.BackgroundColor = Color.White;
        _cart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _cart.MultiSelect = false;
        _cart.ColumnHeadersVisible = true;
        root.Controls.Add(_cart, 0, 2);

        var detailActions = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
        var remove = MakeButton("Quitar producto seleccionado", Color.White, Color.FromArgb(57, 68, 84));
        remove.Click += (_, _) => RemoveLine();
        detailActions.Controls.Add(remove);
        root.Controls.Add(detailActions, 0, 3);

        var bottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _total.Text = "Total: Bs 0,00";
        bottom.Controls.Add(_total, 0, 0);
        var save = MakeButton("Confirmar venta", Color.FromArgb(25, 128, 82), Color.White);
        save.Click += async (_, _) => await SaveSaleAsync();
        bottom.Controls.Add(save, 1, 0);
        root.Controls.Add(bottom, 0, 4);
        Controls.Add(root);
        RefreshCart();
    }

    private void AddLine()
    {
        if (_product.SelectedItem is not Product product) return;
        var quantity = (int)_quantity.Value;
        var existing = _lines.FirstOrDefault(line => line.ProductId == product.Id);
        var totalQuantity = quantity + (existing?.Quantity ?? 0);
        if (totalQuantity > product.Stock)
        {
            MessageBox.Show(this, $"Stock disponible para {product.Name}: {product.Stock}.", "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (existing is not null)
        {
            _lines.Remove(existing);
            _lines.Add(existing with { Quantity = totalQuantity });
        }
        else _lines.Add(new SaleLine(product.Id, product.Name, quantity, product.Price));
        RefreshCart();
    }

    private void RemoveLine()
    {
        if (_cart.CurrentRow is { Index: >= 0 } row && row.Index < _lines.Count)
        {
            _lines.RemoveAt(row.Index);
            RefreshCart();
        }
    }

    private void RefreshCart()
    {
        _cart.DataSource = null;
        _cart.DataSource = _lines.Select(line => new
        {
            Código = line.ProductId, Producto = line.ProductName, Cantidad = line.Quantity,
            Precio = $"Bs {line.UnitPrice:N2}", Importe = $"Bs {line.LineTotal:N2}"
        }).ToList();
        Total = _lines.Sum(line => line.LineTotal);
        _total.Text = $"Total: Bs {Total:N2}";
    }

    private async Task SaveSaleAsync()
    {
        if (_customer.SelectedItem is not Customer customer)
        {
            MessageBox.Show(this, "Selecciona un cliente para la venta.", "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (_lines.Count == 0)
        {
            MessageBox.Show(this, "Agrega uno o más productos al detalle.", "Venta vacía", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        try
        {
            Total = await Task.Run(() => _repository.CreateSale(customer.Id, _lines.ToList()));
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.GetBaseException().Message, "No se pudo registrar la venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static Button MakeButton(string text, Color back, Color fore)
    {
        var button = new Button { Text = text, AutoSize = true, Height = 38, BackColor = back, ForeColor = fore, FlatStyle = FlatStyle.Flat, Padding = new Padding(12, 3, 12, 3) };
        button.FlatAppearance.BorderColor = Color.FromArgb(220, 226, 234);
        button.Cursor = Cursors.Hand;
        return button;
    }
}

