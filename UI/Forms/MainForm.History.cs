using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class MainForm
    {
        private bool _suppressHistoryEvents = false;

        private BufferedPanel pnlHistoryView = null!;
        private Label lblHistSearchRef = null!;
        private TextBox txtHistSearch = null!;
        private Label lblHistStatusRef = null!;
        private ComboBox cmbHistStatusFilter = null!;
        private CheckBox chkEnableDateFilter = null!;
        private Label lblHistFromRef = null!;
        private DateTimePicker dtpHistFrom = null!;
        private Label lblHistToRef = null!;
        private DateTimePicker dtpHistTo = null!;
        private Button btnHistFilter = null!;
        private Button btnHistExport = null!;
        private DataGridView dgvHistory = null!;
        private Label lblSummaryInfo = null!;

        private void InitializeHistoryView()
        {
            pnlHistoryView = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                Size = new Size(1371, 1098),
                BackColor = Theme.Background,
                Visible = false,
                Name = "pnlHistoryView"
            };

            var pnlHistoryFilter = new BufferedPanel
            {
                Dock = DockStyle.Top,
                Size = new Size(1371, 112),
                BackColor = Color.White,
                Name = "pnlHistoryFilter"
            };
            AttachBorderLine(pnlHistoryFilter, BorderSide.Bottom);

            lblHistSearchRef = CreateFieldLabel("🔍 Search:", new Point(24, 21), 9F);
            txtHistSearch = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(118, 16),
                PlaceholderText = "Code, member, or book...",
                Size = new Size(300, 33),
                TabIndex = 1
            };

            lblHistStatusRef = CreateFieldLabel("Status:", new Point(440, 21), 9F);
            cmbHistStatusFilter = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                FormattingEnabled = true,
                Location = new Point(512, 16),
                Size = new Size(175, 33),
                TabIndex = 3
            };
            cmbHistStatusFilter.Items.AddRange(new object[] { "All Statuses", "Borrowed", "Returned", "Overdue" });

            btnHistFilter = new Button
            {
                BackColor = Color.FromArgb(252, 228, 236),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(194, 24, 91),
                Location = new Point(706, 13),
                Size = new Size(110, 40),
                Text = "Filter",
                UseVisualStyleBackColor = false,
                TabIndex = 9
            };

            btnHistExport = new Button
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(233, 30, 99),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(pnlHistoryFilter.Width - 190, 13),
                Size = new Size(166, 40),
                Text = "📥 Export CSV",
                UseVisualStyleBackColor = false,
                TabIndex = 10
            };

            chkEnableDateFilter = new CheckBox
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 45, 66),
                Location = new Point(24, 68),
                Text = "Date Range",
                UseVisualStyleBackColor = true,
                TabIndex = 4
            };

            lblHistFromRef = CreateFieldLabel("From:", new Point(165, 69));
            dtpHistFrom = new DateTimePicker
            {
                Enabled = false,
                Font = new Font("Segoe UI", 9F),
                Format = DateTimePickerFormat.Short,
                Location = new Point(226, 63),
                Size = new Size(165, 31),
                Value = DateTime.Now.AddMonths(-1),
                TabIndex = 6
            };

            lblHistToRef = CreateFieldLabel("To:", new Point(412, 69));
            dtpHistTo = new DateTimePicker
            {
                Enabled = false,
                Font = new Font("Segoe UI", 9F),
                Format = DateTimePickerFormat.Short,
                Location = new Point(450, 63),
                Size = new Size(165, 31),
                Value = DateTime.Now,
                TabIndex = 8
            };

            _suppressHistoryEvents = true;
            cmbHistStatusFilter.SelectedIndex = 0;
            _suppressHistoryEvents = false;

            Theme.StylePrimaryButton(btnHistExport);
            Theme.StyleSecondaryButton(btnHistFilter);

            pnlHistoryFilter.Controls.AddRange(new Control[]
            {
                btnHistExport, btnHistFilter,
                dtpHistTo, lblHistToRef,
                dtpHistFrom, lblHistFromRef,
                chkEnableDateFilter,
                cmbHistStatusFilter, lblHistStatusRef,
                txtHistSearch, lblHistSearchRef
            });

            var pnlHistorySummary = new BufferedPanel
            {
                BackColor = Color.White,
                Dock = DockStyle.Bottom,
                Height = 62,
                Name = "pnlHistorySummary"
            };
            AttachBorderLine(pnlHistorySummary, BorderSide.Top);

            lblSummaryInfo = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(194, 24, 91),
                Location = new Point(24, 19),
                Text = "Total Transactions: 0 items"
            };
            pnlHistorySummary.Controls.Add(lblSummaryInfo);

            var pnlHistoryBody = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 20, 24, 20),
                BackColor = Theme.Background,
                BackdropImage = Theme.LibraryBackdrop
            };

            dgvHistory = new DataGridView
            {
                Dock = DockStyle.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                Name = "dgvHistory",
                RowHeadersWidth = 62,
                TabIndex = 0
            };
            Theme.StyleDataGridView(dgvHistory);

            pnlHistoryBody.Controls.Add(dgvHistory);

            pnlHistoryView.Controls.Add(pnlHistoryBody);
            pnlHistoryView.Controls.Add(pnlHistorySummary);
            pnlHistoryView.Controls.Add(pnlHistoryFilter);
            pnlContent.Controls.Add(pnlHistoryView);

            // Wire History events
            chkEnableDateFilter.CheckedChanged += (s, e) =>
            {
                dtpHistFrom.Enabled = chkEnableDateFilter.Checked;
                dtpHistTo.Enabled = chkEnableDateFilter.Checked;
            };
            btnHistFilter.Click += (s, e) => LoadHistory();
            txtHistSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoadHistory(); };
            cmbHistStatusFilter.SelectedIndexChanged += (s, e) => { if (!_suppressHistoryEvents) LoadHistory(); };
            btnHistExport.Click += (s, e) => ReportExporter.ExportToCsv(dgvHistory, $"Circulation_Report_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }

        private void LoadHistory()
        {
            try
            {
                Database.UpdateOverdueStatuses();

                string search = txtHistSearch.Text.Trim();
                string status = cmbHistStatusFilter.SelectedItem?.ToString() ?? "All Statuses";
                DateTime? from = chkEnableDateFilter.Checked ? dtpHistFrom.Value.Date : null;
                DateTime? to = chkEnableDateFilter.Checked ? dtpHistTo.Value.Date : null;

                int? memberId = null;
                if (Session.IsUser)
                {
                    var member = Database.GetMemberByEmail(Session.CurrentUser?.Email ?? "")
                                 ?? Database.GetMemberByCode("LIB-M1001");
                    memberId = member?.Id;
                }

                var list = Database.GetTransactions(search, status, from, to, memberId);
                BindGrid(dgvHistory, list, () =>
                {
                    foreach (DataGridViewColumn col in dgvHistory.Columns)
                    {
                        string prop = col.DataPropertyName ?? col.Name ?? "";
                        if (string.Equals(prop, "Id", StringComparison.OrdinalIgnoreCase))
                            col.Visible = false;
                        else if (string.Equals(prop, "TransactionCode", StringComparison.OrdinalIgnoreCase))
                            col.HeaderText = "Code";
                        else if (string.Equals(prop, "BookTitle", StringComparison.OrdinalIgnoreCase))
                            col.HeaderText = "Book Title";
                        else if (string.Equals(prop, "ISBN", StringComparison.OrdinalIgnoreCase))
                            col.HeaderText = "ISBN";
                        else if (string.Equals(prop, "MemberName", StringComparison.OrdinalIgnoreCase))
                            col.HeaderText = "Member";
                        else if (string.Equals(prop, "MemberCode", StringComparison.OrdinalIgnoreCase))
                            col.HeaderText = "Member ID";
                        else if (string.Equals(prop, "IssueDate", StringComparison.OrdinalIgnoreCase))
                            col.HeaderText = "Issued Date";
                        else if (string.Equals(prop, "DueDate", StringComparison.OrdinalIgnoreCase))
                            col.HeaderText = "Overdue Date";
                        else if (string.Equals(prop, "ReturnDate", StringComparison.OrdinalIgnoreCase))
                            col.HeaderText = "Returned Date";
                        else if (string.Equals(prop, "Status", StringComparison.OrdinalIgnoreCase))
                            col.HeaderText = "Status";
                        else if (string.Equals(prop, "IssuerName", StringComparison.OrdinalIgnoreCase))
                            col.HeaderText = "Processed By";
                    }
                });

                int total = list.Count;
                int active = list.Count(t => t.Status == "Borrowed");
                int overdue = list.Count(t => t.Status == "Overdue");
                int returned = list.Count(t => t.Status == "Returned");

                lblSummaryInfo.Text = $"Total Transactions: {total:N0}   |   Currently Borrowed: {active:N0}   |   Overdue: {overdue:N0}   |   Returned: {returned:N0}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transaction history: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
