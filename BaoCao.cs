using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using BUS;

namespace GUI
{
    public partial class BaoCao : Form
    {
        public BaoCao()
        {
            InitializeComponent();
        }

        // 1. Hàm nạp dữ liệu Đảng viên (Dùng cho nút Bệnh nhân cũ)
        private void btnBaoCaoDangVien_Click(object sender, EventArgs e)
        {
            try
            {
                lblTieuDe.Text = "DANH SÁCH TẤT CẢ ĐẢNG VIÊN";
                dgvBaoCao.DataSource = DangVien_BUS.LayDangVien();

                // Chỉnh tiêu đề cột cho đẹp
                if (dgvBaoCao.Columns["MaDangVien"] != null)
                    dgvBaoCao.Columns["MaDangVien"].HeaderText = "Mã Đảng Viên";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi báo cáo Đảng viên: " + ex.Message);
            }
        }

        // 2. Hàm nạp dữ liệu Khen thưởng (Dùng cho nút Thuốc cũ)
        private void btnBaoCaoKhenThuong_Click(object sender, EventArgs e)
        {
            try
            {
                lblTieuDe.Text = "DANH SÁCH KHEN THƯỞNG ĐẢNG VIÊN";
                dgvBaoCao.DataSource = KhenThuong_BUS.LayKhenThuong();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi báo cáo Khen thưởng: " + ex.Message);
            }
        }

        // 3. Hàm nạp dữ liệu Thu Đảng phí (Dùng cho nút Doanh thu cũ)
        private void btnBaoCaoDangPhi_Click(object sender, EventArgs e)
        {
            try
            {
                lblTieuDe.Text = "DANH SÁCH THU ĐẢNG PHÍ";
                // Nếu Hào đã làm xong SoThuDangPhi_BUS thì mở comment dòng dưới
                // dgvBaoCao.DataSource = SoThuDangPhi_BUS.LayDanhSachThuPhi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi báo cáo Đảng phí: " + ex.Message);
            }
        }

        // 4. Nút quay lại Menu chính
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        // 3. Hàm nạp danh sách Cán bộ
        private void btnBaoCaoCanBo_Click(object sender, EventArgs e)
        {
            try
            {
                lblTieuDe.Text = "DANH SÁCH CÁN BỘ QUẢN LÝ";
                dgvBaoCao.DataSource = QuanLyCanBo_BUS.LayCanBo();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void BaoCao_Load(object sender, EventArgs e)
        {

        }
    }
}