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
            automat.Proizvodi.Add(new Proizvod("11", 280, 5));
            automat.Proizvodi.Add(new Proizvod("12", 330, 5));
            automat.Proizvodi.Add(new Proizvod("13", 280, 5));
            automat.Proizvodi.Add(new Proizvod("14", 330, 5));
            automat.Proizvodi.Add(new Proizvod("21", 210, 5));
            automat.Proizvodi.Add(new Proizvod("22", 240, 5));
            automat.Proizvodi.Add(new Proizvod("23", 210, 5));
            automat.Proizvodi.Add(new Proizvod("24", 130, 5));
            automat.Proizvodi.Add(new Proizvod("31", 90, 5));
            automat.Proizvodi.Add(new Proizvod("32", 110, 5));
            automat.Proizvodi.Add(new Proizvod("33", 80, 5));
            automat.Proizvodi.Add(new Proizvod("34", 100, 5));
            automat.Proizvodi.Add(new Proizvod("41", 110, 5));
            automat.Proizvodi.Add(new Proizvod("42", 90, 5));
            automat.Proizvodi.Add(new Proizvod("43", 80, 5));
            automat.Proizvodi.Add(new Proizvod("44", 90, 5));

            polja = new TextBox[] { txtProizvod11, txtProizvod12, txtProizvod13, txtProizvod14,txtProizvod21,txtProizvod22,txtProizvod23,txtProizvod24,txtProizvod31,txtProizvod32,txtProizvod33,txtProizvod34,txtProizvod41,txtProizvod42,txtProizvod43,txtProizvod44 };
        }
        //inicijalizujem Automat
        Automat automat = new Automat();
        //Da ne pisem badzmilion linija koda
        private TextBox[] polja;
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

        // Jedan handler za sve cifre
        private void Cifra_Click(object sender, EventArgs e)
        {
            if (rtbIdProizvoda.Text.Length >= 2) return;
            //ovde ((Button)sender) je cast, sender je ono sto je pokrenulo funkciju a posto je to objekat, ne znamo da li ima.text, castujemo taj sender kao Button
            //Onda imam pristup svemu sto je to dugme, znaci dupli cast, meni personal note da zapamtim ovaj trik, nije lose
            rtbIdProizvoda.Text += ((Button)sender).Text;
        }

        private void btnObrisiId_Click(object sender, EventArgs e)
        {
            rtbIdProizvoda.Text = "";
        }
        private async Task Kupi(string id)
        {
            if (automat.Proizvodi[automat.NadjiProizvod(id)].Cena <= ubacenNovac)
            {
                if (automat.Proizvodi[automat.NadjiProizvod(id)].Kolicina > 0)
                {
                    automat.Proizvodi[automat.NadjiProizvod(id)].Kolicina--;
                    ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod(id)].Cena;
                    rtbUbacenNovac.Text = ubacenNovac.ToString();
                    polja[automat.NadjiProizvod(id)].Text = automat.Proizvodi[automat.NadjiProizvod(id)].ToString();
                    rtbIdProizvoda.Text = "";
                    txtIzlaz.Text = "Izbacujem...";
                    await Task.Delay(2000);
                    txtIzlaz.Text = "Uzmite proizvod!";
                }
                else
                {
                    MessageBox.Show("Proizvod je trenutno nedostupan!");
                    rtbIdProizvoda.Text = "";
                }
            }
            else
            {
                MessageBox.Show("Nedovoljno novca za kupovinu proizvoda!");
                rtbIdProizvoda.Text = "";
            }
        }
        private void btnOkId_Click(object sender, EventArgs e)

            //Ovo moze dosta da se skrati, u jednu metodu, al me mrzi bas
            //Skratio metoda Kupi()
        {
            switch(rtbIdProizvoda.Text)
            {
                case "11":
                    Kupi("11");
                    break;
                case "12":
                    Kupi("12");
                    break;
                case "13":
                    Kupi("13");
                    break;
                case "14":
                    Kupi("14");
                    break;
                case "21":
                    Kupi("21");
                    break;
                case "22":
                    Kupi("22");
                    break;
                case "23":
                    Kupi("23");
                    break;
                case "24":
                    Kupi("24");
                    break;
                case "31":
                    Kupi("31");
                    break;
                case "32":
                    Kupi("32");
                    break;
                case "33":
                    Kupi("33");
                    break;
                case "34":
                    Kupi("34");
                    break;
                case "41":
                    Kupi("41");
                    break;
                case "42":
                    Kupi("42");
                    break;
                case "43":
                    Kupi("43");
                    break;
                case "44":
                    Kupi("44");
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
            rtbKasa.Text += $"{((Button)sender).Text} ";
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

        //admin panel kod
        private void btnDodajProizvod_Click(object sender, EventArgs e)
        {
            if (txtAdminIdProizvoda.Text == "" || txtAdminKolicina.Text == "")
            {
                MessageBox.Show("Morate ukucati nesto!");
            }
            else if (Convert.ToInt32(txtAdminKolicina.Text) <= 0 || Convert.ToInt32(txtAdminKolicina.Text) > 5)
            {
                MessageBox.Show("Ovaj broj za kolicinu se ne prihvata, molim vas unesite broj izmedju 1-5");
            }
            else if (automat.NadjiProizvod(txtAdminIdProizvoda.Text) == -1)
            {
                MessageBox.Show("Ovaj proizvod ne postoji!");
            }
            else if (Convert.ToInt32(txtAdminKolicina.Text) + automat.Proizvodi[automat.NadjiProizvod(txtAdminIdProizvoda.Text)].Kolicina >= 5)
            {
                automat.Proizvodi[automat.NadjiProizvod(txtAdminIdProizvoda.Text)].Kolicina = 5;
                polja[automat.NadjiProizvod(txtAdminIdProizvoda.Text)].Text = automat.Proizvodi[automat.NadjiProizvod(txtAdminIdProizvoda.Text)].ToString();
            }
            else 
            { 
                automat.Proizvodi[automat.NadjiProizvod(txtAdminIdProizvoda.Text)].Kolicina += Convert.ToInt32(txtAdminKolicina.Text);
                polja[automat.NadjiProizvod(txtAdminIdProizvoda.Text)].Text = automat.Proizvodi[automat.NadjiProizvod(txtAdminIdProizvoda.Text)].ToString();
            }
        }

        private void btnNapuniAutomat_Click(object sender, EventArgs e)
        {
            for(int i = 0; i < automat.Proizvodi.Count;i++)
            {
                automat.Proizvodi[i].Kolicina = 5;
                polja[i].Text = automat.Proizvodi[i].ToString();
            }
        }

        private void btnIzvadiNovac_Click(object sender, EventArgs e)
        {
            rtbKusur.Text = "";
            foreach (int i in novcanice)
            {
                rtbKusur.Text += i + " ";
            }
            novcanice.Clear();
            rtbTransakcije.Text += "Izbacen sav novac!\n";
            rtbKasa.Text = "";
            ubacenNovac = 0;
            rtbUbacenNovac.Text = "";
        }

        private void exitadmin_Click(object sender, EventArgs e)
        {
            txtLozinka.Text = "";
            pnlAdmin.Visible = false;
            pnlKasa.Visible = false;
        }

        private void rtbTransakcije_TextChanged(object sender, EventArgs e)
        {

        }
        #region Kusurski Algoritam
        private List<int> novcanice = new List<int>();
        //Coin exchange samo sa ogranicenim elementima, skontao sam da ce izbaciti gresku ako ide unapred, iskoristice istu novcanicu dva puta
        //zbog toga unutrasnja petlja ide unazad, za svaku novcanivu proverava da li je moguce napraviti kusur sa njom, i ako jeste, dodaje je u listu kombinacija
        //ako je nemoguce vratiti kusur idem do prvog najblizeg moguceg manjeg kusura
        //skontao sam da i ako unutrasnja petlja ide unazad ne moram da dodajem proveru za novcanice ono da ako uzmem novcanicu od 50
        // ne proveravam za vrednosti ispod dp[5] zato sto se onda trosi vreme bzvz
        // nisam znao da kad se pravi lista konstruktor moze da uzme drugu listu kao startnu vrednost za objekat
        private void btnKusur_Click(object sender, EventArgs e)
        {
            int[] dp = new int[(ubacenNovac/10) + 1];
            List<int>[] komb = new List<int>[dp.Length];
            komb[0] = new List<int>();
            dp[0] = 0;
            int iznos = ubacenNovac / 10;
            for(int i = 1; i < dp.Length; i++)
            {
                dp[i] = int.MaxValue;
            }
            if (dp.Length == 1)
            {
                rtbKusur.Text = "Kusur ne postoji!";
            }
            else 
            {
                rtbKusur.Text = "";
                foreach (int i in novcanice)
                {
                    for (int j = dp.Length - 1; j >= i/10; j--)
                    {
                            if (dp[j - i / 10] != int.MaxValue && dp[j - i / 10] + 1 < dp[j])
                            {
                                dp[j] = dp[j - i / 10] + 1;
                                komb[j]=new List<int>(komb[j-i/10]);
                                komb[j].Add(i);   
                            }
                    }
                }
                //ovo je za najblizi moguci kusur
                while (iznos > 0 && dp[iznos] == int.MaxValue) { iznos--;}
                rtbKasa.Text = "";
                foreach (int i in komb[iznos]) 
                {
                    novcanice.Remove(i);
                    rtbKusur.Text +=i + " ";
                }
                foreach (int i in novcanice)
                {
                    rtbKasa.Text+=i + " ";
                }
                if (iznos == 0) { rtbKusur.Text += "Nemam vise novcanica"; }
                else if (iznos < ubacenNovac / 10) { rtbKusur.Text += "Ostajem ti duzan, nemam vise novcanica"; }
                
                rtbUbacenNovac.Text = "0";
                ubacenNovac = 0;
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

            //Stilizuj exit
            StilizujDugme(exitadmin,Color.Red,9F);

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
