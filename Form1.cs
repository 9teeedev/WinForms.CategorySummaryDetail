using Microsoft.Data.SqlClient;
using System.Data;

namespace WinForms.CategorySummaryDetail
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            select_country();
            select_city();
        }
        private void select_country()
        {
            SqlConnection conn = connectDB.ConnectNorthwind();
            string sql_country = "SELECT DISTINCT Country from Customers Order By Country";
            SqlDataAdapter da = new SqlDataAdapter(sql_country, conn);
            DataTable dt = new DataTable();

            da.Fill(dt);

            cboCountry.DataSource = dt;
            cboCountry.DisplayMember = "Country";
            cboCountry.ValueMember = "Country";
            conn.Close();
        }
        private void select_city()
        {
            SqlConnection conn = connectDB.ConnectNorthwind();
            string sql_country = "SELECT DISTINCT City from Customers WHERE Country = '" + cboCountry.SelectedValue.ToString() + "'";
            SqlDataAdapter da = new SqlDataAdapter(sql_country, conn);
            DataTable dt = new DataTable();

            da.Fill(dt);

            cboCity.DataSource = dt;
            cboCity.DisplayMember = "City";
            cboCity.ValueMember = "City";
            conn.Close();
        }
        private void btnShow_Click(object sender, EventArgs e)
        {
            SqlConnection conn = connectDB.ConnectNorthwind();
            SqlCommand com = new SqlCommand();
            com.Connection = conn;
            com.CommandType = CommandType.StoredProcedure;
            com.CommandText = "sp_categorySale";
            com.Parameters.Add("@country", SqlDbType.VarChar).Value = cboCountry.SelectedValue.ToString();
            com.Parameters.Add("@city", SqlDbType.VarChar).Value = cboCity.SelectedValue.ToString();

            SqlDataAdapter da = new SqlDataAdapter(com);
            DataTable dt = new DataTable();

            da.Fill(dt);
            dgvCategorySale.DataSource = dt;
            conn.Close();
        }

        private void cboCountry_SelectedValueChanged(object sender, EventArgs e)
        {
            select_city();
        }

        private void dgvCategorySale_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SqlConnection conn = connectDB.ConnectNorthwind();
            SqlCommand com = new SqlCommand();
            com.Connection = conn;
            com.CommandType = CommandType.StoredProcedure;
            com.CommandText = "sp_categorySale_detail";
            com.Parameters.Add("@cID", SqlDbType.Int).Value = dgvCategorySale.Rows[e.RowIndex].Cells[0].Value.ToString() ?? string.Empty;
            com.Parameters.Add("@country", SqlDbType.VarChar).Value = cboCountry.SelectedValue.ToString();
            com.Parameters.Add("@city", SqlDbType.VarChar).Value = cboCity.SelectedValue.ToString();

            SqlDataAdapter da = new SqlDataAdapter(com);
            DataTable dt = new DataTable();

            da.Fill(dt);
            dgvCategorySaleDetail.DataSource = dt;
            conn.Close();
        }
    }
}
