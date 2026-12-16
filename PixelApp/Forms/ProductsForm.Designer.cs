#nullable enable
namespace PixelApp.Forms;

partial class ProductsForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel headerPanel = null!;
    private PictureBox picLogo = null!;
    private Label lblTitle = null!;
    private Label lblUser = null!;
    private Button btnLogout = null!;
    private Panel filterPanel = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private Label lblSort = null!;
    private ComboBox cmbSort = null!;
    private Label lblDiscount = null!;
    private ComboBox cmbDiscount = null!;
    private Button btnAdd = null!;
    private Button btnOrders = null!;
    private Button btnDeleteSelected = null!;
    private FlowLayoutPanel productsPanel = null!;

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
        btnLogout = new Button();
        filterPanel = new Panel();
        lblSearch = new Label();
        txtSearch = new TextBox();
        lblSort = new Label();
        cmbSort = new ComboBox();
        lblDiscount = new Label();
        cmbDiscount = new ComboBox();
        btnAdd = new Button();
        btnOrders = new Button();
        btnDeleteSelected = new Button();
        productsPanel = new FlowLayoutPanel();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        headerPanel.SuspendLayout();
        filterPanel.SuspendLayout();
        SuspendLayout();

        headerPanel.Dock = DockStyle.Top;
        headerPanel.Height = 72;
        headerPanel.Padding = new Padding(12);
        headerPanel.Controls.Add(picLogo);
        headerPanel.Controls.Add(lblTitle);
        headerPanel.Controls.Add(btnOrders);
        headerPanel.Controls.Add(lblUser);
        headerPanel.Controls.Add(btnLogout);

        picLogo.Location = new Point(12, 8);
        picLogo.Size = new Size(120, 56);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        var logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "logo.png");
        if (File.Exists(logoPath))
            picLogo.Image = Image.FromFile(logoPath);

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Arial", 14f, FontStyle.Bold);
        lblTitle.Location = new Point(150, 24);
        lblTitle.Text = "Каталог товаров";

        btnOrders.Location = new Point(360, 18);
        btnOrders.Size = new Size(110, 36);
        btnOrders.Text = "Заказы";
        btnOrders.Visible = false;
        btnOrders.Click += btnOrders_Click;

        lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblUser.AutoSize = true;
        lblUser.Location = new Point(520, 16);
        lblUser.TextAlign = ContentAlignment.MiddleRight;

        btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLogout.Location = new Point(700, 18);
        btnLogout.Size = new Size(100, 36);
        btnLogout.Text = "Выход";
        btnLogout.Click += btnLogout_Click;

        filterPanel.Dock = DockStyle.Top;
        filterPanel.Height = 56;
        filterPanel.Padding = new Padding(12, 8, 12, 8);
        filterPanel.Controls.Add(lblSearch);
        filterPanel.Controls.Add(txtSearch);
        filterPanel.Controls.Add(lblSort);
        filterPanel.Controls.Add(cmbSort);
        filterPanel.Controls.Add(lblDiscount);
        filterPanel.Controls.Add(cmbDiscount);
        filterPanel.Controls.Add(btnAdd);
        filterPanel.Controls.Add(btnDeleteSelected);

        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(12, 16);
        lblSearch.Text = "Поиск";

        txtSearch.Location = new Point(70, 12);
        txtSearch.Size = new Size(180, 26);

        lblSort.AutoSize = true;
        lblSort.Location = new Point(270, 16);
        lblSort.Text = "Сортировка";

        cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSort.Location = new Point(370, 12);
        cmbSort.Size = new Size(200, 26);

        lblDiscount.AutoSize = true;
        lblDiscount.Location = new Point(590, 16);
        lblDiscount.Text = "Скидка";

        cmbDiscount.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDiscount.Location = new Point(650, 12);
        cmbDiscount.Size = new Size(140, 26);

        btnAdd.Location = new Point(810, 10);
        btnAdd.Size = new Size(130, 32);
        btnAdd.Text = "Добавить товар";
        btnAdd.Click += btnAdd_Click;

        btnDeleteSelected.Visible = false;
        btnDeleteSelected.Size = new Size(1, 1);

        productsPanel.Dock = DockStyle.Fill;
        productsPanel.AutoScroll = true;
        productsPanel.Padding = new Padding(12);
        productsPanel.WrapContents = false;
        productsPanel.FlowDirection = FlowDirection.TopDown;

        AutoScaleDimensions = new SizeF(8f, 16f);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(980, 680);
        Controls.Add(productsPanel);
        Controls.Add(filterPanel);
        Controls.Add(headerPanel);
        MinimumSize = new Size(1000, 640);
        Name = "ProductsForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Каталог товаров";

        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        filterPanel.ResumeLayout(false);
        filterPanel.PerformLayout();
        ResumeLayout(false);
    }
}
