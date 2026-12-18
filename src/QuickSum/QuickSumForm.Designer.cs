namespace QuickSum;

partial class QuickSumForm
{
    private void InitializeComponent()
    {
        lblBaslik = new Label();
        label2 = new Label();
        txtSayi1 = new TextBox();
        label3 = new Label();
        txtSayi2 = new TextBox();
        btnTopla = new Button();
        btnTemizle = new Button();
        btnCikis = new Button();
        lblSonuc = new Label();
        SuspendLayout();

        lblBaslik.Name = "lblBaslik";
        lblBaslik.Location = new Point(26, 20);
        lblBaslik.Size = new Size(420, 42);
        lblBaslik.TabIndex = 0;
        lblBaslik.Text = "Kayıt ve Toplama";
        lblBaslik.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.Teal;



        label2.Name = "label2";
        label2.Location = new Point(28, 86);
        label2.Size = new Size(105, 28);
        label2.TabIndex = 1;
        label2.Text = "1. Sayı:";

        txtSayi1.Name = "txtSayi1";
        txtSayi1.Location = new Point(141, 83);
        txtSayi1.Size = new Size(307, 29);
        txtSayi1.TabIndex = 2;

        label3.Name = "label3";
        label3.Location = new Point(28, 131);
        label3.Size = new Size(105, 28);
        label3.TabIndex = 3;
        label3.Text = "2. Sayı:";

        txtSayi2.Name = "txtSayi2";
        txtSayi2.Location = new Point(141, 128);
        txtSayi2.Size = new Size(307, 29);
        txtSayi2.TabIndex = 4;



        btnTopla.Name = "btnTopla";
        btnTopla.Location = new Point(28, 180);
        btnTopla.Size = new Size(132, 41);
        btnTopla.TabIndex = 5;
        btnTopla.Text = "Topla";
        btnTopla.Click += btnTopla_Click;
        btnTopla.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnTopla.BackColor = Color.Teal;
        btnTopla.ForeColor = Color.White;
        btnTopla.FlatStyle = FlatStyle.Flat;

        btnTemizle.Name = "btnTemizle";
        btnTemizle.Location = new Point(172, 180);
        btnTemizle.Size = new Size(132, 41);
        btnTemizle.TabIndex = 6;
        btnTemizle.Text = "Temizle";
        btnTemizle.Click += btnTemizle_Click;

        btnCikis.Name = "btnCikis";
        btnCikis.Location = new Point(316, 180);
        btnCikis.Size = new Size(132, 41);
        btnCikis.TabIndex = 7;
        btnCikis.Text = "Çıkış";
        btnCikis.Click += btnCikis_Click;

        lblSonuc.Name = "lblSonuc";
        lblSonuc.Location = new Point(28, 238);
        lblSonuc.Size = new Size(420, 50);
        lblSonuc.TabIndex = 8;
        lblSonuc.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSonuc.ForeColor = Color.Teal;
        lblSonuc.BackColor = Color.FromArgb(230, 245, 244);
        lblSonuc.TextAlign = ContentAlignment.MiddleCenter;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Segoe UI", 11F);
        BackColor = Color.White;
        ClientSize = new Size(476, 313);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kayıt ve Toplama";
        AcceptButton = btnTopla;
        CancelButton = btnTemizle;
        Controls.Add(lblBaslik);
        Controls.Add(label2);
        Controls.Add(txtSayi1);
        Controls.Add(label3);
        Controls.Add(txtSayi2);
        Controls.Add(btnTopla);
        Controls.Add(btnTemizle);
        Controls.Add(btnCikis);
        Controls.Add(lblSonuc);
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblBaslik = null!;
    private Label label2 = null!;
    private TextBox txtSayi1 = null!;
    private Label label3 = null!;
    private TextBox txtSayi2 = null!;
    private Button btnTopla = null!;
    private Button btnTemizle = null!;
    private Button btnCikis = null!;
    private Label lblSonuc = null!;
}
