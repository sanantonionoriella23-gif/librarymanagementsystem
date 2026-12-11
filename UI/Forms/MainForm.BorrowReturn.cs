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
        private bool _isReturnTabActive = false;

        private BufferedPanel pnlBorrowReturnView = null!;
        private BufferedPanel pnlCirculationTabs = null!;
        private Button btnTabBorrow = null!;
        private Button btnTabReturn = null!;
        private BufferedPanel pnlCirculationBody = null!;
        private BufferedPanel pnlBorrowTab = null!;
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

        private BufferedPanel pnlReturnTab = null!;
        private Label lblReturnSearchRef = null!;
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
            pnlBorrowReturnView = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                Size = new Size(1371, 1098),
                BackColor = Theme.Background,
                Visible = false,
                Name = "pnlBorrowReturnView"
            };

            pnlCirculationTabs = new BufferedPanel
            {
                Dock = DockStyle.Top,
                Size = new Size(1371, 68),
                BackColor = Color.White,
                Name = "pnlCirculationTabs"
            };
            AttachBorderLine(pnlCirculationTabs, BorderSide.Bottom);

            btnTabBorrow = CreateCirculationTabButton("Borrow Book", new Point(24, 10), 0);
            btnTabReturn = CreateCirculationTabButton("Return Book", new Point(256, 10), 1);

            pnlCirculationTabs.Controls.Add(btnTabReturn);
            pnlCirculationTabs.Controls.Add(btnTabBorrow);

            pnlCirculationBody = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background,
                Name = "pnlCirculationBody"
            };

            // View 1: Borrow Book
            pnlBorrowTab = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background,
                BackdropImage = Theme.LibraryBackdrop,
                AutoScroll = true,
                Padding = new Padding(24),
                Name = "pnlBorrowTab"
            };

            secIssue = new SectionBox
            {
                BackColor = Color.White,
                BorderRadius = 12,
                HeaderColor = Color.FromArgb(233, 30, 99),
                Location = new Point(160, 28),
                Padding = new Padding(34, 60, 34, 30),
                ShowHeaderBar = true,
                Size = new Size(1043, 790),
                Title = "Borrow Book to Registered Member",
                Name = "secIssue"
            };

            var lblIssueMember = CreateFieldLabel("Member Code or Name:", new Point(43, 75), 9F);
            txtIssueMemberCode = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(43, 108),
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
                Location = new Point(771, 104),
                Size = new Size(229, 44),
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
                Location = new Point(43, 160),
                Padding = new Padding(14, 14, 14, 14),
                Size = new Size(956, 84),
                Text = "No member selected. Enter Member Code or Name and click Verify.",
                TabIndex = 3
            };

            var lblIssueBook = CreateFieldLabel("Book ISBN or Title:", new Point(43, 264), 9F);
            txtIssueIsbn = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(43, 297),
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
                Location = new Point(771, 293),
                Size = new Size(229, 44),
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
                Location = new Point(43, 349),
                Padding = new Padding(14, 14, 14, 14),
                Size = new Size(956, 84),
                Text = "No book selected. Enter ISBN or Title and click Verify.",
                TabIndex = 7
            };

            var lblOverdueDate = CreateFieldLabel("Overdue Date:", new Point(43, 453), 9F);
            dtpOverdueDate = new DateTimePicker
            {
                Font = new Font("Segoe UI", 10F),
                Format = DateTimePickerFormat.Short,
                Location = new Point(43, 486),
                Size = new Size(240, 34),
                Value = DateTime.Today.AddDays(14),
                TabIndex = 9
            };

            lblDueDatePreview = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 125, 50),
                Location = new Point(314, 491),
                Text = "(Standard 14 days)",
                TabIndex = 10
            };

            var lblIssueNotes = CreateFieldLabel("Notes:", new Point(43, 540), 9F);
            txtIssueNotes = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(43, 573),
                Multiline = true,
                PlaceholderText = "Optional notes...",
                Size = new Size(955, 84),
                TabIndex = 12
            };

            btnIssueConfirm = new Button
            {
                BackColor = Color.FromArgb(233, 30, 99),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(43, 682),
                Size = new Size(957, 70),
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
            pnlBorrowTab.Controls.Add(secIssue);
            pnlBorrowTab.Resize += (s, e) => CenterIssueCard();
            pnlBorrowTab.VisibleChanged += (s, e) =>
            {
                if (pnlBorrowTab.Visible) CenterIssueCard();
            };

            // View 2: Return Book
            pnlReturnTab = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background,
                Visible = false,
                Name = "pnlReturnTab"
            };

            var pnlReturnFilter = new BufferedPanel
            {
                BackColor = Color.White,
                Dock = DockStyle.Top,
                Size = new Size(1363, 73),
                Name = "pnlReturnFilter"
            };
            AttachBorderLine(pnlReturnFilter, BorderSide.Bottom);

            lblReturnSearchRef = CreateFieldLabel("Search Borrowed Books:", new Point(24, 23), 9F);
            txtReturnSearch = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(236, 17),
                PlaceholderText = "Search by Transaction Code, Member, or Title...",
                Size = new Size(598, 33),
                TabIndex = 1
            };

            pnlReturnFilter.Controls.Add(txtReturnSearch);
            pnlReturnFilter.Controls.Add(lblReturnSearchRef);

            var pnlReturnBody = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(23, 18, 23, 23),
                BackColor = Theme.Background,
                BackdropImage = Theme.LibraryBackdrop
            };

            dgvActiveLoans = new DataGridView
            {
                Dock = DockStyle.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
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
                Padding = new Padding(23, 60, 23, 27),
                ShowHeaderBar = true,
                Title = "Process Book Return",
                Name = "secReturnDetails"
            };

            var lblRetTrxCode = CreateFieldLabel("Transaction Code:", new Point(29, 75));
            txtRetTrxCode = CreateFieldTextBox(new Point(29, 108), 535, 1, readOnly: true);

            var lblRetBook = CreateFieldLabel("Book Title:", new Point(29, 162));
            txtRetBook = CreateFieldTextBox(new Point(29, 195), 535, 3, readOnly: true);

            var lblRetMember = CreateFieldLabel("Member:", new Point(29, 249));
            txtRetMember = CreateFieldTextBox(new Point(29, 282), 535, 5, readOnly: true);

            var lblRetDue = CreateFieldLabel("Overdue Date:", new Point(29, 336));
            txtRetDue = CreateFieldTextBox(new Point(29, 369), 535, 7, readOnly: true);

            var lblRetNotes = CreateFieldLabel("Return Notes:", new Point(29, 423));
            txtRetNotes = new TextBox
            {
                Font = new Font("Segoe UI", 9F),
                Location = new Point(29, 456),
                Multiline = true,
                Size = new Size(535, 120),
                TabIndex = 13
            };

            btnProcessReturn = new Button
            {
                BackColor = Color.FromArgb(233, 30, 99),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(29, 604),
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

            pnlReturnTab.Controls.Add(pnlReturnBody);
            pnlReturnTab.Controls.Add(pnlReturnFilter);

            pnlCirculationBody.Controls.Add(pnlBorrowTab);
            pnlCirculationBody.Controls.Add(pnlReturnTab);

            pnlBorrowReturnView.Controls.Add(pnlCirculationBody);
            pnlBorrowReturnView.Controls.Add(pnlCirculationTabs);
            pnlContent.Controls.Add(pnlBorrowReturnView);

            UpdateCirculationTabButtons();

            // Wire Borrow & Return events
            btnTabBorrow.Click += (s, e) => ShowBorrowReturnTab(false);
            btnTabReturn.Click += (s, e) => ShowBorrowReturnTab(true);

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
        }

        private Button CreateCirculationTabButton(string text, Point location, int tabIndex)
        {
            var btn = new Button
            {
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Theme.TextSecondary,
                Location = location,
                Size = new Size(220, 48),
                TabIndex = tabIndex,
                Text = text,
                UseMnemonic = false,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Theme.BorderSubtle;
            btn.Paint += (s, e) =>
            {
                bool isSelected = (btn == btnTabBorrow && !_isReturnTabActive) || (btn == btnTabReturn && _isReturnTabActive);
                if (isSelected)
                {
                    using var brush = new SolidBrush(Theme.Primary);
                    e.Graphics.FillRectangle(brush, 0, btn.Height - 3, btn.Width, 3);
                }
            };
            return btn;
        }

        private void UpdateCirculationTabButtons()
        {
            ApplyTabButtonStyle(btnTabBorrow, !_isReturnTabActive);
            ApplyTabButtonStyle(btnTabReturn, _isReturnTabActive);
        }

        private static void ApplyTabButtonStyle(Button btn, bool isActive)
        {
            btn.BackColor = isActive ? Theme.PrimaryLight : Color.White;
            btn.ForeColor = isActive ? Theme.PrimaryDark : Theme.TextSecondary;
            btn.FlatAppearance.BorderColor = isActive ? Theme.Primary : Theme.BorderSubtle;
            btn.FlatAppearance.MouseOverBackColor = isActive ? Theme.PrimaryLight : Color.FromArgb(255, 245, 248);
            btn.FlatAppearance.MouseDownBackColor = Theme.PrimarySoft;
            btn.Invalidate();
        }

        private void ShowBorrowReturnTab(bool showReturn)
        {
            if (_isReturnTabActive == showReturn && pnlBorrowTab.Visible == !showReturn && pnlReturnTab.Visible == showReturn)
            {
                if (showReturn) LoadActiveLoans();
                return;
            }

            _isReturnTabActive = showReturn;
            UpdateCirculationTabButtons();
            if (pnlCirculationTabs.IsHandleCreated) pnlCirculationTabs.Update();

            BeginControlRedraw(pnlCirculationBody);
            pnlCirculationBody.SuspendLayout();
            try
            {
                pnlBorrowTab.Visible = !showReturn;
                pnlReturnTab.Visible = showReturn;
            }
            finally
            {
                pnlCirculationBody.ResumeLayout(true);
            }

            if (showReturn)
            {
                LoadActiveLoans();
            }
            else
            {
                CenterIssueCard();
            }

            EndControlRedraw(pnlCirculationBody);
        }

        private void CenterIssueCard()
        {
            if (pnlBorrowTab.ClientSize.Width <= 0) return;

            int x = Math.Max(20, (pnlBorrowTab.ClientSize.Width - secIssue.Width) / 2) + pnlBorrowTab.AutoScrollPosition.X;
            int y = Math.Max(14, (pnlBorrowTab.ClientSize.Height - secIssue.Height) / 2) + pnlBorrowTab.AutoScrollPosition.Y;
            var target = new Point(x, y);
            if (secIssue.Location != target)
            {
                secIssue.Location = target;
            }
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

                if (_isReturnTabActive)
                {
                    LoadActiveLoans();
                }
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
                BindGrid(dgvActiveLoans, activeLoans, () =>
                {
                    foreach (DataGridViewColumn col in dgvActiveLoans.Columns)
                    {
                        string prop = col.DataPropertyName ?? col.Name ?? "";
                        if (string.Equals(prop, "Id", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(prop, "MemberCode", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(prop, "IssueDate", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(prop, "ReturnDate", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(prop, "IssuerName", StringComparison.OrdinalIgnoreCase))
                        {
                            col.Visible = false;
                        }
                        else if (string.Equals(prop, "TransactionCode", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Code";
                            col.FillWeight = 95;
                        }
                        else if (string.Equals(prop, "BookTitle", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Book Title";
                            col.FillWeight = 165;
                        }
                        else if (string.Equals(prop, "ISBN", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "ISBN";
                            col.FillWeight = 95;
                        }
                        else if (string.Equals(prop, "MemberName", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Borrower";
                            col.FillWeight = 115;
                        }
                        else if (string.Equals(prop, "DueDate", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Overdue";
                            col.FillWeight = 95;
                        }
                        else if (string.Equals(prop, "Status", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Status";
                            col.FillWeight = 70;
                        }
                    }
                });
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
