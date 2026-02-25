using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VectorCukraszda.Database;

namespace VectorCukraszda.Forms
{
    /// <summary>
    /// Részletes forgalmi kimutatás ablak, amely partner-termék szintű bontásban
    /// jeleníti meg az adatokat és kiszámítja a teljes nettó forgalmat.
    /// </summary>
    public partial class KimutatasForm : Form
    {
        public KimutatasForm()
        {
            InitializeComponent();
        }

        private void btnBezaras_Click(object sender, EventArgs e)
        {
            // Form bezárása, visszatérés a főmenühöz
            this.Close();
        }

        private void KimutatasForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Összetett lekérdezés a tételek, partnerek és termékek összekapcsolásával.
                // Itt számoljuk ki a tétel szintű kedvezményes nettó forgalmi értéket.
                string sql = @"
            SELECT 
                p.Nev AS [Ügyfélnév], 
                p.Iranyitoszam + ' ' + p.Telepules + ', ' + p.Utca + ' ' + p.Hazszam AS [Cím],
                tr.Cikkszam AS [Cikkszám],
                tr.Megnevezes AS [Cikknév],
                t.Egysegar AS [Egységár],
                (t.Mennyiseg * t.Egysegar * (1 - t.Engedmeny/100)) AS [Nettó forgalmi érték]
            FROM Tetelek t
            JOIN Partnerek p ON t.PartnerID = p.ID
            JOIN Termekek tr ON t.TermekID = tr.ID
            ORDER BY p.Nev";

                // Adatok lekérése a központi DbHelper osztályon keresztül
                DataTable dt = DbHelper.GetDataTable(sql);
                dgvKimutatas.DataSource = dt;

                // Oszlopok formázása a felhasználói élmény javítása érdekében
                // Az 'N0' formátum ezres csoportosítást ad tizedesjegyek nélkül, ami ideális pénzügyi adatokhoz.
                dgvKimutatas.Columns["Egységár"].DefaultCellStyle.Format = "N0";
                dgvKimutatas.Columns["Nettó forgalmi érték"].DefaultCellStyle.Format = "N0";

                // Globális összesítő kiszámítása
                decimal osszForgalom = 0;
                foreach (DataRow row in dt.Rows)
                {
                    // A kiszámított nettó értékek összegzése a ciklus segítségével
                    osszForgalom += Convert.ToDecimal(row["Nettó forgalmi érték"]);
                }

                lblOsszforgalom.Text = $"Ügyfelek összforgalma: {osszForgalom:N0} Ft";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba: " + ex.Message);
            }
        }
    }
}
