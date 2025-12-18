using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLySinhVien
{
    public partial class Form1 : Form
    {
        Model1 db = new Model1();

        public Form1()
        {
            InitializeComponent();
        }

        // ================= FORM LOAD =================
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadKhoaVaoComboBox();
            LoadDanhSachSinhVien();
        }

        // Designer gọi nhầm
        private void Form1_Load_1(object sender, EventArgs e)
        {
            Form1_Load(sender, e);
        }

        // ================= LOAD KHOA =================
        private void LoadKhoaVaoComboBox()
        {
            cboKhoa.DataSource = db.Faculties.ToList();
            cboKhoa.DisplayMember = "FacultyName";
            cboKhoa.ValueMember = "FacultyID";
        }

        // ================= LOAD SINH VIÊN =================
        private void LoadDanhSachSinhVien()
        {
            dgvStudent.DataSource = db.Students
                .Select(s => new
                {
                    MaSV = s.StudentID,
                    HoTen = s.FullName,
                    DiemTB = s.AverageScore,
                    TenKhoa = s.Faculty.FacultyName
                })
                .ToList();
        }

        // ================= THÊM =================
        private void btnThem_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            if (maSV == "" || txtHoTen.Text == "" || txtDiemTB.Text == "")
            {
                MessageBox.Show("Nhập đầy đủ thông tin!");
                return;
            }

            if (db.Students.Any(s => s.StudentID == maSV))
            {
                MessageBox.Show("Mã sinh viên đã tồn tại!");
                return;
            }

            if (!double.TryParse(txtDiemTB.Text, out double diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải từ 0 đến 10");
                return;
            }

            Student sv = new Student
            {
                StudentID = maSV,
                FullName = txtHoTen.Text.Trim(),
                AverageScore = diem,
                FacultyID = (int)cboKhoa.SelectedValue
            };

            db.Students.Add(sv);
            db.SaveChanges();
            LoadDanhSachSinhVien();

            MessageBox.Show("Thêm thành công");
        }

        // ================= SỬA =================
        private void btnSua_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();

            var sv = db.Students.FirstOrDefault(s => s.StudentID == maSV);
            if (sv == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên");
                return;
            }

            if (!double.TryParse(txtDiemTB.Text, out double diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm không hợp lệ");
                return;
            }

            sv.FullName = txtHoTen.Text.Trim();
            sv.AverageScore = diem;
            sv.FacultyID = (int)cboKhoa.SelectedValue;

            db.SaveChanges();
            LoadDanhSachSinhVien();
            MessageBox.Show("Cập nhật thành công");
        }

        // ================= XÓA =================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();

            var sv = db.Students.FirstOrDefault(s => s.StudentID == maSV);
            if (sv == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên");
                return;
            }

            if (MessageBox.Show("Xóa sinh viên này?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                db.Students.Remove(sv);
                db.SaveChanges();
                LoadDanhSachSinhVien();
                MessageBox.Show("Xóa thành công");
            }
        }

        // ================= CLICK GRID =================
        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudent.Rows[e.RowIndex];
                txtMaSV.Text = row.Cells["MaSV"].Value.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                txtDiemTB.Text = row.Cells["DiemTB"].Value.ToString();
                cboKhoa.Text = row.Cells["TenKhoa"].Value.ToString();
            }
        }

        // ================= EVENT RỖNG =================
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }

        private void txtMaSV_TextChanged(object sender, EventArgs e) { }
        private void txtHoTen_TextChanged(object sender, EventArgs e) { }
        private void txtDiemTB_TextChanged(object sender, EventArgs e) { }
        private void cboKhoa_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}
