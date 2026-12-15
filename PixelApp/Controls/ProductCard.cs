using PixelApp.Models;
using PixelApp.Style;

namespace PixelApp.Controls;

public sealed class ProductCard : Panel
{
    public ProductItem Product { get; }

    public event EventHandler? EditRequested;
    public event EventHandler? DeleteRequested;

    public ProductCard(ProductItem product, bool showAdminActions)
    {
        Product = product;
        Width = 780;
        Height = 160;
        Margin = new Padding(8);
        Padding = new Padding(8);
        BorderStyle = BorderStyle.FixedSingle;
        BackColor = ResolveBackground(product);
        Font = AppTheme.BodyFont;
        Cursor = showAdminActions ? Cursors.Hand : Cursors.Default;

        var photo = new PictureBox
        {
            Location = new Point(8, 8),
            Size = new Size(140, 140),
            SizeMode = PictureBoxSizeMode.Zoom,
            BorderStyle = BorderStyle.FixedSingle,
            Image = LoadImage(product.ImageUrl)
        };

        var categoryName = new Label
        {
            AutoSize = false,
            Location = new Point(160, 8),
            Size = new Size(420, 24),
            Font = AppTheme.TitleFont,
            ForeColor = AppTheme.Text,
            Text = $"{product.Category} | {product.Name}"
        };

        var description = new Label
        {
            AutoSize = false,
            Location = new Point(160, 36),
            Size = new Size(420, 36),
            ForeColor = AppTheme.Text,
            Text = product.Description
        };

        var manufacturerExporter = new Label
        {
            AutoSize = false,
            Location = new Point(160, 76),
            Size = new Size(420, 22),
            ForeColor = AppTheme.Text,
            Text = $"{product.Manufacturer}; {product.Exporter}"
        };

        var pricePanel = new FlowLayoutPanel
        {
            Location = new Point(160, 102),
            Size = new Size(420, 28),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };

        if (product.HasDiscount)
        {
            pricePanel.Controls.Add(new Label
            {
                AutoSize = true,
                ForeColor = AppTheme.OldPrice,
                Font = new Font(AppTheme.BodyFont, FontStyle.Strikeout),
                Text = $"{product.Price:0.00} ₽"
            });
            pricePanel.Controls.Add(new Label
            {
                AutoSize = true,
                ForeColor = AppTheme.Text,
                Margin = new Padding(8, 0, 0, 0),
                Text = $"{product.FinalPrice:0.00} ₽; {product.Measurement}"
            });
        }
        else
        {
            pricePanel.Controls.Add(new Label
            {
                AutoSize = true,
                ForeColor = AppTheme.Text,
                Text = $"{product.Price:0.00} ₽; {product.Measurement}"
            });
        }

        var quantity = new Label
        {
            AutoSize = false,
            Location = new Point(160, 130),
            Size = new Size(420, 22),
            ForeColor = AppTheme.Text,
            Text = $"Количество на складе: {product.Quantity}"
        };

        var discount = new Label
        {
            AutoSize = false,
            Location = new Point(590, 8),
            Size = new Size(110, 140),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = AppTheme.TitleFont,
            ForeColor = AppTheme.Text,
            Text = $"Скидка\n{product.Discount:0.##}%"
        };

        Controls.Add(photo);
        Controls.Add(categoryName);
        Controls.Add(description);
        Controls.Add(manufacturerExporter);
        Controls.Add(pricePanel);
        Controls.Add(quantity);
        Controls.Add(discount);

        if (showAdminActions)
        {
            var btnEdit = new Button
            {
                Text = "Изменить",
                Location = new Point(700, 40),
                Size = new Size(70, 32),
                BackColor = AppTheme.Accent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnEdit.Click += (_, _) => EditRequested?.Invoke(this, EventArgs.Empty);

            var btnDelete = new Button
            {
                Text = "Удалить",
                Location = new Point(700, 84),
                Size = new Size(70, 32),
                BackColor = AppTheme.Accent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnDelete.Click += (_, _) => DeleteRequested?.Invoke(this, EventArgs.Empty);

            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Click += (_, _) => EditRequested?.Invoke(this, EventArgs.Empty);
            foreach (Control child in Controls)
            {
                if (child is Button)
                    continue;
                child.Click += (_, _) => EditRequested?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    private static Color ResolveBackground(ProductItem product)
    {
        if (product.OutOfStock)
            return AppTheme.OutOfStock;
        if (product.HighDiscount)
            return AppTheme.HighDiscount;
        return Color.White;
    }

    private static Image LoadImage(string? relativePath)
    {
        var resources = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
        var fallback = Path.Combine(resources, "picture.png");

        if (string.IsNullOrWhiteSpace(relativePath))
            return Image.FromFile(fallback);

        var candidate = Path.Combine(resources, relativePath.Replace('/', Path.DirectorySeparatorChar));
        return File.Exists(candidate) ? Image.FromFile(candidate) : Image.FromFile(fallback);
    }
}
