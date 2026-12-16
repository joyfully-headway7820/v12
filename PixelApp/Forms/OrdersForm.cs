using PixelApp.Data;
using PixelApp.Models;
using PixelApp.Session;
using PixelApp.Style;

namespace PixelApp.Forms;

public sealed partial class OrdersForm : Form
{
    private readonly OrderRepository _orders = new();
    private Form? _openEditForm;

    public OrdersForm()
    {
        InitializeComponent();
        ApplyTheme();
        BindUserHeader();
        ConfigureRoleUi();
        LayoutHeader();
        ReloadOrders();
        Resize += (_, _) => LayoutHeader();
    }

    private void LayoutHeader()
    {
        btnBack.Left = headerPanel.ClientSize.Width - btnBack.Width - 12;
        lblUser.Left = btnBack.Left - lblUser.PreferredWidth - 16;
        lblUser.Top = 28;
        btnBack.Top = 18;
    }

    private void ApplyTheme()
    {
        BackColor = AppTheme.Background;
        Font = AppTheme.BodyFont;
        ForeColor = AppTheme.Text;
        gridOrders.BackgroundColor = Color.White;
        gridOrders.DefaultCellStyle.Font = AppTheme.BodyFont;
        gridOrders.ColumnHeadersDefaultCellStyle.Font = AppTheme.TitleFont;

        foreach (var button in new[] { btnBack, btnAdd, btnEdit, btnDelete })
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
        Text = $"Заказы — {user.Role}";
    }

    private void ConfigureRoleUi()
    {
        var isAdmin = CurrentUser.Value?.IsAdmin == true;
        actionsPanel.Visible = isAdmin;
        btnAdd.Visible = isAdmin;
        btnEdit.Visible = isAdmin;
        btnDelete.Visible = isAdmin;
        gridOrders.ReadOnly = true;
        gridOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridOrders.MultiSelect = false;
        gridOrders.AllowUserToAddRows = false;
        gridOrders.AllowUserToDeleteRows = false;
        gridOrders.RowHeadersVisible = false;
        gridOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        if (isAdmin)
            gridOrders.CellDoubleClick += (_, _) => OpenEditSelected();
    }

    private void ReloadOrders()
    {
        try
        {
            var orders = _orders.GetAll();
            gridOrders.DataSource = orders
                .Select(o => new
                {
                    o.Id,
                    Артикул = o.Articule,
                    Статус = o.Status,
                    АдресПунктаВыдачи = o.GivePointAddress,
                    ДатаЗаказа = o.CreatedAt.ToString("dd.MM.yyyy"),
                    ДатаВыдачи = o.GiveDate.ToString("dd.MM.yyyy")
                })
                .ToList();

            if (gridOrders.Columns["Id"] is not null)
                gridOrders.Columns["Id"]!.Visible = false;

            RenameColumn("Артикул", "Артикул заказа");
            RenameColumn("Статус", "Статус заказа");
            RenameColumn("АдресПунктаВыдачи", "Адрес пункта выдачи");
            RenameColumn("ДатаЗаказа", "Дата заказа");
            RenameColumn("ДатаВыдачи", "Дата выдачи");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось загрузить заказы.\n{ex.Message}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void RenameColumn(string name, string header)
    {
        if (gridOrders.Columns[name] is not null)
            gridOrders.Columns[name]!.HeaderText = header;
    }

    private OrderItem? GetSelectedOrder()
    {
        if (gridOrders.CurrentRow?.DataBoundItem is null)
            return null;

        var idProperty = gridOrders.CurrentRow.DataBoundItem.GetType().GetProperty("Id");
        if (idProperty?.GetValue(gridOrders.CurrentRow.DataBoundItem) is not int id)
            return null;

        return _orders.GetById(id);
    }

    private void OpenEditSelected()
    {
        var selected = GetSelectedOrder();
        if (selected is null)
        {
            MessageBox.Show(
                "Выберите заказ в списке.",
                "Редактирование заказа",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        OpenEdit(selected);
    }

    private void OpenEdit(OrderItem? existing)
    {
        if (_openEditForm is { IsDisposed: false })
        {
            MessageBox.Show(
                "Окно редактирования уже открыто. Закройте его перед открытием нового.",
                "Редактирование заказа",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            _openEditForm.BringToFront();
            return;
        }

        var form = new OrderEditForm(existing);
        _openEditForm = form;
        form.FormClosed += (_, _) =>
        {
            _openEditForm = null;
            if (form.DialogResult == DialogResult.OK)
                ReloadOrders();
        };
        form.Show(this);
    }

    private void btnAdd_Click(object? sender, EventArgs e) => OpenEdit(null);

    private void btnEdit_Click(object? sender, EventArgs e) => OpenEditSelected();

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedOrder();
        if (selected is null)
        {
            MessageBox.Show(
                "Выберите заказ в списке.",
                "Удаление заказа",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        var confirm = MessageBox.Show(
            $"Удалить заказ «{selected.Articule}»?\nПозиции заказа будут удалены, товары в каталоге останутся.\nЭто действие необратимо.",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes)
            return;

        try
        {
            _orders.Delete(selected.Articule);
            ReloadOrders();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось удалить заказ.\n{ex.Message}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnBack_Click(object? sender, EventArgs e) => Close();
}
