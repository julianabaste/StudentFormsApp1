using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btbBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.png;*.gif;*.bmp;";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(ofd.FileName);
                }
            }
        }
        //from picture to sql
        private byte[] ImageToByteArray(Image image)
        {
            using (var ms = new MemoryStream())
            {
                image.Save(ms, image.RawFormat);
                return ms.ToArray();
            }
        }
        //from sql to picture
        private Image ByteArrayToImage(byte[] data)
        {
            using (var ms = new MemoryStream(data))
            {
                return Image.FromStream(ms);
            }

        }

        private void LoadData()
        {
            try
            {
                using (var context = new StudentContext())
                {
                    var data = context.Students
                        .Select(s => new
                        {
                            s.ID,
                            s.Name,
                            s.Age,
                            s.Email,
                            s.Photo,

                        }).ToList();
                    dgvStudent.DataSource = data;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error:" + ex.Message);
            }
        }

        private void btbAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new StudentContext())
                {
                    var student = new Student
                    {
                        Name = txtName.Text,
                        Age = int.Parse(txtAge.Text),
                        Email = txtEmail.Text,
                        Photo = pictureBox1.Image != null ? ImageToByteArray(pictureBox1.Image) : null,

                    };
                    context.Students.Add(student);
                    context.SaveChanges();
                      
                       
                }
                LoadData();
                MessageBox.Show("Student Added");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error: " + ex.Message);
            }
        }

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       
        private void btbSearch_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new StudentContext())
                {
                    var result = context.Students
                        .Where(s => s.Name.Contains (txtName.Text))
                        .ToList();
                    dgvStudent.DataSource = result;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error:" + ex.Message);
            }
        }

        private void btbView_Click_1(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btbDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvStudent.CurrentRow == null)
                {
                    MessageBox.Show("Please select a student to delete");
                    return;
                }
                int id = Convert.ToInt32(dgvStudent.CurrentRow.Cells[0].Value);
                string name = dgvStudent.CurrentRow.Cells[1].Value.ToString();

                //show confirmation dialog
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete the student '{name}'?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    using (var context = new StudentContext())
                    {
                        var student = context.Students.Find(id);
                        if (student != null)
                        {
                            context.Students.Remove(student);
                            context.SaveChanges();
                            MessageBox.Show("Student Deleted Succesfully.  ");

                        }

                    }
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error: " + ex.Message);
            }
        }

        private void btbUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(dgvStudent.CurrentRow.Cells[0].Value);
                using (var context = new StudentContext())
                {
                    var student = context.Students.Find(id);
                    if (student != null)
                    {
                        student.Name = txtName.Text;
                        student.Age = int.Parse(txtAge.Text);
                        student.Email = txtEmail.Text;
                        if (pictureBox1.Image != null)
                            student.Photo = ImageToByteArray(pictureBox1.Image);
                        context.SaveChanges();

                    }
                }
                LoadData();
                MessageBox.Show("Student Updated.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Selection error: " + ex.Message);
            }
        }


        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    txtName.Text = dgvStudent.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                    txtAge.Text = dgvStudent.Rows[e.RowIndex].Cells["Age"].Value.ToString();
                    txtEmail.Text = dgvStudent.Rows[e.RowIndex].Cells["Email"].Value.ToString();

                    var photoData = dgvStudent.Rows[e.RowIndex].Cells["Photo"].Value as byte[];
                    if (photoData != null)
                    {
                        pictureBox1.Image = ByteArrayToImage(photoData);
                    }
                    else
                    {
                        pictureBox1.Image = null;
                    }
               
            
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Selection error:" + ex.Message);
            }
        }
    }

}



