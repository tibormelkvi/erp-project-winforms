using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using VectorCukraszda.Database;
using VectorCukraszda.Forms;

namespace VectorCukraszda
{
    /// <summary>
    /// Bejelentkező felület, amely dinamikusan építi fel a kapcsolati karakterláncot (ConnectionString).
    /// Kezeli az SQL Server hitelesítést és a keret nélküli ablak mozgatását.
    /// </summary>
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// A Windows üzenetszórásának felülbírálása (Overriding WndProc).
        /// Lehetővé teszi a Form mozgatását az ablak bármely pontján történő kattintással és vonszolással, 
        /// ami elengedhetetlen a FormBorderStyle = None stílusú ablakoknál.
        /// </summary>
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == 0x84)
            {
                m.Result = (IntPtr)0x2;
            }
        }
        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Fejlesztői alapértékek beállítása a tesztelés gyorsításához
            try
            {
                pbLogo.Image = Properties.Resources.logo;
            }
            catch
            {
                pbLogo.Image = null;
            }

            txtServer.Text = @"DESKTOP-8TKQRVS\SQLEXPRESS";
            txtDatabase.Text = "ERPProjectDb";
            txtUser.Text = "CukraszdaAdmin";
            txtPassword.Text = "AdminPassword123";
        }

        /// <summary>
        /// Kapcsolódási kísérlet az adatbázishoz a megadott hitelesítő adatokkal.
        /// </summary>
        private void btnConnect_Click(object sender, EventArgs e)
        {
            string server = txtServer.Text.Trim();
            string database = txtDatabase.Text.Trim();
            string user = txtUser.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(server) ||
                string.IsNullOrWhiteSpace(database) ||
                string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("A szerver, adatbázis, felhasználónév és jelszó megadása kötelező.", "Hiányzó adatok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Biztonságos kapcsolati szöveg összeállítása SQL Authentication használatával.
            // A TrustServerCertificate=True szükséges a modern SQL Server verziókhoz (SSL miatt).    
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
            {
                DataSource = server,
                InitialCatalog = database,
                UserID = user,
                Password = password,
                PersistSecurityInfo = false,
                TrustServerCertificate = true,
                ConnectTimeout = 10
            };

            string connectionString = builder.ConnectionString;

            // SqlConnection példányosítása 'using' blokkban, hogy az erőforrások (portok, memória) 
            // hiba esetén is automatikusan felszabaduljanak (Disposable pattern).
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    MessageBox.Show("Sikeres csatlakozás az ERP Project adatbázishoz!", "Siker", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // A globális DbHelper osztály felruházása az érvényes kapcsolati szöveggel
                    DbHelper.ConnectionString = connectionString;

                    // A főmenü/lista megjelenítése modális ablaként (ShowDialog)
                    this.Hide();

                    using (PartnerListaForm lista = new PartnerListaForm())
                    {
                        lista.ShowDialog();
                    }

                    // Miután a főablakot bezárták, az alkalmazás is leáll
                    this.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(BuildSqlErrorMessage(ex, server, database, user), "Kapcsolódási hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    // Részletes hibajelzés az esetleges hálózati vagy jogosultsági problémákról
                    MessageBox.Show("Kapcsolódási hiba: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string BuildSqlErrorMessage(SqlException ex, string server, string database, string user)
        {
            string hint;

            switch (ex.Number)
            {
                case 18456:
                    hint = "Hibás SQL felhasználónév/jelszó, vagy az SQL Server nincs Mixed Mode-ra állítva.";
                    break;
                case 4060:
                    hint = "A megadott adatbázis nem érhető el ezzel a felhasználóval, vagy nem létezik.";
                    break;
                case 53:
                case -1:
                    hint = "A szerver nem érhető el. Ellenőrizd a szervernevet és hogy fut-e az SQL Server szolgáltatás.";
                    break;
                case 26:
                    hint = "Az SQL példány nem található. Ellenőrizd a példánynevet (pl. GEPNEV\\SQLEXPRESS).";
                    break;
                case 258:
                    hint = "Kapcsolódási időtúllépés. Ellenőrizd a hálózatot/tűzfalat és az SQL Server elérhetőségét.";
                    break;
                default:
                    hint = "Ellenőrizd a szerver, adatbázis és SQL login adatokat.";
                    break;
            }

            return
                "Sikertelen csatlakozás.\n\n" +
                $"Szerver: {server}\nAdatbázis: {database}\nFelhasználó: {user}\n\n" +
                $"SQL hibakód: {ex.Number}\n" +
                $"Részlet: {ex.Message}\n\n" +
                $"Javaslat: {hint}";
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
            Application.Exit();
        }
    }
}
