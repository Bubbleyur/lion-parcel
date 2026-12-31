using System.Data;
using FastReport;
using FastReport.Export.PdfSimple;

namespace WinFormsApp1
{
    public partial class History_Pengiriman : Form
    {
        public History_Pengiriman()
        {
            InitializeComponent();
            this.Load += History_Pengiriman_Load;
        }

        private void History_Pengiriman_Load(object? sender, EventArgs e)
        {
            dtpDari.Value = DateTime.Today.AddDays(-30);
            dtpSampai.Value = DateTime.Today;
            LoadData();
        }

        private void btnTampilkan_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                dgvHistory.DataSource = ReportRepository.GetHistoryPengiriman(dtpDari.Value, dtpSampai.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat history pengiriman:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCetakPdf_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = ReportRepository.GetHistoryPengiriman(dtpDari.Value, dtpSampai.Value);
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Tidak ada data untuk dicetak.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "PDF File|*.pdf";
                    sfd.FileName = $"Laporan_History_Pengiriman_{Session.Username}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    DataSet ds = new DataSet("Data");
                    ds.Tables.Add(dt.Copy());

                    string reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LaporanHistoryPengiriman.frx");
                    if (!File.Exists(reportPath))
                    {
                        MessageBox.Show("File laporan tidak ditemukan:\n" + reportPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    using (Report report = new Report())
                    {
                        report.Load(reportPath);
                        report.RegisterData(ds);
                        report.GetDataSource("HistoryPengiriman").Enabled = true;
                        report.SetParameterValue("NamaKurir", $"{Session.Nama} ({Session.Username})");
                        report.SetParameterValue("Periode", $"{dtpDari.Value:dd-MM-yyyy} s/d {dtpSampai.Value:dd-MM-yyyy}");
                        report.Prepare();

                        using (PDFSimpleExport pdf = new PDFSimpleExport())
                        {
                            report.Export(pdf, sfd.FileName);
                        }
                    }

                    MessageBox.Show("Laporan PDF berhasil dibuat:\n" + sfd.FileName, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal membuat laporan PDF:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
