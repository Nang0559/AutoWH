using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;

namespace AutoWH.View
{
    /// <summary>Quản lý danh mục Model và Part No; Ma_Hoa được cấp tuần tự theo quy tắc hiện hữu.</summary>
    public sealed class Frm_DangKyDanhMucVatTu : UserControl
    {
        private readonly string _connectionString = ChoseEveroimentcs.ConnectSql;
        private readonly TextBox _newModel = new TextBox();
        private readonly TextBox _modelCode = new TextBox();
        private readonly ComboBox _modelForPart = new ComboBox();
        private readonly TextBox _partNo = new TextBox();
        private readonly TextBox _partCode = new TextBox();
        private readonly NumericUpDown _sl = new NumericUpDown();
        private readonly TextBox _sl1 = new TextBox();
        private readonly DateTimePicker _nhl = new DateTimePicker();
        private readonly CheckBox _hasNhl = new CheckBox();
        private readonly Button _saveModel = new Button();
        private readonly Button _savePart = new Button();
        private readonly Button _refresh = new Button();
        private readonly DataGridView _models = new DataGridView();
        private readonly DataGridView _parts = new DataGridView();

        public Frm_DangKyDanhMucVatTu()
        {
            BuildUi();
            Load += (s, e) => LoadData();
        }

        private void BuildUi()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;
            var title = new Label { Text = "ĐĂNG KÝ DANH MỤC MODEL / MÃ SẢN PHẨM", Dock = DockStyle.Top, Height = 48,
                Font = new Font("Segoe UI", 15, FontStyle.Bold), Padding = new Padding(12, 0, 0, 0), TextAlign = ContentAlignment.MiddleLeft };
            Controls.Add(title);

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 3 };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var modelGroup = new GroupBox { Text = "1. Đăng ký Model mới", Dock = DockStyle.Fill };
            var mg = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8), ColumnCount = 4, RowCount = 2 };
            mg.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110)); mg.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            mg.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100)); mg.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            Add(mg, "Tên Model", _newModel, 0, 0); Add(mg, "Mã tự sinh", _modelCode, 2, 0);
            _modelCode.ReadOnly = true; _modelCode.BackColor = SystemColors.Control;
            _saveModel.Text = "Đăng ký Model"; _saveModel.Click += SaveModel_Click; mg.Controls.Add(_saveModel, 1, 1);
            modelGroup.Controls.Add(mg);

            var partGroup = new GroupBox { Text = "2. Đăng ký mã sản phẩm mới", Dock = DockStyle.Fill };
            var pg = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8), ColumnCount = 4, RowCount = 3 };
            pg.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110)); pg.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            pg.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100)); pg.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            Add(pg, "Model", _modelForPart, 0, 0); Add(pg, "Mã tự sinh", _partCode, 2, 0);
            Add(pg, "Part No.", _partNo, 0, 1); Add(pg, "Số lượng (SL)", _sl, 2, 1);
            Add(pg, "SL1 (tùy chọn)", _sl1, 0, 2);
            var nhlPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            _hasNhl.Text = "Có ngày áp dụng"; _nhl.Format = DateTimePickerFormat.Custom; _nhl.CustomFormat = "dd/MM/yyyy"; _nhl.Width = 125;
            nhlPanel.Controls.Add(_hasNhl); nhlPanel.Controls.Add(_nhl);
            pg.Controls.Add(nhlPanel, 2, 2); pg.SetColumnSpan(nhlPanel, 2);
            _partCode.ReadOnly = true; _partCode.BackColor = SystemColors.Control;
            _sl.Minimum = 0; _sl.Maximum = short.MaxValue; _sl.Dock = DockStyle.Fill;
            _savePart.Text = "Đăng ký sản phẩm"; _savePart.Click += SavePart_Click; pg.Controls.Add(_savePart, 1, 2);
            partGroup.Controls.Add(pg);

            var data = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterDistance = 400 };
            ConfigureGrid(_models); ConfigureGrid(_parts);
            data.Panel1.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 25, Controls = { new Label { Text = "Danh sách Model", Dock = DockStyle.Fill } } });
            data.Panel1.Controls.Add(_models);
            data.Panel2.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 25, Controls = { new Label { Text = "Danh sách mã sản phẩm", Dock = DockStyle.Fill } } });
            data.Panel2.Controls.Add(_parts);
            _models.Dock = DockStyle.Fill; _parts.Dock = DockStyle.Fill;
            _modelForPart.SelectedIndexChanged += (s, e) => { UpdateNextPartCode(); LoadParts(); };
            _refresh.Text = "Làm mới"; _refresh.Dock = DockStyle.Right; _refresh.Click += (s, e) => LoadData();
            var tools = new Panel { Dock = DockStyle.Bottom, Height = 34 }; tools.Controls.Add(_refresh);
            root.Controls.Add(modelGroup, 0, 0); root.Controls.Add(partGroup, 0, 1); root.Controls.Add(data, 0, 2);
            Controls.Add(root); Controls.Add(tools); Controls.Add(title); title.BringToFront();
        }

        private static void Add(TableLayoutPanel p, string label, Control c, int col, int row)
        {
            p.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, col, row);
            c.Dock = DockStyle.Fill; p.Controls.Add(c, col + 1, row);
        }
        private static void ConfigureGrid(DataGridView g)
        {
            g.ReadOnly = true; g.AllowUserToAddRows = false; g.AllowUserToDeleteRows = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void LoadData()
        {
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var da = new SqlDataAdapter("SELECT Model, Ma_Hoa FROM dbo.MODEL ORDER BY Ma_Hoa", cn))
                {
                    var dt = new DataTable(); da.Fill(dt); _models.DataSource = dt;
                    _modelForPart.DisplayMember = "Model"; _modelForPart.ValueMember = "Model"; _modelForPart.DataSource = dt.Copy();
                }
                using (var cn = new SqlConnection(_connectionString))
                using (var da = new SqlDataAdapter("SELECT Model, Part_no, SL, Ma_Hoa, SL1, NHL FROM dbo.SP_4 ORDER BY Model, Ma_Hoa", cn))
                { var dt = new DataTable(); da.Fill(dt); _parts.DataSource = dt; }
                UpdateNextModelCode(); UpdateNextPartCode();
            }
            catch (Exception ex) { Error("Không tải được danh mục", ex); }
        }

        private void LoadParts()
        {
            if (_modelForPart.SelectedValue == null || _modelForPart.SelectedValue is DataRowView) return;
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var da = new SqlDataAdapter("SELECT Model, Part_no, SL, Ma_Hoa, SL1, NHL FROM dbo.SP_4 WHERE Model=@Model ORDER BY Ma_Hoa", cn))
                {
                    da.SelectCommand.Parameters.Add("@Model", SqlDbType.NChar, 20).Value = _modelForPart.Text.Trim();
                    var dt = new DataTable(); da.Fill(dt); _parts.DataSource = dt;
                }
            }
            catch (Exception ex) { Error("Không tải được mã sản phẩm", ex); }
        }

        private void UpdateNextModelCode()
        {
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("SELECT ISNULL(MAX(Ma_Hoa),0)+1 FROM dbo.MODEL", cn))
                { cn.Open(); _modelCode.Text = EncodeCode(Convert.ToInt32(cmd.ExecuteScalar())); }
            }
            catch { _modelCode.Clear(); }
        }
        private void UpdateNextPartCode()
        {
            if (_modelForPart.SelectedIndex < 0) { _partCode.Clear(); return; }
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("SELECT ISNULL(MAX(Ma_Hoa),0)+1 FROM dbo.SP_4 WHERE Model=@Model", cn))
                {
                    cmd.Parameters.Add("@Model", SqlDbType.NChar, 20).Value = _modelForPart.Text.Trim();
                    cn.Open(); _partCode.Text = EncodeCode(Convert.ToInt32(cmd.ExecuteScalar()));
                }
            }
            catch { _partCode.Clear(); }
        }

        private void SaveModel_Click(object sender, EventArgs e)
        {
            string model = _newModel.Text.Trim();
            if (model.Length == 0 || model.Length > 20) { MessageBox.Show("Tên Model không được để trống và tối đa 20 ký tự."); return; }
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                {
                    cn.Open(); using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            string assignedCode;
                            using (var cmd = new SqlCommand(
                                "IF EXISTS (SELECT 1 FROM dbo.MODEL WHERE RTRIM(LTRIM(Model))=@Model) THROW 50001, N'Model đã tồn tại.', 1; " +
                                "DECLARE @Code int; SELECT @Code=ISNULL(MAX(Ma_Hoa),0)+1 FROM dbo.MODEL WITH (UPDLOCK,HOLDLOCK); " +
                                "IF @Code>35 THROW 50002, N'Đã hết mã một ký tự (tối đa 35 = Z).', 1; " +
                                "INSERT INTO dbo.MODEL(Model,Ma_Hoa) VALUES(@Model,@Code); SELECT @Code;", cn, tx))
                            {
                                cmd.Parameters.Add("@Model", SqlDbType.NChar, 20).Value = model;
                                assignedCode = EncodeCode(Convert.ToInt32(cmd.ExecuteScalar()));
                            }
                            tx.Commit();
                            _modelCode.Text = assignedCode;
                        }
                        catch { tx.Rollback(); throw; }
                    }
                }
                string assigned = _modelCode.Text;
                _newModel.Clear(); LoadData(); MessageBox.Show("Đã đăng ký Model. Mã quy đổi: " + assigned, "AutoWH");
            }
            catch (Exception ex) { Error("Không đăng ký được Model", ex); }
        }

        private void SavePart_Click(object sender, EventArgs e)
        {
            string model = _modelForPart.Text.Trim(), part = _partNo.Text.Trim(), sl1 = _sl1.Text.Trim();
            if (model.Length == 0 || part.Length == 0 || part.Length > 120) { MessageBox.Show("Vui lòng chọn Model và nhập Part No (tối đa 120 ký tự)."); return; }
            if (_sl.Value <= 0) { MessageBox.Show("SL phải lớn hơn 0."); return; }
            if (sl1.Length > 20) { MessageBox.Show("SL1 tối đa 20 ký tự."); return; }
            try
            {
                using (var cn = new SqlConnection(_connectionString))
                {
                    cn.Open(); using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            using (var cmd = new SqlCommand(
                                "IF EXISTS (SELECT 1 FROM dbo.SP_4 WHERE Model=@Model AND RTRIM(LTRIM(Part_no))=@Part) THROW 50003, N'Part No đã tồn tại trong Model này.', 1; " +
                                "DECLARE @Code int; SELECT @Code=ISNULL(MAX(Ma_Hoa),0)+1 FROM dbo.SP_4 WITH (UPDLOCK,HOLDLOCK) WHERE Model=@Model; " +
                                "IF @Code>35 THROW 50004, N'Model này đã hết mã sản phẩm một ký tự (tối đa 35 = Z).', 1; " +
                                "INSERT INTO dbo.SP_4(Model,Part_no,SL,Ma_Hoa,SL1,NHL) VALUES(@Model,@Part,@SL,@Code,@SL1,@NHL); SELECT @Code;", cn, tx))
                            {
                                cmd.Parameters.Add("@Model", SqlDbType.NChar, 20).Value = model;
                                cmd.Parameters.Add("@Part", SqlDbType.NChar, 120).Value = part;
                                cmd.Parameters.Add("@SL", SqlDbType.SmallInt).Value = Decimal.ToInt16(_sl.Value);
                                cmd.Parameters.Add("@SL1", SqlDbType.NChar, 20).Value = String.IsNullOrEmpty(sl1) ? (object)DBNull.Value : sl1;
                                cmd.Parameters.Add("@NHL", SqlDbType.SmallDateTime).Value = _hasNhl.Checked ? (object)_nhl.Value.Date : DBNull.Value;
                                _partCode.Text = EncodeCode(Convert.ToInt32(cmd.ExecuteScalar()));
                            }
                            tx.Commit();
                        }
                        catch { tx.Rollback(); throw; }
                    }
                }
                string assigned = _partCode.Text; _partNo.Clear(); _sl.Value = 0; _sl1.Clear(); _hasNhl.Checked = false;
                LoadData(); MessageBox.Show("Đã đăng ký Part No. Mã quy đổi trong Model " + model + ": " + assigned, "AutoWH");
            }
            catch (Exception ex) { Error("Không đăng ký được mã sản phẩm", ex); }
        }

        private static string EncodeCode(int number)
        {
            if (number < 0 || number > 35) throw new InvalidOperationException("Mã quy đổi phải nằm trong phạm vi 0-35 (một ký tự).");
            return number <= 9 ? number.ToString(CultureInfo.InvariantCulture) : ((char)('A' + number - 10)).ToString();
        }

        private static void Error(string title, Exception ex)
        { MessageBox.Show(title + Environment.NewLine + ex.Message, "AutoWH", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}