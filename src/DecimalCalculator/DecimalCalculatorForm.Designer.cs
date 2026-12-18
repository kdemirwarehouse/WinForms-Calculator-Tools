namespace DecimalCalculator;

partial class DecimalCalculatorForm
{
    private void InitializeComponent()
    {
        lblBaslik = new Label();
        label1 = new Label();
        txtAd = new TextBox();
        label2 = new Label();
        txtSayi1 = new TextBox();
        label3 = new Label();
        txtSayi2 = new TextBox();
        label4 = new Label();
        txtSifre = new TextBox();
        btnTopla = new Button();
        btnCikar = new Button();
        btnCarp = new Button();
        btnBol = new Button();
        btnTemizle = new Button();
        btnCikis = new Button();
        lblSonuc = new Label();
        SuspendLayout();

        lblBaslik.Name = "lblBaslik";
        lblBaslik.Location = new Point(26, 20);
        lblBaslik.Size = new Size(420, 42);
        lblBaslik.TabIndex = 0;
        lblBaslik.Text = "Hesap Makinesi";
        lblBaslik.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.Teal;

        label1.Name = "label1";
        label1.Location = new Point(28, 86);
        label1.Size = new Size(105, 28);
        label1.TabIndex = 1;
        label1.Text = "Ad Soyad:";

        txtAd.Name = "txtAd";
        txtAd.Location = new Point(141, 83);
        txtAd.Size = new Size(307, 29);
        txtAd.TabIndex = 2;

        label2.Name = "label2";
        label2.Location = new Point(28, 131);
        label2.Size = new Size(105, 28);
        label2.TabIndex = 3;
        label2.Text = "1. Sayı:";

        txtSayi1.Name = "txtSayi1";
        txtSayi1.Location = new Point(141, 128);
        txtSayi1.Size = new Size(307, 29);
        txtSayi1.TabIndex = 4;

        label3.Name = "label3";
        label3.Location = new Point(28, 176);
        label3.Size = new Size(105, 28);
        label3.TabIndex = 5;
        label3.Text = "2. Sayı:";

        txtSayi2.Name = "txtSayi2";
        txtSayi2.Location = new Point(141, 173);
        txtSayi2.Size = new Size(307, 29);
        txtSayi2.TabIndex = 6;

        label4.Name = "label4";
        label4.Location = new Point(28, 221);
        label4.Size = new Size(105, 28);
        label4.TabIndex = 7;
        label4.Text = "Şifre:";

        txtSifre.Name = "txtSifre";
        txtSifre.Location = new Point(141, 218);
        txtSifre.Size = new Size(307, 29);
        txtSifre.TabIndex = 8;
        txtSifre.PasswordChar = '*';

        btnTopla.Name = "btnTopla";
        btnTopla.Location = new Point(28, 270);
        btnTopla.Size = new Size(99, 41);
        btnTopla.TabIndex = 9;
        btnTopla.Text = "Topla";
        btnTopla.Click += btnTopla_Click;
        btnTopla.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnTopla.ForeColor = Color.Teal;
        btnTopla.BackColor = Color.Teal;
        btnTopla.ForeColor = Color.White;
        btnTopla.FlatStyle = FlatStyle.Flat;

        btnCikar.Name = "btnCikar";
        btnCikar.Location = new Point(135, 270);
        btnCikar.Size = new Size(99, 41);
        btnCikar.TabIndex = 10;
        btnCikar.Text = "Çıkar";
        btnCikar.Click += btnCikar_Click;

        btnCarp.Name = "btnCarp";
        btnCarp.Location = new Point(242, 270);
        btnCarp.Size = new Size(99, 41);
        btnCarp.TabIndex = 11;
        btnCarp.Text = "Çarp";
        btnCarp.Click += btnCarp_Click;

        btnBol.Name = "btnBol";
        btnBol.Location = new Point(349, 270);
        btnBol.Size = new Size(99, 41);
        btnBol.TabIndex = 12;
        btnBol.Text = "Böl";
        btnBol.Click += btnBol_Click;

        btnTemizle.Name = "btnTemizle";
        btnTemizle.Location = new Point(28, 322);
        btnTemizle.Size = new Size(206, 41);
        btnTemizle.TabIndex = 13;
        btnTemizle.Text = "Temizle";
        btnTemizle.Click += btnTemizle_Click;

        btnCikis.Name = "btnCikis";
        btnCikis.Location = new Point(242, 322);
        btnCikis.Size = new Size(206, 41);
        btnCikis.TabIndex = 14;
        btnCikis.Text = "Çıkış";
        btnCikis.Click += btnCikis_Click;

        lblSonuc.Name = "lblSonuc";
        lblSonuc.Location = new Point(28, 380);
        lblSonuc.Size = new Size(420, 50);
        lblSonuc.TabIndex = 15;
        lblSonuc.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSonuc.ForeColor = Color.Teal;
        lblSonuc.BackColor = Color.FromArgb(230, 245, 244);
        lblSonuc.TextAlign = ContentAlignment.MiddleCenter;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Segoe UI", 11F);
        BackColor = Color.White;
        ClientSize = new Size(476, 455);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Hesap Makinesi";
        AcceptButton = btnTopla;
        Controls.Add(lblBaslik);
        Controls.Add(label1);
        Controls.Add(txtAd);
        Controls.Add(label2);
        Controls.Add(txtSayi1);
        Controls.Add(label3);
        Controls.Add(txtSayi2);
        Controls.Add(label4);
        Controls.Add(txtSifre);
        Controls.Add(btnTopla);
        Controls.Add(btnCikar);
        Controls.Add(btnCarp);
        Controls.Add(btnBol);
        Controls.Add(btnTemizle);
        Controls.Add(btnCikis);
        Controls.Add(lblSonuc);
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblBaslik = null!;
    private Label label1 = null!;
    private TextBox txtAd = null!;
    private Label label2 = null!;
    private TextBox txtSayi1 = null!;
    private Label label3 = null!;
    private TextBox txtSayi2 = null!;
    private Label label4 = null!;
    private TextBox txtSifre = null!;
    private Button btnTopla = null!;
    private Button btnCikar = null!;
    private Button btnCarp = null!;
    private Button btnBol = null!;
    private Button btnTemizle = null!;
    private Button btnCikis = null!;
    private Label lblSonuc = null!;
}
