using PixelApp.Data;
using PixelApp.Session;
using PixelApp.Style;

namespace PixelApp.Forms;

public sealed partial class LoginForm : Form
{
    private readonly UserRepository _users = new();

    public LoginForm()
    {
        InitializeComponent();
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        BackColor = AppTheme.Background;
        Font = AppTheme.BodyFont;
        ForeColor = AppTheme.Text;
        btnLogin.BackColor = AppTheme.Accent;
        btnLogin.ForeColor = Color.White;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnGuest.BackColor = AppTheme.Accent;
        btnGuest.ForeColor = Color.White;
        btnGuest.FlatStyle = FlatStyle.Flat;
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        var login = txtLogin.Text.Trim();
        var password = txtPassword.Text;

        if (login.Length == 0 || password.Length == 0)
        {
            MessageBox.Show(
                "Введите логин и пароль.",
                "Авторизация",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var user = _users.FindByLoginPassword(login, password);
            if (user is null)
            {
                MessageBox.Show(
                    "Неверный логин или пароль.",
                    "Авторизация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            CurrentUser.SignIn(user);
            OpenProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось подключиться к базе данных.\n{ex.Message}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnGuest_Click(object? sender, EventArgs e)
    {
        CurrentUser.EnterAsGuest();
        OpenProducts();
    }

    private void OpenProducts()
    {
        Hide();
        using var productsForm = new ProductsForm();
        productsForm.ShowDialog();
        CurrentUser.SignOut();
        txtPassword.Clear();
        Show();
        txtLogin.Focus();
    }
}
