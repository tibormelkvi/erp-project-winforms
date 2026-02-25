using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VectorCukraszda.Database;

namespace VectorCukraszda.Forms
{
    /// <summary>
    /// Új tétel felvételére és meglévő tétel módosítására szolgáló szerkesztő ablak.
    /// Tartalmazza a dinamikus árkalkulációt és a mező-szintű validációt.
    /// </summary>
    public partial class TetelSzerkesztoForm : Form
    {
        // Ha az ID -1, új rekordot szúrunk be, egyébként a megadott rekordot frissítjük.
        public int ModositandoId = -1;
        private bool _isLoading = true;

        public TetelSzerkesztoForm()
        {
            InitializeComponent();
        }

        private void TetelSzerkesztoForm_Load(object sender, EventArgs e)
        {
            _isLoading = true;

            cmbPartner.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTermek.DropDownStyle = ComboBoxStyle.DropDownList;
            txtEgysegAr.ReadOnly = true;
            txtEgysegAr.TabStop = false;

            numMennyiseg.Minimum = 1;
            numMennyiseg.Maximum = 1000000;
            numMennyiseg.DecimalPlaces = 2;
            numMennyiseg.Value = 1;

            lblNetto.Text = "Kedv. egységár:";
            lblBrutto.Text = "Tétel érték (N/B):";

            // UI állapot beállítása a művelet típusától függően (Insert/Update)
            if (ModositandoId == -1)
            {
                lblFejlec.Text = "ÚJ TÉTEL RÖGZÍTÉSE";
            }
            else
            {
                lblFejlec.Text = "TÉTEL MÓDOSÍTÁSA";
            }
            try
            {
                // Partnerek betöltése az SQL-ből.
                // Az ID-t elrejtjük a háttérbe, a NEV-et megmutatjuk.
                DataTable partnerek = DbHelper.GetDataTable("SELECT ID, Nev FROM Partnerek");
                cmbPartner.DataSource = partnerek;
                cmbPartner.DisplayMember = "Nev";
                cmbPartner.ValueMember = "ID";

                // Termékek betöltése
                // Termékek betöltése az árakkal együtt a későbbi kalkulációhoz
                DataTable termekek = DbHelper.GetDataTable("SELECT ID, Cikkszam, Megnevezes, AfaKulcs, EladasiEgysegarNetto FROM Termekek");
                cmbTermek.DataSource = termekek;
                cmbTermek.DisplayMember = "Megnevezes";
                cmbTermek.ValueMember = "ID";

                // Új tétel esetén inicializáljuk a partner-függő mezőket
                if (ModositandoId == -1 && cmbPartner.Items.Count > 0)
                {
                    cmbPartner_SelectedIndexChanged(null, null);
                }

                // Módosítás esetén az eredeti adatok visszatöltése
                if (ModositandoId != -1)
                {
                    DataTable dt = DbHelper.GetDataTable(
                        "SELECT ID, PartnerID, TermekID, Mennyiseg, Engedmeny, Megjegyzes FROM Tetelek WHERE ID = @ID",
                        new[] { new SqlParameter("@ID", ModositandoId) });

                    if (dt.Rows.Count > 0)
                    {
                        DataRow r = dt.Rows[0];
                        cmbPartner.SelectedValue = r["PartnerID"];
                        cmbTermek.SelectedValue = r["TermekID"];
                        numMennyiseg.Value = Convert.ToDecimal(r["Mennyiseg"]);
                        txtEngedmeny.Text = r["Engedmeny"].ToString();
                        txtMegjegyzes.Text = r["Megjegyzes"].ToString();

                        // Üzleti szabály: módosításkor a Partner és Termék fix, nem változtatható meg
                        cmbPartner.Enabled = false;
                        cmbTermek.Enabled = false;
                    }
                }

                Szamolas();
                _isLoading = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba az adatok betöltésekor: " + ex.Message);
            }
        }

        /// <summary>
        /// Dinamikus árkalkulátor. Minden mezőváltozáskor újraszámolja a nettó és bruttó értékeket,
        /// figyelembe véve a partner-specifikus engedményeket.
        /// </summary>
        private void Szamolas()
        {
            if (_isLoading)
            {
                return;
            }

            // A kiválasztott termék adatainak elérése
            DataRowView termek = cmbTermek.SelectedItem as DataRowView;

            // Figyelem: Itt az 'EladasiEgysegarNetto' oszlopnevet kell használni!
            decimal egysegAr = termek != null ? Convert.ToDecimal(termek["EladasiEgysegarNetto"]) : 0;
            decimal afaKulcs = termek != null ? Convert.ToDecimal(termek["AfaKulcs"]) : 0;

            decimal mennyiseg = (decimal)numMennyiseg.Value;

            // Engedmény kezelése
            decimal engedmenySzazalek = ParseDecimal(txtEngedmeny.Text);

            if (engedmenySzazalek < 0) engedmenySzazalek = 0;
            if (engedmenySzazalek > 100) engedmenySzazalek = 100;

            // Számítások
            decimal nettoEgysegAr = egysegAr * (1 - (engedmenySzazalek / 100));
            decimal osszesNetto = nettoEgysegAr * mennyiseg;
            decimal osszesBrutto = osszesNetto * (1 + (afaKulcs / 100m));

            // Megjelenítés a TextBoxban és Labeleken
            txtEgysegAr.Text = egysegAr.ToString("N2");
            lblNettoErtek.Text = nettoEgysegAr.ToString("N2") + " Ft";
            lblBruttoErtek.Text = $"{osszesNetto:N2} Ft / {osszesBrutto:N2} Ft";
        }

        private void numMennyiseg_ValueChanged(object sender, EventArgs e)
        {
            Szamolas();
        }

        private void txtEngedmeny_TextChanged(object sender, EventArgs e)
        {
            Szamolas();
        }

        private void cmbTermek_SelectedIndexChanged(object sender, EventArgs e)
        {
            Szamolas();
        }

        private void btnMentes_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidalasMentesehez(out decimal engedmeny))
                {
                    return;
                }

                DataRowView termek = cmbTermek.SelectedItem as DataRowView;
                decimal egysegAr = termek != null ? Convert.ToDecimal(termek["EladasiEgysegarNetto"]) : 0;

                // Paraméterek összeállítása
                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(new SqlParameter("@PartnerID", (int)cmbPartner.SelectedValue));
                p.Add(new SqlParameter("@TermekID", (int)cmbTermek.SelectedValue));
                p.Add(new SqlParameter("@Mennyiseg", numMennyiseg.Value));
                p.Add(new SqlParameter("@Egysegar", egysegAr));
                p.Add(new SqlParameter("@Engedmeny", engedmeny));

                p.Add(new SqlParameter("@Megjegyzes", txtMegjegyzes.Text ?? ""));

                string sql;
                if (ModositandoId == -1)
                {
                    // INSERT - A változók helyett csak a @neveket használjuk
                    sql = @"INSERT INTO Tetelek (PartnerID, TermekID, Mennyiseg, Egysegar, Engedmeny, Megjegyzes) 
                    VALUES (@PartnerID, @TermekID, @Mennyiseg, @Egysegar, @Engedmeny, @Megjegyzes)";
                }
                else
                {
                    // UPDATE
                    sql = @"UPDATE Tetelek SET 
                    Mennyiseg = @Mennyiseg, 
                    Engedmeny = @Engedmeny, 
                    Megjegyzes = @Megjegyzes 
                    WHERE ID = @ID";
                    p.Add(new SqlParameter("@ID", ModositandoId));
                }

                // Végrehajtás a listává konvertált paraméterekkel
                DbHelper.ExecuteNonQuery(sql, p.ToArray());

                MessageBox.Show("A mentés sikeres!", "Siker", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a mentés során: " + ex.Message);
            }
        }

        private bool ValidalasMentesehez(out decimal engedmeny)
        {
            engedmeny = 0;

            if (cmbPartner.SelectedValue == null)
            {
                MessageBox.Show("Kérlek válassz partnert.", "Hiányzó adat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbTermek.SelectedValue == null)
            {
                MessageBox.Show("Kérlek válassz terméket.", "Hiányzó adat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (numMennyiseg.Value <= 0)
            {
                MessageBox.Show("A mennyiségnek nagyobbnak kell lennie, mint 0.", "Érvénytelen adat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!TryParseDecimal(txtEngedmeny.Text, out engedmeny))
            {
                MessageBox.Show("Az engedmény csak szám lehet.", "Érvénytelen adat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (engedmeny < 0 || engedmeny > 100)
            {
                MessageBox.Show("Az engedmény 0 és 100 közé eshet.", "Érvénytelen adat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private decimal ParseDecimal(string value)
        {
            return TryParseDecimal(value, out decimal result) ? result : 0m;
        }

        private bool TryParseDecimal(string value, out decimal result)
        {
            if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out result))
            {
                return true;
            }

            if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out result))
            {
                return true;
            }

            return false;
        }

        private void cmbPartner_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading)
            {
                return;
            }

            // Fontos a null-check, hogy ne szálljon el a program betöltéskor
            if (cmbPartner.SelectedValue != null && int.TryParse(cmbPartner.SelectedValue.ToString(), out int pID))
            {
                DataTable dt = DbHelper.GetDataTable(
                    "SELECT Iranyitoszam, Telepules, Utca, Hazszam, Engedmeny FROM Partnerek WHERE ID = @ID",
                    new[] { new SqlParameter("@ID", pID) });

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];

                    lblPartnerCim.Text = $"{r["Iranyitoszam"]} {r["Telepules"]}, {r["Utca"]} {r["Hazszam"]}";

                    txtEngedmeny.Text = r["Engedmeny"].ToString();

                    Szamolas();
                }
            }
        }

        private void lblClose_MouseEnter(object sender, EventArgs e)
        {
            lblClose.ForeColor = Color.Red;
        }
        private void lblClose_MouseLeave(object sender, EventArgs e)
        {
            lblClose.ForeColor = Color.FromArgb(150, 150, 150);
        }
        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // --- ABLAK MOZGATÁSA (WinAPI hívások) ---
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private void Mozgatas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, 0xA1, 0x2, 0);
            }
        }

        private void pnlValasztok_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
