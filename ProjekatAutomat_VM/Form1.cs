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

        //Promenljiva za prikazivanje ubacenog novca
        private int ubacenNovac = 0;
        //adminpswd
        private string adminPswd = "admin";

        private void txtAdminIdProizvoda_TextChanged(object sender, EventArgs e)
        {

        }

        private void rtbIdProizvoda_TextChanged(object sender, EventArgs e)
        {

        }

        // Jedan handler za sve cifre (0-9): dopisuje tekst kliknutog dugmeta
        // ID ima najvise 2 cifre, pa kad je polje puno, klik se ignorise
        private void Cifra_Click(object sender, EventArgs e)
        {
            if (rtbIdProizvoda.Text.Length >= 2) return;
            rtbIdProizvoda.Text += ((Button)sender).Text;
        }

        private void btnObrisiId_Click(object sender, EventArgs e)
        {
            rtbIdProizvoda.Text = "";
        }

        private void btnOkId_Click(object sender, EventArgs e)
        {
            switch(rtbIdProizvoda.Text)
            {
                case "11":
                    
                    break;
                case "12": 
                    break;
                case "13": 
                    break;
                case "14": 
                    break;
                case "21": 
                    break;
                case "22": 
                    break;
                case "23": 
                    break;
                case "24": 
                    break;
                case "31": 
                    break;
                case "32": 
                    break;
                case "33": 
                    break;
                case "34": 
                    break;
                case "41": 
                    break;
                case "42": 
                    break;
                case "43": 
                    break;
                case "44": 
                    break;
                default:
                    MessageBox.Show("Pogresan ID proizvoda!");
                    rtbIdProizvoda.Text = "";
                    break;
            }
        }

        // Dugme za ubacivanje novca jedan handler
        private void btnNovac_Click(object sender, EventArgs e)
        {
            ubacenNovac += Convert.ToInt32(((Button)sender).Text);
            rtbUbacenNovac.Text = ubacenNovac.ToString();
            rtbKasa.Text += $" {((Button)sender).Text}";
            rtbTransakcije.Text += $"Ubacio sam {((Button)sender).Text} dinara.\n";
            novcanice.Add(Convert.ToInt32(((Button)sender).Text));
        }

        private void confirm_pswd_Click(object sender, EventArgs e)
        {
            if (txtLozinka.Text == adminPswd)
            {
                pnlAdmin.Visible = true;
                pnlKasa.Visible = true;
            }

            else
            {
                txtLozinka.Text = "";
                MessageBox.Show("Pogresna lozinka!");
            }
        }

        private void rtbTransakcije_TextChanged(object sender, EventArgs e)
        {

        }
        #region GreedyZaKusur
        private List<int> novcanice = new List<int>();
        private void btnKusur_Click(object sender, EventArgs e)
        {
            novcanice.OrderByDescending(x => x);
            int[] uKasi = new int[] { 0, 0, 0, 0, 0, 0 };
            for (int i = 0; i < novcanice.Count; i++)
            {
                switch(novcanice[i])
                {
                    case 10:
                        uKasi[0]++;
                        break;
                    case 20:
                        uKasi[1]++;
                        break;
                    case 50:
                        uKasi[2]++;
                        break;
                    case 100:
                        uKasi[3]++;
                        break;
                    case 200:
                        uKasi[4]++;
                        break;
                    case 500:
                        uKasi[5]++;
                        break;
                }
            }
        }
        #endregion

        #region Stil (izgled forme)

        // Paleta boja na jednom mestu, da bi se lako menjala.
        private static readonly Color BojaPozadine   = Color.FromArgb(0, 0, 0);
        private static readonly Color BojaPanela     = Color.FromArgb(20, 20, 20);
        private static readonly Color BojaPolja      = Color.FromArgb(10, 10, 10);
        private static readonly Color BojaTeksta     = Color.FromArgb(235, 238, 245);
        private static readonly Color BojaTasta      = Color.FromArgb(45, 45, 45);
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
                // Panel ima boju forme, a zaobljeni pravougaonik crtamo sami (glatke ivice)
                p.BackColor = BojaPozadine;
                p.Paint += Panel_Paint;
            }

            lblUnesiId.BackColor = Color.Transparent;
            lblUbaciNovac.BackColor = Color.Transparent;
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
            StilizujDugme(confirm_pswd, BojaAdmina, 9F);

            // Ekrani (displeji)
            foreach (RichTextBox r in new[] { rtbIdProizvoda, rtbUbacenNovac, rtbKusur, rtbKasa, rtbTransakcije })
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
            b.Font = new Font("Segoe UI Semibold", velicinaFonta);
            b.Cursor = Cursors.Hand;

            // Dugme crtamo sami, sa anti-aliasingom, da ivice budu glatke.
            bool misIznad = false, pritisnuto = false;
            b.MouseEnter += (s, e) => { misIznad = true; b.Invalidate(); };
            b.MouseLeave += (s, e) => { misIznad = false; pritisnuto = false; b.Invalidate(); };
            b.MouseDown += (s, e) => { pritisnuto = true; b.Invalidate(); };
            b.MouseUp += (s, e) => { pritisnuto = false; b.Invalidate(); };

            b.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                // Uglovi van zaobljenja dobijaju boju podloge (panela ili forme)
                g.Clear(b.Parent is Panel ? BojaPanela : BojaPozadine);

                Color c = pritisnuto ? ControlPaint.Dark(boja, 0.1f)
                        : misIznad ? ControlPaint.Light(boja, 0.3f)
                        : boja;
                using (var putanja = ZaobljenaPutanja(new RectangleF(0.5f, 0.5f, b.Width - 1f, b.Height - 1f), 10))
                using (var cetka = new SolidBrush(c))
                {
                    g.FillPath(cetka, putanja);
                }

                TextRenderer.DrawText(g, b.Text, b.Font, b.ClientRectangle, b.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            };
        }

        private void StilizujPolje(TextBox t)
        {
            t.BackColor = BojaPolja;
            t.ForeColor = BojaTeksta;
            t.BorderStyle = BorderStyle.FixedSingle;
            t.TextAlign = HorizontalAlignment.Center;
        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            var p = (Panel)sender;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var putanja = ZaobljenaPutanja(new RectangleF(0.5f, 0.5f, p.Width - 1f, p.Height - 1f), 16))
            using (var cetka = new SolidBrush(BojaPanela))
            {
                e.Graphics.FillPath(cetka, putanja);
            }
        }

        // Pravougaonik sa zaobljenim uglovima, poluprecnika "radijus".
        private static System.Drawing.Drawing2D.GraphicsPath ZaobljenaPutanja(RectangleF r, float radijus)
        {
            float d = radijus * 2;
            var putanja = new System.Drawing.Drawing2D.GraphicsPath();
            putanja.AddArc(r.X, r.Y, d, d, 180, 90);
            putanja.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            putanja.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            putanja.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            putanja.CloseFigure();
            return putanja;
        }

        #endregion

        
    }
}
