using Microsoft.Data.SqlClient;
using NexCodeSales.Data;

namespace NexCodeSales;

internal sealed class ConnectionSetupDialog : Form
{
    private readonly TextBox _server = new() { Text = Database.Server, Width = 420 };
    private readonly Label _message = new() { AutoSize = true, MaximumSize = new Size(530, 0), ForeColor = Color.FromArgb(78, 88, 103) };
    private readonly Button _test = new() { Text = "Probar conexión", AutoSize = true };
    private readonly Button _save = new() { Text = "Guardar y conectar", AutoSize = true, Enabled = false };

    internal ConnectionSetupDialog()
    {
        Text = "Conexión con SQL Server";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(620, 370);
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(26), ColumnCount = 1, RowCount = 7 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

        layout.Controls.Add(new Label
        {
            Text = "Conecta tu instancia local",
            Font = new Font("Segoe UI Semibold", 18), ForeColor = Color.FromArgb(28, 48, 76), AutoSize = true
        }, 0, 0);
        layout.Controls.Add(new Label
        {
            Text = "Instancia del servidor SQL Server (no es la base de datos):",
            AutoSize = true, ForeColor = Color.FromArgb(58, 68, 83)
        }, 0, 1);
        layout.Controls.Add(_server, 0, 2);
        _server.TextChanged += (_, _) => _save.Enabled = false;
        var presets = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
        foreach (var (label, value) in new[]
        {
            ("SQL Express", @".\SQLEXPRESS"),
            ("LocalDB", @"(localdb)\MSSQLLocalDB"),
            ("Instancia predeterminada", "localhost")
        })
        {
            var button = new Button { Text = label, AutoSize = true, FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(31, 82, 133) };
            button.Click += (_, _) => { _server.Text = value; _save.Enabled = false; };
            presets.Controls.Add(button);
        }
        layout.Controls.Add(presets, 0, 3);
        layout.Controls.Add(_message, 0, 4);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var close = new Button { Text = "Continuar sin conexión", AutoSize = true, DialogResult = DialogResult.Cancel };
        _save.Click += (_, _) =>
        {
            Database.SaveServer(_server.Text);
            DialogResult = DialogResult.OK;
            Close();
        };
        _test.Click += async (_, _) => await TestAsync();
        actions.Controls.Add(close);
        actions.Controls.Add(_save);
        actions.Controls.Add(_test);
        layout.Controls.Add(actions, 0, 5);
        layout.Controls.Add(new Label
        {
            Text = "Si la prueba falla, inicia el servicio SQL Server y ejecuta database/01_create_database.sql en SSMS.",
            AutoSize = true, ForeColor = Color.FromArgb(105, 113, 126), Font = new Font("Segoe UI", 8.5f)
        }, 0, 6);
        Controls.Add(layout);
        CancelButton = close;
    }

    private async Task TestAsync()
    {
        if (string.IsNullOrWhiteSpace(_server.Text))
        {
            _message.Text = "Escribe el nombre de la instancia, por ejemplo .\\SQLEXPRESS.";
            _message.ForeColor = Color.Firebrick;
            return;
        }

        _test.Enabled = false;
        _save.Enabled = false;
        _message.Text = "Probando servidor y base de datos…";
        _message.ForeColor = Color.FromArgb(78, 88, 103);
        var server = _server.Text.Trim();
        try
        {
            await Task.Run(() => Database.TestConnectionAsync(server));
            _message.Text = "Conexión correcta. NexCodeSales está disponible en esta instancia.";
            _message.ForeColor = Color.FromArgb(25, 128, 82);
            _save.Enabled = true;
        }
        catch (Exception ex)
        {
            _message.Text = GetGuidance(ex);
            _message.ForeColor = Color.Firebrick;
        }
        finally { _test.Enabled = true; }
    }

    private static string GetGuidance(Exception exception)
    {
        var message = exception.GetBaseException().Message;
        if (message.Contains("error: 40", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("instance-specific", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("No se encontró", StringComparison.OrdinalIgnoreCase))
            return "No se encontró esa instancia. Prueba .\\SQLEXPRESS o (localdb)\\MSSQLLocalDB. En Windows, abre Servicios y confirma que SQL Server (SQLEXPRESS) esté iniciado.\n\nDetalle: " + message;
        if (message.Contains("No existe la base de datos", StringComparison.OrdinalIgnoreCase))
            return "El servidor responde, pero falta la base NexCodeSales. Ejecuta database/01_create_database.sql en SSMS y vuelve a probar.\n\nDetalle: " + message;
        if (message.Contains("Cannot open database", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("no se puede abrir la base de datos", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("Login failed for user", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("Error Number: 4060", StringComparison.OrdinalIgnoreCase))
            return "La base NexCodeSales existe, pero el usuario de Windows no tiene permisos. Abre database/02_grant_windows_access.sql, cambia DOMINIO\\Usuario por el usuario indicado en este error y ejecútalo en SSMS con una cuenta administradora de SQL Server. Luego vuelve a probar.\n\nDetalle: " + message;
        return "No se pudo conectar. Comprueba que SQL Server esté iniciado y que tu usuario de Windows tenga acceso.\n\nDetalle: " + message;
    }
}

