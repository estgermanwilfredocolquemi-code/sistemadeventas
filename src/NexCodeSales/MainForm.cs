using NexCodeSales.Data;
using NexCodeSales.Models;

namespace NexCodeSales;

internal sealed class MainForm : Form
{
    private readonly SalesRepository _repository = new();
    private readonly DataGridView _productsGrid = CreateGrid();
    private readonly DataGridView _customersGrid = CreateGrid();
    private readonly ComboBox _productPicker = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 380 };
    private readonly ComboBox _customerPicker = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280 };
    private readonly NumericUpDown _quantity = new() { Minimum = 1, Maximum = 100000, Value = 1, Width = 90 };
    private readonly Label _status = new() { AutoSize = true, ForeColor = Color.DimGray, Padding = new Padding(12, 8, 0, 0) };

    internal MainForm()
    {
        Text = "NexCode Sales | Ventas e inventario";
        MinimumSize = new Size(900, 620);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        BuildLayout();
        Shown += async (_, _) => await RefreshAllAsync();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(18) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        var title = new Label { Text = "NEXCODE SALES", Font = new Font("Segoe UI Semibold", 20), Dock = DockStyle.Fill, ForeColor = Color.FromArgb(31, 55, 85) };
        var tabs = new TabControl { Dock = DockStyle.Fill };
        tabs.TabPages.Add(BuildProductsTab());
        tabs.TabPages.Add(BuildCustomersTab());
        tabs.TabPages.Add(BuildSaleTab());
        tabs.TabPages.Add(BuildSummaryTab());
        root.Controls.Add(title, 0, 0);
        root.Controls.Add(tabs, 0, 1);
        root.Controls.Add(_status, 0, 2);
        Controls.Add(root);
    }

    private TabPage BuildProductsTab()
    {
        var page = new TabPage("Productos e inventario");
        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 52, FlowDirection = FlowDirection.LeftToRight };
        var add = new Button { Text = "Agregar producto", AutoSize = true };
        var refresh = new Button { Text = "Actualizar", AutoSize = true };
        add.Click += async (_, _) => await AddProductAsync();
        refresh.Click += async (_, _) => await LoadProductsAsync();
        toolbar.Controls.AddRange([add, refresh]);
        _productsGrid.Dock = DockStyle.Fill;
        panel.Controls.Add(_productsGrid);
        panel.Controls.Add(toolbar);
        page.Controls.Add(panel);
        return page;
    }

    private TabPage BuildCustomersTab()
    {
        var page = new TabPage("Clientes");
        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 52 };
        var add = new Button { Text = "Agregar cliente", AutoSize = true };
        var refresh = new Button { Text = "Actualizar", AutoSize = true };
        add.Click += async (_, _) => await AddCustomerAsync();
        refresh.Click += async (_, _) => await LoadCustomersAsync();
        toolbar.Controls.AddRange([add, refresh]);
        _customersGrid.Dock = DockStyle.Fill;
        panel.Controls.Add(_customersGrid);
        panel.Controls.Add(toolbar);
        page.Controls.Add(panel);
        return page;
    }

    private TabPage BuildSaleTab()
    {
        var page = new TabPage("Registrar venta");
        var form = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(24), ColumnCount = 2, RowCount = 4 };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        form.Controls.Add(new Label { Text = "Producto", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        form.Controls.Add(_productPicker, 1, 0);
        form.Controls.Add(new Label { Text = "Cliente", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        form.Controls.Add(_customerPicker, 1, 1);
        form.Controls.Add(new Label { Text = "Cantidad", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        form.Controls.Add(_quantity, 1, 2);
        var save = new Button { Text = "Registrar venta", AutoSize = true, Padding = new Padding(12, 5, 12, 5) };
        save.Click += async (_, _) => await RegisterSaleAsync();
        form.Controls.Add(save, 1, 3);
        page.Controls.Add(form);
        return page;
    }

    private TabPage BuildSummaryTab()
    {
        var page = new TabPage("Resumen");
        var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Padding = new Padding(24), AutoSize = true };
        var summary = new Label { Name = "summaryLabel", AutoSize = true, Font = new Font("Segoe UI", 14), MinimumSize = new Size(500, 100) };
        var refresh = new Button { Text = "Actualizar resumen", AutoSize = true };
        refresh.Click += async (_, _) => await LoadSummaryAsync(summary);
        panel.Controls.Add(summary);
        panel.Controls.Add(refresh);
        page.Controls.Add(panel);
        return page;
    }

    private async Task RefreshAllAsync()
    {
        await RunDatabaseActionAsync(async () =>
        {
            await LoadProductsAsync();
            await LoadCustomersAsync();
        });
    }

    private Task LoadProductsAsync() => Task.Run(() => _repository.GetProducts()).ContinueWith(task =>
    {
        if (task.IsFaulted) throw task.Exception!.GetBaseException();
        var products = task.Result;
        _productsGrid.DataSource = products.Select(p => new { p.Id, p.Name, p.Category, Price = p.Price.ToString("N2"), p.Stock }).ToList();
        _productPicker.DataSource = products;
        _productPicker.DisplayMember = nameof(Product.Name);
        _productPicker.ValueMember = nameof(Product.Id);
        _productPicker.Enabled = products.Count > 0;
    }, TaskScheduler.FromCurrentSynchronizationContext());

    private Task LoadCustomersAsync() => Task.Run(() => _repository.GetCustomers()).ContinueWith(task =>
    {
        if (task.IsFaulted) throw task.Exception!.GetBaseException();
        var customers = task.Result;
        _customersGrid.DataSource = customers.Select(c => new { c.Id, c.Name, c.Phone, c.Email }).ToList();
        _customerPicker.DataSource = customers;
        _customerPicker.DisplayMember = nameof(Customer.Name);
        _customerPicker.ValueMember = nameof(Customer.Id);
        _customerPicker.Enabled = customers.Count > 0;
    }, TaskScheduler.FromCurrentSynchronizationContext());

    private async Task AddProductAsync()
    {
        using var dialog = new ProductDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        await RunDatabaseActionAsync(async () =>
        {
            await Task.Run(() => _repository.AddProduct(dialog.ProductName, dialog.Category, dialog.Price, dialog.Stock));
            await LoadProductsAsync();
            SetStatus("Producto guardado en SQL Server.");
        });
    }

    private async Task AddCustomerAsync()
    {
        using var dialog = new CustomerDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        await RunDatabaseActionAsync(async () =>
        {
            await Task.Run(() => _repository.AddCustomer(dialog.CustomerName, dialog.Phone, dialog.Email));
            await LoadCustomersAsync();
            SetStatus("Cliente guardado en SQL Server.");
        });
    }

    private async Task RegisterSaleAsync()
    {
        if (_productPicker.SelectedItem is not Product product || _customerPicker.SelectedItem is not Customer customer)
        {
            MessageBox.Show(this, "Agrega al menos un producto y un cliente antes de registrar una venta.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        var quantity = (int)_quantity.Value;
        await RunDatabaseActionAsync(async () =>
        {
            var total = await Task.Run(() => _repository.CreateSale(product.Id, customer.Id, quantity));
            await LoadProductsAsync();
            SetStatus($"Venta guardada. Total: Bs {total:N2}.");
            MessageBox.Show(this, $"Venta registrada correctamente.\nTotal: Bs {total:N2}", "Venta completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private async Task LoadSummaryAsync(Label summary)
    {
        await RunDatabaseActionAsync(async () =>
        {
            var data = await Task.Run(() => _repository.GetSummary());
            summary.Text = $"Productos: {data.Products}\nClientes: {data.Customers}\nVentas registradas: {data.Sales}\nIngresos acumulados: Bs {data.Revenue:N2}";
            SetStatus("Resumen actualizado desde SQL Server.");
        });
    }

    private async Task RunDatabaseActionAsync(Func<Task> action)
    {
        UseWaitCursor = true;
        try { await action(); }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                $"No se pudo completar la operación. Comprueba que SQL Server esté iniciado y que database/01_create_database.sql se haya ejecutado.\n\nDetalle: {ex.GetBaseException().Message}",
                "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetStatus("Error al comunicarse con SQL Server.");
        }
        finally { UseWaitCursor = false; }
    }

    private void SetStatus(string message) => _status.Text = message;

    private static DataGridView CreateGrid() => new()
    {
        ReadOnly = true,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle
    };
}
