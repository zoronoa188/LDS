using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2312735_LuongDucSang_Lab4
{
    public partial class FoodForm : Form
    {

        string connectionString =
    @"Data Source=PC637\SQLEXPRESS;Initial Catalog=RestaurantManagement;Integrated Security=True";
        int categoryID;

        public FoodForm(int categoryId)
        {
            InitializeComponent();
            this.categoryID = categoryId;
        }

        private string GetCategoryName(int categoryId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT Name FROM Category WHERE ID = @ID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", categoryId);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result?.ToString() ?? "(Không xác định)";
            }
        }
        private void LoadFoodByCategory(int categoryId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT 
                        ID AS [Mã món], 
                        Name AS [Tên món], 
                        Unit AS [Đơn vị tính], 
                        FoodCategoryID AS [Mã nhóm], 
                        Price AS [Đơn giá], 
                        Notes AS [Ghi chú]
                       FROM Food
                       WHERE FoodCategoryID = @CategoryID";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@CategoryID", categoryId);

                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvFood.DataSource = table;
                dgvFood.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvFood.ReadOnly = true;
                dgvFood.AllowUserToAddRows = false;
                dgvFood.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
        }

        private void FoodForm_Load_1(object sender, EventArgs e)
        {
            this.Text = "Danh sách các món ăn thuộc nhóm: " + GetCategoryName(categoryID);
            LoadFoodByCategory(categoryID);
        }
    }
}
