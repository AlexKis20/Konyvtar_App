
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MySqlConnector;
using System.Data;

namespace Konyvtar_App
{
    
    public partial class MainWindow : Window
    {
        string connString = "server=localhost;user=root;password =;database=konyvtar_db;";
        public MainWindow()
        {
            InitializeComponent();
            Betoltes();
        }

        private void Betoltes()
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT * FROM konyvek";

                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgKonyvek.ItemsSource = dt.DefaultView;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hiba az adatbetöltés során!");
                }
            }
        }

        private void btn_hozzaadas_Click(object sender, RoutedEventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string sql = "INSERT INTO konyvek (cim, szerzo, ev, mufaj) VALUES (@c, @s, @k, @m)";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@c", txtCim.Text);
                cmd.Parameters.AddWithValue("@s", txtSzerzo.Text);
                cmd.Parameters.AddWithValue("@k", txtKiadaseve.Text);
                cmd.Parameters.AddWithValue("@m", cxtMufaj.Text);
                cmd.ExecuteNonQuery();
            }
            Betoltes();
        }

        private void btn_Modosit_Click(object sender, RoutedEventArgs e)
        {
            if (dgKonyvek.SelectedItem == null) return;
            DataRowView drv = (DataRowView)dgKonyvek.SelectedItem;


            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string sql = "UPDATE konyvek SET cim=@c, szerzo=@s, ev=@k, mufaj=@m WHERE id=@id";


                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@c", txtCim.Text);
                cmd.Parameters.AddWithValue("@s", txtSzerzo.Text);
                cmd.Parameters.AddWithValue("@k", txtKiadaseve.Text);
                cmd.Parameters.AddWithValue("@m", cxtMufaj.Text);
                cmd.Parameters.AddWithValue("@id", drv["id"]);
                cmd.ExecuteNonQuery();
            }
            Betoltes();
        }

        private void btn_Torles_Click(object sender, RoutedEventArgs e)
        {
            if (dgKonyvek.SelectedItem == null) return;
            DataRowView drv = (DataRowView)dgKonyvek.SelectedItem;


            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string sql = "DELETE FROM konyvek WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", drv["id"]);
                cmd.ExecuteNonQuery();
            }
            Betoltes();
        }
    }
}
