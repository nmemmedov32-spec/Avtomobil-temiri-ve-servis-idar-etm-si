namespace Usta;

public partial class Form1 : Form
{
    int qiymet;
    string isler;

    public Form1()
    {
        InitializeComponent();
        cedvel.Columns.Add("ad", "Müştəri");
        cedvel.Columns.Add("nomre", "Nömrə");
        cedvel.Columns.Add("model", "Model");
        cedvel.Columns.Add("is", "Xidmətlər");
        cedvel.Columns.Add("nov", "Ödəniş");
        cedvel.Columns.Add("pul", "AZN");
        cedvel.Columns[3].FillWeight = 180;
        cedvel.Columns[5].FillWeight = 60;
        cedvel.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

        yag.CheckedChanged += (s, e) => hesabla();
        teker.CheckedChanged += (s, e) => hesabla();
        yoxlama.CheckedChanged += (s, e) => hesabla();
        yuma.CheckedChanged += (s, e) => hesabla();
        elave.Click += (s, e) => sifarisEt();
        axtar.Click += (s, e) => tap();
        sil.Click += (s, e) => secileniSil();
        cedvel.SelectionChanged += (s, e) => qebzGoster();
        cixis.Click += (s, e) => Close();
    }

    // Hər seçim dəyişəndə qiyməti yenidən hesablayırıq.
    void hesabla()
    {
        qiymet = 0;
        isler = "";
        if (yag.Checked) { qiymet += 50; isler += "Yağ, "; }
        if (teker.Checked) { qiymet += 15; isler += "Təkər, "; }
        if (yoxlama.Checked) { qiymet += 30; isler += "Diaqnostika, "; }
        if (yuma.Checked) { qiymet += 10; isler += "Yuma, "; }
        isler = isler.TrimEnd(',', ' ');
        mebleg.Text = "Məbləğ: " + qiymet + " AZN";
    }

    void sifarisEt()
    {
        if (ad.Text.Trim() == "" || nomre.Text.Trim() == "" || model.Text.Trim() == "")
            MessageBox.Show("Adı, nömrəni və modeli yazın.");
        else if (qiymet == 0)
            MessageBox.Show("Ən azı bir xidmət seçin.");
        else
        {
            string odenis = "Nağd";
            if (kart.Checked) odenis = "Kart";

            int i = cedvel.Rows.Add(ad.Text.Trim(), nomre.Text.Trim(), model.Text.Trim(),
                isler, odenis, qiymet);
            cedvel.CurrentCell = cedvel.Rows[i].Cells[0];
            yekunGoster();

            ad.Clear();
            nomre.Clear();
            model.Clear();
            yag.Checked = teker.Checked = yoxlama.Checked = yuma.Checked = false;
            nagd.Checked = true;
        }
    }

    void qebzGoster()
    {
        qebz.Items.Clear();
        if (cedvel.SelectedRows.Count == 0) return;
        DataGridViewRow setir = cedvel.SelectedRows[0];
        for (int i = 0; i < 6; i++)
            qebz.Items.Add(cedvel.Columns[i].HeaderText + ": " + setir.Cells[i].Value);
    }

    void tap()
    {
        string axtaris = sorqu.Text.Trim().ToUpper();
        if (axtaris == "") { MessageBox.Show("Nömrə yazın."); return; }
        foreach (DataGridViewRow setir in cedvel.Rows)
        {
            if (setir.Cells[1].Value.ToString().ToUpper().Contains(axtaris))
            {
                cedvel.CurrentCell = setir.Cells[0];
                return;
            }
        }
        MessageBox.Show("Nömrə tapılmadı.");
    }

    void secileniSil()
    {
        if (cedvel.SelectedRows.Count == 0) return;
        if (MessageBox.Show("Seçilmiş sifariş silinsin?", "Təsdiq",
            MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            cedvel.Rows.RemoveAt(cedvel.SelectedRows[0].Index);
            yekunGoster();
        }
    }

    void yekunGoster()
    {
        int cem = 0;
        foreach (DataGridViewRow setir in cedvel.Rows)
            cem += Convert.ToInt32(setir.Cells[5].Value);

        yekun.Text = "Sifariş sayı: " + cedvel.Rows.Count + "       Cəmi: " + cem + " AZN";
        qebzGoster();
    }
}
