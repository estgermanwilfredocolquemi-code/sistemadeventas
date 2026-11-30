using NexCodeSales.Models;

namespace NexCodeSales;

internal sealed class CustomerDialog : Form
{
    private readonly TextBox _name = new();
    private readonly TextBox _phone = new();
    private readonly TextBox _email = new();

    internal string CustomerName => _name.Text.Trim();
    internal string Phone => _phone.Text.Trim();
    internal string Email => _email.Text.Trim();
    internal int? ExistingCustomerId { get; }

    internal CustomerDialog(Customer? customer = null)
    {
        ExistingCustomerId = customer?.Id;
        Text = customer is null ? "Agregar cliente" : "Editar cliente";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ClientSize = new Size(420, 230);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = 4 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AddRow(layout, 0, "Nombre", _name);
        AddRow(layout, 1, "Teléfono", _phone);
        AddRow(layout, 2, "Correo", _email);
        if (customer is not null)
        {
            _name.Text = customer.Name;
            _phone.Text = customer.Phone;
            _email.Text = customer.Email;
        }
        var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
        var save = new Button { Text = customer is null ? "Guardar cliente" : "Guardar cambios", AutoSize = true };
        var cancel = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, AutoSize = true };
        save.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(CustomerName))
            {
                MessageBox.Show(this, "El nombre es obligatorio.", "Datos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        };
        buttons.Controls.Add(save);
        buttons.Controls.Add(cancel);
        layout.Controls.Add(buttons, 0, 3);
        layout.SetColumnSpan(buttons, 2);
        Controls.Add(layout);
        AcceptButton = save;
        CancelButton = cancel;
    }

    private static void AddRow(TableLayoutPanel layout, int row, string label, Control input)
    {
        input.Dock = DockStyle.Fill;
        layout.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
        layout.Controls.Add(input, 1, row);
    }
}

