using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using VectorCukraszda.Database;

namespace VectorCukraszda.Forms
{
    /// <summary>
    /// A partnerek és a hozzájuk tartozó tételek hierarchikus kimutatásáért felelős belső ablak.
    /// Speciális SQL UNION lekérdezést használ a csoportosított megjelenítéshez.
    /// </summary>
    public partial class KimutatasBelsoForm : Form
    {
        public KimutatasBelsoForm()
        {
            InitializeComponent();
        }

        private void KimutatasBelsoForm_Load(object sender, EventArgs e)
        {
            // UI és az adatok betöltése szétválasztva a jobb átláthatóság érdekében
            StyleKimutatasGrid();
            BetoltKimutatasAdatok();
        }

        /// <summary>
        /// Összetett SQL lekérdezés futtatása, amely egyetlen táblázatban jeleníti meg:
        /// 1. A partner fejlécet, 2. A partner tételeit, 3. Az ügyfél összesített egyenlegét.
        /// </summary>
        private void BetoltKimutatasAdatok()
        {
            try
            {
                // UNION lekérdezéssel fűzzük össze a különböző típusú sorokat.
                // A 'Rendezes' és 'Tipus' mezők biztosítják a helyes sorrendet:
                // Ügyfél neve szerint csoportosítva, azon belül Fejléc (1), Tételek (2), Összegzés (3).
                string sql = @"
            WITH TetelSorok AS
            (
                SELECT
                    p.ID AS PartnerID,
                    p.Nev AS PartnerNev,
                    CONCAT(p.Iranyitoszam, ' ', p.Telepules, ', ', p.Utca, ' ', p.Hazszam) AS Cim,
                    tr.Cikkszam,
                    tr.Megnevezes,
                    t.Egysegar,
                    CAST(t.Mennyiseg * t.Egysegar * (1 - t.Engedmeny / 100.0) AS DECIMAL(18,2)) AS NettoErtek
                FROM Tetelek t
                INNER JOIN Partnerek p ON t.PartnerID = p.ID
                INNER JOIN Termekek tr ON t.TermekID = tr.ID
            )
            SELECT
                SorTipus,
                Ugyfel,
                Cim,
                Cikkszam,
                Cikknev,
                Egysegar,
                NettoErtek,
                SortPartner,
                SortOrder
            FROM
            (
                SELECT
                    1 AS SorTipus,
                    t.PartnerNev AS Ugyfel,
                    t.Cim,
                    CAST(NULL AS NVARCHAR(50)) AS Cikkszam,
                    CAST(NULL AS NVARCHAR(255)) AS Cikknev,
                    CAST(NULL AS DECIMAL(18,2)) AS Egysegar,
                    CAST(NULL AS DECIMAL(18,2)) AS NettoErtek,
                    t.PartnerNev AS SortPartner,
                    1 AS SortOrder
                FROM TetelSorok t
                GROUP BY t.PartnerNev, t.Cim

                UNION ALL

                SELECT
                    2 AS SorTipus,
                    CAST(NULL AS NVARCHAR(100)) AS Ugyfel,
                    CAST(NULL AS NVARCHAR(400)) AS Cim,
                    t.Cikkszam,
                    t.Megnevezes AS Cikknev,
                    t.Egysegar,
                    t.NettoErtek,
                    t.PartnerNev AS SortPartner,
                    2 AS SortOrder
                FROM TetelSorok t

                UNION ALL

                SELECT
                    3 AS SorTipus,
                    N'Adott ügyfél összesen:' AS Ugyfel,
                    CAST(NULL AS NVARCHAR(400)) AS Cim,
                    CAST(NULL AS NVARCHAR(50)) AS Cikkszam,
                    CAST(NULL AS NVARCHAR(255)) AS Cikknev,
                    CAST(NULL AS DECIMAL(18,2)) AS Egysegar,
                    SUM(t.NettoErtek) AS NettoErtek,
                    t.PartnerNev AS SortPartner,
                    3 AS SortOrder
                FROM TetelSorok t
                GROUP BY t.PartnerNev

                UNION ALL

                SELECT
                    4 AS SorTipus,
                    N'Ügyfelek összforgalma:' AS Ugyfel,
                    CAST(NULL AS NVARCHAR(400)) AS Cim,
                    CAST(NULL AS NVARCHAR(50)) AS Cikkszam,
                    CAST(NULL AS NVARCHAR(255)) AS Cikknev,
                    CAST(NULL AS DECIMAL(18,2)) AS Egysegar,
                    SUM(t.NettoErtek) AS NettoErtek,
                    N'Ω' AS SortPartner,
                    4 AS SortOrder
                FROM TetelSorok t
            ) q
            ORDER BY q.SortPartner, q.SortOrder, q.Cikkszam";

                // Adatkötés a központi adatkezelő osztályon keresztül
                dgvKimutatas.DataSource = DbHelper.GetDataTable(sql);

                if (dgvKimutatas.Columns.Contains("SortPartner")) dgvKimutatas.Columns["SortPartner"].Visible = false;
                if (dgvKimutatas.Columns.Contains("SortOrder")) dgvKimutatas.Columns["SortOrder"].Visible = false;
                if (dgvKimutatas.Columns.Contains("SorTipus")) dgvKimutatas.Columns["SorTipus"].Visible = false;

                if (dgvKimutatas.Columns.Contains("Egysegar"))
                {
                    dgvKimutatas.Columns["Egysegar"].HeaderText = "Egységár";
                    dgvKimutatas.Columns["Egysegar"].DefaultCellStyle.Format = "N2";
                }
                if (dgvKimutatas.Columns.Contains("NettoErtek"))
                {
                    dgvKimutatas.Columns["NettoErtek"].HeaderText = "Nettó forgalmi érték";
                    dgvKimutatas.Columns["NettoErtek"].DefaultCellStyle.Format = "N2";
                }
                if (dgvKimutatas.Columns.Contains("Ugyfel")) dgvKimutatas.Columns["Ugyfel"].HeaderText = "Ügyfélnév";
                if (dgvKimutatas.Columns.Contains("Cim")) dgvKimutatas.Columns["Cim"].HeaderText = "Cím";
                if (dgvKimutatas.Columns.Contains("Cikkszam")) dgvKimutatas.Columns["Cikkszam"].HeaderText = "Cikkszám";
                if (dgvKimutatas.Columns.Contains("Cikknev")) dgvKimutatas.Columns["Cikknev"].HeaderText = "Cikknév";

                // A technikai (rendező) oszlopok elrejtése a felhasználó elől
                foreach (DataGridViewColumn col in dgvKimutatas.Columns)
                {
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
            }
            catch (Exception ex)
            {
                // Hibakezelés: felhasználóbarát üzenet megjelenítése hiba esetén
                MessageBox.Show("Hiba a kimutatás betöltésekor: " + ex.Message);
            }
        }

        /// <summary>
        /// A DataGridView egyedi vizuális stílusának beállítása (Modern Dark Theme).
        /// </summary>
        private void StyleKimutatasGrid()
        {
            Color mentaSzin = Color.FromArgb(0, 224, 165);

            // Általános Grid tulajdonságok a letisztult megjelenésért
            dgvKimutatas.BackgroundColor = Color.FromArgb(38, 40, 43);
            dgvKimutatas.ForeColor = Color.White;
            dgvKimutatas.BorderStyle = BorderStyle.None;
            dgvKimutatas.EnableHeadersVisualStyles = false;
            dgvKimutatas.RowHeadersVisible = false;
            dgvKimutatas.AllowUserToAddRows = false;
            dgvKimutatas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKimutatas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKimutatas.GridColor = Color.FromArgb(60, 63, 65);

            // Fejléc stílusának beállítása (Vector menta színséma)
            dgvKimutatas.ColumnHeadersDefaultCellStyle.BackColor = mentaSzin;
            dgvKimutatas.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvKimutatas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvKimutatas.ColumnHeadersDefaultCellStyle.SelectionBackColor = mentaSzin;
            dgvKimutatas.ColumnHeadersHeight = 40;
            dgvKimutatas.DefaultCellStyle.SelectionBackColor = mentaSzin;
            dgvKimutatas.DefaultCellStyle.SelectionForeColor = Color.Black;

            // Dinamikus sorformázás a sor típusa alapján
            dgvKimutatas.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    int sorTipus = Convert.ToInt32(dgvKimutatas.Rows[e.RowIndex].Cells["SorTipus"].Value);

                    // Összesítő sorok kiemelése (Arany szín)
                    if (sorTipus == 3 || sorTipus == 4)
                    {
                        e.CellStyle.BackColor = Color.FromArgb(60, 63, 65);
                        e.CellStyle.ForeColor = Color.Gold;
                        e.CellStyle.Font = new Font(dgvKimutatas.Font, FontStyle.Bold);
                    }
                    // Partner fejlécek kiemelése (Kék szín)
                    else if (sorTipus == 1)
                    {
                        e.CellStyle.BackColor = Color.FromArgb(70, 75, 80);
                        e.CellStyle.ForeColor = Color.LightSkyBlue;
                        e.CellStyle.Font = new Font(dgvKimutatas.Font, FontStyle.Bold);
                    }
                    // Tétel sorok (Alapértelmezett sötét stílus)
                    else
                    {
                        e.CellStyle.BackColor = Color.FromArgb(45, 47, 50);
                        e.CellStyle.ForeColor = Color.White;
                    }
                    // Kijelölési stílus szinkronizálása
                    e.CellStyle.SelectionBackColor = mentaSzin;
                    e.CellStyle.SelectionForeColor = Color.Black;
                }
            };
        }
    }
}