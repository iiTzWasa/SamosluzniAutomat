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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox26_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            id_box.Text = id_box.Text + "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            id_box.Text = id_box.Text + "2";
        }
        
        private void button3_Click(object sender, EventArgs e)
        {
            id_box.Text = id_box.Text + "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            id_box.Text = id_box.Text + "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            id_box.Text = id_box.Text + "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            id_box.Text = id_box.Text + "6";
        }   

        private void button7_Click(object sender, EventArgs e)
        {
            id_box.Text = id_box.Text + "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            id_box.Text = id_box.Text + "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            id_box.Text = id_box.Text + "9";
        }

        private void button0_Click(object sender, EventArgs e)
        {
            id_box.Text = id_box.Text + "0";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            id_box.Text = "";
        }

        private void button12_Click(object sender, EventArgs e)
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

            foreach (Panel p in new[] { panel1, panel2, panel3 })
            {
                p.BackColor = BojaPanela;
                ZaobliUglove(p, 16);
            }

            label1.ForeColor = BojaTeksta;
            label2.ForeColor = BojaTeksta;
            label1.Font = new Font("Segoe UI Semibold", 10F);
            label2.Font = new Font("Segoe UI Semibold", 10F);

            // Tastatura za ID
            foreach (Button b in new[] { button1, button2, button3, button4, button5,
                                         button6, button7, button8, button9, button11 })
            {
                StilizujDugme(b, BojaTasta, 14F);
            }
            StilizujDugme(ok_id, BojaOk, 11F);
            StilizujDugme(clear_id, BojaObrisi, 8F);

            // Novcanice
            foreach (Button b in new[] { button13, button14, button15, button16, button17, button18 })
            {
                StilizujDugme(b, BojaNovca, 11F);
                b.ForeColor = Color.FromArgb(40, 30, 10);
            }
            StilizujDugme(button19, BojaKusura, 11F);

            // Admin panel
            foreach (Button b in new[] { button20, button21, button23 })
            {
                StilizujDugme(b, BojaAdmina, 9F);
            }

            // Ekrani (displeji)
            foreach (RichTextBox r in new[] { id_box, richTextBox2, richTextBox3, richTextBox4 })
            {
                r.BackColor = BojaPolja;
                r.ForeColor = Color.FromArgb(120, 230, 160);
                r.BorderStyle = BorderStyle.None;
                r.Font = new Font("Consolas", 12F, FontStyle.Bold);
            }
            // Iskljucen (Enabled = false) RichTextBox ignorise boje i uvek je siv,
            // zato ga pravimo samo za citanje: korisnik i dalje ne moze da kuca u njega.
            id_box.Enabled = true;
            id_box.ReadOnly = true;
            id_box.TabStop = false;
            id_box.Cursor = Cursors.Default;
            id_box.Font = new Font("Consolas", 18F, FontStyle.Bold);

            // Mala polja preko slike i polja u admin panelu
            foreach (Control c in Controls)
            {
                if (c is TextBox t) StilizujPolje(t);
            }
            foreach (Control c in panel3.Controls)
            {
                if (c is TextBox t) StilizujPolje(t);
            }

            // Slika ima providnu pozadinu, pa kroz nju treba da se vidi boja forme
            pictureBox1.BackColor = Color.Transparent;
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
