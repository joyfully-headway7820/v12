#nullable enable
namespace PixelApp.Forms;

partial class OrderEditForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblArticule = null!;
    private TextBox txtArticule = null!;
    private Label lblStatus = null!;
    private ComboBox cmbStatus = null!;
    private Label lblGivePoint = null!;
    private ComboBox cmbGivePoint = null!;
    private Label lblCreatedAt = null!;
    private DateTimePicker dtCreatedAt = null!;
    private Label lblGiveDate = null!;
    private DateTimePicker dtGiveDate = null!;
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
        lblArticule = new Label();
        txtArticule = new TextBox();
        lblStatus = new Label();
        cmbStatus = new ComboBox();
        lblGivePoint = new Label();
        cmbGivePoint = new ComboBox();
        lblCreatedAt = new Label();
        dtCreatedAt = new DateTimePicker();
        lblGiveDate = new Label();
        dtGiveDate = new DateTimePicker();
        btnSave = new Button();
        btnCancel = new Button();
        SuspendLayout();

        var left = 24;
        var fieldLeft = 180;
        var y = 24;

        void PlaceLabel(Label label, string text)
        {
            label.AutoSize = true;
            label.Location = new Point(left, y + 4);
            label.Text = text;
        }

        PlaceLabel(lblArticule, "Артикул заказа");
        txtArticule.Location = new Point(fieldLeft, y);
        txtArticule.Size = new Size(320, 26);
        y += 40;

        PlaceLabel(lblStatus, "Статус");
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatus.Location = new Point(fieldLeft, y);
        cmbStatus.Size = new Size(320, 26);
        y += 40;

        PlaceLabel(lblGivePoint, "Пункт выдачи");
        cmbGivePoint.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbGivePoint.Location = new Point(fieldLeft, y);
        cmbGivePoint.Size = new Size(320, 26);
        y += 40;

        PlaceLabel(lblCreatedAt, "Дата заказа");
        dtCreatedAt.Format = DateTimePickerFormat.Short;
        dtCreatedAt.Location = new Point(fieldLeft, y);
        dtCreatedAt.Size = new Size(160, 26);
        y += 40;

        PlaceLabel(lblGiveDate, "Дата выдачи");
        dtGiveDate.Format = DateTimePickerFormat.Short;
        dtGiveDate.Location = new Point(fieldLeft, y);
        dtGiveDate.Size = new Size(160, 26);
        y += 56;

        btnSave.Location = new Point(180, y);
        btnSave.Size = new Size(140, 40);
        btnSave.Text = "Сохранить";
        btnSave.Click += btnSave_Click;

        btnCancel.Location = new Point(340, y);
        btnCancel.Size = new Size(140, 40);
        btnCancel.Text = "Назад";
        btnCancel.Click += btnCancel_Click;

        AutoScaleDimensions = new SizeF(8f, 16f);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(560, 340);
        Controls.Add(lblArticule);
        Controls.Add(txtArticule);
        Controls.Add(lblStatus);
        Controls.Add(cmbStatus);
        Controls.Add(lblGivePoint);
        Controls.Add(cmbGivePoint);
        Controls.Add(lblCreatedAt);
        Controls.Add(dtCreatedAt);
        Controls.Add(lblGiveDate);
        Controls.Add(dtGiveDate);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "OrderEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Заказ";
        ResumeLayout(false);
        PerformLayout();
    }
}
