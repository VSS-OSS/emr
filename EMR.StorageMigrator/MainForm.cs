using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMR.StorageMigrator
{
    /// <summary>
    /// Man hinh chinh cua tool chuyen file EMR tu o dia FSS sang MongoDB.
    /// Giao dien dung bang code (khong dung designer) de de bao tri.
    /// </summary>
    public class MainForm : Form
    {
        // Cau hinh
        private TextBox txtEmrUri, txtMosUri, txtFssRoot;
        private Button btnSaveConfig, btnTestConnection;

        // Nguon
        private RadioButton rbCodes, rbFolder;
        private TextBox txtCodes, txtFolder;
        private Button btnImportCodes, btnBrowse, btnScan;
        private Label lblScan;
        private CheckBox chkMos;

        // Thao tac
        private Button btnCheck, btnMigrate, btnRollback, btnMosResync, btnStop, btnOpenLog;

        // Ket qua
        private DataGridView gridTreatments, gridFiles;
        private TextBox txtLog;
        private ToolStripProgressBar progress;
        private ToolStripStatusLabel lblStatus;

        private readonly Dictionary<string, DataGridViewRow> _gridRows = new Dictionary<string, DataGridViewRow>(StringComparer.OrdinalIgnoreCase);
        private List<string> _scannedUrls;
        private string _scannedFolder;
        private CancellationTokenSource _cts;

        public MainForm()
        {
            this.Text = "EMR Storage Migrator - Chuyển file EMR từ ổ đĩa FSS sang MongoDB";
            this.Width = 1280;
            this.Height = 860;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9F);

            this.BuildUi();
            this.LoadSettings();

            Logger.LineWritten += this.OnLogLine;
            this.FormClosed += (s, e) => Logger.LineWritten -= this.OnLogLine;

            Logger.Info("Mo tool. Thu muc log: " + Logger.Folder);
        }

        #region Dung giao dien

        private void BuildUi()
        {
            TableLayoutPanel root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(6) };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.Controls.Add(root);

            root.Controls.Add(this.BuildConfigGroup(), 0, 0);
            root.Controls.Add(this.BuildSourceGroup(), 0, 1);
            root.Controls.Add(this.BuildActionPanel(), 0, 2);
            root.Controls.Add(this.BuildResultPanel(), 0, 3);

            StatusStrip status = new StatusStrip();
            progress = new ToolStripProgressBar { Width = 300, Minimum = 0, Maximum = 100 };
            lblStatus = new ToolStripStatusLabel("Sẵn sàng") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
            status.Items.Add(progress);
            status.Items.Add(lblStatus);
            this.Controls.Add(status);
        }

        private Control BuildConfigGroup()
        {
            GroupBox group = new GroupBox { Text = "Cấu hình", Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(6) };
            TableLayoutPanel t = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 6 };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            txtEmrUri = new TextBox { Dock = DockStyle.Fill };
            txtMosUri = new TextBox { Dock = DockStyle.Fill };
            txtFssRoot = new TextBox { Dock = DockStyle.Fill };
            btnSaveConfig = new Button { Text = "Lưu cấu hình", AutoSize = true };
            btnTestConnection = new Button { Text = "Kiểm tra kết nối", AutoSize = true };
            btnSaveConfig.Click += (s, e) => this.SaveSettings();
            btnTestConnection.Click += async (s, e) => await this.TestConnection();

            t.Controls.Add(Lbl("EMR API:"), 0, 0);
            t.Controls.Add(txtEmrUri, 1, 0);
            t.Controls.Add(Lbl("MOS API:"), 2, 0);
            t.Controls.Add(txtMosUri, 3, 0);
            t.Controls.Add(btnSaveConfig, 4, 0);
            t.Controls.Add(btnTestConnection, 5, 0);
            t.Controls.Add(Lbl("Thư mục gốc FSS:"), 0, 1);
            t.Controls.Add(txtFssRoot, 1, 1);
            t.Controls.Add(Lbl("(vd E:\\FSS — dùng để đổi đường dẫn file thành URL \\Upload2\\EMR\\...)"), 2, 1);
            t.SetColumnSpan(t.GetControlFromPosition(2, 1), 4);

            group.Controls.Add(t);
            return group;
        }

        private Control BuildSourceGroup()
        {
            GroupBox group = new GroupBox { Text = "Nguồn dữ liệu", Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(6) };
            TableLayoutPanel t = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 5 };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            rbCodes = new RadioButton { Text = "Theo mã hồ sơ", AutoSize = true, Checked = true };
            rbFolder = new RadioButton { Text = "Theo thư mục", AutoSize = true };
            txtCodes = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical, Height = 60 };
            txtFolder = new TextBox { Dock = DockStyle.Fill };
            btnImportCodes = new Button { Text = "Nhập từ file...", AutoSize = true };
            btnBrowse = new Button { Text = "Chọn...", AutoSize = true };
            btnScan = new Button { Text = "Quét thư mục", AutoSize = true };
            lblScan = new Label { AutoSize = true, ForeColor = Color.DimGray, Text = "Chưa quét.", Anchor = AnchorStyles.Left };
            chkMos = new CheckBox { Text = "Đồng bộ URL sang MOS (HIS_TRACKING, HIS_INFUSION) ngay sau khi đổi URL EMR", AutoSize = true, Checked = true };

            btnImportCodes.Click += (s, e) => this.ImportCodes();
            btnBrowse.Click += (s, e) => this.BrowseFolder();
            btnScan.Click += (s, e) => this.ScanFolder();
            txtCodes.Enter += (s, e) => rbCodes.Checked = true;
            txtFolder.Enter += (s, e) => rbFolder.Checked = true;

            t.Controls.Add(rbCodes, 0, 0);
            t.Controls.Add(txtCodes, 1, 0);
            t.Controls.Add(btnImportCodes, 2, 0);
            t.Controls.Add(Lbl("Mỗi dòng (hoặc cách nhau dấu phẩy) một mã điều trị"), 3, 0);
            t.SetColumnSpan(t.GetControlFromPosition(3, 0), 2);

            t.Controls.Add(rbFolder, 0, 1);
            t.Controls.Add(txtFolder, 1, 1);
            t.Controls.Add(btnBrowse, 2, 1);
            t.Controls.Add(btnScan, 3, 1);
            t.Controls.Add(lblScan, 4, 1);

            t.Controls.Add(chkMos, 1, 2);
            t.SetColumnSpan(chkMos, 4);

            group.Controls.Add(t);
            return group;
        }

        private Control BuildActionPanel()
        {
            FlowLayoutPanel p = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(0, 4, 0, 4) };
            btnCheck = new Button { Text = "1. Kiểm tra (chạy thử)", AutoSize = true };
            btnMigrate = new Button { Text = "2. Chuyển sang MongoDB", AutoSize = true, BackColor = Color.FromArgb(220, 235, 255) };
            btnMosResync = new Button { Text = "Đồng bộ lại MOS (từ CSV)", AutoSize = true };
            btnRollback = new Button { Text = "Hoàn tác", AutoSize = true, BackColor = Color.FromArgb(255, 235, 220) };
            btnStop = new Button { Text = "Dừng", AutoSize = true, Enabled = false };
            btnOpenLog = new Button { Text = "Mở thư mục log", AutoSize = true };

            btnCheck.Click += async (s, e) => await this.StartRun(RunMode.Check);
            btnMigrate.Click += async (s, e) => await this.StartRun(RunMode.Migrate);
            btnRollback.Click += async (s, e) => await this.StartRun(RunMode.Rollback);
            btnMosResync.Click += async (s, e) => await this.StartMosResync();
            btnStop.Click += (s, e) => this.RequestStop();
            btnOpenLog.Click += (s, e) => Process.Start("explorer.exe", Logger.Folder);

            p.Controls.AddRange(new Control[] { btnCheck, btnMigrate, btnMosResync, btnRollback, btnStop, btnOpenLog });
            return p;
        }

        private Control BuildResultPanel()
        {
            SplitContainer outer = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 420 };
            SplitContainer inner = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 220 };

            gridTreatments = NewGrid();
            AddCol(gridTreatments, "TreatmentCode", "Mã hồ sơ", 120);
            AddCol(gridTreatments, "FileCount", "Số file", 60);
            AddCol(gridTreatments, "Done", "Sẵn sàng / Đã xử lý", 110);
            AddCol(gridTreatments, "Already", "Đã chuyển trước", 90);
            AddCol(gridTreatments, "Missing", "Mất file", 60);
            AddCol(gridTreatments, "Error", "Lỗi", 50);
            AddCol(gridTreatments, "Rows", "Dòng CSDL đổi", 90);
            AddCol(gridTreatments, "Scaned", "Đã quét", 60);
            AddCol(gridTreatments, "Mos", "MOS", 200);
            AddCol(gridTreatments, "Status", "Trạng thái", 260);
            AddCol(gridTreatments, "Note", "Ghi chú EMR", 400);
            gridTreatments.SelectionChanged += (s, e) => this.ShowFiles();

            gridFiles = NewGrid();
            AddCol(gridFiles, "Status", "Trạng thái", 90);
            AddCol(gridFiles, "LegacyUrl", "URL cũ", 380);
            AddCol(gridFiles, "NewUrl", "ObjectId (URL mới)", 180);
            AddCol(gridFiles, "Length", "Kích thước", 80);
            AddCol(gridFiles, "Columns", "Vị trí trong CSDL", 300);
            AddCol(gridFiles, "Message", "Ghi chú", 300);

            txtLog = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false, Font = new Font("Consolas", 8.5F), BackColor = Color.White };

            inner.Panel1.Controls.Add(gridTreatments);
            inner.Panel2.Controls.Add(gridFiles);
            outer.Panel1.Controls.Add(inner);
            outer.Panel2.Controls.Add(txtLog);
            return outer;
        }

        private static Label Lbl(string text)
        {
            return new Label { Text = text, AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 6, 0, 0) };
        }

        private static DataGridView NewGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
                BackgroundColor = Color.White
            };
        }

        private static void AddCol(DataGridView grid, string name, string header, int width)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = name, HeaderText = header, Width = width, SortMode = DataGridViewColumnSortMode.Automatic });
        }

        #endregion

        #region Cau hinh

        private void LoadSettings()
        {
            Settings s = Settings.Load();
            txtEmrUri.Text = s.EmrApiUri;
            txtMosUri.Text = s.MosApiUri;
            txtFssRoot.Text = s.FssRootFolder;
        }

        private Settings CurrentSettings()
        {
            Settings s = Settings.Load();
            s.EmrApiUri = txtEmrUri.Text.Trim();
            s.MosApiUri = txtMosUri.Text.Trim();
            s.FssRootFolder = txtFssRoot.Text.Trim();
            return s;
        }

        private void SaveSettings()
        {
            try
            {
                Settings s = this.CurrentSettings();
                s.Save();
                Logger.Info(String.Format("Luu cau hinh: EMR={0}; MOS={1}; FSS root={2}", s.EmrApiUri, s.MosApiUri, s.FssRootFolder));
                MessageBox.Show(this, "Đã lưu cấu hình.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.Error("Loi luu cau hinh", ex);
                MessageBox.Show(this, "Không lưu được cấu hình: " + ex.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task TestConnection()
        {
            Settings s = this.CurrentSettings();
            this.SetBusy(true, "Đang kiểm tra kết nối...");
            string text = await Task.Run(() =>
            {
                List<string> lines = new List<string>();
                using (ApiClient api = new ApiClient(60))
                {
                    try
                    {
                        ApiResponse<List<EmrMigrateResult>> r = api.Post<List<EmrMigrateResult>>(s.EmrApiUri, "api/EmrStorageMigrate/Check",
                            new EmrMigrateRequest { TreatmentCodes = new List<string> { "__KIEM_TRA_KET_NOI__" } });
                        lines.Add(r.Data != null
                            ? "EMR: kết nối OK, API chuyển kho đang BẬT."
                            : "EMR: kết nối được nhưng API từ chối: " + r.MessageText);
                    }
                    catch (Exception ex)
                    {
                        lines.Add("EMR: LỖI - " + ex.Message);
                    }

                    try
                    {
                        ApiResponse<List<MosUrlChangeResult>> r = api.Post<List<MosUrlChangeResult>>(s.MosApiUri, MigrationRunner.MOS_PATH, new List<MosUrlChange>());
                        lines.Add("MOS: kết nối OK (API " + MigrationRunner.MOS_PATH + " có phản hồi).");
                    }
                    catch (Exception ex)
                    {
                        lines.Add("MOS: LỖI - " + ex.Message + " (kiểm tra MOS đã cập nhật bản có API DocumentUrlUpdate chưa)");
                    }
                }
                return String.Join(Environment.NewLine, lines);
            });
            this.SetBusy(false, "Sẵn sàng");
            Logger.Info("Kiem tra ket noi: " + text.Replace(Environment.NewLine, " | "));
            MessageBox.Show(this, text, "Kiểm tra kết nối", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Nguon du lieu

        private void ImportCodes()
        {
            using (OpenFileDialog dlg = new OpenFileDialog { Filter = "Danh sách mã (*.txt;*.csv)|*.txt;*.csv|Tất cả|*.*" })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                List<string> codes = File.ReadAllLines(dlg.FileName)
                    .Select(l => l.Split(',', ';', '\t')[0].Trim().Trim('"'))
                    .Where(c => c.Length > 0 && !c.Equals("TreatmentCode", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                txtCodes.Text = String.Join(Environment.NewLine, ParseCodes(txtCodes.Text).Concat(codes).Distinct());
                rbCodes.Checked = true;
                Logger.Info(String.Format("Nhap {0} ma ho so tu file {1}", codes.Count, dlg.FileName));
            }
        }

        private void BrowseFolder()
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Chọn thư mục chứa file EMR trên server FSS (vd E:\\FSS\\Upload2\\EMR hoặc một tháng/một hồ sơ)";
                if (Directory.Exists(txtFolder.Text)) dlg.SelectedPath = txtFolder.Text;
                else if (Directory.Exists(txtFssRoot.Text)) dlg.SelectedPath = txtFssRoot.Text;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                txtFolder.Text = dlg.SelectedPath;
                rbFolder.Checked = true;
                this.ScanFolder();
            }
        }

        private bool ScanFolder()
        {
            try
            {
                List<string> urls = FolderScanner.Scan(txtFolder.Text.Trim(), txtFssRoot.Text.Trim());
                _scannedUrls = urls;
                _scannedFolder = txtFolder.Text.Trim();
                int folders = urls.Select(u => u.Substring(0, Math.Max(u.LastIndexOf('\\'), 0))).Distinct(StringComparer.OrdinalIgnoreCase).Count();
                lblScan.Text = String.Format("Tìm thấy {0} file trong {1} thư mục hồ sơ.", urls.Count, folders);
                lblScan.ForeColor = Color.DarkGreen;
                Logger.Info(String.Format("Quet thu muc {0}: {1} file, {2} thu muc. Vi du URL: {3}", _scannedFolder, urls.Count, folders, urls.FirstOrDefault()));
                return true;
            }
            catch (Exception ex)
            {
                _scannedUrls = null;
                lblScan.Text = "Lỗi: " + ex.Message;
                lblScan.ForeColor = Color.Firebrick;
                Logger.Error("Loi quet thu muc " + txtFolder.Text, ex);
                return false;
            }
        }

        private static List<string> ParseCodes(string text)
        {
            return (text ?? "").Split(new char[] { '\r', '\n', ',', ';', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(o => o.Trim())
                .Where(o => o.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private List<EmrMigrateRequest> BuildRequests(Settings s, out string description)
        {
            List<EmrMigrateRequest> requests = new List<EmrMigrateRequest>();
            if (rbCodes.Checked)
            {
                List<string> codes = ParseCodes(txtCodes.Text);
                foreach (string code in codes)
                {
                    requests.Add(new EmrMigrateRequest { TreatmentCodes = new List<string> { code } });
                }
                description = codes.Count + " mã hồ sơ";
                return requests;
            }

            if (_scannedUrls == null || !String.Equals(_scannedFolder, txtFolder.Text.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                if (!this.ScanFolder())
                {
                    description = null;
                    return requests;
                }
            }

            foreach (List<string> batch in FolderScanner.GroupByFolder(_scannedUrls, Math.Min(s.UrlBatchSize, 500)))
            {
                requests.Add(new EmrMigrateRequest { LegacyUrls = batch });
            }
            description = String.Format("{0} file trong thư mục {1}", _scannedUrls.Count, _scannedFolder);
            return requests;
        }

        #endregion

        #region Chay

        private async Task StartRun(RunMode mode)
        {
            Settings s = this.CurrentSettings();
            if (!ValidateUri(s.EmrApiUri, "EMR API")) return;
            if (mode != RunMode.Check && chkMos.Checked && !ValidateUri(s.MosApiUri, "MOS API")) return;

            string description;
            List<EmrMigrateRequest> requests = this.BuildRequests(s, out description);
            if (requests.Count == 0)
            {
                MessageBox.Show(this, "Chưa có mã hồ sơ hoặc thư mục không có file.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (mode != RunMode.Check)
            {
                string question = mode == RunMode.Migrate
                    ? String.Format("Chuyển {0} sang MongoDB và ĐỔI URL trong CSDL EMR{1}?\n\nFile trên ổ đĩa được giữ nguyên. Có thể hoàn tác.", description, chkMos.Checked ? " và MOS" : "")
                    : String.Format("HOÀN TÁC {0}: đổi URL về đường dẫn ổ đĩa cũ trong CSDL EMR{1}?\n\nChỉ hoàn tác file còn tồn tại trên ổ đĩa.", description, chkMos.Checked ? " và MOS" : "");
                if (MessageBox.Show(this, question, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    Logger.Info("Nguoi dung huy " + MigrationRunner.ModeText(mode));
                    return;
                }
            }

            this.ClearResults();
            this.SetBusy(true, MigrationRunner.ModeText(mode) + " " + description);
            Logger.Info(String.Format("Nguoi dung chay {0}: {1}", MigrationRunner.ModeText(mode), description));

            _cts = new CancellationTokenSource();
            bool syncMos = chkMos.Checked;
            List<TreatmentRow> rows = null;
            try
            {
                rows = await Task.Run(() =>
                {
                    using (ApiClient api = new ApiClient(s.RequestTimeoutSeconds))
                    {
                        MigrationRunner runner = this.NewRunner(s, api);
                        runner.Run(requests, mode, syncMos);
                        return runner.Rows;
                    }
                });
            }
            catch (Exception ex)
            {
                Logger.Error("Loi khong mong muon", ex);
            }

            this.Finish(rows, mode.ToString());
        }

        private async Task StartMosResync()
        {
            Settings s = this.CurrentSettings();
            if (!ValidateUri(s.MosApiUri, "MOS API")) return;

            string path;
            using (OpenFileDialog dlg = new OpenFileDialog { Filter = "File MosUrls (MosUrls_*.csv)|MosUrls_*.csv|CSV|*.csv", InitialDirectory = Logger.Folder })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                path = dlg.FileName;
            }

            List<MosCsvRow> csvRows;
            try
            {
                csvRows = CsvFile.ReadMos(path);
            }
            catch (Exception ex)
            {
                Logger.Error("Loi doc file " + path, ex);
                MessageBox.Show(this, "Không đọc được file: " + ex.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int pending = csvRows.Count(o => !String.Equals(o.MosStatus, "OK", StringComparison.OrdinalIgnoreCase));
            if (pending == 0)
            {
                MessageBox.Show(this, "Mọi cặp URL trong file đã đồng bộ MOS (OK).", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show(this, String.Format("Gửi lại {0} cặp URL chưa đồng bộ sang MOS?", pending), "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            this.ClearResults();
            this.SetBusy(true, "Đồng bộ lại MOS từ " + Path.GetFileName(path));
            Logger.Info("Nguoi dung chay DONG BO LAI MOS tu file " + path);

            _cts = new CancellationTokenSource();
            List<TreatmentRow> rows = null;
            try
            {
                rows = await Task.Run(() =>
                {
                    using (ApiClient api = new ApiClient(s.RequestTimeoutSeconds))
                    {
                        MigrationRunner runner = this.NewRunner(s, api);
                        runner.ResyncMos(csvRows);
                        return runner.Rows;
                    }
                });
            }
            catch (Exception ex)
            {
                Logger.Error("Loi khong mong muon", ex);
            }

            this.Finish(rows, "DongBoLaiMOS");
        }

        private MigrationRunner NewRunner(Settings s, ApiClient api)
        {
            MigrationRunner runner = new MigrationRunner(s, api, _cts.Token);
            runner.RowChanged += row => this.BeginInvoke(new Action(() => this.UpsertRow(row)));
            runner.Progress += (done, total, text) => this.BeginInvoke(new Action(() =>
            {
                progress.Maximum = Math.Max(total, 1);
                progress.Value = Math.Min(done, progress.Maximum);
                lblStatus.Text = String.Format("{0}/{1} - {2}", done, total, text);
            }));
            return runner;
        }

        private void Finish(List<TreatmentRow> rows, string label)
        {
            string summary = "Không có kết quả.";
            if (rows != null && rows.Count > 0)
            {
                try
                {
                    string[] files = CsvFile.Write(rows, label);
                    Logger.Info("Da xuat ket qua: " + String.Join(" ; ", files));
                }
                catch (Exception ex)
                {
                    Logger.Error("Loi xuat CSV", ex);
                }

                int ok = rows.Count(o => o.EmrSuccess && o.ErrorCount == 0 && o.MosOk != false);
                summary = String.Format("Xong {0} hồ sơ: {1} thành công, {2} có lỗi, {3} có file đã mất.\nKết quả CSV và log nằm trong: {4}",
                    rows.Count, ok, rows.Count - ok, rows.Count(o => o.MissingCount > 0), Logger.Folder);
            }

            this.SetBusy(false, "Xong");
            MessageBox.Show(this, summary, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RequestStop()
        {
            if (_cts != null && !_cts.IsCancellationRequested)
            {
                _cts.Cancel();
                btnStop.Enabled = false;
                lblStatus.Text = "Đang dừng sau khi xử lý xong yêu cầu hiện tại...";
                Logger.Warn("Nguoi dung bam Dung.");
            }
        }

        private bool ValidateUri(string uri, string name)
        {
            Uri parsed;
            if (!Uri.TryCreate(uri, UriKind.Absolute, out parsed) || (parsed.Scheme != Uri.UriSchemeHttp && parsed.Scheme != Uri.UriSchemeHttps))
            {
                MessageBox.Show(this, name + " chưa đúng định dạng (vd http://192.168.1.10:8080/).", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void SetBusy(bool busy, string text)
        {
            foreach (Control c in new Control[] { btnCheck, btnMigrate, btnRollback, btnMosResync, btnTestConnection, btnSaveConfig, btnScan, btnBrowse, btnImportCodes, rbCodes, rbFolder, txtCodes, txtFolder, chkMos })
            {
                c.Enabled = !busy;
            }
            btnStop.Enabled = busy;
            lblStatus.Text = text;
            this.UseWaitCursor = busy;
            if (!busy) progress.Value = 0;
        }

        #endregion

        #region Hien thi ket qua

        private void ClearResults()
        {
            _gridRows.Clear();
            gridTreatments.Rows.Clear();
            gridFiles.Rows.Clear();
        }

        private void UpsertRow(TreatmentRow r)
        {
            DataGridViewRow row;
            if (!_gridRows.TryGetValue(r.TreatmentCode, out row))
            {
                int index = gridTreatments.Rows.Add();
                row = gridTreatments.Rows[index];
                _gridRows[r.TreatmentCode] = row;
            }

            row.Tag = r;
            row.Cells["TreatmentCode"].Value = r.TreatmentCode;
            row.Cells["FileCount"].Value = r.FileCount;
            row.Cells["Done"].Value = r.DoneCount;
            row.Cells["Already"].Value = r.AlreadyCount;
            row.Cells["Missing"].Value = r.MissingCount;
            row.Cells["Error"].Value = r.ErrorCount;
            row.Cells["Rows"].Value = r.UpdatedRowCount;
            row.Cells["Scaned"].Value = r.IsScaned ? "Có" : "Chưa";
            row.Cells["Mos"].Value = r.MosMessage;
            row.Cells["Status"].Value = r.Status;
            row.Cells["Note"].Value = r.EmrMessage;

            string status = (r.Status ?? "").ToUpperInvariant();
            Color color = Color.White;
            if (status.Contains("LOI") || status.Contains("KHONG XAC DINH")) color = Color.FromArgb(255, 220, 220);
            else if (status.Contains("CHUA") || status.Contains("MOS")) color = Color.FromArgb(255, 245, 200);
            else if (status.Contains("AN TOAN") || status.Contains("SAN SANG") || status.Contains("HOAN TAC")) color = Color.FromArgb(220, 245, 220);
            row.DefaultCellStyle.BackColor = color;

            if (gridTreatments.CurrentRow == row) this.ShowFiles();
        }

        private void ShowFiles()
        {
            gridFiles.Rows.Clear();
            if (gridTreatments.CurrentRow == null) return;
            TreatmentRow r = gridTreatments.CurrentRow.Tag as TreatmentRow;
            if (r == null) return;

            foreach (EmrMigrateFile f in r.Files.ToList())
            {
                int i = gridFiles.Rows.Add(f.Status, f.LegacyUrl, f.NewUrl, f.Length, f.Columns != null ? String.Join(" ; ", f.Columns) : "", f.Message);
                Color color = Color.White;
                if (f.Status == "ERROR" || f.Status == "NO_TREATMENT") color = Color.FromArgb(255, 220, 220);
                else if (f.Status == "MISSING" || f.Status == "NOT_IN_DB") color = Color.FromArgb(255, 245, 200);
                else if (f.Status == "MIGRATED" || f.Status == "READY" || f.Status == "ROLLED_BACK") color = Color.FromArgb(220, 245, 220);
                gridFiles.Rows[i].DefaultCellStyle.BackColor = color;
            }
        }

        private void OnLogLine(string line)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            this.BeginInvoke(new Action(() =>
            {
                if (txtLog.TextLength > 2000000)
                {
                    txtLog.Text = txtLog.Text.Substring(txtLog.TextLength - 1000000);
                }
                txtLog.AppendText(line + Environment.NewLine);
            }));
        }

        #endregion
    }
}
