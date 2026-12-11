using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjekatAutomat_VM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            PrimeniStil();
        }

        private void txtAdminIdProizvoda_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCifra1_Click(object sender, EventArgs e)
        {
            rtbIdProizvoda.Text = rtbIdProizvoda.Text + "1";
        }

        private void btnCifra2_Click(object sender, EventArgs e)
        {
            rtbIdProizvoda.Text = rtbIdProizvoda.Text + "2";
        }
        
        private void btnCifra3_Click(object sender, EventArgs e)
        {
            rtbIdProizvoda.Text = rtbIdProizvoda.Text + "3";
        }

        private void btnCifra4_Click(object sender, EventArgs e)
        {
            rtbIdProizvoda.Text = rtbIdProizvoda.Text + "4";
        }

        private void btnCifra5_Click(object sender, EventArgs e)
        {
            rtbIdProizvoda.Text = rtbIdProizvoda.Text + "5";
        }

        private void btnCifra6_Click(object sender, EventArgs e)
        {
            rtbIdProizvoda.Text = rtbIdProizvoda.Text + "6";
        }   

        private void btnCifra7_Click(object sender, EventArgs e)
        {
            rtbIdProizvoda.Text = rtbIdProizvoda.Text + "7";
        }

        private void btnCifra8_Click(object sender, EventArgs e)
        {
            rtbIdProizvoda.Text = rtbIdProizvoda.Text + "8";
        }

        private void btnCifra9_Click(object sender, EventArgs e)
        {
            rtbIdProizvoda.Text = rtbIdProizvoda.Text + "9";
        }

        private void btnCifra0_Click(object sender, EventArgs e)
        {
            rtbIdProizvoda.Text = rtbIdProizvoda.Text + "0";
        }

        private void btnObrisiId_Click(object sender, EventArgs e)
        {
            rtbIdProizvoda.Text = "";
        }

        private void btnOkId_Click(object sender, EventArgs e)
        {

        }

        #region Stil (izgled forme)

        // Paleta boja na jednom mestu, da bi se lako menjala.
        private static readonly Color BojaPozadine   = Color.FromArgb(24, 26, 38);
        private static readonly Color BojaPanela     = Color.FromArgb(36, 40, 58);
        private static readonly Color BojaPolja      = Color.FromArgb(18, 20, 30);
        private static readonly Color BojaTeksta     = Color.FromArgb(235, 238, 245);
        private static readonly Color BojaTasta      = Color.FromArgb(58, 64, 92);
        private static readonly Color BojaOk         = Color.FromArgb(46, 160, 90);
        private static readonly Color BojaObrisi     = Color.FromArgb(205, 70, 70);
        private static readonly Color BojaNovca      = Color.FromArgb(230, 170, 40);
        private static readonly Color BojaKusura     = Color.FromArgb(60, 130, 220);
        private static readonly Color BojaAdmina     = Color.FromArgb(130, 90, 200);

        private void PrimeniStil()
        {
            Text = "Samoslužni automat";
            BackColor = BojaPozadine;
            ForeColor = BojaTeksta;
            Font = new Font("Segoe UI", 9F);
            StartPosition = FormStartPosition.CenterScreen;

            foreach (Panel p in new[] { pnlKupac, pnlKasa, pnlAdmin })
            {
                p.BackColor = BojaPanela;
                ZaobliUglove(p, 16);
            }

            lblUnesiId.ForeColor = BojaTeksta;
            lblUbaciNovac.ForeColor = BojaTeksta;
            lblUnesiId.Font = new Font("Segoe UI Semibold", 10F);
            lblUbaciNovac.Font = new Font("Segoe UI Semibold", 10F);

            // Tastatura za ID
            foreach (Button b in new[] { btnCifra1, btnCifra2, btnCifra3, btnCifra4, btnCifra5,
                                         btnCifra6, btnCifra7, btnCifra8, btnCifra9, btnCifra0 })
            {
                StilizujDugme(b, BojaTasta, 14F);
            }
            StilizujDugme(btnOkId, BojaOk, 11F);
            StilizujDugme(btnObrisiId, BojaObrisi, 8F);

            // Novcanice
            foreach (Button b in new[] { btnNovac10, btnNovac20, btnNovac50, btnNovac100, btnNovac200, btnNovac500 })
            {
                StilizujDugme(b, BojaNovca, 11F);
                b.ForeColor = Color.FromArgb(40, 30, 10);
            }
            StilizujDugme(btnKusur, BojaKusura, 11F);

            // Admin panel
            foreach (Button b in new[] { btnIzvadiNovac, btnNapuniAutomat, btnDodajProizvod })
            {
                StilizujDugme(b, BojaAdmina, 9F);
            }

            // Ekrani (displeji)
            foreach (RichTextBox r in new[] { rtbIdProizvoda, rtbUbacenNovac, rtbKusur, rtbKasa })
            {
                r.BackColor = BojaPolja;
                r.ForeColor = Color.FromArgb(120, 230, 160);
                r.BorderStyle = BorderStyle.None;
                r.Font = new Font("Consolas", 12F, FontStyle.Bold);
            }
            // Iskljucen (Enabled = false) RichTextBox ignorise boje i uvek je siv,
            // zato ga pravimo samo za citanje: korisnik i dalje ne moze da kuca u njega.
            rtbIdProizvoda.Enabled = true;
            rtbIdProizvoda.ReadOnly = true;
            rtbIdProizvoda.TabStop = false;
            rtbIdProizvoda.Cursor = Cursors.Default;
            rtbIdProizvoda.Font = new Font("Consolas", 18F, FontStyle.Bold);

            // Mala polja preko slike i polja u admin panelu
            foreach (Control c in Controls)
            {
                if (c is TextBox t) StilizujPolje(t);
            }
            foreach (Control c in pnlAdmin.Controls)
            {
                if (c is TextBox t) StilizujPolje(t);
            }

            // Slika ima providnu pozadinu, pa kroz nju treba da se vidi boja forme
            picAutomat.BackColor = Color.Transparent;
        }

        private void StilizujDugme(Button b, Color boja, float velicinaFonta)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = boja;
            b.ForeColor = Color.White;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Light(boja, 0.3f);
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(boja, 0.1f);
            b.Font = new Font("Segoe UI Semibold", velicinaFonta);
            b.Cursor = Cursors.Hand;
            ZaobliUglove(b, 12);
        }

        private void StilizujPolje(TextBox t)
        {
            t.BackColor = BojaPolja;
            t.ForeColor = BojaTeksta;
            t.BorderStyle = BorderStyle.FixedSingle;
            t.TextAlign = HorizontalAlignment.Center;
        }

        // Zaobljava uglove kontrole tako sto joj postavlja Region (oblik)
        // napravljen od pravougaonika sa zaobljenim uglovima.
        private static void ZaobliUglove(Control c, int radijus)
        {
            void Primeni()
            {
                int d = radijus * 2;
                var r = new Rectangle(0, 0, c.Width, c.Height);
                var putanja = new System.Drawing.Drawing2D.GraphicsPath();
                putanja.AddArc(r.X, r.Y, d, d, 180, 90);
                putanja.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                putanja.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                putanja.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                putanja.CloseFigure();
                c.Region?.Dispose();
                c.Region = new Region(putanja);
            }

            Primeni();
            c.Resize += (s, e) => Primeni();
        }

        #endregion
    }
}
