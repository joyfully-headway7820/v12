#nullable enable
namespace PixelApp.Forms;

partial class ProductEditForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblId = null!;
    private Label lblIdValue = null!;
    private Label lblArticule = null!;
    private TextBox txtArticule = null!;
    private Label lblName = null!;
    private TextBox txtName = null!;
    private Label lblCategory = null!;
    private ComboBox cmbCategory = null!;
    private Label lblDescription = null!;
    private TextBox txtDescription = null!;
    private Label lblManufacturer = null!;
    private ComboBox cmbManufacturer = null!;
    private Label lblExporter = null!;
    private ComboBox cmbExporter = null!;
    private Label lblPrice = null!;
    private NumericUpDown numPrice = null!;
    private Label lblMeasurement = null!;
    private TextBox txtMeasurement = null!;
    private Label lblQuantity = null!;
    private NumericUpDown numQuantity = null!;
    private Label lblDiscount = null!;
    private NumericUpDown numDiscount = null!;
    private PictureBox picPhoto = null!;
    private Button btnChoosePhoto = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblId = new Label();
        lblIdValue = new Label();
        lblArticule = new Label();
        txtArticule = new TextBox();
        lblName = new Label();
        txtName = new TextBox();
        lblCategory = new Label();
        cmbCategory = new ComboBox();
        lblDescription = new Label();
        txtDescription = new TextBox();
        lblManufacturer = new Label();
        cmbManufacturer = new ComboBox();
        lblExporter = new Label();
        cmbExporter = new ComboBox();
        lblPrice = new Label();
        numPrice = new NumericUpDown();
        lblMeasurement = new Label();
        txtMeasurement = new TextBox();
        lblQuantity = new Label();
        numQuantity = new NumericUpDown();
        lblDiscount = new Label();
        numDiscount = new NumericUpDown();
        picPhoto = new PictureBox();
        btnChoosePhoto = new Button();
        btnSave = new Button();
        btnCancel = new Button();
        ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numDiscount).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picPhoto).BeginInit();
        SuspendLayout();

        var left = 24;
        var labelWidth = 140;
        var fieldLeft = 180;
        var y = 20;

        void PlaceLabel(Label label, string text)
        {
            label.AutoSize = true;
            label.Location = new Point(left, y + 4);
            label.Text = text;
        }

        PlaceLabel(lblId, "ID");
        lblIdValue.Location = new Point(fieldLeft, y);
        lblIdValue.Size = new Size(360, 24);
        y += 36;

        PlaceLabel(lblArticule, "Артикул");
        txtArticule.Location = new Point(fieldLeft, y);
        txtArticule.Size = new Size(360, 26);
        y += 36;

        PlaceLabel(lblName, "Наименование");
        txtName.Location = new Point(fieldLeft, y);
        txtName.Size = new Size(360, 26);
        y += 36;

        PlaceLabel(lblCategory, "Категория");
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.Location = new Point(fieldLeft, y);
        cmbCategory.Size = new Size(360, 26);
        y += 36;

        PlaceLabel(lblDescription, "Описание");
        txtDescription.Location = new Point(fieldLeft, y);
        txtDescription.Multiline = true;
        txtDescription.ScrollBars = ScrollBars.Vertical;
        txtDescription.Size = new Size(360, 70);
        y += 80;

        PlaceLabel(lblManufacturer, "Производитель");
        cmbManufacturer.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbManufacturer.Location = new Point(fieldLeft, y);
        cmbManufacturer.Size = new Size(360, 26);
        y += 36;

        PlaceLabel(lblExporter, "Поставщик");
        cmbExporter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbExporter.Location = new Point(fieldLeft, y);
        cmbExporter.Size = new Size(360, 26);
        y += 36;

        PlaceLabel(lblPrice, "Цена");
        numPrice.DecimalPlaces = 2;
        numPrice.Minimum = 0;
        numPrice.Maximum = 999999;
        numPrice.Location = new Point(fieldLeft, y);
        numPrice.Size = new Size(120, 26);
        y += 36;

        PlaceLabel(lblMeasurement, "Ед. измерения");
        txtMeasurement.Location = new Point(fieldLeft, y);
        txtMeasurement.Size = new Size(120, 26);
        txtMeasurement.Text = "шт.";
        y += 36;

        PlaceLabel(lblQuantity, "Количество");
        numQuantity.Minimum = 0;
        numQuantity.Maximum = 1000000;
        numQuantity.Location = new Point(fieldLeft, y);
        numQuantity.Size = new Size(120, 26);
        y += 36;

        PlaceLabel(lblDiscount, "Скидка %");
        numDiscount.DecimalPlaces = 2;
        numDiscount.Minimum = 0;
        numDiscount.Maximum = 100;
        numDiscount.Location = new Point(fieldLeft, y);
        numDiscount.Size = new Size(120, 26);
        y += 44;

        picPhoto.BorderStyle = BorderStyle.FixedSingle;
        picPhoto.Location = new Point(560, 20);
        picPhoto.Size = new Size(300, 200);
        picPhoto.SizeMode = PictureBoxSizeMode.Zoom;

        btnChoosePhoto.Location = new Point(560, 230);
        btnChoosePhoto.Size = new Size(300, 36);
        btnChoosePhoto.Text = "Выбрать фото";
        btnChoosePhoto.Click += btnChoosePhoto_Click;

        btnSave.Location = new Point(560, 520);
        btnSave.Size = new Size(140, 40);
        btnSave.Text = "Сохранить";
        btnSave.Click += btnSave_Click;

        btnCancel.Location = new Point(720, 520);
        btnCancel.Size = new Size(140, 40);
        btnCancel.Text = "Назад";
        btnCancel.Click += btnCancel_Click;

        AutoScaleDimensions = new SizeF(8f, 16f);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 580);
        Controls.Add(lblId);
        Controls.Add(lblIdValue);
        Controls.Add(lblArticule);
        Controls.Add(txtArticule);
        Controls.Add(lblName);
        Controls.Add(txtName);
        Controls.Add(lblCategory);
        Controls.Add(cmbCategory);
        Controls.Add(lblDescription);
        Controls.Add(txtDescription);
        Controls.Add(lblManufacturer);
        Controls.Add(cmbManufacturer);
        Controls.Add(lblExporter);
        Controls.Add(cmbExporter);
        Controls.Add(lblPrice);
        Controls.Add(numPrice);
        Controls.Add(lblMeasurement);
        Controls.Add(txtMeasurement);
        Controls.Add(lblQuantity);
        Controls.Add(numQuantity);
        Controls.Add(lblDiscount);
        Controls.Add(numDiscount);
        Controls.Add(picPhoto);
        Controls.Add(btnChoosePhoto);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ProductEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Товар";

        ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
        ((System.ComponentModel.ISupportInitialize)numDiscount).EndInit();
        ((System.ComponentModel.ISupportInitialize)picPhoto).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
