using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Lab05.BUS;
using Lab05.DAL.Entities;

namespace Lab05.GUI
{
    public partial class Form1 : Form
    {
        private StudentService studentService = new StudentService();
        private FacultyService facultyService = new FacultyService();
        private string selectedImagePath = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFaculties();
            LoadStudents();
            
            // Đăng ký sự kiện cho checkbox
            chkChuaCoChuyenNganh.CheckedChanged += chkUnregisterMajor_CheckedChanged;
        }

        private void LoadFaculties()
        {
            try
            {
                var faculties = facultyService.GetAll();
                cmbKhoa.DataSource = faculties;
                cmbKhoa.DisplayMember = "FacultyName";
                cmbKhoa.ValueMember = "FacultyID";
                
                // Set default selection
                if (faculties.Count > 0)
                {
                    cmbKhoa.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối database: " + ex.Message);
                // Tạo dữ liệu mặc định nếu không kết nối được
                var defaultFaculties = new List<Faculty>
                {
                    new Faculty { FacultyID = 1, FacultyName = "Công nghệ thông tin" },
                    new Faculty { FacultyID = 2, FacultyName = "Kinh tế" }
                };
                cmbKhoa.DataSource = defaultFaculties;
                cmbKhoa.DisplayMember = "FacultyName";
                cmbKhoa.ValueMember = "FacultyID";
            }
        }

        private void LoadStudents()
        {
            try
            {
                // Lấy danh sách sinh viên từ CSDL
                var students = chkChuaCoChuyenNganh.Checked ? 
                    studentService.GetStudentsWithoutMajor() : 
                    studentService.GetAll();
                
                // Fill vào DataGridView
                dgvStudents.DataSource = students;
                
                // Cấu hình hiển thị cột
                if (dgvStudents.Columns.Count > 0)
                {
                    dgvStudents.Columns["StudentID"].HeaderText = "MSSV";
                    dgvStudents.Columns["FullName"].HeaderText = "Họ Tên";
                    dgvStudents.Columns["AverageScore"].HeaderText = "Điểm TB";
                    dgvStudents.Columns["MajorID"].HeaderText = "Mã ngành";
                    dgvStudents.Columns["FacultyID"].HeaderText = "Mã khoa";

                    // Ẩn các cột không cần thiết
                    if (dgvStudents.Columns["Avatar"] != null)
                        dgvStudents.Columns["Avatar"].Visible = false;
                    if (dgvStudents.Columns["Major"] != null)
                        dgvStudents.Columns["Major"].Visible = false;
                    if (dgvStudents.Columns["Faculty"] != null)
                        dgvStudents.Columns["Faculty"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = openFile.FileName;
                picAvatar.Image = Image.FromFile(selectedImagePath);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrEmpty(txtHoTen.Text))
                {
                    MessageBox.Show("Vui lòng nhập họ tên!");
                    return;
                }
                if (string.IsNullOrEmpty(txtDTB.Text) || !double.TryParse(txtDTB.Text, out double score))
                {
                    MessageBox.Show("Vui lòng nhập điểm trung bình hợp lệ!");
                    return;
                }

                string studentId;
                if (txtMSSV.Tag != null)
                {
                    studentId = txtMSSV.Tag.ToString();
                }
                else
                {
                    studentId = txtMSSV.Text;
                    if (string.IsNullOrEmpty(studentId))
                    {
                        MessageBox.Show("Vui lòng nhập MSSV hợp lệ!");
                        return;
                    }
                }

                var student = new Student
                {
                    StudentID = studentId,
                    FullName = txtHoTen.Text,
                    FacultyID = (int)cmbKhoa.SelectedValue,
                    MajorID = null, // Mặc định chưa có chuyên ngành
                    AverageScore = score
                };

                if (!string.IsNullOrEmpty(selectedImagePath))
                {
                    string imagesDir = Path.Combine(Application.StartupPath, "Images");
                    if (!Directory.Exists(imagesDir))
                        Directory.CreateDirectory(imagesDir);
                        
                    string fileName = student.StudentID + Path.GetExtension(selectedImagePath);
                    string destPath = Path.Combine(imagesDir, fileName);
                    File.Copy(selectedImagePath, destPath, true);
                }

                studentService.InsertUpdate(student);
                LoadStudents();
                ClearForm();
                MessageBox.Show("Thêm/cập nhật thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow != null)
            {
                if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    var student = (Student)dgvStudents.CurrentRow.DataBoundItem;
                    studentService.Delete(student.StudentID);
                    LoadStudents();
                    ClearForm();
                    MessageBox.Show("Xóa thành công!");
                }
            }
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvStudents.Rows[e.RowIndex].DataBoundItem != null)
            {
                try
                {
                    var student = (Student)dgvStudents.Rows[e.RowIndex].DataBoundItem;
                    txtMSSV.Text = student.StudentID;
                    txtMSSV.Tag = student.StudentID;
                    txtHoTen.Text = student.FullName;
                    
                    // Kiểm tra FacultyID trước khi set
                    if (student.FacultyID.HasValue && cmbKhoa.Items.Count > 0)
                    {
                        cmbKhoa.SelectedValue = student.FacultyID.Value;
                    }
                    
                    txtDTB.Text = student.AverageScore?.ToString() ?? "";

                    // Load avatar
                    string imagePath = Path.Combine(Application.StartupPath, "Images", student.StudentID + ".png");
                    if (File.Exists(imagePath))
                    {
                        picAvatar.Image = Image.FromFile(imagePath);
                    }
                    else
                    {
                        picAvatar.Image = null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi load thông tin sinh viên: " + ex.Message);
                }
            }
        }

        private void chkChuaCoChuyenNganh_CheckedChanged(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void chkUnregisterMajor_CheckedChanged(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void ClearForm()
        {
            txtMSSV.Text = "";
            txtMSSV.Tag = null;
            txtHoTen.Text = "";
            txtDTB.Text = "";
            picAvatar.Image = null;
            selectedImagePath = "";
        }

        private void btnOpenForm2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void gbQLSV_Enter(object sender, EventArgs e)
        {

        }
    }
}
