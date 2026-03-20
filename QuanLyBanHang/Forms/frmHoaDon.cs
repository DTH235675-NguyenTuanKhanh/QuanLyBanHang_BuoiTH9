using ClosedXML.Excel;
using QuanLyBanHang.Data;
using QuanLyBanHang.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanHang.Forms
{
    public partial class frmHoaDon : Form
    {
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        int id; // Lấy mã hóa đơn (dùng cho Sửa và Xóa)
        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {

        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDonChiTiet chiTiet = new frmHoaDonChiTiet())
            {
                chiTiet.ShowDialog();
            }
            Close();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;
            List<DanhSachHoaDon> hd = new List<DanhSachHoaDon>();
            hd = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = (int)r.ID,
                NhanVienID = (int)r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,
                KhachHangID = (int)r.KhachHangID,
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                GhiChuHoaDon = r.GhiChuHoaDon,
                // Tính tổng tiền an toàn hơn
                TongTienHoaDon = r.HoaDonChiTiet != null ? r.HoaDonChiTiet.Sum(ct => ct.SoLuongBan * ct.SanPham.DonGia) : 0,
                XemChiTiet = "Xem chi tiết"
            }).ToList();
            dataGridView.DataSource = hd;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem có dòng nào đang được chọn không
            if (dataGridView.CurrentRow != null)
            {
                // 2. Lấy giá trị ID (nên dùng TryParse hoặc kiểm tra Value != null)
                var cellValue = dataGridView.CurrentRow.Cells["colID"].Value;

                if (cellValue != null)
                {
                    id = Convert.ToInt32(cellValue.ToString());

                    using (frmHoaDonChiTiet chiTiet = new frmHoaDonChiTiet())
                    {
                        chiTiet.ShowDialog();
                    }
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["colID"].Value.ToString());
                HoaDon hd = context.HoaDon.Find(id);
                if (hd != null)
                {
                    context.HoaDon.Remove(hd);
                }
                context.SaveChanges();
                frmHoaDon_Load(sender, e);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // Hiển thị hộp thoại nhập ID
            string input = Microsoft.VisualBasic.Interaction.InputBox("Nhập mã ID hóa đơn cần tìm:", "Tìm kiếm theo ID", "");

            if (!string.IsNullOrEmpty(input))
            {
                // Kiểm tra xem người dùng có nhập đúng định dạng số không
                if (int.TryParse(input, out int id))
                {
                    DataTable dt = (DataTable)dataGridView.DataSource;
                    if (dt != null)
                    {
                        // Lọc chính xác theo cột ID
                        dt.DefaultView.RowFilter = string.Format("colID = {0}", id);

                        // Thông báo nếu không thấy
                        if (dataGridView.Rows.Count == 0)
                        {
                            MessageBox.Show("Không tìm thấy hóa đơn có ID: " + id, "Thông báo");
                            dt.DefaultView.RowFilter = ""; // Hiển thị lại toàn bộ danh sách
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chỉ nhập số (ID là số nguyên)!", "Lỗi nhập liệu");
                }
            }
            else
            {
                // Nếu nhấn Cancel hoặc để trống thì hiện lại tất cả
                if (dataGridView.DataSource is BindingSource bs)
                {
                    bs.RemoveFilter();
                }
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất danh sách hóa đơn ra Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "DanhSachHoaDon_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    // Định nghĩa các cột hiển thị trong file Excel
                    table.Columns.Add("ID Hóa Đơn", typeof(int));
                    table.Columns.Add("Ngày Lập", typeof(DateTime));
                    table.Columns.Add("Khách Hàng", typeof(string));
                    table.Columns.Add("Nhân Viên Lập", typeof(string));
                    table.Columns.Add("Tổng Tiền", typeof(decimal));

                    // Lấy dữ liệu từ Context kèm theo thông tin Khách hàng và Nhân viên
                    var danhSachHoaDon = context.HoaDon.Select(hd => new
                    {
                        hd.ID,
                        hd.NgayLap,
                        TenKhachHang = hd.KhachHang.HoVaTen,
                        TenNhanVien = hd.NhanVien.HoVaTen,
                        hd.TongTien
                    }).ToList();

                    foreach (var hd in danhSachHoaDon)
                    {
                        table.Rows.Add(
                            hd.ID,
                            hd.NgayLap,
                            hd.TenKhachHang,
                            hd.TenNhanVien,
                            hd.TongTien
                        );
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "DanhSachHoaDon");

                        // Định dạng cột Ngày Lập
                        sheet.Column(2).Style.DateFormat.Format = "dd/MM/yyyy";
                        // Định dạng cột Tổng Tiền (phân cách hàng nghìn)
                        sheet.Column(5).Style.NumberFormat.Format = "#,##0";

                        sheet.Columns().AdjustToContents(); // Tự động căn chỉnh độ rộng
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Xuất danh sách hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Chọn file Excel Hóa đơn";
            openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        // Bỏ qua dòng tiêu đề, bắt đầu từ dòng 2
                        var rows = worksheet.RowsUsed().Skip(1);

                        int count = 0;
                        foreach (var row in rows)
                        {
                            HoaDon hd = new HoaDon();

                            // 1. Đọc Ngày lập (Cột 1)
                            if (DateTime.TryParse(row.Cell(1).Value.ToString(), out DateTime ngayLap))
                            {
                                hd.NgayLap = ngayLap;
                            }
                            else
                            {
                                hd.NgayLap = DateTime.Now;
                            }

                            // 2. Tìm ID Khách hàng theo tên (Cột 2)
                            string tenKH = row.Cell(2).Value.ToString();
                            var kh = context.KhachHang.FirstOrDefault(k => k.HoVaTen == tenKH);
                            if (kh != null) hd.KhachHangID = kh.ID;

                            // 3. Tìm ID Nhân viên theo tên (Cột 3)
                            string tenNV = row.Cell(3).Value.ToString();
                            var nv = context.NhanVien.FirstOrDefault(n => n.HoVaTen == tenNV);
                            if (nv != null) hd.NhanVienID = nv.Id;

                            // 4. Đọc Tổng tiền (Cột 4)
                            hd.TongTien = decimal.Parse(row.Cell(4).Value.ToString());

                            context.HoaDon.Add(hd);
                            count++;
                        }

                        context.SaveChanges();
                        MessageBox.Show($"Đã nhập thành công {count} hóa đơn.", "Thành công");

                        // Gọi lại hàm Load để cập nhật DataGridView
                        frmHoaDon_Load(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi nhập file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            using (frmInHoaDon inHoaDon = new frmInHoaDon(id))
            {
                inHoaDon.ShowDialog();
            }
        }

        private void btnInHoaDon_Click_1(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["colID"].Value.ToString());
            using (frmInHoaDon inHoaDon = new frmInHoaDon(id))
            {
                inHoaDon.ShowDialog();
            }
        }
    }
}
