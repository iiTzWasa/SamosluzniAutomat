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
        }
        //inicijalizujem Automat
        Automat automat = new Automat();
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
            rtbIdProizvoda.Text += ((Button)sender).Text;
        }

        private void btnObrisiId_Click(object sender, EventArgs e)
        {
            rtbIdProizvoda.Text = "";
        }

        private void btnOkId_Click(object sender, EventArgs e)

            //Ovo moze dosta da se skrati, u jednu metodu, al me mrzi bas
        {
            switch(rtbIdProizvoda.Text)
            {
                case "11":
                    if(automat.Proizvodi[automat.NadjiProizvod("11")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("11")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("11")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("11")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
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
                    break;
                case "12":
                    if(automat.Proizvodi[automat.NadjiProizvod("12")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("12")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("12")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("12")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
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
                    break;
                case "13":
                    if(automat.Proizvodi[automat.NadjiProizvod("13")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("13")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("13")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("13")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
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
                    break;
                case "14":
                    if(automat.Proizvodi[automat.NadjiProizvod("14")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("14")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("14")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("14")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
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
                    break;
                case "21":
                    if(automat.Proizvodi[automat.NadjiProizvod("21")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("21")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("21")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("21")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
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
                    break;
                case "22":
                    if(automat.Proizvodi[automat.NadjiProizvod("22")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("22")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("22")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("22")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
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
                    break;
                case "23":
                    if(automat.Proizvodi[automat.NadjiProizvod("23")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("23")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("23")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("23")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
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
                    break;
                case "24":
                    if(automat.Proizvodi[automat.NadjiProizvod("24")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("24")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("24")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("24")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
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
                    break;
                case "31":
                    if(automat.Proizvodi[automat.NadjiProizvod("31")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("31")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("31")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("31")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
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
                    break;
                case "32":
                    if(automat.Proizvodi[automat.NadjiProizvod("32")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("32")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("32")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("32")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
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
                    break;
                case "33":
                    if(automat.Proizvodi[automat.NadjiProizvod("33")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("33")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("33")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("33")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
                        }
                        else
                        {
                            MessageBox.Show("Proizvod je trenutno nedostupan!"); rtbIdProizvoda.Text = "";
                        }
                    }
                    else
                    {
                        MessageBox.Show("Nedovoljno novca za kupovinu proizvoda!");
                        rtbIdProizvoda.Text = "";
                    }
                    break;
                case "34":
                    if(automat.Proizvodi[automat.NadjiProizvod("34")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("34")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("34")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("34")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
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
                    break;
                case "41":
                    if(automat.Proizvodi[automat.NadjiProizvod("41")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("41")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("41")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("41")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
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
                    break;
                case "42":
                    if(automat.Proizvodi[automat.NadjiProizvod("42")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("42")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("42")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("42")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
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
                    break;
                case "43":
                    if(automat.Proizvodi[automat.NadjiProizvod("43")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("43")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("43")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("43")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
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
                    break;
                case "44":
                    if(automat.Proizvodi[automat.NadjiProizvod("44")].Cena <= ubacenNovac)
                    {
                        if (automat.Proizvodi[automat.NadjiProizvod("44")].Kolicina > 0)
                        {
                            automat.Proizvodi[automat.NadjiProizvod("44")].Kolicina--;
                            ubacenNovac -= automat.Proizvodi[automat.NadjiProizvod("44")].Cena;
                            rtbUbacenNovac.Text = ubacenNovac.ToString();
                            rtbIdProizvoda.Text = "";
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
       /* private void btnKusur_Click(object sender, EventArgs e)
        {
            novcanice.OrderByDescending(x => x);
            int[] uKasi = new int[] { 0, 0, 0, 0, 0, 0 };
            for (int i = 0; i < novcanice.Count; i++)
            {
                switch(novcanice[i])
                {
                    case 10:
                        uKasi[0]++;
                        kupovniNovac += 10;
                        break;
                    case 20:
                        uKasi[1]++;
                        kupovniNovac += 20;
                        break;
                    case 50:
                        uKasi[2]++;
                        kupovniNovac += 50;
                        break;
                    case 100:
                        uKasi[3]++;
                        kupovniNovac += 100;
                        break;
                    case 200:
                        uKasi[4]++;
                        kupovniNovac += 200;
                        break;
                    case 500:
                        uKasi[5]++;
                        kupovniNovac += 500;
                        break;
                }
            }
        }*/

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
