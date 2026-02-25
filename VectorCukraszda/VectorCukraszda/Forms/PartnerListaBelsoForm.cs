using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VectorCukraszda.Database;

namespace VectorCukraszda.Forms
{
    /// <summary>
    /// A rögzített tételek listázásáért felelős belső Form. 
    /// Ez az ablak felel a Dashboard táblázatos nézetének kiszolgálásáért.
    /// </summary>
    public partial class PartnerListaBelsoForm : Form
    {
        public PartnerListaBelsoForm()
        {
            InitializeComponent();

            // A UI testreszabása és az adatok betöltése rögtön az inicializálás után.
            StyleDataGridView();
            FrissitPartnerLista();
        }

        /// <summary>
        /// Amikor a belső form betöltődik a konténerbe (Dashboard), biztosítjuk az adatok frissességét.
        /// </summary>
        private void PartnerListaBelsoForm_Load(object sender, EventArgs e)
        {
            FrissitPartnerLista();
        }

        // --- ADATBÁZIS LOGIKA ---

        /// <summary>
        /// Lekéri a tételeket az adatbázisból a kapcsolódó partner és termék adatokkal együtt (JOIN).
        /// </summary>
        public void FrissitPartnerLista()
        {
            try
            {
                // SQL JOIN-ok használata az ID-k helyetti olvasható megnevezések megjelenítéséhez.
                // Az alias-ok (AS) segítségével már a lekérdezés szintjén elnevezzük az oszlopokat a UI számára.
                string sql = @"
            SELECT 
                t.ID, 
                p.Nev AS [Partner Neve], 
                CONCAT(p.Iranyitoszam, ' ', p.Telepules, ', ', p.Utca, ' ', p.Hazszam) AS [Cím],
                tr.Cikkszam AS [Cikkszám],
                tr.Megnevezes AS [Termék], 
                t.Mennyiseg AS [Mennyiség], 
                t.Egysegar AS [Egységár], 
                t.Engedmeny AS [Engedmény %],
                (t.Egysegar * (1 - t.Engedmeny / 100.0)) AS [Kedv. egységár],
                (t.Mennyiseg * t.Egysegar * (1 - t.Engedmeny / 100.0)) AS [Nettó érték],
                (t.Mennyiseg * t.Egysegar * (1 - t.Engedmeny / 100.0) * (1 + tr.AfaKulcs / 100.0)) AS [Bruttó érték],
                t.Megjegyzes AS [Megjegyzés]
                FROM Tetelek t
                JOIN Partnerek p ON t.PartnerID = p.ID
                JOIN Termekek tr ON t.TermekID = tr.ID
                ORDER BY t.ID DESC";

                // Adatkötés (Data Binding) a DbHelper osztályon keresztül
                dgvPartnerek.DataSource = DbHelper.GetDataTable(sql);

                // Az elsődleges kulcs (ID) elrejtése a felhasználó elől, 
                // de a háttérben elérhető marad a módosítási műveletekhez.
                if (dgvPartnerek.Columns.Contains("ID"))
                {
                    dgvPartnerek.Columns["ID"].Visible = false;
                }

                if (dgvPartnerek.Columns.Contains("Egységár")) dgvPartnerek.Columns["Egységár"].DefaultCellStyle.Format = "N2";
                if (dgvPartnerek.Columns.Contains("Kedv. egységár")) dgvPartnerek.Columns["Kedv. egységár"].DefaultCellStyle.Format = "N2";
                if (dgvPartnerek.Columns.Contains("Nettó érték")) dgvPartnerek.Columns["Nettó érték"].DefaultCellStyle.Format = "N2";
                if (dgvPartnerek.Columns.Contains("Bruttó érték")) dgvPartnerek.Columns["Bruttó érték"].DefaultCellStyle.Format = "N2";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a lista frissítésekor: " + ex.Message);
            }
        }

        // --- MODERN DESIGN BEÁLLÍTÁSA A TÁBLÁZATHOZ ---
        private void StyleDataGridView()
        {
            // Szín definíciók
            Color hatterSzin = Color.FromArgb(45, 47, 50);
            Color mentaSzin = Color.FromArgb(0, 224, 165);
            Color racsSzin = Color.FromArgb(60, 62, 65);

            // Alapbeállítások
            dgvPartnerek.BackgroundColor = hatterSzin;
            dgvPartnerek.ForeColor = Color.White;
            dgvPartnerek.BorderStyle = BorderStyle.None;
            dgvPartnerek.GridColor = racsSzin;
            dgvPartnerek.RowHeadersVisible = false;
            dgvPartnerek.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPartnerek.MultiSelect = false;
            dgvPartnerek.EnableHeadersVisualStyles = false;

            // Fejléc stílusa
            dgvPartnerek.ColumnHeadersDefaultCellStyle.BackColor = mentaSzin;
            dgvPartnerek.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvPartnerek.ColumnHeadersDefaultCellStyle.SelectionBackColor = mentaSzin;
            dgvPartnerek.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Cellák alapstílusa
            dgvPartnerek.DefaultCellStyle.BackColor = hatterSzin;
            dgvPartnerek.DefaultCellStyle.ForeColor = Color.White;
            dgvPartnerek.DefaultCellStyle.Font = new Font("Segoe UI", 9);

            // Kijelölés
            dgvPartnerek.DefaultCellStyle.SelectionBackColor = mentaSzin;
            dgvPartnerek.DefaultCellStyle.SelectionForeColor = Color.Black;

            // Fókusz és egyéb javítások
            dgvPartnerek.StandardTab = true;
        }
    }
}