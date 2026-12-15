using PixelApp.Data;
using PixelApp.Models;
using PixelApp.Services;
using PixelApp.Style;

namespace PixelApp.Forms;

public sealed partial class ProductEditForm : Form
{
    private readonly ProductRepository _products = new();
    private readonly LookupRepository _lookups = new();
    private readonly ProductImageService _images = new();
    private readonly ProductItem? _existing;
    private string? _pendingImageRelative;
    private string? _originalImageRelative;
    private bool _photoChanged;

    public ProductEditForm(ProductItem? existing = null)
    {
        _existing = existing;
        InitializeComponent();
        ApplyTheme();
        LoadLookups();
        BindExisting();
    }

    private void ApplyTheme()
    {
        BackColor = AppTheme.Background;
        Font = AppTheme.BodyFont;
        ForeColor = AppTheme.Text;
        foreach (Control control in Controls)
        {
            if (control is Button button)
            {
                button.BackColor = AppTheme.Accent;
                button.ForeColor = Color.White;
                button.FlatStyle = FlatStyle.Flat;
            }
        }
    }

    private void LoadLookups()
    {
        cmbCategory.Items.Clear();
        foreach (var category in LookupRepository.Categories)
            cmbCategory.Items.Add(category);

        cmbManufacturer.DisplayMember = nameof(NamedItem.Name);
        cmbManufacturer.ValueMember = nameof(NamedItem.Id);
        cmbManufacturer.DataSource = _lookups.GetManufacturers().ToList();

        cmbExporter.DisplayMember = nameof(NamedItem.Name);
        cmbExporter.ValueMember = nameof(NamedItem.Id);
        cmbExporter.DataSource = _lookups.GetExporters().ToList();
    }

    private void BindExisting()
    {
        if (_existing is null)
        {
            Text = "Добавление товара";
            lblIdValue.Text = "(назначается автоматически)";
            txtArticule.ReadOnly = false;
            _pendingImageRelative = null;
            _originalImageRelative = null;
            ShowPhoto(null);
            return;
        }

        Text = "Редактирование товара";
        lblIdValue.Text = _existing.Id.ToString();
        txtArticule.Text = _existing.Articule;
        txtArticule.ReadOnly = true;
        txtName.Text = _existing.Name;
        cmbCategory.SelectedItem = _existing.Category;
        txtDescription.Text = _existing.Description;
        cmbManufacturer.SelectedValue = _existing.ManufacturerId;
        cmbExporter.SelectedValue = _existing.ExporterId;
        numPrice.Value = _existing.Price;
        txtMeasurement.Text = _existing.Measurement;
        numQuantity.Value = _existing.Quantity;
        numDiscount.Value = _existing.Discount;
        _pendingImageRelative = _existing.ImageUrl;
        _originalImageRelative = _existing.ImageUrl;
        ShowPhoto(_existing.ImageUrl);
    }

    private void ShowPhoto(string? relativePath)
    {
        picPhoto.Image?.Dispose();
        picPhoto.Image = Image.FromFile(_images.ResolveAbsolutePath(relativePath));
    }

    private void btnChoosePhoto_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Выбор фото товара",
            Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp;*.gif"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var articule = txtArticule.Text.Trim();
            if (articule.Length == 0)
                articule = "product";

            _pendingImageRelative = _images.SaveResizedCopy(dialog.FileName, articule);
            _photoChanged = true;
            ShowPhoto(_pendingImageRelative);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось обработать изображение.\n{ex.Message}",
                "Фото товара",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (!TryBuildData(out var data))
            return;

        try
        {
            if (_existing is null)
            {
                if (_products.ArticuleExists(data.Articule))
                {
                    MessageBox.Show(
                        "Товар с таким артикулом уже существует.",
                        "Добавление товара",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                _products.Insert(data);
            }
            else
            {
                _products.Update(_existing.Id, data);
                if (_photoChanged)
                {
                    _images.TryDeleteUnused(
                        _originalImageRelative,
                        path => _products.CountImageUsage(path));
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось сохранить товар.\n{ex.Message}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private bool TryBuildData(out ProductSaveData data)
    {
        data = null!;

        var articule = txtArticule.Text.Trim();
        var name = txtName.Text.Trim();
        var description = txtDescription.Text.Trim();
        var measurement = txtMeasurement.Text.Trim();

        if (articule.Length == 0 || name.Length == 0 || description.Length == 0 || measurement.Length == 0)
        {
            MessageBox.Show(
                "Заполните артикул, наименование, описание и единицу измерения.",
                "Проверка данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        if (cmbCategory.SelectedItem is null
            || cmbManufacturer.SelectedItem is not NamedItem manufacturer
            || cmbExporter.SelectedItem is not NamedItem exporter)
        {
            MessageBox.Show(
                "Выберите категорию, производителя и поставщика.",
                "Проверка данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        data = new ProductSaveData
        {
            Articule = articule,
            Name = name,
            Category = cmbCategory.SelectedItem.ToString()!,
            Description = description,
            ManufacturerId = manufacturer.Id,
            ExporterId = exporter.Id,
            Price = numPrice.Value,
            Measurement = measurement,
            Quantity = (int)numQuantity.Value,
            Discount = numDiscount.Value,
            ImageUrl = _pendingImageRelative
        };
        return true;
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
