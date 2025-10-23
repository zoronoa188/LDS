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
    public partial class Form1 : Form
    {
        string connectionString = "Data Source=PC637\\SQLEXPRESS;Initial Catalog=RestaurantManagement;Integrated Security=True";
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            string sql = "INSERT INTO Category(Name, Type) VALUES(@Name, @Type)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@Type", int.Parse(txtType.Text));

            conn.Open();
            int num = cmd.ExecuteNonQuery();
            conn.Close();

            if (num > 0)
                MessageBox.Show("Thêm dữ liệu thành công!");
            else
                MessageBox.Show("Thêm thất bại!");
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT * FROM Category";
                SqlCommand cmd = new SqlCommand(sql, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    DisplayCategory(reader);
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
                }
            }
        }
        private void DisplayCategory(SqlDataReader reader)
        {
            lvCategory.Items.Clear();
            while (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader["ID"].ToString());
                item.SubItems.Add(reader["Name"].ToString());
                item.SubItems.Add(reader["Type"].ToString());
                lvCategory.Items.Add(item);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            string sql = "UPDATE Category SET Name=@Name, Type=@Type WHERE ID=@ID";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@Type", txtType.Text);
            cmd.Parameters.AddWithValue("@ID", int.Parse(txtID.Text));

            conn.Open();
            int num = cmd.ExecuteNonQuery();
            conn.Close();

            if (num > 0)
                MessageBox.Show("Cập nhật thành công!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            string sql = "DELETE FROM Category WHERE ID=@ID";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ID", int.Parse(txtID.Text));

            conn.Open();
            int num = cmd.ExecuteNonQuery();
            conn.Close();

            if (num > 0)
                MessageBox.Show("Xóa thành công!");
        }

        private void lvCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvCategory.SelectedItems.Count > 0)
            {
                ListViewItem item = lvCategory.SelectedItems[0];
                txtID.Text = item.SubItems[0].Text;
                txtName.Text = item.SubItems[1].Text;
                txtType.Text = item.SubItems[2].Text;
            }
        }

        private void tsmViewFood_Click(object sender, EventArgs e)
        {
            if (lvCategory.SelectedItems.Count > 0)
            {
                int categoryID = int.Parse(lvCategory.SelectedItems[0].SubItems[0].Text);
                FoodForm f = new FoodForm(categoryID);
                f.ShowDialog();
            }
        }
    }
}
