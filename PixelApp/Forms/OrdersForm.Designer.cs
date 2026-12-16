#nullable enable
namespace PixelApp.Forms;

partial class OrdersForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel headerPanel = null!;
    private PictureBox picLogo = null!;
    private Label lblTitle = null!;
    private Label lblUser = null!;
    private Button btnBack = null!;
    private Panel actionsPanel = null!;
    private Button btnAdd = null!;
    private Button btnEdit = null!;
    private Button btnDelete = null!;
    private DataGridView gridOrders = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        headerPanel = new Panel();
        picLogo = new PictureBox();
        lblTitle = new Label();
        lblUser = new Label();
        btnBack = new Button();
        actionsPanel = new Panel();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        gridOrders = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridOrders).BeginInit();
        headerPanel.SuspendLayout();
        actionsPanel.SuspendLayout();
        SuspendLayout();

        headerPanel.Dock = DockStyle.Top;
        headerPanel.Height = 72;
        headerPanel.Padding = new Padding(12);
        headerPanel.Controls.Add(picLogo);
        headerPanel.Controls.Add(lblTitle);
        headerPanel.Controls.Add(lblUser);
        headerPanel.Controls.Add(btnBack);

        picLogo.Location = new Point(12, 8);
        picLogo.Size = new Size(120, 56);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        var logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "logo.png");
        if (File.Exists(logoPath))
            picLogo.Image = Image.FromFile(logoPath);

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Arial", 14f, FontStyle.Bold);
        lblTitle.Location = new Point(150, 24);
        lblTitle.Text = "Заказы";

        lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblUser.AutoSize = true;
        lblUser.Location = new Point(520, 16);

        btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBack.Location = new Point(700, 18);
        btnBack.Size = new Size(100, 36);
        btnBack.Text = "Назад";
        btnBack.Click += btnBack_Click;

        actionsPanel.Dock = DockStyle.Top;
        actionsPanel.Height = 52;
        actionsPanel.Padding = new Padding(12, 8, 12, 8);
        actionsPanel.Controls.Add(btnAdd);
        actionsPanel.Controls.Add(btnEdit);
        actionsPanel.Controls.Add(btnDelete);

        btnAdd.Location = new Point(12, 8);
        btnAdd.Size = new Size(140, 32);
        btnAdd.Text = "Добавить заказ";
        btnAdd.Click += btnAdd_Click;

        btnEdit.Location = new Point(164, 8);
        btnEdit.Size = new Size(140, 32);
        btnEdit.Text = "Редактировать";
        btnEdit.Click += btnEdit_Click;

        btnDelete.Location = new Point(316, 8);
        btnDelete.Size = new Size(140, 32);
        btnDelete.Text = "Удалить";
        btnDelete.Click += btnDelete_Click;

        gridOrders.Dock = DockStyle.Fill;
        gridOrders.Margin = new Padding(12);

        AutoScaleDimensions = new SizeF(8f, 16f);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(980, 640);
        Controls.Add(gridOrders);
        Controls.Add(actionsPanel);
        Controls.Add(headerPanel);
        MinimumSize = new Size(900, 500);
        Name = "OrdersForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Заказы";

        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridOrders).EndInit();
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        actionsPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
