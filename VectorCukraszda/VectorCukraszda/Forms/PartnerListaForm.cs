using System;
using System.Drawing;
using System.Windows.Forms;
using VectorCukraszda.Database;
using System.Runtime.InteropServices;
using System.Data;

namespace VectorCukraszda.Forms
{
    /// <summary>
    /// Az alkalmazás fő keretablaka. 
    /// Kezeli a navigációt, a dinamikus tartalommegjelenítést és az ablakkezelési műveleteket.
    /// </summary>
    public partial class PartnerListaForm : Form
    {
        private Form _aktivForm = null;

        public PartnerListaForm()
        {
            InitializeComponent();
        }

        private void PartnerListaForm_Load(object sender, EventArgs e)
        {
            // Alapértelmezett nézet betöltése és gomb színezése.
            GyerekFormMegnyitasa(new PartnerListaBelsoForm());
            AktivMenuSzinezes(btnMenuPartnerek);
        }

        // --- NAVIGÁCIÓS LOGIKA ---

        /// <summary>
        /// Dinamikusan betölt egy belső Form-ot a központi pnlContent konténerbe.
        /// Biztosítja az előző nézet szabályos lezárását és az erőforrások felszabadítását.
        /// </summary>
        private void GyerekFormMegnyitasa(Form gyerekForm)
        {
            if (_aktivForm != null)
            {
                // Erőforrás-kezelés: a korábbi form bezárása és explicit felszabadítása
                _aktivForm.Close();
                _aktivForm.Dispose();
            }

            // Beágyazás beállításai
            _aktivForm = gyerekForm;
            gyerekForm.TopLevel = false;
            gyerekForm.FormBorderStyle = FormBorderStyle.None;
            gyerekForm.Dock = DockStyle.Fill;

            if (pnlContent != null)
            {
                pnlContent.Controls.Add(gyerekForm);
                pnlContent.Tag = gyerekForm;
                gyerekForm.BringToFront();
                gyerekForm.Show();
            }
        }

        // --- DINAMIKUS MENÜ SZÍNEZÉS ---

        /// <summary>
        /// Vizuális visszajelzés a felhasználónak: az aktív menüpont kiemelése.
        /// </summary>
        private void AktivMenuSzinezes(object sender)
        {
            if (sender == null) return;

            Color mentaSzin = Color.FromArgb(0, 224, 165);
            Color alapHatter = Color.FromArgb(38, 40, 43);
            Color alapSzoveg = Color.White;
            Color aktivSzoveg = Color.Black;

            foreach (Control gomb in pnlMenu.Controls)
            {
                if (gomb is Button btn)
                {
                    btn.BackColor = alapHatter;
                    btn.ForeColor = alapSzoveg;
                }
            }

            if (sender is Button aktivGomb)
            {
                aktivGomb.BackColor = mentaSzin;
                aktivGomb.ForeColor = aktivSzoveg;
            }
        }

        // --- ESEMÉNYKEZELŐK ---

        private void btnMenuPartnerek_Click(object sender, EventArgs e)
        {
            AktivMenuSzinezes(sender);
            GyerekFormMegnyitasa(new PartnerListaBelsoForm());
        }

        private void btnMenuKimutatas_Click(object sender, EventArgs e)
        {
            AktivMenuSzinezes(sender);
            GyerekFormMegnyitasa(new KimutatasBelsoForm());
        }

        // --- ADATKEZELÉSI MŰVELETEK ---

        private void btnMenuUjTetel_Click(object sender, EventArgs e)
        {
            using (TetelSzerkesztoForm szerkeszto = new TetelSzerkesztoForm())
            {
                szerkeszto.ShowDialog();

                // Ha sikerült a mentés, frissítjük az aktuális listát (ha az van nyitva)
                if (_aktivForm is PartnerListaBelsoForm listaForm)
                {
                    listaForm.FrissitPartnerLista();
                }
            }
        }

        private void btnMenuModositas_Click(object sender, EventArgs e)
        {
            // Csak akkor módosítunk, ha a partnerlista nézetben vagyunk
            if (_aktivForm is PartnerListaBelsoForm listaForm)
            {
                if (listaForm.dgvPartnerek.CurrentRow != null)
                {
                    int id = Convert.ToInt32(listaForm.dgvPartnerek.CurrentRow.Cells["ID"].Value);

                    using (TetelSzerkesztoForm szerkeszto = new TetelSzerkesztoForm())
                    {
                        szerkeszto.ModositandoId = id;
                        szerkeszto.ShowDialog();
                    }
                    listaForm.FrissitPartnerLista();
                }
                else
                {
                    MessageBox.Show("Kérlek, jelölj ki egy sort a táblázatban a módosításhoz!");
                }
            }
            else
            {
                MessageBox.Show("Módosításhoz válts vissza a Partnerek listájára!");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // --- NATIVE WINDOWS API HÍVÁSOK (Win32 Interop) ---
        // Lehetővé teszik a keret nélküli ablak mozgatását és átméretezését.
        
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private void Mozgatas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, 0xA1, 0x2, 0);
            }
        }

        protected override void WndProc(ref Message m)
        {
            const int RESIZE_HANDLE_SIZE = 10;
            base.WndProc(ref m);

            if (m.Msg == 0x84)
            {
                IntPtr pos = m.LParam;
                int x = (pos.ToInt32() & 0xffff);
                int y = (pos.ToInt32() >> 16);
                Point clientPoint = this.PointToClient(new Point(x, y));

                if (clientPoint.X >= this.ClientSize.Width - RESIZE_HANDLE_SIZE && clientPoint.Y >= this.ClientSize.Height - RESIZE_HANDLE_SIZE)
                {
                    m.Result = (IntPtr)17;
                    return;
                }
            }

            if (m.Msg == 0x84 && m.Result == (IntPtr)1)
            {
                m.Result = (IntPtr)2;
            }
        }

        private void btnExit_MouseEnter(object sender, EventArgs e) { btnExit.ForeColor = Color.Red; }
        private void btnExit_MouseLeave(object sender, EventArgs e) { btnExit.ForeColor = Color.Gray; }
    }
}