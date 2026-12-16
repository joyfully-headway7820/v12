using PixelApp.Data;
using PixelApp.Models;
using PixelApp.Style;

namespace PixelApp.Forms;

public sealed partial class OrderEditForm : Form
{
    private readonly OrderRepository _orders = new();
    private readonly LookupRepository _lookups = new();
    private readonly OrderItem? _existing;

    public OrderEditForm(OrderItem? existing = null)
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
        cmbStatus.Items.Clear();
        foreach (var status in LookupRepository.OrderStatuses)
            cmbStatus.Items.Add(status);

        cmbGivePoint.DisplayMember = nameof(NamedItem.Name);
        cmbGivePoint.ValueMember = nameof(NamedItem.Id);
        cmbGivePoint.DataSource = _lookups.GetGivePoints().ToList();
    }

    private void BindExisting()
    {
        if (_existing is null)
        {
            Text = "Добавление заказа";
            txtArticule.ReadOnly = false;
            cmbStatus.SelectedItem = "Новый";
            dtCreatedAt.Value = DateTime.Today;
            dtGiveDate.Value = DateTime.Today;
            return;
        }

        Text = "Редактирование заказа";
        txtArticule.Text = _existing.Articule;
        txtArticule.ReadOnly = true;
        cmbStatus.SelectedItem = _existing.Status;
        cmbGivePoint.SelectedValue = _existing.GivePointId;
        dtCreatedAt.Value = _existing.CreatedAt;
        dtGiveDate.Value = _existing.GiveDate;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (!TryBuildData(out var data))
            return;

        try
        {
            if (_existing is null)
            {
                if (_orders.ArticuleExists(data.Articule))
                {
                    MessageBox.Show(
                        "Заказ с таким артикулом уже существует.",
                        "Добавление заказа",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                _orders.Insert(data);
            }
            else
            {
                _orders.Update(_existing.Id, data);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось сохранить заказ.\n{ex.Message}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private bool TryBuildData(out OrderSaveData data)
    {
        data = null!;

        var articule = txtArticule.Text.Trim();
        if (articule.Length == 0)
        {
            MessageBox.Show(
                "Укажите артикул заказа.",
                "Проверка данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        if (cmbStatus.SelectedItem is null || cmbGivePoint.SelectedItem is not NamedItem point)
        {
            MessageBox.Show(
                "Выберите статус и пункт выдачи.",
                "Проверка данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        if (dtGiveDate.Value.Date < dtCreatedAt.Value.Date)
        {
            MessageBox.Show(
                "Дата выдачи не может предшествовать дате заказа.",
                "Проверка данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        data = new OrderSaveData
        {
            Articule = articule,
            Status = cmbStatus.SelectedItem.ToString()!,
            GivePointId = point.Id,
            CreatedAt = dtCreatedAt.Value.Date,
            GiveDate = dtGiveDate.Value.Date
        };
        return true;
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
