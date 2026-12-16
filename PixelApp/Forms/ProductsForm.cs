using PixelApp.Controls;
using PixelApp.Data;
using PixelApp.Models;
using PixelApp.Services;
using PixelApp.Session;
using PixelApp.Style;

namespace PixelApp.Forms;

public sealed partial class ProductsForm : Form
{
    private readonly ProductRepository _products = new();
    private readonly ProductImageService _images = new();
    private IReadOnlyList<ProductItem> _allProducts = [];
    private Form? _openEditForm;

    public ProductsForm()
    {
        InitializeComponent();
        ApplyTheme();
        BindUserHeader();
        ConfigureRoleUi();
        LayoutHeader();
        ReloadFromDatabase();
        Resize += (_, _) => LayoutHeader();
    }

    private void LayoutHeader()
    {
        btnLogout.Left = headerPanel.ClientSize.Width - btnLogout.Width - 12;
        lblUser.Left = btnLogout.Left - lblUser.PreferredWidth - 16;
        lblUser.Top = 28;
        btnLogout.Top = 18;
        if (btnOrders.Visible)
            btnOrders.Left = Math.Max(320, lblUser.Left - btnOrders.Width - 16);
    }

    private void ApplyTheme()
    {
        BackColor = AppTheme.Background;
        Font = AppTheme.BodyFont;
        ForeColor = AppTheme.Text;
        productsPanel.BackColor = AppTheme.Background;
        filterPanel.BackColor = AppTheme.Background;

        foreach (var button in new[] { btnLogout, btnAdd, btnOrders, btnDeleteSelected })
        {
            button.BackColor = AppTheme.Accent;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
        }
    }

    private void BindUserHeader()
    {
        var user = CurrentUser.Value;
        if (user is null)
        {
            lblUser.Text = string.Empty;
            return;
        }

        lblUser.Text = user.IsGuest ? "Гость" : $"{user.FullName} ({user.Role})";
        Text = user.IsGuest ? "Каталог товаров — гость" : $"Каталог товаров — {user.Role}";
    }

    private void ConfigureRoleUi()
    {
        var user = CurrentUser.Value;
        var canFilter = user?.IsManager == true;
        var isAdmin = user?.IsAdmin == true;

        filterPanel.Visible = canFilter;
        btnOrders.Visible = canFilter;
        btnAdd.Visible = isAdmin;
        btnDeleteSelected.Visible = false;

        if (!canFilter)
            return;

        cmbSort.Items.Clear();
        cmbSort.Items.AddRange(
        [
            "Без сортировки",
            "Цена по возрастанию",
            "Цена по убыванию",
            "Количество по возрастанию",
            "Количество по убыванию"
        ]);
        cmbSort.SelectedIndex = 0;

        cmbDiscount.Items.Clear();
        cmbDiscount.Items.AddRange(
        [
            "Все диапазоны",
            "0–9,99%",
            "10–19,99%",
            "20% и более"
        ]);
        cmbDiscount.SelectedIndex = 0;

        txtSearch.TextChanged += (_, _) => RenderProducts();
        cmbSort.SelectedIndexChanged += (_, _) => RenderProducts();
        cmbDiscount.SelectedIndexChanged += (_, _) => RenderProducts();
    }

    private void ReloadFromDatabase()
    {
        try
        {
            _allProducts = _products.GetAll();
            RenderProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось загрузить товары.\n{ex.Message}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void RenderProducts()
    {
        productsPanel.SuspendLayout();
        productsPanel.Controls.Clear();

        var isAdmin = CurrentUser.Value?.IsAdmin == true;
        foreach (var item in ApplyViewPipeline(_allProducts))
        {
            var card = new ProductCard(item, isAdmin);
            if (isAdmin)
            {
                card.EditRequested += (_, _) => OpenEdit(item.Id);
                card.DeleteRequested += (_, _) => DeleteProduct(item);
            }

            productsPanel.Controls.Add(card);
        }

        productsPanel.ResumeLayout();
    }

    private IEnumerable<ProductItem> ApplyViewPipeline(IEnumerable<ProductItem> source)
    {
        var result = source;

        if (CurrentUser.Value?.IsManager == true)
        {
            var query = txtSearch.Text.Trim();
            if (query.Length > 0)
                result = result.Where(p => MatchesSearch(p, query));

            result = cmbDiscount.SelectedIndex switch
            {
                1 => result.Where(p => p.Discount >= 0 && p.Discount <= 9.99m),
                2 => result.Where(p => p.Discount >= 10 && p.Discount <= 19.99m),
                3 => result.Where(p => p.Discount >= 20),
                _ => result
            };

            result = cmbSort.SelectedIndex switch
            {
                1 => result.OrderBy(p => p.Price),
                2 => result.OrderByDescending(p => p.Price),
                3 => result.OrderBy(p => p.Quantity),
                4 => result.OrderByDescending(p => p.Quantity),
                _ => result
            };
        }

        return result;
    }

    private static bool MatchesSearch(ProductItem product, string query)
    {
        var haystack = string.Join(
            ' ',
            product.Articule,
            product.Name,
            product.Category,
            product.Description,
            product.Manufacturer,
            product.Exporter,
            product.Measurement,
            product.Price.ToString("0.##"),
            product.Quantity.ToString(),
            product.Discount.ToString("0.##"));

        return haystack.Contains(query, StringComparison.OrdinalIgnoreCase);
    }

    private void OpenEdit(int? productId)
    {
        if (_openEditForm is { IsDisposed: false })
        {
            MessageBox.Show(
                "Окно редактирования уже открыто. Закройте его перед открытием нового.",
                "Редактирование товара",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            _openEditForm.BringToFront();
            return;
        }

        ProductItem? existing = null;
        if (productId is not null)
        {
            existing = _products.GetById(productId.Value);
            if (existing is null)
            {
                MessageBox.Show(
                    "Товар не найден в базе данных.",
                    "Редактирование товара",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                ReloadFromDatabase();
                return;
            }
        }

        var form = new ProductEditForm(existing);
        _openEditForm = form;
        form.FormClosed += (_, _) =>
        {
            _openEditForm = null;
            if (form.DialogResult == DialogResult.OK)
                ReloadFromDatabase();
        };
        form.Show(this);
    }

    private void DeleteProduct(ProductItem product)
    {
        if (_products.IsUsedInOrders(product.Articule))
        {
            MessageBox.Show(
                "Нельзя удалить товар, который входит в заказ.",
                "Удаление запрещено",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Удалить товар «{product.Name}»?\nЭто действие необратимо.",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes)
            return;

        try
        {
            var imageUrl = product.ImageUrl;
            _products.Delete(product.Id);
            _images.TryDeleteUnused(imageUrl, path => _products.CountImageUsage(path));
            ReloadFromDatabase();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось удалить товар.\n{ex.Message}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnAdd_Click(object? sender, EventArgs e) => OpenEdit(null);

    private void btnOrders_Click(object? sender, EventArgs e)
    {
        using var ordersForm = new OrdersForm();
        Hide();
        ordersForm.ShowDialog(this);
        Show();
    }

    private void btnLogout_Click(object? sender, EventArgs e) => Close();
}
