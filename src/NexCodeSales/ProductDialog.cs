using NexCodeSales.Models;
using NexCodeSales.Data;

namespace NexCodeSales;

internal sealed class ProductDialog : Form
{
    private readonly TextBox _name = new();
    private readonly TextBox _category = new();
    private readonly NumericUpDown _price = new() { DecimalPlaces = 2, Maximum = 10000000, Minimum = 0.01m, Value = 1, Width = 180 };
    private readonly NumericUpDown _stock = new() { Maximum = 1000000, Minimum = 0, Width = 180 };
    private readonly PictureBox _preview = new() { Width = 82, Height = 64, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(245, 247, 251) };
    internal string ImagePath { get; private set; } = "";

    internal string ProductName => _name.Text.Trim();
    internal string Category => _category.Text.Trim();
    internal decimal Price => _price.Value;
    internal int Stock => (int)_stock.Value;
    internal int? ExistingProductId { get; }

    internal ProductDialog(Product? product = null)
    {
        ExistingProductId = product?.Id;
        Text = product is null ? "Agregar producto" : "Editar producto";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ClientSize = new Size(480, 360);
        Font = new Font("Segoe UI", 10);
        BackColor = Color.White;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22), ColumnCount = 2, RowCount = 6 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AddRow(layout, 0, "Nombre", _name);
        AddRow(layout, 1, "Categoría", _category);
        AddRow(layout, 2, "Precio (Bs)", _price);
        AddRow(layout, 3, "Stock", _stock);
        if (product is not null)
        {
            ImagePath = product.ImagePath;
            _name.Text = product.Name;
            _category.Text = product.Category;
            _price.Value = Math.Max(_price.Minimum, Math.Min(_price.Maximum, product.Price));
            _stock.Value = Math.Min(_stock.Maximum, product.Stock);
            LoadPreview(ProductImageStorage.Resolve(ImagePath));
        }
        var imageRow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
        var chooseImage = new Button { Text = "Elegir fotografía", AutoSize = true, Anchor = AnchorStyles.Left };
        chooseImage.Click += (_, _) => ChooseImage();
        imageRow.Controls.Add(_preview);
        imageRow.Controls.Add(chooseImage);
        layout.Controls.Add(new Label { Text = "Imagen", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 4);
        layout.Controls.Add(imageRow, 1, 4);
        var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
        var save = new Button { Text = product is null ? "Guardar producto" : "Guardar cambios", DialogResult = DialogResult.None, AutoSize = true };
        var cancel = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, AutoSize = true };
        save.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(ProductName) || string.IsNullOrWhiteSpace(Category))
            {
                MessageBox.Show(this, "Completa el nombre y la categoría.", "Datos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        };
        buttons.Controls.Add(save);
        buttons.Controls.Add(cancel);
        layout.Controls.Add(buttons, 0, 5);
        layout.SetColumnSpan(buttons, 2);
        Controls.Add(layout);
        AcceptButton = save;
        CancelButton = cancel;
    }

    private void ChooseImage()
    {
        using var picker = new OpenFileDialog
        {
            Title = "Selecciona la fotografía del producto",
            Filter = "Imágenes|*.png;*.jpg;*.jpeg;*.webp;*.bmp",
            CheckFileExists = true
        };
        if (picker.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            ImagePath = ProductImageStorage.StoreSelectedImage(picker.FileName);
            LoadPreview(ImagePath);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "No se pudo cargar la imagen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void LoadPreview(string path)
    {
        if (!File.Exists(path)) return;
        using var image = Image.FromFile(path);
        var copy = new Bitmap(image);
        _preview.Image?.Dispose();
        _preview.Image = copy;
    }

    private static void AddRow(TableLayoutPanel layout, int row, string label, Control input)
    {
        input.Dock = DockStyle.Fill;
        layout.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
        layout.Controls.Add(input, 1, row);
    }
}

