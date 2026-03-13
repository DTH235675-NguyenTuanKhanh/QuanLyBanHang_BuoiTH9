using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using QuanLyBanHang.Data;
using DisplayMode = Microsoft.Reporting.WinForms.DisplayMode;
namespace QuanLyBanHang.Reports

{
    public partial class frmThongKeDoanhThu : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        QLBHDataSet.DanhSachDoanhThuDataTable danhSachDoanhThuDataTable = new QLBHDataSet.DanhSachDoanhThuDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net9.0-windows", "Reports");
        public frmThongKeDoanhThu()
        {
            InitializeComponent();
        }

        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            var danhSachDoanhThu = context.HoaDonChiTiet.Select(r => new DanhSachHoaDon_ChiTiet
            {
                ID = r.HoaDonID,
                TenSanPham = r.SanPham.TenSanPham,
                SoLuongBan = r.SoLuongBan,
                DonGiaBan = r.DonGiaBan,
                ThanhTien = r.SoLuongBan * r.DonGiaBan
            }).ToList();
            danhSachDoanhThuDataTable.Clear();
            foreach (var row in danhSachDoanhThu)
            {
                danhSachDoanhThuDataTable.AddDanhSachDoanhThuRow(row.ID,
                row.TenSanPham,
                row.SoLuongBan,
                row.DonGiaBan,
                row.ThanhTien);
            }
            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "DanhSachDoanhThu";
            reportDataSource.Value = danhSachDoanhThuDataTable;
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(reportDataSource);
            reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeDoanhThu.rdlc");
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;
            reportViewer.RefreshReport();
        }
    }
}
