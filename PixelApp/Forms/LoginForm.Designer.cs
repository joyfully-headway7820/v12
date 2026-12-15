#nullable enable
namespace PixelApp.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblLogin = null!;
    private Label lblPassword = null!;
    private TextBox txtLogin = null!;
    private TextBox txtPassword = null!;
    private Button btnLogin = null!;
    private Button btnGuest = null!;
    private PictureBox picLogo = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblTitle = new Label();
        lblLogin = new Label();
        lblPassword = new Label();
        txtLogin = new TextBox();
        txtPassword = new TextBox();
        btnLogin = new Button();
        btnGuest = new Button();
        picLogo = new PictureBox();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        SuspendLayout();

        picLogo.Location = new Point(150, 20);
        picLogo.Size = new Size(180, 70);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        var logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "logo.png");
        if (File.Exists(logoPath))
            picLogo.Image = Image.FromFile(logoPath);

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Arial", 14f, FontStyle.Bold);
        lblTitle.Location = new Point(150, 100);
        lblTitle.Text = "Авторизация";

        lblLogin.AutoSize = true;
        lblLogin.Location = new Point(80, 150);
        lblLogin.Text = "Логин";

        txtLogin.Location = new Point(180, 146);
        txtLogin.Size = new Size(220, 26);

        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(80, 196);
        lblPassword.Text = "Пароль";

        txtPassword.Location = new Point(180, 192);
        txtPassword.Size = new Size(220, 26);
        txtPassword.UseSystemPasswordChar = true;

        btnLogin.Location = new Point(180, 250);
        btnLogin.Size = new Size(100, 36);
        btnLogin.Text = "Войти";
        btnLogin.Click += btnLogin_Click;

        btnGuest.Location = new Point(300, 250);
        btnGuest.Size = new Size(100, 36);
        btnGuest.Text = "Гость";
        btnGuest.Click += btnGuest_Click;

        AutoScaleDimensions = new SizeF(8f, 16f);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(480, 340);
        Controls.Add(picLogo);
        Controls.Add(lblTitle);
        Controls.Add(lblLogin);
        Controls.Add(txtLogin);
        Controls.Add(lblPassword);
        Controls.Add(txtPassword);
        Controls.Add(btnLogin);
        Controls.Add(btnGuest);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Авторизация";
        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
