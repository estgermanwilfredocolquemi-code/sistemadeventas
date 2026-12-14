using System.Data;
using System.Diagnostics;
using NexCodeSales.Data;
using NexCodeSales.Models;

namespace NexCodeSales;

internal sealed class MainForm : Form
{
    private static readonly Color Ink = Color.FromArgb(25, 39, 61);
    private static readonly Color Navy = Color.FromArgb(20, 35, 58);
    private static readonly Color Blue = Color.FromArgb(44, 106, 202);
    private static readonly Color Canvas = Color.FromArgb(245, 247, 251);
    private readonly SalesRepository _repository = new();
    private readonly WebOrdersRepository _webOrdersRepository = new();
    private readonly LocalApiHost _localApiHost = new();
    private readonly Panel _content = new() { Dock = DockStyle.Fill, Padding = new Padding(26) };
    private readonly Label _status = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(99, 110, 128) };
    private readonly List<Button> _navButtons = [];
    private List<Product> _products = [];
    private List<Customer> _customers = [];
    private Label? _connectionBadge;
    private string _activePage = "Inicio";
    private bool _administratorUnlocked;

    internal MainForm()
    {
        Text = "NexCode Sales | Gestión comercial";
        MinimumSize = new Size(1120, 720);
        Size = new Size(1380, 860);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Canvas;
        Font = new Font("Segoe UI", 10);
        BuildShell();
        Shown += async (_, _) => await ConnectOnStartupAsync();
        FormClosed += (_, _) => _localApiHost.Dispose();
    }

    private void BuildShell()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Canvas };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        root.Controls.Add(BuildHeader(), 0, 0);

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 228));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        body.Controls.Add(BuildSidebar(), 0, 0);
        _content.BackColor = Canvas;
        body.Controls.Add(_content, 1, 0);
        root.Controls.Add(body, 0, 1);

        var footer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 0, 20, 0), BackColor = Color.White };
        footer.Controls.Add(_status);
        root.Controls.Add(footer, 0, 2);
        Controls.Add(root);
        ShowPage("Inicio");
    }

    private Control BuildHeader()
    {
        var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(26, 10, 24, 10) };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Color.White, Margin = Padding.Empty };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 228));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 410));

        var title = new Label { Text = "NEXCODE  /  SALES", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI Semibold", 19), ForeColor = Ink };
        var universityBox = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 5, 16, 5), Padding = new Padding(12, 4, 10, 4), BackColor = Color.FromArgb(243, 247, 252), BorderStyle = BorderStyle.FixedSingle };
        var universityLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.Transparent, Margin = Padding.Empty };
        universityLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        universityLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        universityLayout.Controls.Add(new Label { Text = "UNIVERSIDAD PRIVADA", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft, Font = new Font("Segoe UI", 7.5f), ForeColor = Color.FromArgb(94, 112, 137) }, 0, 0);
        universityLayout.Controls.Add(new Label { Text = "UNIFRANZ", Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft, Font = new Font("Segoe UI Semibold", 13), ForeColor = Ink }, 0, 1);
        universityBox.Controls.Add(universityLayout);

        var right = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 10, 0, 0), Margin = Padding.Empty };
        var settings = MakeButton("⚙  Conexión SQL", ButtonStyle.Secondary);
        settings.Click += async (_, _) => await OpenConnectionSettingsAsync();
        _connectionBadge = new Label { Text = "●  Conectando…", AutoSize = true, ForeColor = Color.DarkGoldenrod, Padding = new Padding(8, 11, 14, 0) };
        right.Controls.Add(settings);
        right.Controls.Add(_connectionBadge);

        layout.Controls.Add(title, 0, 0);
        layout.Controls.Add(universityBox, 1, 0);
        layout.Controls.Add(right, 2, 0);
        header.Controls.Add(layout);
        return header;
    }

    private Control BuildSidebar()
    {
        var side = new Panel { Dock = DockStyle.Fill, BackColor = Navy, Padding = new Padding(14, 24, 14, 16) };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 11, BackColor = Navy };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
        for (var i = 1; i <= 9; i++) layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(new Label
        {
            Text = "GESTIÓN\nCOMERCIAL", ForeColor = Color.FromArgb(177, 194, 219), Font = new Font("Segoe UI Semibold", 9),
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        var nav = new[]
        {
            ("Inicio", "▦   Inicio"), ("Productos", "▣   Productos"), ("Clientes", "◎   Clientes"),
            ("Ventas", "▤   Ventas"), ("Reportes", "◷   Reportes"), ("Administrador", "◆   Administrador"),
            ("Vendedor", "◆   Vendedor"), ("Cliente", "◆   Cliente"), ("Pedidos web", "▤   Pedidos web")
        };
        for (var i = 0; i < nav.Length; i++)
        {
            var (page, caption) = nav[i];
            var button = new Button
            {
                Text = caption, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14, 0, 0, 0),
                FlatStyle = FlatStyle.Flat, BackColor = Navy, ForeColor = Color.FromArgb(207, 217, 232), Font = new Font("Segoe UI", 10)
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (_, _) => ShowPage(page);
            _navButtons.Add(button);
            layout.Controls.Add(button, 0, i + 1);
        }
        layout.Controls.Add(new Label
        {
            Text = "NEXCODE SALES  •  PERFILES", Dock = DockStyle.Bottom, ForeColor = Color.FromArgb(129, 148, 176),
            Font = new Font("Segoe UI", 8), TextAlign = ContentAlignment.BottomLeft
        }, 0, 9);
        side.Controls.Add(layout);
        return side;
    }

    private void ShowPage(string page)
    {
        if (page == "Administrador" && !_administratorUnlocked)
        {
            if (!RequestAdministratorAccess())
            {
                SetStatus("Acceso de administrador cancelado o código incorrecto.");
                return;
            }
            _administratorUnlocked = true;
        }

        _activePage = page;
        foreach (var button in _navButtons)
        {
            var active = button.Text.Contains(page, StringComparison.OrdinalIgnoreCase);
            button.BackColor = active ? Color.FromArgb(43, 65, 95) : Navy;
            button.ForeColor = active ? Color.White : Color.FromArgb(207, 217, 232);
        }
        _content.Controls.Clear();
        _content.Controls.Add(page switch
        {
            "Productos" => BuildProductsPage(),
            "Clientes" => BuildCustomersPage(),
            "Ventas" => BuildSalesPage(),
            "Reportes" => BuildReportsPage(),
            "Administrador" => BuildAdministratorPage(),
            "Vendedor" => BuildSellerPage(),
            "Cliente" => BuildClientPage(),
            "Pedidos web" => BuildWebOrdersPage(),
            _ => BuildDashboardPage()
        });
    }

    private Control BuildWebOrdersPage()
    {
        var page = new Panel { Dock = DockStyle.Fill };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(PageTitle("Pedidos de la tienda web", "Pedidos compartidos en SQL Server desde NexCode Market"), 0, 0);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 8), WrapContents = false };
        var status = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };
        status.Items.AddRange(["Pedido recibido", "En preparación", "Listo para salir", "En camino", "Entregado", "Cancelado"]);
        status.SelectedIndex = 0;
        var minutes = new NumericUpDown { Minimum = 0, Maximum = 240, Value = 25, Width = 76, TextAlign = HorizontalAlignment.Center };
        var update = MakeButton("Actualizar estado", ButtonStyle.Primary);
        var refresh = MakeButton("Recargar pedidos", ButtonStyle.Secondary);
        var hint = new Label { Text = "Estado", AutoSize = true, Padding = new Padding(0, 9, 0, 0) };
        var etaHint = new Label { Text = "Min. entrega", AutoSize = true, Padding = new Padding(8, 9, 0, 0) };
        toolbar.Controls.AddRange([status, hint, minutes, etaHint, update, refresh]);
        layout.Controls.Add(toolbar, 0, 1);
        var grid = CreateGrid();
        grid.RowTemplate.Height = 48;
        grid.DataSource = WebOrderRows([]);
        update.Click += async (_, _) =>
        {
            if (grid.CurrentRow is null || grid.CurrentRow.DataBoundItem is not DataRowView row) { MessageBox.Show(this, "Selecciona un pedido.", "Pedidos web"); return; }
            try
            {
                var orderId = Convert.ToInt32(row["Id"]);
                var selectedStatus = Convert.ToString(status.SelectedItem)!;
                int? deliveryMinutes = (int)minutes.Value == 0 ? null : (int)minutes.Value;
                await Task.Run(() => _webOrdersRepository.UpdateStatus(orderId, selectedStatus, deliveryMinutes));
                await LoadWebOrderRowsAsync(grid);
                SetStatus("Estado del pedido web actualizado.");
            }
            catch (Exception ex) { ShowDatabaseError(ex); }
        };
        refresh.Click += async (_, _) => await LoadWebOrderRowsAsync(grid);
        grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex < 0 || grid.Rows[e.RowIndex].DataBoundItem is not DataRowView row) return;
            MessageBox.Show(this, $"Cliente: {row["Cliente"]}\nTeléfono: {row["Teléfono"]}\nDirección: {row["Zona"]}, {row["Dirección"]}\nProductos: {row["Productos"]}\nTotal: {row["Total"]}", "Detalle del pedido");
        };
        layout.Controls.Add(grid, 0, 2);
        page.Controls.Add(layout);
        _ = LoadWebOrderRowsAsync(grid);
        return page;
    }

    private async Task LoadWebOrderRowsAsync(DataGridView grid)
    {
        try
        {
            var orders = await Task.Run(_webOrdersRepository.GetOrders);
            grid.DataSource = WebOrderRows(orders);
            if (grid.Columns["Id"] is { } idColumn) idColumn.Visible = false;
            SetStatus($"Pedidos web cargados: {orders.Count}.");
        }
        catch (Exception ex) { ShowDatabaseError(ex); }
    }

    private static DataTable WebOrderRows(IEnumerable<WebOrder> orders)
    {
        var table = new DataTable();
        table.Columns.Add("Id", typeof(int)); table.Columns.Add("Código", typeof(string));
        table.Columns.Add("Cliente", typeof(string)); table.Columns.Add("Teléfono", typeof(string));
        table.Columns.Add("Zona", typeof(string)); table.Columns.Add("Dirección", typeof(string));
        table.Columns.Add("Productos", typeof(string)); table.Columns.Add("Total", typeof(string));
        table.Columns.Add("Estado", typeof(string)); table.Columns.Add("Creado", typeof(string));
        table.Columns.Add("Minutos", typeof(string));
        foreach (var order in orders)
            table.Rows.Add(order.Id, order.Code, order.Customer, order.Phone, order.Zone, order.Address, order.Items,
                $"Bs {order.Total:N2}", order.Status, order.CreatedAt.ToString("g"), order.DeliveryMinutes?.ToString() ?? "—");
        return table;
    }

    private Control BuildDashboardPage()
    {
        var page = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        var stack = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1, RowCount = 5 };
        stack.Controls.Add(PageTitle("Panel principal", "Resumen de actividad y accesos rápidos"), 0, 0);
        var cards = new FlowLayoutPanel { Name = "metricCards", Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Padding = new Padding(0, 12, 0, 16) };
        cards.Controls.Add(MetricCard("Ventas de hoy", "—", "Bs", Color.FromArgb(46, 111, 205)));
        cards.Controls.Add(MetricCard("Operaciones", "—", "ventas", Color.FromArgb(26, 150, 126)));
        cards.Controls.Add(MetricCard("Productos", "—", "registrados", Color.FromArgb(125, 86, 194)));
        cards.Controls.Add(MetricCard("Stock por revisar", "—", "productos", Color.FromArgb(222, 143, 50)));
        stack.Controls.Add(cards, 0, 1);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 2, 0, 20) };
        var sale = MakeButton("＋  Nueva venta", ButtonStyle.Primary);
        sale.Click += async (_, _) => await OpenSaleAsync();
        var product = MakeButton("＋  Agregar producto", ButtonStyle.Secondary);
        product.Click += async (_, _) => await AddProductAsync();
        var customer = MakeButton("＋  Agregar cliente", ButtonStyle.Secondary);
        customer.Click += async (_, _) => await AddCustomerAsync();
        var web = MakeButton("Abrir tienda web", ButtonStyle.Secondary);
        web.Click += async (_, _) =>
        {
            if (!await _localApiHost.StartAsync())
            {
                MessageBox.Show(this, "No se pudo iniciar la tienda local. Revisa la carpeta api junto al ejecutable.", "Tienda web");
                return;
            }
            Process.Start(new ProcessStartInfo("http://localhost:5080") { UseShellExecute = true });
        };
        actions.Controls.AddRange([sale, product, customer, web]);
        stack.Controls.Add(actions, 0, 2);

        var hint = new Panel { Dock = DockStyle.Top, Height = 128, BackColor = Color.White, Padding = new Padding(22) };
        hint.Controls.Add(new Label
        {
            Text = "Empieza aquí\n\nRegistra ventas con varios productos, controla el stock y consulta el historial desde el menú lateral.\nSi ves el estado ‘Sin conexión’, usa ‘Conexión SQL’ para elegir tu instancia.",
            Dock = DockStyle.Fill, ForeColor = Color.FromArgb(63, 76, 97), Font = new Font("Segoe UI", 10)
        });
        stack.Controls.Add(hint, 0, 3);
        var refresh = MakeButton("Actualizar panel", ButtonStyle.Link);
        refresh.Click += async (_, _) => await RefreshDataAsync();
        stack.Controls.Add(refresh, 0, 4);
        page.Controls.Add(stack);
        return page;
    }

    private Control BuildProductsPage()
    {
        var page = new Panel { Dock = DockStyle.Fill };
        var stack = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        stack.Controls.Add(PageTitle("Productos e inventario", "Consulta precios, categorías y niveles de stock"), 0, 0);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 8, 0, 8) };
        var search = new TextBox { PlaceholderText = "Buscar producto o categoría…", Width = 350, Height = 36 };
        var add = MakeButton("＋  Nuevo producto", ButtonStyle.Primary);
        var edit = MakeButton("Editar seleccionado", ButtonStyle.Secondary);
        var refresh = MakeButton("Actualizar", ButtonStyle.Secondary);
        toolbar.Controls.AddRange([search, add, edit, refresh]);
        stack.Controls.Add(toolbar, 0, 1);
        var grid = CreateGrid();
        SetProductTable(grid, _products);
        search.TextChanged += (_, _) => SetProductTable(grid, _products.Where(p =>
            p.Name.Contains(search.Text, StringComparison.OrdinalIgnoreCase) || p.Category.Contains(search.Text, StringComparison.OrdinalIgnoreCase)).ToList());
        add.Click += async (_, _) => await AddProductAsync();
        edit.Click += async (_, _) => await EditProductAsync(grid);
        refresh.Click += async (_, _) => await LoadProductsAsync();
        stack.Controls.Add(grid, 0, 2);
        page.Controls.Add(stack);
        return page;
    }

    private Control BuildCustomersPage()
    {
        var page = new Panel { Dock = DockStyle.Fill };
        var stack = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        stack.Controls.Add(PageTitle("Clientes", "Directorio de clientes y datos de contacto"), 0, 0);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 8) };
        var search = new TextBox { PlaceholderText = "Buscar por nombre, teléfono o correo…", Width = 390 };
        var add = MakeButton("＋  Nuevo cliente", ButtonStyle.Primary);
        var edit = MakeButton("Editar seleccionado", ButtonStyle.Secondary);
        var refresh = MakeButton("Actualizar", ButtonStyle.Secondary);
        toolbar.Controls.AddRange([search, add, edit, refresh]);
        stack.Controls.Add(toolbar, 0, 1);
        var grid = CreateGrid();
        grid.DataSource = CustomerRows(_customers);
        search.TextChanged += (_, _) => grid.DataSource = CustomerRows(_customers.Where(c =>
            c.Name.Contains(search.Text, StringComparison.OrdinalIgnoreCase) || c.Phone.Contains(search.Text, StringComparison.OrdinalIgnoreCase) || c.Email.Contains(search.Text, StringComparison.OrdinalIgnoreCase)).ToList());
        add.Click += async (_, _) => await AddCustomerAsync();
        edit.Click += async (_, _) => await EditCustomerAsync(grid);
        refresh.Click += async (_, _) => await LoadCustomersAsync();
        stack.Controls.Add(grid, 0, 2);
        page.Controls.Add(stack);
        return page;
    }

    private Control BuildSalesPage()
    {
        var page = new Panel { Dock = DockStyle.Fill };
        var stack = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        stack.Controls.Add(PageTitle("Ventas", "Historial reciente y nuevas operaciones"), 0, 0);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 8) };
        var add = MakeButton("＋  Registrar venta", ButtonStyle.Primary);
        var refresh = MakeButton("Actualizar historial", ButtonStyle.Secondary);
        toolbar.Controls.AddRange([add, refresh]);
        stack.Controls.Add(toolbar, 0, 1);
        var grid = CreateGrid();
        grid.DataSource = EmptySalesTable();
        add.Click += async (_, _) => await OpenSaleAsync();
        refresh.Click += async (_, _) => await LoadSalesAsync(grid);
        stack.Controls.Add(grid, 0, 2);
        page.Controls.Add(stack);
        _ = LoadSalesAsync(grid);
        return page;
    }

    private Control BuildReportsPage()
    {
        var page = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        var stack = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1, RowCount = 4 };
        stack.Controls.Add(PageTitle("Reportes", "Indicadores del día e historial de ventas"), 0, 0);
        var summary = new Label { Text = "Conecta a SQL Server para cargar los indicadores.", AutoSize = true, Font = new Font("Segoe UI", 13), ForeColor = Ink, Padding = new Padding(0, 20, 0, 22) };
        stack.Controls.Add(summary, 0, 1);
        var grid = CreateGrid();
        grid.DataSource = EmptySalesTable();
        grid.Height = 420;
        stack.Controls.Add(grid, 0, 2);
        var refresh = MakeButton("Actualizar reporte", ButtonStyle.Secondary);
        refresh.Click += async (_, _) =>
        {
            await LoadDashboardStatsAsync(summary);
            await LoadSalesAsync(grid);
        };
        stack.Controls.Add(refresh, 0, 3);
        page.Controls.Add(stack);
        _ = LoadDashboardStatsAsync(summary);
        _ = LoadSalesAsync(grid);
        return page;
    }

    private bool RequestAdministratorAccess()
    {
        using var prompt = new Form
        {
            Text = "Acceso de administrador",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ClientSize = new Size(360, 150),
            BackColor = Color.White,
            Font = new Font("Segoe UI", 10)
        };
        var label = new Label { Text = "Introduce el código de administrador:", Left = 18, Top = 18, Width = 324, Height = 26 };
        var input = new TextBox { Left = 18, Top = 50, Width = 324, UseSystemPasswordChar = true, MaxLength = 12 };
        var enter = new Button { Text = "Entrar", Left = 178, Top = 98, Width = 78, DialogResult = DialogResult.OK };
        var cancel = new Button { Text = "Cancelar", Left = 264, Top = 98, Width = 78, DialogResult = DialogResult.Cancel };
        prompt.Controls.AddRange([label, input, enter, cancel]);
        prompt.AcceptButton = enter;
        prompt.CancelButton = cancel;
        return prompt.ShowDialog(this) == DialogResult.OK && input.Text == "1234";
    }

    private Control BuildAdministratorPage()
    {
        var page = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        var stack = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1, RowCount = 4 };
        stack.Controls.Add(PageTitle("Panel del administrador", "Control general del catálogo, clientes, ventas e inventario"), 0, 0);
        var cards = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Padding = new Padding(0, 12, 0, 18) };
        cards.Controls.Add(MetricCard("Acciones", "Catálogo", "productos e inventario", Color.FromArgb(125, 86, 194)));
        cards.Controls.Add(MetricCard("Supervisión", "Ventas", "historial y reportes", Color.FromArgb(46, 111, 205)));
        cards.Controls.Add(MetricCard("Relaciones", "Clientes", "altas y consultas", Color.FromArgb(26, 150, 126)));
        stack.Controls.Add(cards, 0, 1);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 0, 0, 20) };
        var catalog = MakeButton("Administrar productos", ButtonStyle.Primary);
        catalog.Click += (_, _) => ShowPage("Productos");
        var customers = MakeButton("Administrar clientes", ButtonStyle.Secondary);
        customers.Click += (_, _) => ShowPage("Clientes");
        var sales = MakeButton("Consultar ventas", ButtonStyle.Secondary);
        sales.Click += (_, _) => ShowPage("Ventas");
        var reports = MakeButton("Ver reportes", ButtonStyle.Secondary);
        reports.Click += (_, _) => ShowPage("Reportes");
        buttons.Controls.AddRange([catalog, customers, sales, reports]);
        stack.Controls.Add(buttons, 0, 2);
        var note = new Label
        {
            Text = "El panel solicita el código de demostración 1234. Este código está fijo en el código fuente y no sustituye una autenticación segura. Los demás perfiles siguen siendo pantallas de demostración.",
            AutoSize = true, MaximumSize = new Size(820, 0), Padding = new Padding(18), BackColor = Color.White, ForeColor = Color.FromArgb(74, 84, 102)
        };
        stack.Controls.Add(note, 0, 3);
        page.Controls.Add(stack);
        return page;
    }

    private Control BuildSellerPage()
    {
        var page = new Panel { Dock = DockStyle.Fill };
        var stack = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        stack.Controls.Add(PageTitle("Espacio del vendedor", "Busca artículos, revisa existencias y registra ventas"), 0, 0);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 8) };
        var sale = MakeButton("＋  Nueva venta", ButtonStyle.Primary);
        sale.Click += async (_, _) => await OpenSaleAsync();
        var refresh = MakeButton("Actualizar productos", ButtonStyle.Secondary);
        refresh.Click += async (_, _) => await LoadProductsAsync();
        var search = new TextBox { PlaceholderText = "Buscar artículo…", Width = 310 };
        toolbar.Controls.AddRange([sale, refresh, search]);
        stack.Controls.Add(toolbar, 0, 1);
        var grid = CreateGrid();
        SetProductTable(grid, _products);
        search.TextChanged += (_, _) => SetProductTable(grid, _products.Where(p => p.Name.Contains(search.Text, StringComparison.OrdinalIgnoreCase)).ToList());
        stack.Controls.Add(grid, 0, 2);
        page.Controls.Add(stack);
        return page;
    }

    private Control BuildClientPage()
    {
        var page = new Panel { Dock = DockStyle.Fill };
        var stack = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        stack.Controls.Add(PageTitle("Portal del cliente", "Consulta el catálogo y revisa tus compras registradas"), 0, 0);
        var selector = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12, 8, 12, 8) };
        selector.Controls.Add(new Label { Text = "Cliente de consulta", AutoSize = true, Padding = new Padding(0, 6, 8, 0), ForeColor = Ink });
        var customerPicker = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 390 };
        customerPicker.DataSource = _customers.ToList();
        customerPicker.DisplayMember = nameof(Customer.Name);
        customerPicker.ValueMember = nameof(Customer.Id);
        selector.Controls.Add(customerPicker);
        stack.Controls.Add(selector, 0, 1);
        var split = new SplitContainer { Dock = DockStyle.Fill, Size = new Size(950, 500), Orientation = Orientation.Vertical, SplitterDistance = 430, BackColor = Canvas };
        var catalogPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 12, 0) };
        catalogPanel.Controls.Add(CreateSectionGrid("Catálogo disponible", ProductRows(_products)));
        var historyPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 0, 0, 0) };
        var purchaseGrid = CreateGrid();
        historyPanel.Controls.Add(purchaseGrid);
        split.Panel1.Controls.Add(catalogPanel);
        split.Panel2.Controls.Add(historyPanel);
        stack.Controls.Add(new Label { Text = "CATÁLOGO                                              MIS COMPRAS", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(104, 115, 132), Font = new Font("Segoe UI Semibold", 8.5f) }, 0, 2);
        stack.Controls.Add(split, 0, 3);
        customerPicker.SelectedValueChanged += async (_, _) =>
        {
            if (customerPicker.SelectedItem is Customer customer)
                await LoadCustomerPurchasesAsync(customer.Id, purchaseGrid);
        };
        if (_customers.Count > 0) _ = LoadCustomerPurchasesAsync(_customers[0].Id, purchaseGrid);
        page.Controls.Add(stack);
        return page;
    }

    private static Control CreateSectionGrid(string title, object data)
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(new Label { Text = title, Dock = DockStyle.Fill, ForeColor = Ink, Font = new Font("Segoe UI Semibold", 10) }, 0, 0);
        var grid = CreateGrid(); grid.DataSource = data;
        layout.Controls.Add(grid, 0, 1);
        return layout;
    }

    private async Task LoadCustomerPurchasesAsync(int customerId, DataGridView grid)
    {
        try { grid.DataSource = await Task.Run(() => _repository.GetCustomerPurchases(customerId)); }
        catch (Exception ex) { ShowDatabaseError(ex); }
    }

    private async Task ConnectOnStartupAsync()
    {
        try
        {
            await RefreshDataAsync();
            SetConnectionState(true, "SQL Server conectado");
            var apiReady = await _localApiHost.StartAsync();
            SetStatus(apiReady
                ? "Tienda web local lista: http://localhost:5080"
                : "SQL Server conectado. No se encontró la API local; vuelve a descargar el ejecutable completo.");
        }
        catch
        {
            SetConnectionState(false, "Sin conexión con SQL Server");
            SetStatus("Modo sin conexión. Configura SQL Server desde el botón superior para guardar y consultar datos.");
        }
    }

    private async Task OpenConnectionSettingsAsync()
    {
        using var dialog = new ConnectionSetupDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            await RefreshDataAsync();
            SetConnectionState(true, "SQL Server conectado");
            var apiReady = await _localApiHost.RestartAsync();
            SetStatus(apiReady
                ? "Conexión comprobada. Tienda web disponible en http://localhost:5080."
                : "Conexión comprobada, pero no se pudo iniciar la API local.");
        }
        catch (Exception ex) { ShowDatabaseError(ex); }
    }

    private async Task RefreshDataAsync()
    {
        await LoadProductsAsync();
        await LoadCustomersAsync();
        await LoadDashboardAsync();
        if (_activePage is "Ventas" or "Reportes") ShowPage(_activePage);
    }

    private async Task LoadProductsAsync()
    {
        _products = await Task.Run(_repository.GetProducts);
        if (_activePage == "Productos") ShowPage("Productos");
    }

    private async Task LoadCustomersAsync()
    {
        _customers = await Task.Run(_repository.GetCustomers);
        if (_activePage == "Clientes") ShowPage("Clientes");
    }

    private async Task LoadDashboardAsync()
    {
        var stats = await Task.Run(_repository.GetDashboardStats);
        var cardHost = FindControl<FlowLayoutPanel>(_content, "metricCards");
        if (cardHost is null) return;
        cardHost.Controls.Clear();
        cardHost.Controls.Add(MetricCard("Ventas de hoy", $"Bs {stats.RevenueToday:N2}", $"{stats.SalesToday} operaciones", Color.FromArgb(46, 111, 205)));
        cardHost.Controls.Add(MetricCard("Productos", stats.Products.ToString("N0"), "en catálogo", Color.FromArgb(125, 86, 194)));
        cardHost.Controls.Add(MetricCard("Clientes", stats.Customers.ToString("N0"), "registrados", Color.FromArgb(26, 150, 126)));
        cardHost.Controls.Add(MetricCard("Stock bajo", stats.LowStock.ToString("N0"), "5 unidades o menos", Color.FromArgb(222, 143, 50)));
    }

    private async Task LoadDashboardStatsAsync(Label summary)
    {
        try
        {
            var stats = await Task.Run(_repository.GetDashboardStats);
            summary.Text = $"Ventas de hoy: {stats.SalesToday}\nIngresos de hoy: Bs {stats.RevenueToday:N2}\nProductos registrados: {stats.Products}\nClientes registrados: {stats.Customers}\nProductos con stock bajo: {stats.LowStock}";
            SetConnectionState(true, "SQL Server conectado");
        }
        catch (Exception ex) { summary.Text = "No se pudo cargar el reporte. Revisa la conexión con SQL Server."; ShowDatabaseError(ex); }
    }

    private async Task LoadSalesAsync(DataGridView grid)
    {
        try { grid.DataSource = await Task.Run(() => _repository.GetRecentSales()); }
        catch (Exception ex) { ShowDatabaseError(ex); }
    }

    private async Task AddProductAsync()
    {
        using var dialog = new ProductDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            await Task.Run(() => _repository.AddProduct(dialog.ItemName, dialog.Category, dialog.Price, dialog.Stock, dialog.ImagePath));
            await LoadProductsAsync(); await LoadDashboardAsync();
            SetStatus("Producto guardado correctamente.");
        }
        catch (Exception ex) { ShowDatabaseError(ex); }
    }

    private async Task EditProductAsync(DataGridView grid)
    {
        if (grid.CurrentRow is null || !int.TryParse(Convert.ToString(grid.CurrentRow.Cells[0].Value), out var id))
        {
            MessageBox.Show(this, "Selecciona un producto de la lista.", "Producto requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        var selected = _products.FirstOrDefault(product => product.Id == id);
        if (selected is null) return;
        using var dialog = new ProductDialog(selected);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            await Task.Run(() => _repository.UpdateProduct(id, dialog.ItemName, dialog.Category, dialog.Price, dialog.Stock, dialog.ImagePath));
            await LoadProductsAsync(); await LoadDashboardAsync();
            SetStatus("Producto actualizado correctamente.");
        }
        catch (Exception ex) { ShowDatabaseError(ex); }
    }

    private async Task AddCustomerAsync()
    {
        using var dialog = new CustomerDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            await Task.Run(() => _repository.AddCustomer(dialog.CustomerName, dialog.Phone, dialog.Email));
            await LoadCustomersAsync(); await LoadDashboardAsync();
            SetStatus("Cliente guardado correctamente.");
        }
        catch (Exception ex) { ShowDatabaseError(ex); }
    }

    private async Task EditCustomerAsync(DataGridView grid)
    {
        if (grid.CurrentRow is null || !int.TryParse(Convert.ToString(grid.CurrentRow.Cells[0].Value), out var id))
        {
            MessageBox.Show(this, "Selecciona un cliente de la lista.", "Cliente requerido", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        var selected = _customers.FirstOrDefault(customer => customer.Id == id);
        if (selected is null) return;
        using var dialog = new CustomerDialog(selected);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            await Task.Run(() => _repository.UpdateCustomer(id, dialog.CustomerName, dialog.Phone, dialog.Email));
            await LoadCustomersAsync(); await LoadDashboardAsync();
            SetStatus("Cliente actualizado correctamente.");
        }
        catch (Exception ex) { ShowDatabaseError(ex); }
    }

    private async Task OpenSaleAsync()
    {
        try
        {
            if (_products.Count == 0) _products = await Task.Run(_repository.GetProducts);
            if (_customers.Count == 0) _customers = await Task.Run(_repository.GetCustomers);
            using var dialog = new SaleDialog(_repository, _products, _customers);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            await LoadProductsAsync(); await LoadDashboardAsync();
            if (_activePage == "Ventas") ShowPage("Ventas");
            SetStatus($"Venta registrada. Total: Bs {dialog.Total:N2}.");
        }
        catch (Exception ex) { ShowDatabaseError(ex); }
    }

    private void ShowDatabaseError(Exception ex)
    {
        SetConnectionState(false, "Sin conexión con SQL Server");
        SetStatus("No se pudo guardar o cargar información. Revisa la configuración de SQL Server.");
        var result = MessageBox.Show(this,
            $"No se pudo completar la operación.\n\n{ex.GetBaseException().Message}\n\n¿Quieres configurar la instancia SQL Server ahora?",
            "Conexión con SQL Server", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (result == DialogResult.Yes) _ = OpenConnectionSettingsAsync();
    }

    private void SetConnectionState(bool connected, string text)
    {
        if (_connectionBadge is null) return;
        _connectionBadge.Text = connected ? $"●  {text}" : $"●  {text}";
        _connectionBadge.ForeColor = connected ? Color.FromArgb(25, 128, 82) : Color.FromArgb(190, 75, 65);
    }

    private void SetStatus(string text) => _status.Text = text;

    private static Control PageTitle(string title, string subtitle)
    {
        var panel = new Panel { Dock = DockStyle.Fill };
        panel.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI Semibold", 20), ForeColor = Ink, Dock = DockStyle.Top, Height = 38 });
        panel.Controls.Add(new Label { Text = subtitle, Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(111, 121, 137), Dock = DockStyle.Bottom, Height = 28 });
        return panel;
    }

    private static Panel MetricCard(string title, string value, string note, Color accent)
    {
        var card = new Panel { Width = 238, Height = 128, BackColor = Color.White, Margin = new Padding(0, 0, 14, 14), Padding = new Padding(18, 14, 14, 12) };
        var stripe = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = accent };
        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        body.Controls.Add(new Label { Text = title.ToUpperInvariant(), Dock = DockStyle.Fill, Font = new Font("Segoe UI Semibold", 8.5f), ForeColor = Color.FromArgb(101, 112, 130) }, 0, 0);
        body.Controls.Add(new Label { Text = value, Dock = DockStyle.Fill, Font = new Font("Segoe UI Semibold", 19), ForeColor = Ink }, 0, 1);
        body.Controls.Add(new Label { Text = note, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(118, 127, 143) }, 0, 2);
        card.Controls.Add(body);
        card.Controls.Add(stripe);
        return card;
    }

    private static DataGridView CreateGrid() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        AllowUserToAddRows = false, AllowUserToDeleteRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
        RowHeadersVisible = false, EnableHeadersVisualStyles = false, GridColor = Color.FromArgb(233, 237, 243),
        ColumnHeadersDefaultCellStyle = { BackColor = Color.FromArgb(237, 241, 247), ForeColor = Ink, Font = new Font("Segoe UI Semibold", 9), Padding = new Padding(8) },
        DefaultCellStyle = { Font = new Font("Segoe UI", 9.5f), Padding = new Padding(7), SelectionBackColor = Color.FromArgb(225, 237, 253), SelectionForeColor = Ink },
        RowTemplate = { Height = 68 }
    };

    private static DataTable ProductRows(IEnumerable<Product> products)
    {
        var table = new DataTable();
        table.Columns.Add("Foto", typeof(Image));
        table.Columns.Add("Código", typeof(int));
        table.Columns.Add("Producto", typeof(string));
        table.Columns.Add("Categoría", typeof(string));
        table.Columns.Add("Precio", typeof(string));
        table.Columns.Add("Stock", typeof(int));
        table.Columns.Add("Estado", typeof(string));
        foreach (var product in products)
        {
            var row = table.NewRow();
            var thumbnail = ProductImageStorage.CreateThumbnail(product.ImagePath);
            row["Foto"] = thumbnail is null ? DBNull.Value : thumbnail;
            row["Código"] = product.Id;
            row["Producto"] = product.Name;
            row["Categoría"] = product.Category;
            row["Precio"] = $"Bs {product.Price:N2}";
            row["Stock"] = product.Stock;
            row["Estado"] = product.Stock == 0 ? "Agotado" : product.Stock <= 5 ? "Stock bajo" : "Disponible";
            table.Rows.Add(row);
        }
        return table;
    }

    private static void SetProductTable(DataGridView grid, IEnumerable<Product> products)
    {
        grid.DataSource = ProductRows(products);
        var photoColumn = grid.Columns["Foto"];
        if (photoColumn is not null)
        {
            photoColumn.Width = 88;
            photoColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            if (photoColumn is DataGridViewImageColumn imageColumn)
                imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
        }
    }

    private static object CustomerRows(IEnumerable<Customer> customers) => customers.Select(c => new
    {
        Código = c.Id, Cliente = c.Name, Teléfono = c.Phone, Correo = c.Email
    }).ToList();

    private static DataTable EmptySalesTable() => new();

    private static Button MakeButton(string text, ButtonStyle style)
    {
        var (back, fore) = style switch
        {
            ButtonStyle.Primary => (Blue, Color.White),
            ButtonStyle.Secondary => (Color.White, Ink),
            _ => (Canvas, Blue)
        };
        var button = new Button { Text = text, AutoSize = true, Height = 38, BackColor = back, ForeColor = fore, FlatStyle = FlatStyle.Flat, Padding = new Padding(12, 2, 12, 2), Margin = new Padding(0, 0, 10, 0) };
        button.FlatAppearance.BorderColor = style == ButtonStyle.Secondary ? Color.FromArgb(220, 226, 234) : back;
        button.FlatAppearance.BorderSize = style == ButtonStyle.Link ? 0 : 1;
        button.Cursor = Cursors.Hand;
        return button;
    }

    private static T? FindControl<T>(Control root, string name) where T : Control
    {
        foreach (Control child in root.Controls)
        {
            if (child is T match && child.Name == name) return match;
            var nested = FindControl<T>(child, name);
            if (nested is not null) return nested;
        }
        return null;
    }

    private enum ButtonStyle { Primary, Secondary, Link }
}
