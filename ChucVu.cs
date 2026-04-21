using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class ChucVu : Form
    {
        public ChucVu()
        {
            InitializeComponent();
        }

        private void ChucVu_Load(object sender, EventArgs e)
        {
            List<ChucVu_DTO> lstcv = ChucVu_BUS.LayChucVu();
            dtvChucVu.DataSource = lstcv;
            dtvChucVu.Columns["Ma_chuc_vu1"].HeaderText = "Mã chức vụ";
            dtvChucVu.Columns["Ten_chuc_vu1"].HeaderText = "Tên chức vụ";

        }

        private void dtvChucVu_Click(object sender, EventArgs e)
        {
            if (dtvChucVu.SelectedRows.Count > 0)
            {
                DataGridViewRow dr = dtvChucVu.SelectedRows[0];
                txtMaChucVu.Text = dr.Cells["Ma_chuc_vu1"].Value.ToString();
                txtTenChucVu.Text = dr.Cells["Ten_chuc_vu1"].Value.ToString();
            }

        }
    }
}
