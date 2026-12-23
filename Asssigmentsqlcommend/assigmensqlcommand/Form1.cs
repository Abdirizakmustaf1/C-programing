
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace assigmensqlcommand
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=DESKTOP-L6U02BM;Initial Catalog=SchoolDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

        public Form1()
        {
            InitializeComponent();
        }

        // FORM LOAD
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // READ DATA
        private void btnreadd_Click(object sender, EventArgs e)
        {
            LoadData();
        }

      
        private void LoadData()
        {
            try
            {
                string query = "SELECT * FROM Student";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

      
        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"INSERT INTO Student
                (StudentID, StudentName, Age, Gender, Phone)
                VALUES (@ID, @Name, @Age, @Gender, @Phone)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", int.Parse(txtid.Text));
                    cmd.Parameters.AddWithValue("@Name", txtname.Text);
                    cmd.Parameters.AddWithValue("@Age", int.Parse(txtage.Text));
                    cmd.Parameters.AddWithValue("@Gender", txtgender.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtphone.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                MessageBox.Show("Student Added Successfully!");

                LoadData();
                ClearData();
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                MessageBox.Show(ex.Message);
            }
        }

      
        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"UPDATE Student SET
                StudentName=@Name,
                Age=@Age,
                Gender=@Gender,
                Phone=@Phone
                WHERE StudentID=@ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", int.Parse(txtid.Text));
                    cmd.Parameters.AddWithValue("@Name", txtname.Text);
                    cmd.Parameters.AddWithValue("@Age", int.Parse(txtage.Text));
                    cmd.Parameters.AddWithValue("@Gender", txtgender.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtphone.Text);

                    con.Open();

                    int result = cmd.ExecuteNonQuery();

                    con.Close();

                    if (result > 0)
                        MessageBox.Show("Student Updated Successfully!");
                    else
                        MessageBox.Show("Student Not Found!");
                }

                LoadData();
                ClearData();
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                MessageBox.Show(ex.Message);
            }
        }

      
        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete this student?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.No)
                    return;

                string query =
                    "DELETE FROM Student WHERE StudentID=@ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", int.Parse(txtid.Text));

                    con.Open();

                    int result = cmd.ExecuteNonQuery();

                    con.Close();

                    if (result > 0)
                        MessageBox.Show("Student Deleted Successfully!");
                    else
                        MessageBox.Show("Student Not Found!");
                }

                LoadData();
                ClearData();
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                MessageBox.Show(ex.Message);
            }
        }

      
        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearData();
        }

        private void ClearData()
        {
            txtid.Clear();
            txtname.Clear();
            txtage.Clear();
            txtgender.Clear();
            txtphone.Clear();

            txtid.Focus();
        }

       
        private void dataGridView1_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtid.Text = row.Cells["StudentID"].Value.ToString();
                txtname.Text = row.Cells["StudentName"].Value.ToString();
                txtage.Text = row.Cells["Age"].Value.ToString();
                txtgender.Text = row.Cells["Gender"].Value.ToString();
                txtphone.Text = row.Cells["Phone"].Value.ToString();
            }
        }
    }
}
