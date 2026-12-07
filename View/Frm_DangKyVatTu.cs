using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace AutoWH.View
{
    /// <summary>
    /// Registers material cases in WH_HIS using the existing AutoWH barcode-code rules.
    /// </summary>
    public sealed class Frm_DangKyVatTu : UserControl
    {
        private readonly string _connectionString;
        private readonly ComboBox _model = new ComboBox();
        private readonly ComboBox _partNo = new ComboBox();
        private readonly DateTimePicker _lotDate = new DateTimePicker();
        private readonly NumericUpDown _caseFrom = new NumericUpDown();
        private readonly NumericUpDown _caseTo = new NumericUpDown();
        private readonly NumericUpDown _monthlyCase = new NumericUpDown();
        private readonly TextBox _quantity = new TextBox();
        private readonly DataGridView _preview = new DataGridView();
        private readonly Button _previewButton = new Button();
        private readonly Button _saveButton = new Button();
        private readonly Button _clearButton = new Button();
        private DataTable _modelData;
        private DataTable _partData;
        private DataTable _pending = new DataTable();

        public Frm_DangKyVatTu()
        {
            _connectionString = ChoseEveroimentcs.ConnectSql;
            BuildLayout();
            Load += Frm_DangKyVatTu_Load;
        }

        private void BuildLayout()
        {
            BackColor = Color.White;
            Dock = DockStyle.Fill;
            var title = new Label { Text = "ĐĂNG KÝ VẬT TƯ / TẠO MÃ THÙNG", Dock = DockStyle.Top, Height = 48,
                Font = new Font("Segoe UI", 15, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0) };
            Controls.Add(title);

            var input = new TableLayoutPanel { Dock = DockStyle.Top, Height = 190, Padding = new Padding(14), ColumnCount = 4, RowCount = 4 };
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));
            input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            for (int i = 0; i < 4; i++) input.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            AddField(input, "Model", _model, 0, 0);
            AddField(input, "Part No.", _partNo, 2, 0);
            AddField(input, "Ngày Lot", _lotDate, 0, 1);
            AddField(input, "Số lượng / Case", _quantity, 2, 1);
            AddField(input, "Case ngày từ", _caseFrom, 0, 2);
            AddField(input, "Đến", _caseTo, 2, 2);
            AddField(input, "Case tháng bắt đầu", _monthlyCase, 0, 3);
            _quantity.ReadOnly = true;
            _quantity.BackColor = SystemColors.Control;
            _model.DropDownStyle = ComboBoxStyle.DropDownList;
            _partNo.DropDownStyle = ComboBoxStyle.DropDownList;
            _lotDate.Format = DateTimePickerFormat.Custom;
            _lotDate.CustomFormat = "dd/MM/yyyy";
            ConfigureNumber(_caseFrom, 1, 35);
            ConfigureNumber(_caseTo, 1, 35);
            ConfigureNumber(_monthlyCase, 1, 999999);
            Controls.Add(input);

            var actions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(14, 4, 0, 0) };
            ConfigureButton(_previewButton, "Xem trước");
            ConfigureButton(_saveButton, "Đăng ký vật tư");
            ConfigureButton(_clearButton, "Làm mới");
            _saveButton.Enabled = false;
            actions.Controls.AddRange(new Control[] { _previewButton, _saveButton, _clearButton });
            Controls.Add(actions);

            _preview.Dock = DockStyle.Fill;
            _preview.ReadOnly = true;
            _preview.AllowUserToAddRows = false;
            _preview.AllowUserToDeleteRows = false;
            _preview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _preview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Controls.Add(_preview);
            _preview.BringToFront();
            actions.BringToFront();
            input.BringToFront();
            title.BringToFront();

            _model.SelectedIndexChanged += delegate { LoadParts(); UpdateDefaults(); };
            _partNo.SelectedIndexChanged += delegate { UpdateDefaults(); };
            _lotDate.ValueChanged += delegate { UpdateDefaults(); };
            _previewButton.Click += PreviewButton_Click;
            _saveButton.Click += SaveButton_Click;
            _clearButton.Click += delegate { ResetForm(); };
        }

        private static void AddField(TableLayoutPanel panel, string caption, Control editor, int column, int row)
        {
            panel.Controls.Add(new Label { Text = caption, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, column, row);
            editor.Dock = DockStyle.Fill;
            panel.Controls.Add(editor, column + 1, row);
        }

        private static void ConfigureNumber(NumericUpDown number, decimal min, decimal max)
        {
            number.Minimum = min;
            number.Maximum = max;
            number.Value = min;
            number.Dock = DockStyle.Fill;
        }

        private static void ConfigureButton(Button button, string text)
        {
            button.Text = text;
            button.Width = 145;
            button.Height = 32;
            button.Margin = new Padding(0, 0, 10, 0);
        }

        private void Frm_DangKyVatTu_Load(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_connectionString))
                    throw new InvalidOperationException("Chưa chọn kết nối cơ sở dữ liệu.");
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand("SELECT Ma_Hoa, LTRIM(RTRIM(Model)) AS Model FROM dbo.MODEL ORDER BY Model", connection))
                using (var adapter = new SqlDataAdapter(command))
                {
                    _modelData = new DataTable();
                    adapter.Fill(_modelData);
                }
                // Set display/value members before binding to avoid an early
                // SelectedIndexChanged event while SelectedValue is still a DataRowView.
                _model.DisplayMember = "Model";
                _model.ValueMember = "Ma_Hoa";
                _model.DataSource = _modelData;
                if (_model.Items.Count > 0)
                {
                    _model.SelectedIndex = 0;
                    // Binding can raise SelectedIndexChanged before SelectedValue is ready.
                    // Explicitly load products after the binding has completed.
                    LoadParts();
                    UpdateDefaults();
                }
            }
            catch (Exception ex)
            {
                ShowError("Không tải được danh sách Model", ex);
            }
        }

        private void LoadParts()
        {
            _partNo.DataSource = null;
            _partData = new DataTable();
            if (_model.SelectedIndex < 0 || String.IsNullOrWhiteSpace(_model.Text)) return;
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand(
                    "SELECT Ma_Hoa, LTRIM(RTRIM(Part_no)) AS Part_no " +
                    "FROM dbo.SP_4 WHERE RTRIM(LTRIM(Model)) = @Model " +
                    "ORDER BY Part_no", connection))
                using (var adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.Add("@Model", SqlDbType.NChar, 20).Value = _model.Text.Trim();
                    adapter.Fill(_partData);
                }
                _partNo.DisplayMember = "Part_no";
                _partNo.ValueMember = "Ma_Hoa";
                _partNo.DataSource = _partData;
                if (_partData.Rows.Count == 0)
                {
                    _quantity.Clear();
                    _saveButton.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ShowError("Không tải được danh sách Part No.", ex);
            }
        }

        private void UpdateDefaults()
        {
            _saveButton.Enabled = false;
            _pending.Clear();
            _preview.DataSource = null;
            if (_partNo.SelectedValue == null || _partNo.SelectedValue is DataRowView) return;
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(
                        "SELECT NHL, CASE WHEN NHL IS NOT NULL AND NHL < GETDATE() THEN SL1 ELSE SL END AS Qty " +
                        "FROM dbo.SP_4 WHERE Model=@Model AND Part_no=@PartNo", connection))
                    {
                        command.Parameters.Add("@Model", SqlDbType.NChar, 20).Value = _model.Text.Trim();
                        command.Parameters.Add("@PartNo", SqlDbType.NChar, 120).Value = _partNo.Text.Trim();
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read() && reader["Qty"] != DBNull.Value)
                                _quantity.Text = Convert.ToString(reader["Qty"], CultureInfo.InvariantCulture).Trim();
                            else
                                _quantity.Clear();
                        }
                    }
                    using (var command = new SqlCommand(
                        "SELECT ISNULL(MAX(TRY_CONVERT(int, LEFT(Case_Thang, CHARINDEX('-', Case_Thang + '-') - 1))), 0) + 1 " +
                        "FROM dbo.WH_HIS WHERE Model=@Model AND Part_no=@PartNo " +
                        "AND TRY_CONVERT(int, SUBSTRING(Lot_no, 4, 2)) = @Month " +
                        "AND TRY_CONVERT(int, SUBSTRING(Lot_no, 7, 4)) = @Year", connection))
                    {
                        command.Parameters.Add("@Model", SqlDbType.NChar, 20).Value = _model.Text.Trim();
                        command.Parameters.Add("@PartNo", SqlDbType.NChar, 120).Value = _partNo.Text.Trim();
                        command.Parameters.Add("@Month", SqlDbType.Int).Value = _lotDate.Value.Month;
                        command.Parameters.Add("@Year", SqlDbType.Int).Value = _lotDate.Value.Year;
                        _monthlyCase.Value = Math.Max(1, Convert.ToInt32(command.ExecuteScalar()));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Không xác định được số lượng hoặc Case tháng.", ex);
            }
        }

        private void PreviewButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (_model.SelectedValue == null || _partNo.SelectedValue == null)
                    throw new InvalidOperationException("Vui lòng chọn Model và Part No.");
                int from = Decimal.ToInt32(_caseFrom.Value);
                int to = Decimal.ToInt32(_caseTo.Value);
                if (to < from) throw new InvalidOperationException("Case ngày đến phải lớn hơn hoặc bằng Case ngày từ.");
                if (to - from + 1 > 35) throw new InvalidOperationException("Mỗi lần đăng ký tối đa 35 Case.");
                int qty;
                if (!int.TryParse(_quantity.Text.Trim(), out qty) || qty <= 0 || qty > short.MaxValue)
                    throw new InvalidOperationException("Số lượng mỗi Case phải nằm trong khoảng 1 đến 32767 theo kiểu dữ liệu SMALLINT của WH_HIS.");
                _pending = BuildPreview(from, to, qty);
                _preview.DataSource = _pending;
                _saveButton.Enabled = _pending.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private DataTable BuildPreview(int from, int to, int qty)
        {
            var table = new DataTable();
            table.Columns.Add("Ma_Hoa", typeof(string));
            table.Columns.Add("Model", typeof(string));
            table.Columns.Add("Part_no", typeof(string));
            table.Columns.Add("Lot_no", typeof(string));
            table.Columns.Add("Case_Ngay", typeof(int));
            table.Columns.Add("Case_Thang", typeof(string));
            table.Columns.Add("SL_Case", typeof(int));

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string dayCode = Convert.ToString(Scalar(connection, "SELECT Ma_Hoa FROM dbo.NGAY WHERE Ngay=@Value", "@Value", _lotDate.Value.Day));
                string monthCode = Convert.ToString(Scalar(connection, "SELECT Ma_Hoa FROM dbo.THANG WHERE Thang=@Value", "@Value", _lotDate.Value.Month));
                string yearCode = Convert.ToString(Scalar(connection, "SELECT Ma_Hoa FROM dbo.NAM WHERE Nam=@Value", "@Value", _lotDate.Value.Year));
                string modelCode = Convert.ToString(Scalar(connection, "SELECT Ma_Hoa FROM dbo.MODEL WHERE Model=@Value", "@Value", _model.Text.Trim()));
                string partCode = Convert.ToString(Scalar(connection, "SELECT Ma_Hoa FROM dbo.SP_4 WHERE Model=@Model AND Part_no=@PartNo", "@Model", _model.Text.Trim(), "@PartNo", _partNo.Text.Trim()));
                if (new[] { dayCode, monthCode, yearCode, modelCode, partCode }.Any(String.IsNullOrWhiteSpace))
                    throw new InvalidOperationException("Thiếu mã quy đổi ngày/tháng/năm, Model hoặc Part No trong bảng cấu hình.");
                for (int caseDay = from; caseDay <= to; caseDay++)
                {
                    string caseCode = Convert.ToString(Scalar(connection, "SELECT Ma_Hoa FROM dbo.CAS WHERE C_NGAY=@Value", "@Value", caseDay));
                    if (String.IsNullOrWhiteSpace(caseCode))
                        throw new InvalidOperationException("Chưa khai báo mã CAS cho Case ngày " + caseDay + ".");
                    string materialCode = EncodeCode(modelCode) + EncodeCode(partCode) + EncodeCode(yearCode) + EncodeCode(monthCode) + EncodeCode(dayCode) + EncodeCode(caseCode);
                    if (materialCode.Length > 20)
                        throw new InvalidOperationException("Mã vật tư tạo ra dài hơn 20 ký tự, không thể lưu vào WH_HIS.Ma_Hoa.");
                    var row = table.NewRow();
                    row["Ma_Hoa"] = materialCode;
                    row["Model"] = _model.Text.Trim();
                    row["Part_no"] = _partNo.Text.Trim();
                    row["Lot_no"] = _lotDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    row["Case_Ngay"] = caseDay;
                    row["Case_Thang"] = (Decimal.ToInt32(_monthlyCase.Value) + caseDay - from).ToString(CultureInfo.InvariantCulture) + "-" + _lotDate.Value.Month;
                    row["SL_Case"] = qty;
                    table.Rows.Add(row);
                }
            }
            return table;
        }

        // SQL lưu mã dạng số; barcode chuyển từng thành phần thành đúng một ký tự (0-9, A-Z).
        private static string EncodeCode(string value)
        {
            int number;
            if (!Int32.TryParse((value ?? String.Empty).Trim(), out number) || number < 0 || number > 35)
                throw new InvalidOperationException("Mã quy đổi " + value + " nằm ngoài phạm vi một ký tự (0-35).");
            return number <= 9 ? number.ToString(CultureInfo.InvariantCulture) : ((char)('A' + number - 10)).ToString();
        }

        private static object Scalar(SqlConnection connection, string sql, string parameter, object value)
        {
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue(parameter, value ?? DBNull.Value);
                return command.ExecuteScalar();
            }
        }

        private static object Scalar(SqlConnection connection, string sql, string p1, object v1, string p2, object v2)
        {
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue(p1, v1 ?? DBNull.Value);
                command.Parameters.AddWithValue(p2, v2 ?? DBNull.Value);
                return command.ExecuteScalar();
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (_pending.Rows.Count == 0) return;
            if (MessageBox.Show("Đăng ký " + _pending.Rows.Count + " Case vào WH_HIS?", "Xác nhận đăng ký",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            foreach (DataRow row in _pending.Rows)
                            {
                                const string sql = "IF EXISTS (SELECT 1 FROM dbo.WH_HIS WHERE Ma_Hoa=@Ma_Hoa) " +
                                    "THROW 50001, N'Mã vật tư đã tồn tại trong WH_HIS.', 1; " +
                                    "INSERT INTO dbo.WH_HIS (Model, Part_no, Lot_no, Case_Ngay, Ma_Hoa, Ngay_NHap, PL_Status, Case_Thang, SL_Case) " +
                                    "VALUES (@Model, @PartNo, @LotNo, @CaseDay, @Ma_Hoa, @NgayNhap, N'IN CHUA DAN', @CaseMonth, @Qty);";
                                using (var command = new SqlCommand(sql, connection, transaction))
                                {
                                    command.Parameters.Add("@Model", SqlDbType.NChar, 20).Value = row["Model"];
                                    command.Parameters.Add("@PartNo", SqlDbType.NChar, 120).Value = row["Part_no"];
                                    command.Parameters.Add("@LotNo", SqlDbType.NVarChar, 40).Value = row["Lot_no"];
                                    command.Parameters.Add("@CaseDay", SqlDbType.SmallInt).Value = row["Case_Ngay"];
                                    command.Parameters.Add("@Ma_Hoa", SqlDbType.NChar, 20).Value = row["Ma_Hoa"];
                                    command.Parameters.Add("@NgayNhap", SqlDbType.SmallDateTime).Value = DateTime.Now;
                                    command.Parameters.Add("@CaseMonth", SqlDbType.NChar, 20).Value = row["Case_Thang"];
                                    command.Parameters.Add("@Qty", SqlDbType.SmallInt).Value = row["SL_Case"];
                                    command.ExecuteNonQuery();
                                }
                            }
                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
                MessageBox.Show("Đã đăng ký thành công " + _pending.Rows.Count + " Case. Trạng thái ban đầu: IN CHUA DAN.",
                    "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetForm();
            }
            catch (Exception ex)
            {
                ShowError("Không thể đăng ký vật tư. Không có Case nào được lưu nếu giao dịch thất bại.", ex);
            }
        }

        private void ResetForm()
        {
            _preview.DataSource = null;
            _pending.Clear();
            _saveButton.Enabled = false;
            _caseFrom.Value = 1;
            _caseTo.Value = 1;
            _quantity.Clear();
            if (_model.Items.Count > 0) LoadParts();
            UpdateDefaults();
        }

        private static void ShowError(string title, Exception ex)
        {
            MessageBox.Show(title + Environment.NewLine + ex.Message, "AutoWH", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
