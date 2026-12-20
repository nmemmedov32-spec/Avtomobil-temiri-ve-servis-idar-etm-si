namespace Usta;

partial class Form1
{
    private Label l1;
    private Label lblad;
    private TextBox ad;
    private Label lblnomre;
    private TextBox nomre;
    private Label lblmodel;
    private TextBox model;
    private Label l2;
    private CheckBox yag;
    private CheckBox teker;
    private CheckBox yoxlama;
    private CheckBox yuma;
    private Label l3;
    private RadioButton nagd;
    private RadioButton kart;
    private Label mebleg;
    private Button elave;
    private Label l4;
    private DataGridView cedvel;
    private TextBox sorqu;
    private Button axtar;
    private Button sil;
    private Label l5;
    private ListBox qebz;
    private Label yekun;
    private Button cixis;

    private void InitializeComponent()
    {
        l1 = new Label();
        lblad = new Label();
        ad = new TextBox();
        lblnomre = new Label();
        nomre = new TextBox();
        lblmodel = new Label();
        model = new TextBox();
        l2 = new Label();
        yag = new CheckBox();
        teker = new CheckBox();
        yoxlama = new CheckBox();
        yuma = new CheckBox();
        l3 = new Label();
        nagd = new RadioButton();
        kart = new RadioButton();
        mebleg = new Label();
        elave = new Button();
        l4 = new Label();
        cedvel = new DataGridView();
        sorqu = new TextBox();
        axtar = new Button();
        sil = new Button();
        l5 = new Label();
        qebz = new ListBox();
        yekun = new Label();
        cixis = new Button();
        SuspendLayout();
        l1.Name = "l1";
        l1.Location = new Point(20, 18);
        l1.Size = new Size(310, 28);
        l1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        l1.Text = "1. Müştəri və avtomobil";
        l1.ForeColor = Color.Teal;

        lblad.Name = "lblad";
        lblad.Location = new Point(20, 60);
        lblad.Size = new Size(130, 26);
        lblad.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblad.Text = "Ad, soyad";

        ad.Name = "ad";
        ad.Location = new Point(158, 56);
        ad.Size = new Size(168, 26);
        ad.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        ad.MaxLength = 30;

        lblnomre.Name = "lblnomre";
        lblnomre.Location = new Point(20, 98);
        lblnomre.Size = new Size(130, 26);
        lblnomre.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblnomre.Text = "Dövlət nömrəsi";

        nomre.Name = "nomre";
        nomre.Location = new Point(158, 94);
        nomre.Size = new Size(168, 26);
        nomre.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        nomre.MaxLength = 30;

        lblmodel.Name = "lblmodel";
        lblmodel.Location = new Point(20, 136);
        lblmodel.Size = new Size(130, 26);
        lblmodel.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblmodel.Text = "Marka və model";

        model.Name = "model";
        model.Location = new Point(158, 132);
        model.Size = new Size(168, 26);
        model.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        model.MaxLength = 30;

        l2.Name = "l2";
        l2.Location = new Point(20, 184);
        l2.Size = new Size(310, 28);
        l2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        l2.Text = "2. Xidmətləri seç";
        l2.ForeColor = Color.Teal;

        yag.Name = "yag";
        yag.Location = new Point(25, 218);
        yag.Size = new Size(290, 27);
        yag.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        yag.Text = "Yağ dəyişimi     (50 AZN)";

        teker.Name = "teker";
        teker.Location = new Point(25, 250);
        teker.Size = new Size(290, 27);
        teker.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        teker.Text = "Təkər təmiri       (15 AZN)";

        yoxlama.Name = "yoxlama";
        yoxlama.Location = new Point(25, 282);
        yoxlama.Size = new Size(290, 27);
        yoxlama.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        yoxlama.Text = "Diaqnostika       (30 AZN)";

        yuma.Name = "yuma";
        yuma.Location = new Point(25, 314);
        yuma.Size = new Size(290, 27);
        yuma.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        yuma.Text = "Avtoyuma          (10 AZN)";

        l3.Name = "l3";
        l3.Location = new Point(20, 367);
        l3.Size = new Size(310, 28);
        l3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        l3.Text = "3. Ödəniş üsulu";
        l3.ForeColor = Color.Teal;

        nagd.Name = "nagd";
        nagd.Location = new Point(25, 400);
        nagd.Size = new Size(130, 28);
        nagd.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        nagd.Text = "Nağd";
        nagd.Checked = true;

        kart.Name = "kart";
        kart.Location = new Point(165, 400);
        kart.Size = new Size(130, 28);
        kart.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        kart.Text = "Kart";

        mebleg.Name = "mebleg";
        mebleg.Location = new Point(20, 465);
        mebleg.Size = new Size(310, 28);
        mebleg.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        mebleg.Text = "Məbləğ: 0 AZN";
        mebleg.ForeColor = Color.Teal;

        elave.Name = "elave";
        elave.Location = new Point(20, 504);
        elave.Size = new Size(306, 40);
        elave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        elave.Text = "Sifariş əlavə et";
        elave.BackColor = Color.Teal;
        elave.ForeColor = Color.White;
        elave.FlatStyle = FlatStyle.Flat;

        l4.Name = "l4";
        l4.Location = new Point(352, 18);
        l4.Size = new Size(310, 28);
        l4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        l4.Text = "Servis sifarişləri";
        l4.ForeColor = Color.Teal;

        cedvel.Name = "cedvel";
        cedvel.Location = new Point(352, 56);
        cedvel.Size = new Size(628, 218);
        cedvel.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        cedvel.ReadOnly = true;
        cedvel.AllowUserToAddRows = false;
        cedvel.AllowUserToDeleteRows = false;
        cedvel.MultiSelect = false;
        cedvel.RowHeadersVisible = false;
        cedvel.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        cedvel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        cedvel.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        cedvel.BackgroundColor = Color.White;

        sorqu.Name = "sorqu";
        sorqu.Location = new Point(352, 290);
        sorqu.Size = new Size(200, 26);
        sorqu.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        sorqu.PlaceholderText = "Məsələn, 10-AA-123";

        axtar.Name = "axtar";
        axtar.Location = new Point(562, 286);
        axtar.Size = new Size(160, 34);
        axtar.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        axtar.Text = "Nömrəyə görə axtar";

        sil.Name = "sil";
        sil.Location = new Point(800, 286);
        sil.Size = new Size(180, 34);
        sil.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        sil.Text = "Seçilmiş sifarişi sil";

        l5.Name = "l5";
        l5.Location = new Point(352, 336);
        l5.Size = new Size(310, 28);
        l5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        l5.Text = "Seçilmiş sifarişin qəbzi";
        l5.ForeColor = Color.Teal;

        qebz.Name = "qebz";
        qebz.Location = new Point(352, 365);
        qebz.Size = new Size(628, 129);
        qebz.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        qebz.IntegralHeight = false;
        qebz.HorizontalScrollbar = true;

        yekun.Name = "yekun";
        yekun.Location = new Point(352, 515);
        yekun.Size = new Size(460, 27);
        yekun.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        yekun.Text = "Sifariş sayı: 0       Cəmi: 0 AZN";

        cixis.Name = "cixis";
        cixis.Location = new Point(865, 506);
        cixis.Size = new Size(115, 38);
        cixis.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        cixis.Text = "Çıxış";

        ClientSize = new Size(1000, 564);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(242, 245, 249);
        ForeColor = Color.FromArgb(21, 37, 59);
        Text = "Avtomobil təmiri və servis idarəetməsi";
        Controls.Add(l1);
        Controls.Add(lblad);
        Controls.Add(ad);
        Controls.Add(lblnomre);
        Controls.Add(nomre);
        Controls.Add(lblmodel);
        Controls.Add(model);
        Controls.Add(l2);
        Controls.Add(yag);
        Controls.Add(teker);
        Controls.Add(yoxlama);
        Controls.Add(yuma);
        Controls.Add(l3);
        Controls.Add(nagd);
        Controls.Add(kart);
        Controls.Add(mebleg);
        Controls.Add(elave);
        Controls.Add(l4);
        Controls.Add(cedvel);
        Controls.Add(sorqu);
        Controls.Add(axtar);
        Controls.Add(sil);
        Controls.Add(l5);
        Controls.Add(qebz);
        Controls.Add(yekun);
        Controls.Add(cixis);
        ResumeLayout(false);
        PerformLayout();
    }
}
