using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Lab05.BUS;
using Lab05.DAL.Entities;

namespace Lab05.GUI
{
    public partial class Form2 : Form
    {
        private StudentService studentService = new StudentService();
        private FacultyService facultyService = new FacultyService();
        private MajorService majorService = new MajorService();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadFaculties();
            if (cmbKhoa.Items.Count > 0)
            {
                cmbKhoa_SelectedIndexChanged(null, null); // Gọi thủ công để load chuyên ngành lần đầu
            }
        }

        private void LoadFaculties()
        {
            try
            {
                var faculties = facultyService.GetAll();
                cmbKhoa.DataSource = faculties;
                cmbKhoa.DisplayMember = "FacultyName";
                cmbKhoa.ValueMember = "FacultyID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load khoa: " + ex.Message);
            }
        }

        private void cmbKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Kiểm tra SelectedValue có phải là kiểu int không (tránh lỗi khi đang binding)
            if (cmbKhoa.SelectedValue is int facultyId)
            {
                var majors = majorService.GetByFacultyId(facultyId);

                cmbChuyenNganh.DataSource = null; // Xóa cũ
                cmbChuyenNganh.DataSource = majors;
                cmbChuyenNganh.DisplayMember = "Name";
                cmbChuyenNganh.ValueMember = "MajorID";

                LoadStudentsWithoutMajor(facultyId);
            }
        }

        private void LoadStudentsWithoutMajor(int facultyId)
        {
            try
            {
                var students = studentService.GetAll()
                    .Where(s => s.FacultyID == facultyId && s.MajorID == null)
                    .ToList();
                
                dgvStudents.Rows.Clear();
                
                foreach (var student in students)
                {
                    dgvStudents.Rows.Add(
                        student.StudentID,
                        student.FullName,
                        cmbKhoa.Text,
                        student.AverageScore
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load sinh viên: " + ex.Message);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0 && cmbChuyenNganh.SelectedValue != null)
            {
                try
                {
                    string studentId = dgvStudents.SelectedRows[0].Cells["colMSSV"].Value.ToString();
                    int majorId = (int)cmbChuyenNganh.SelectedValue;
                    int facultyId = (int)cmbKhoa.SelectedValue;
                    
                    var student = studentService.FindById(studentId);
                    if (student != null)
                    {
                        student.MajorID = majorId;
                        studentService.InsertUpdate(student);
                        
                        MessageBox.Show("Đăng ký chuyên ngành thành công!");
                        LoadStudentsWithoutMajor(facultyId);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi đăng ký: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sinh viên và chuyên ngành!");
            }
        }
    }
}