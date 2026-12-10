using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class MainForm
    {
        private Member? _verifiedMember = null;
        private Book? _verifiedBook = null;
        private int _selectedReturnTrxId = 0;

        private Panel pnlBorrowReturnView = null!;
        private TabControl tabCirculation = null!;
        private TabPage tabIssue = null!;
        private SectionBox secIssue = null!;
        private TextBox txtIssueMemberCode = null!;
        private Button btnFindMember = null!;
        private Label lblMemberInfo = null!;
        private TextBox txtIssueIsbn = null!;
        private Button btnFindBook = null!;
        private Label lblBookInfo = null!;
        private DateTimePicker dtpOverdueDate = null!;
        private Label lblDueDatePreview = null!;
        private TextBox txtIssueNotes = null!;
        private Button btnIssueConfirm = null!;

        private TabPage tabReturn = null!;
        private TextBox txtReturnSearch = null!;
        private DataGridView dgvActiveLoans = null!;
        private SectionBox secReturnDetails = null!;
        private TextBox txtRetTrxCode = null!;
        private TextBox txtRetBook = null!;
        private TextBox txtRetMember = null!;
        private TextBox txtRetDue = null!;
        private TextBox txtRetNotes = null!;
        private Button btnProcessReturn = null!;

        private void InitializeBorrowReturnView()
        {
            pnlBorrowReturnView = new Panel
            {
                Dock = DockStyle.Fill,
                Size = new Size(1371, 1098),
                BackColor = Color.Transparent,
                Visible = false,
                Name = "pnlBorrowReturnView"
            };

            tabCirculation = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Name = "tabCirculation"
            };

            // Tab 1: Borrow Book
            tabIssue = new TabPage
            {
                BackColor = Color.FromArgb(255, 247, 250),
                BackgroundImage = Properties.Resources.lib,
                BackgroundImageLayout = ImageLayout.Stretch,
                AutoScroll = true,
                Padding = new Padding(24),
                Text = "  Borrow Book  ",
                Name = "tabIssue"
            };

            secIssue = new SectionBox
            {
                BackColor = Color.Transparent,
                BorderRadius = 12,
                HeaderColor = Color.FromArgb(233, 30, 99),
                Location = new Point(160, 28),
                Padding = new Padding(34, 83, 34, 40),
                ShowHeaderBar = true,
                Size = new Size(1043, 933),
                Title = "Borrow Book to Registered Member",
                Name = "secIssue"
            };

            var lblIssueMember = CreateFieldLabel("Member Code or Name:", new Point(43, 80), 9F);
            txtIssueMemberCode = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(43, 117),
                PlaceholderText = "Enter Member Code (e.g. LIB-M1001) or Name...",
                Size = new Size(698, 34),
                TabIndex = 1
            };

            btnFindMember = new Button
            {
                BackColor = Color.FromArgb(252, 228, 236),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(194, 24, 91),
                Location = new Point(771, 113),
                Size = new Size(229, 47),
                Text = "Verify Member",
                UseVisualStyleBackColor = false,
                TabIndex = 2
            };

            lblMemberInfo = new Label
            {
                BackColor = Color.FromArgb(255, 247, 250),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(108, 117, 125),
                Location = new Point(43, 175),
                Padding = new Padding(14, 17, 14, 17),
                Size = new Size(956, 90),
                Text = "No member selected. Enter Member Code or Name and click Verify.",
                TabIndex = 3
            };

            var lblIssueBook = CreateFieldLabel("Book ISBN or Title:", new Point(43, 300), 9F);
            txtIssueIsbn = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(43, 337),
                PlaceholderText = "Enter ISBN (e.g. 978-0132350884) or Book Title...",
                Size = new Size(698, 34),
                TabIndex = 5
            };

            btnFindBook = new Button
            {
                BackColor = Color.FromArgb(252, 228, 236),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(194, 24, 91),
                Location = new Point(771, 333),
                Size = new Size(229, 47),
                Text = "Verify Book",
                UseVisualStyleBackColor = false,
                TabIndex = 6
            };

            lblBookInfo = new Label
            {
                BackColor = Color.FromArgb(255, 247, 250),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(108, 117, 125),
                Location = new Point(43, 400),
                Padding = new Padding(14, 17, 14, 17),
                Size = new Size(956, 90),
                Text = "No book selected. Enter ISBN or Title and click Verify.",
                TabIndex = 7
            };

            var lblOverdueDate = CreateFieldLabel("Overdue Date:", new Point(43, 525), 9F);
            dtpOverdueDate = new DateTimePicker
            {
                Font = new Font("Segoe UI", 10F),
                Format = DateTimePickerFormat.Short,
                Location = new Point(43, 560),
                Size = new Size(240, 34),
                Value = DateTime.Today.AddDays(14),
                TabIndex = 9
            };

            lblDueDatePreview = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 125, 50),
                Location = new Point(314, 565),
                Text = "(Standard 14 days)",
                TabIndex = 10
            };

            var lblIssueNotes = CreateFieldLabel("Notes:", new Point(43, 633), 9F);
            txtIssueNotes = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(43, 667),
                Multiline = true,
                PlaceholderText = "Optional notes...",
                Size = new Size(955, 89),
                TabIndex = 12
            };

            btnIssueConfirm = new Button
            {
                BackColor = Color.FromArgb(233, 30, 99),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(43, 800),
                Size = new Size(957, 73),
                Text = "Confirm Borrow Book",
                UseVisualStyleBackColor = false,
                TabIndex = 13
            };

            secIssue.Controls.AddRange(new Control[]
            {
                btnIssueConfirm, txtIssueNotes, lblIssueNotes,
                lblDueDatePreview, dtpOverdueDate, lblOverdueDate,
                lblBookInfo, btnFindBook, txtIssueIsbn, lblIssueBook,
                lblMemberInfo, btnFindMember, txtIssueMemberCode, lblIssueMember
            });
            tabIssue.Controls.Add(secIssue);
            tabIssue.Resize += (s, e) =>
            {
                int x = Math.Max(24, (tabIssue.ClientSize.Width - secIssue.Width) / 2) + tabIssue.AutoScrollPosition.X;
                int y = Math.Max(20, Math.Min(33, (tabIssue.ClientSize.Height - secIssue.Height) / 2)) + tabIssue.AutoScrollPosition.Y;
                secIssue.Location = new Point(x, y);
            };

            // Tab 2: Return Book
            tabReturn = new TabPage
            {
                BackColor = Color.FromArgb(255, 247, 250),
                BackgroundImage = Properties.Resources.lib,
                BackgroundImageLayout = ImageLayout.Stretch,
                Padding = new Padding(0),
                Text = "  Return Book  ",
                Name = "tabReturn"
            };

            var pnlReturnFilter = new Panel
            {
                BackColor = Color.PapayaWhip,
                Dock = DockStyle.Top,
                Size = new Size(1363, 73),
                Name = "pnlReturnFilter"
            };
            AttachBorderLine(pnlReturnFilter, BorderSide.Bottom);

            var lblReturnSearch = CreateFieldLabel("Search Borrowed Books:", new Point(24, 23), 9F);
            txtReturnSearch = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(236, 17),
                PlaceholderText = "Search by Transaction Code, Member, or Title...",
                Size = new Size(598, 33),
                TabIndex = 1
            };

            pnlReturnFilter.Controls.Add(txtReturnSearch);
            pnlReturnFilter.Controls.Add(lblReturnSearch);

            var pnlReturnBody = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(23, 18, 23, 23),
                BackColor = Color.Transparent
            };

            dgvActiveLoans = new DataGridView
            {
                Dock = DockStyle.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                GridColor = Color.PapayaWhip,
                Name = "dgvActiveLoans",
                RowHeadersWidth = 62,
                TabIndex = 0
            };
            Theme.StyleDataGridView(dgvActiveLoans);

            var pnlReturnSpacer = new Panel
            {
                Dock = DockStyle.Right,
                Width = 20,
                BackColor = Color.Transparent
            };

            secReturnDetails = new SectionBox
            {
                Dock = DockStyle.Right,
                Width = 594,
                AutoScroll = true,
                BackColor = Color.White,
                BorderRadius = 12,
                HeaderColor = Color.FromArgb(233, 30, 99),
                Padding = new Padding(23, 75, 23, 27),
                ShowHeaderBar = true,
                Title = "Process Book Return",
                Name = "secReturnDetails"
            };

            var lblRetTrxCode = CreateFieldLabel("Transaction Code:", new Point(29, 145));
            txtRetTrxCode = CreateFieldTextBox(new Point(29, 175), 535, 1, readOnly: true);

            var lblRetBook = CreateFieldLabel("Book Title:", new Point(29, 245));
            txtRetBook = CreateFieldTextBox(new Point(29, 275), 535, 3, readOnly: true);

            var lblRetMember = CreateFieldLabel("Member:", new Point(29, 345));
            txtRetMember = CreateFieldTextBox(new Point(29, 375), 535, 5, readOnly: true);

            var lblRetDue = CreateFieldLabel("Overdue Date:", new Point(29, 445));
            txtRetDue = CreateFieldTextBox(new Point(29, 475), 535, 7, readOnly: true);

            var lblRetNotes = CreateFieldLabel("Return Notes:", new Point(29, 550));
            txtRetNotes = new TextBox
            {
                Font = new Font("Segoe UI", 9F),
                Location = new Point(29, 583),
                Multiline = true,
                Size = new Size(535, 139),
                TabIndex = 13
            };

            btnProcessReturn = new Button
            {
                BackColor = Color.FromArgb(233, 30, 99),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(29, 767),
                Size = new Size(537, 70),
                Text = "Complete Return",
                UseVisualStyleBackColor = false,
                TabIndex = 14
            };

            Theme.StylePrimaryButton(btnIssueConfirm);
            Theme.StylePrimaryButton(btnProcessReturn);
            Theme.StyleSecondaryButton(btnFindMember);
            Theme.StyleSecondaryButton(btnFindBook);

            secReturnDetails.Controls.AddRange(new Control[]
            {
                btnProcessReturn, txtRetNotes, lblRetNotes,
                txtRetDue, lblRetDue,
                txtRetMember, lblRetMember,
                txtRetBook, lblRetBook,
                txtRetTrxCode, lblRetTrxCode
            });

            pnlReturnBody.Controls.Add(dgvActiveLoans);
            pnlReturnBody.Controls.Add(pnlReturnSpacer);
            pnlReturnBody.Controls.Add(secReturnDetails);

            tabReturn.Controls.Add(pnlReturnBody);
            tabReturn.Controls.Add(pnlReturnFilter);

            tabCirculation.Controls.Add(tabIssue);
            tabCirculation.Controls.Add(tabReturn);

            pnlBorrowReturnView.Controls.Add(tabCirculation);
            pnlContent.Controls.Add(pnlBorrowReturnView);

            // Wire Borrow & Return events
            btnFindMember.Click += (s, e) => VerifyMember();
            txtIssueMemberCode.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) VerifyMember(); };

            btnFindBook.Click += (s, e) => VerifyBook();
            txtIssueIsbn.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) VerifyBook(); };

            dtpOverdueDate.ValueChanged += (s, e) => UpdateDueDatePreview();
            btnIssueConfirm.Click += (s, e) => PerformIssueBook();

            txtReturnSearch.TextChanged += (s, e) => LoadActiveLoans();
            dgvActiveLoans.SelectionChanged += (s, e) =>
            {
                if (dgvActiveLoans.CurrentRow != null && dgvActiveLoans.CurrentRow.DataBoundItem is TransactionDetailView item)
                {
                    PopulateReturnFields(item);
                }
            };
            btnProcessReturn.Click += (s, e) => PerformReturnBook();
            tabCirculation.SelectedIndexChanged += (s, e) =>
            {
                if (tabCirculation.SelectedTab == tabReturn)
                {
                    LoadActiveLoans();
                }
            };
        }

        private void UpdateDueDatePreview()
        {
            DateTime due = dtpOverdueDate.Value;
            int days = (int)(due.Date - DateTime.Today).TotalDays;
            if (days > 0)
                lblDueDatePreview.Text = $"({days} days until overdue)";
            else if (days == 0)
                lblDueDatePreview.Text = "(Overdue today)";
            else
                lblDueDatePreview.Text = $"({Math.Abs(days)} days overdue)";
        }

        private void VerifyMember()
        {
            string input = txtIssueMemberCode.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Please enter a member code or name.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _verifiedMember = Database.GetMemberByCode(input);
            if (_verifiedMember == null)
            {
                var matches = Database.GetMembers(input);
                if (matches != null && matches.Count > 0)
                {
                    _verifiedMember = matches[0];
                }
            }

            if (_verifiedMember != null)
            {
                lblMemberInfo.ForeColor = Theme.TextPrimary;
                lblMemberInfo.Text = $"✓ {_verifiedMember.FullName} ({_verifiedMember.MemberCode})\nType: {_verifiedMember.MemberType} | Status: {_verifiedMember.Status} | {_verifiedMember.Email}";
            }
            else
            {
                lblMemberInfo.ForeColor = Theme.Danger;
                lblMemberInfo.Text = $"✗ Member '{input}' not found. Please verify member code or name.";
            }
        }

        private void VerifyBook()
        {
            string input = txtIssueIsbn.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Please enter an ISBN or book title.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _verifiedBook = Database.GetBookByIsbn(input);
            if (_verifiedBook == null)
            {
                var matches = Database.GetBooks(input);
                if (matches != null && matches.Count > 0)
                {
                    _verifiedBook = matches[0];
                }
            }

            if (_verifiedBook != null)
            {
                Color statusColor = _verifiedBook.AvailableCopies > 0 ? Theme.Success : Theme.Danger;
                lblBookInfo.ForeColor = statusColor;
                lblBookInfo.Text = $"✓ {_verifiedBook.Title} by {_verifiedBook.Author}\nISBN: {_verifiedBook.ISBN} | Available: {_verifiedBook.AvailableCopies} of {_verifiedBook.TotalCopies} | Shelf: {_verifiedBook.ShelfLocation}";
            }
            else
            {
                lblBookInfo.ForeColor = Theme.Danger;
                lblBookInfo.Text = $"✗ Book '{input}' not found in catalog.";
            }
        }

        private void PerformIssueBook()
        {
            if (_verifiedMember == null)
            {
                MessageBox.Show("Please verify a valid member before borrowing.", "Verification Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIssueMemberCode.Focus();
                return;
            }

            if (_verifiedBook == null)
            {
                MessageBox.Show("Please verify a valid book before borrowing.", "Verification Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIssueIsbn.Focus();
                return;
            }

            int userId = Session.CurrentUser?.Id ?? 1;
            DateTime dueDate = dtpOverdueDate.Value.Date;
            int days = Math.Max(1, (int)(dueDate - DateTime.Today).TotalDays);
            string notes = txtIssueNotes.Text.Trim();

            string memberName = _verifiedMember.FullName;
            string bookTitle = _verifiedBook.Title;

            var (success, message) = Database.IssueBook(_verifiedBook.Id, _verifiedMember.Id, userId, days, notes, dueDate);
            if (success)
            {
                MessageBox.Show($"Success! '{bookTitle}' has been borrowed by {memberName}.\n\nOverdue Date: {dueDate:MMMM dd, yyyy}", "Book Borrowed Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _verifiedMember = null;
                _verifiedBook = null;
                txtIssueMemberCode.Clear();
                txtIssueIsbn.Clear();
                txtIssueNotes.Clear();
                dtpOverdueDate.Value = DateTime.Today.AddDays(14);
                UpdateDueDatePreview();
                lblMemberInfo.Text = "No member selected. Enter Member Code or Name and click Verify.";
                lblMemberInfo.ForeColor = Theme.TextSecondary;
                lblBookInfo.Text = "No book selected. Enter ISBN or Title and click Verify.";
                lblBookInfo.ForeColor = Theme.TextSecondary;

                LoadActiveLoans();
            }
            else
            {
                MessageBox.Show(message, "Borrow Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadActiveLoans()
        {
            try
            {
                Database.UpdateOverdueStatuses();
                string search = txtReturnSearch.Text.Trim();
                var all = Database.GetTransactions(search) ?? new List<TransactionDetailView>();

                var activeLoans = all.FindAll(t => t != null && (t.Status == "Borrowed" || t.Status == "Overdue"));
                dgvActiveLoans.DataSource = null;
                dgvActiveLoans.DataSource = activeLoans;

                foreach (DataGridViewColumn col in dgvActiveLoans.Columns)
                {
                    string prop = col.DataPropertyName ?? col.Name ?? "";
                    if (string.Equals(prop, "Id", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(prop, "ReturnDate", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(prop, "IssuerName", StringComparison.OrdinalIgnoreCase))
                    {
                        col.Visible = false;
                    }
                    else if (string.Equals(prop, "TransactionCode", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "Code";
                        col.Width = 120;
                    }
                    else if (string.Equals(prop, "BookTitle", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "Book Title";
                        col.Width = 200;
                    }
                    else if (string.Equals(prop, "ISBN", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "ISBN";
                        col.Width = 130;
                    }
                    else if (string.Equals(prop, "MemberName", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "Borrower";
                        col.Width = 150;
                    }
                    else if (string.Equals(prop, "DueDate", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "Overdue Date";
                        col.Width = 130;
                    }
                    else if (string.Equals(prop, "Status", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "Status";
                        col.Width = 90;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in LoadActiveLoans: " + ex.Message);
            }
        }

        private void PopulateReturnFields(TransactionDetailView item)
        {
            _selectedReturnTrxId = item.Id;
            txtRetTrxCode.Text = item.TransactionCode;
            txtRetBook.Text = $"{item.BookTitle} ({item.ISBN})";
            txtRetMember.Text = $"{item.MemberName} ({item.MemberCode})";
            txtRetDue.Text = $"{item.DueDate} [Status: {item.Status}]";
        }

        private void PerformReturnBook()
        {
            if (_selectedReturnTrxId <= 0)
            {
                MessageBox.Show("Please select a borrowed book from the list to return.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string notes = txtRetNotes.Text.Trim();
            var (success, message) = Database.ReturnBook(_selectedReturnTrxId, notes);

            if (success)
            {
                MessageBox.Show(message, "Return Processed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _selectedReturnTrxId = 0;
                txtRetTrxCode.Clear();
                txtRetBook.Clear();
                txtRetMember.Clear();
                txtRetDue.Clear();
                txtRetNotes.Clear();

                LoadActiveLoans();
            }
            else
            {
                MessageBox.Show(message, "Return Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
