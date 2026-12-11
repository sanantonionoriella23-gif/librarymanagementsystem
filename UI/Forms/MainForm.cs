using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class MainForm : Form
    {
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private const int WM_SETREDRAW = 0x000B;

        private enum AppView
        {
            Dashboard,
            Books,
            BorrowReturn,
            Members,
            History,
            Users
        }

        private enum BorderSide
        {
            Top,
            Bottom,
            Right
        }

        private AppView _currentView = AppView.Dashboard;
        private bool _hasLoadedInitialView = false;

        public MainForm()
        {
            InitializeComponent();
            DoubleBuffered = true;
            InitializeBooksView();
            InitializeBorrowReturnView();
            InitializeMembersView();
            InitializeHistoryView();
            InitializeUsersView();
            ApplyCustomStyling();
            WireNavigationEvents();

            Load += (s, e) =>
            {
                ScaleMergedViewsToDpi();
                ShowCurrentUser();
                LayoutTopBarControls();
                ShowView(AppView.Dashboard);
            };
        }

        private void ScaleMergedViewsToDpi()
        {
            float scaleX = pnlSidebar.Width / 343f;
            float scaleY = pnlTopBar.Height / 72f;
            if (Math.Abs(scaleX - 1f) >= 0.02f || Math.Abs(scaleY - 1f) >= 0.02f)
            {
                var factor = new SizeF(scaleX, scaleY);
                pnlContent.SuspendLayout();
                foreach (Control view in new Control[] { pnlBooksView, pnlBorrowReturnView, pnlMembersView, pnlHistoryView, pnlUsersView })
                {
                    view.Scale(factor);
                }
                pnlContent.ResumeLayout(true);
            }

            FixFilterBarSpacing();
            CenterIssueCard();
        }

        private void FixFilterBarSpacing()
        {
            // Ensure auto-sized filter labels never touch adjacent input controls across DPI scales
            EnsureControlGap(lblBooksSearchRef, txtBooksSearch, 10);
            EnsureControlGap(txtBooksSearch, lblBooksCatFilterRef, 20);
            EnsureControlGap(lblBooksCatFilterRef, cmbBooksCategoryFilter, 10);

            EnsureControlGap(lblMembersSearchRef, txtMembersSearch, 10);
            EnsureControlGap(lblReturnSearchRef, txtReturnSearch, 10);

            EnsureControlGap(lblHistSearchRef, txtHistSearch, 10);
            EnsureControlGap(txtHistSearch, lblHistStatusRef, 18);
            EnsureControlGap(lblHistStatusRef, cmbHistStatusFilter, 10);
            EnsureControlGap(cmbHistStatusFilter, btnHistFilter, 16);
            EnsureControlGap(chkEnableDateFilter, lblHistFromRef, 18);
            EnsureControlGap(lblHistFromRef, dtpHistFrom, 8);
            EnsureControlGap(dtpHistFrom, lblHistToRef, 18);
            EnsureControlGap(lblHistToRef, dtpHistTo, 8);
        }

        private static void EnsureControlGap(Control left, Control right, int minGap)
        {
            if (right.Left < left.Right + minGap)
            {
                right.Left = left.Right + minGap;
            }
        }

        private static void BeginControlRedraw(Control control)
        {
            if (control.IsHandleCreated)
            {
                SendMessage(control.Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
            }
        }

        private static void EndControlRedraw(Control control)
        {
            if (control.IsHandleCreated)
            {
                SendMessage(control.Handle, WM_SETREDRAW, (IntPtr)1, IntPtr.Zero);
                control.Invalidate(true);
                control.Update();
            }
        }

        private static void BindGrid(DataGridView dgv, object dataSource, Action configureColumns)
        {
            BeginControlRedraw(dgv);
            dgv.SuspendLayout();
            try
            {
                dgv.DataSource = null;
                dgv.DataSource = dataSource;
                configureColumns();
            }
            finally
            {
                dgv.ResumeLayout(true);
                EndControlRedraw(dgv);
            }
        }

        private void ApplyCustomStyling()
        {
            Theme.StyleDataGridView(dgvRecent);
            Theme.EnableDoubleBuffering(pnlSidebar);
            Theme.EnableDoubleBuffering(pnlSidebarBottom);
            Theme.EnableDoubleBuffering(pnlTopBar);

            pnlContent.BackColor = Theme.Background;
            pnlContent.BackdropImage = Theme.LibraryBackdrop;
            pnlDashboardView.BackColor = Theme.Background;
            pnlDashboardView.BackdropImage = Theme.LibraryBackdrop;

            // Solid top bar styling with subtle bottom divider line
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.BackgroundImage = null;
            lblPageTitle.BackColor = Color.White;
            lblPageTitle.UseMnemonic = false;
            lblCurrentUser.BackColor = Color.White;
            AttachBorderLine(pnlTopBar, BorderSide.Bottom);

            // Style refresh button with smooth hover effect
            btnRefreshStats.Cursor = Cursors.Hand;
            btnRefreshStats.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 187, 208);
            btnRefreshStats.FlatAppearance.MouseDownBackColor = Theme.PrimarySoft;
            btnRefreshStats.MouseEnter += (s, e) => btnRefreshStats.BackColor = Color.FromArgb(248, 187, 208);
            btnRefreshStats.MouseLeave += (s, e) => btnRefreshStats.BackColor = Color.FromArgb(253, 237, 242);

            btnLogout.Cursor = Cursors.Hand;
            btnLogout.MouseEnter += (s, e) => btnLogout.BackColor = Color.FromArgb(254, 226, 226);
            btnLogout.MouseLeave += (s, e) => btnLogout.BackColor = Color.FromArgb(254, 242, 242);

            AttachBorderLine(pnlSidebar, BorderSide.Right);
            AttachBorderLine(pnlSidebarBottom, BorderSide.Right);
            pnlSidebar.Resize += (s, e) => LayoutSidebarNavigation();
            pnlTopBar.Resize += (s, e) => LayoutTopBarControls();
        }

        private static void AttachBorderLine(Control control, BorderSide side)
        {
            control.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Theme.BorderSubtle, 1))
                {
                    switch (side)
                    {
                        case BorderSide.Top:
                            e.Graphics.DrawLine(pen, 0, 0, control.Width, 0);
                            break;
                        case BorderSide.Bottom:
                            e.Graphics.DrawLine(pen, 0, control.Height - 1, control.Width, control.Height - 1);
                            break;
                        case BorderSide.Right:
                            e.Graphics.DrawLine(pen, control.Width - 1, 0, control.Width - 1, control.Height);
                            break;
                    }
                }
            };
        }

        private static Label CreateFieldLabel(string text, Point location, float fontSize = 8.5F)
        {
            return new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", fontSize, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 45, 66),
                Location = location,
                Text = text
            };
        }

        private static TextBox CreateFieldTextBox(Point location, int width, int tabIndex, bool readOnly = false, float fontSize = 9F)
        {
            return new TextBox
            {
                Font = new Font("Segoe UI", fontSize),
                Location = location,
                ReadOnly = readOnly,
                Size = new Size(width, 31),
                TabIndex = tabIndex
            };
        }

        public void ShowCurrentUser()
        {
            var user = Session.CurrentUser;
            if (user != null)
            {
                lblCurrentUser.Text = !string.IsNullOrWhiteSpace(user.FullName) ? user.FullName : user.Username;
                lblUserRoleBadge.Visible = false;

                // Enforce 3-Tier Hierarchy Permissions
                btnUsers.Visible = Access.CanManageUsers(user.Role);
                btnMembers.Visible = Access.CanManageMembers(user.Role);
                btnBorrowReturn.Visible = Access.CanIssueAndReturn(user.Role);

                pnlTopBar.Visible = true;
                lblBrandTitle.Visible = false;
                lblBrandSubtitle.Visible = false;

                if (user.Role == UserRole.User)
                {
                    lblPageTitle.Text = "Student Library Portal";
                    btnDashboard.Text = "Dashboard";
                    btnBooks.Text = "Borrow Books";
                    btnHistory.Text = "My Borrowed Books";
                    secRecentActivity.Title = "My Borrowed Books & Overdue Dates";
                }
                else if (user.Role == UserRole.Librarian)
                {
                    lblPageTitle.Text = "Circulation & Catalog Dashboard";
                    btnDashboard.Text = "Dashboard";
                    btnBooks.Text = "Books Catalog";
                    btnBorrowReturn.Text = "Borrow & Return";
                    btnMembers.Text = "Members";
                    btnHistory.Text = "Transactions";
                    secRecentActivity.Title = "Circulation Activity & Recent Transactions";
                }
                else
                {
                    lblPageTitle.Text = "System Administrator Dashboard";
                    btnDashboard.Text = "Dashboard";
                    btnBooks.Text = "Books Catalog";
                    btnBorrowReturn.Text = "Borrow & Return";
                    btnMembers.Text = "Members";
                    btnHistory.Text = "Transactions";
                    btnUsers.Text = "User Management";
                    secRecentActivity.Title = "Circulation Activity & Recent Transactions";
                }

                LayoutSidebarNavigation();
                LayoutTopBarControls();
                ConfigureDashboardLayout(user.Role);
            }
            else
            {
                lblCurrentUser.Text = "Guest";
                lblUserRoleBadge.Visible = false;
                LayoutSidebarNavigation();
                LayoutTopBarControls();
            }
        }

        private void LayoutSidebarNavigation()
        {
            int leftPad = pnlSidebarBottom.Padding.Left;
            int rightPad = pnlSidebarBottom.Padding.Right;
            int btnWidth = Math.Max(120, pnlSidebar.ClientSize.Width - leftPad - rightPad);

            int btnHeight = Math.Max(42, (int)Math.Ceiling(btnDashboard.Font.GetHeight() * 2.5f));
            int gap = Math.Max(10, pnlSidebarBottom.Padding.Top);
            int y = Math.Max(16, pnlSidebarBottom.Padding.Top + 6);

            var navButtons = new[] { btnDashboard, btnBooks, btnBorrowReturn, btnMembers, btnHistory, btnUsers };

            pnlSidebar.SuspendLayout();
            foreach (var btn in navButtons)
            {
                btn.Cursor = Cursors.Hand;
                btn.UseMnemonic = false;
                if (!btn.Visible) continue;
                btn.Location = new Point(leftPad, y);
                btn.Size = new Size(btnWidth, btnHeight);
                y += btnHeight + gap;
            }
            pnlSidebar.ResumeLayout(true);
        }

        private void LayoutTopBarControls()
        {
            if (pnlTopBar.ClientSize.Width <= 0) return;

            Size textSize = TextRenderer.MeasureText(btnRefreshStats.Text, btnRefreshStats.Font);
            int btnWidth = Math.Max(104, textSize.Width + 28);
            int btnHeight = Math.Max(30, Math.Min(pnlTopBar.ClientSize.Height - 12, textSize.Height + 14));
            int rightMargin = 18;

            btnRefreshStats.Size = new Size(btnWidth, btnHeight);
            btnRefreshStats.Location = new Point(
                pnlTopBar.ClientSize.Width - btnWidth - rightMargin,
                (pnlTopBar.ClientSize.Height - btnHeight) / 2);

            int userLeft = Math.Max(lblPageTitle.Right + 16, btnRefreshStats.Left - lblCurrentUser.Width - 14);
            int userWidth = Math.Max(120, btnRefreshStats.Left - userLeft - 14);
            lblCurrentUser.Location = new Point(userLeft, (pnlTopBar.ClientSize.Height - lblCurrentUser.Height) / 2);
            lblCurrentUser.Size = new Size(userWidth, lblCurrentUser.Height);

            lblPageTitle.Location = new Point(lblPageTitle.Left, (pnlTopBar.ClientSize.Height - lblPageTitle.Height) / 2);
        }

        private void ConfigureDashboardLayout(UserRole role)
        {
            tlpMetrics.SuspendLayout();
            tlpMetrics.Controls.Clear();
            tlpMetrics.ColumnStyles.Clear();
            tlpMetrics.RowStyles.Clear();

            const int rowHeight = 110;

            if (role == UserRole.User)
            {
                tlpMetrics.ColumnCount = 4;
                tlpMetrics.RowCount = 1;
                tlpMetrics.Height = rowHeight + tlpMetrics.Padding.Bottom;

                tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                tlpMetrics.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));

                cardTotalBooks.Title = "MY BORROWED BOOKS";
                cardTotalBooks.Subtitle = "Currently in your possession";
                cardTotalBooks.IconName = "borrowreturn";
                cardTotalBooks.AccentColor = Theme.Primary;

                cardAvailableBooks.Title = "MY OVERDUE BOOKS";
                cardAvailableBooks.Subtitle = "Requires return to desk";
                cardAvailableBooks.IconName = "warning";
                cardAvailableBooks.AccentColor = Theme.Danger;

                cardBorrowedBooks.Title = "TOTAL READ & BORROWED";
                cardBorrowedBooks.Subtitle = "Lifetime borrow records";
                cardBorrowedBooks.IconName = "history";
                cardBorrowedBooks.AccentColor = Color.FromArgb(124, 58, 237);

                cardOverdueBooks.Title = "CATALOG AVAILABLE";
                cardOverdueBooks.Subtitle = "Books ready on shelves";
                cardOverdueBooks.IconName = "books";
                cardOverdueBooks.AccentColor = Color.FromArgb(22, 101, 52);

                tlpMetrics.Controls.Add(cardTotalBooks, 0, 0);
                tlpMetrics.Controls.Add(cardAvailableBooks, 1, 0);
                tlpMetrics.Controls.Add(cardBorrowedBooks, 2, 0);
                tlpMetrics.Controls.Add(cardOverdueBooks, 3, 0);
            }
            else if (role == UserRole.Librarian)
            {
                tlpMetrics.ColumnCount = 3;
                tlpMetrics.RowCount = 2;
                tlpMetrics.Height = (2 * rowHeight) + tlpMetrics.Padding.Bottom;

                tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
                tlpMetrics.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));
                tlpMetrics.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));

                cardTotalBooks.Title = "TOTAL VOLUMES";
                cardTotalBooks.Subtitle = "Collection catalog volume";
                cardTotalBooks.IconName = "books";
                cardTotalBooks.AccentColor = Color.FromArgb(216, 27, 96);

                cardAvailableBooks.Title = "SHELF AVAILABLE";
                cardAvailableBooks.Subtitle = "Ready for patron checkout";
                cardAvailableBooks.IconName = "books";
                cardAvailableBooks.AccentColor = Color.FromArgb(22, 101, 52);

                cardBorrowedBooks.Title = "ON CIRCULATION";
                cardBorrowedBooks.Subtitle = "Currently checked out";
                cardBorrowedBooks.IconName = "borrowreturn";
                cardBorrowedBooks.AccentColor = Color.FromArgb(233, 30, 99);

                cardOverdueBooks.Title = "OVERDUE BOOKS";
                cardOverdueBooks.Subtitle = "Requires return follow-up";
                cardOverdueBooks.IconName = "warning";
                cardOverdueBooks.AccentColor = Color.FromArgb(185, 28, 28);

                cardTotalMembers.Title = "REGISTERED PATRONS";
                cardTotalMembers.Subtitle = "Enrolled library members";
                cardTotalMembers.IconName = "members";
                cardTotalMembers.AccentColor = Color.FromArgb(173, 20, 87);

                cardExtra.Title = "COMPLETED RETURNS";
                cardExtra.Subtitle = "Successfully returned books";
                cardExtra.IconName = "history";
                cardExtra.AccentColor = Color.FromArgb(2, 132, 199);

                tlpMetrics.Controls.Add(cardTotalBooks, 0, 0);
                tlpMetrics.Controls.Add(cardAvailableBooks, 1, 0);
                tlpMetrics.Controls.Add(cardBorrowedBooks, 2, 0);
                tlpMetrics.Controls.Add(cardOverdueBooks, 0, 1);
                tlpMetrics.Controls.Add(cardTotalMembers, 1, 1);
                tlpMetrics.Controls.Add(cardExtra, 2, 1);
            }
            else
            {
                tlpMetrics.ColumnCount = 3;
                tlpMetrics.RowCount = 2;
                tlpMetrics.Height = (2 * rowHeight) + tlpMetrics.Padding.Bottom;

                tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
                tlpMetrics.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));
                tlpMetrics.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));

                cardTotalBooks.Title = "TOTAL VOLUMES";
                cardTotalBooks.Subtitle = "Complete catalog volume";
                cardTotalBooks.IconName = "books";
                cardTotalBooks.AccentColor = Color.FromArgb(216, 27, 96);

                cardAvailableBooks.Title = "SHELF AVAILABLE";
                cardAvailableBooks.Subtitle = "Ready on library shelves";
                cardAvailableBooks.IconName = "books";
                cardAvailableBooks.AccentColor = Color.FromArgb(22, 101, 52);

                cardBorrowedBooks.Title = "ON CIRCULATION";
                cardBorrowedBooks.Subtitle = "Books currently borrowed";
                cardBorrowedBooks.IconName = "borrowreturn";
                cardBorrowedBooks.AccentColor = Color.FromArgb(233, 30, 99);

                cardOverdueBooks.Title = "OVERDUE BOOKS";
                cardOverdueBooks.Subtitle = "Requires return follow-up";
                cardOverdueBooks.IconName = "warning";
                cardOverdueBooks.AccentColor = Color.FromArgb(185, 28, 28);

                cardTotalMembers.Title = "REGISTERED PATRONS";
                cardTotalMembers.Subtitle = "Students and faculty";
                cardTotalMembers.IconName = "members";
                cardTotalMembers.AccentColor = Color.FromArgb(173, 20, 87);

                cardExtra.Title = "SYSTEM USERS";
                cardExtra.Subtitle = "Admin & staff accounts";
                cardExtra.IconName = "members";
                cardExtra.AccentColor = Color.FromArgb(79, 70, 229);

                tlpMetrics.Controls.Add(cardTotalBooks, 0, 0);
                tlpMetrics.Controls.Add(cardAvailableBooks, 1, 0);
                tlpMetrics.Controls.Add(cardBorrowedBooks, 2, 0);
                tlpMetrics.Controls.Add(cardOverdueBooks, 0, 1);
                tlpMetrics.Controls.Add(cardTotalMembers, 1, 1);
                tlpMetrics.Controls.Add(cardExtra, 2, 1);
            }

            tlpMetrics.ResumeLayout(true);
        }

        public void LoadDashboard()
        {
            try
            {
                var role = Session.CurrentUser?.Role ?? UserRole.User;

                if (role == UserRole.User)
                {
                    var member = Database.GetMemberByEmail(Session.CurrentUser?.Email ?? "")
                                 ?? Database.GetMemberByCode("LIB-M1001");
                    int memberId = member?.Id ?? 1;
                    var userStats = Database.GetUserDashboardStats(memberId);

                    cardTotalBooks.Value = userStats.MyBorrowedBooks.ToString("N0");
                    cardTotalBooks.Subtitle = userStats.MyBorrowedBooks == 1 ? "1 book currently checked out" : $"{userStats.MyBorrowedBooks} books currently checked out";

                    cardAvailableBooks.Value = userStats.MyOverdueBooks.ToString("N0");
                    cardAvailableBooks.Subtitle = userStats.MyOverdueBooks > 0 ? "Requires return to library" : "All books within overdue date";
                    cardAvailableBooks.AccentColor = userStats.MyOverdueBooks > 0 ? Theme.Danger : Theme.Success;

                    cardBorrowedBooks.Value = userStats.MyTotalHistory.ToString("N0");
                    cardBorrowedBooks.Subtitle = "Lifetime borrow records";

                    cardOverdueBooks.Value = userStats.TotalCatalogAvailable.ToString("N0");
                    cardOverdueBooks.Subtitle = "Ready on library shelves";

                    BindGrid(dgvRecent, Database.GetTransactions(memberId: memberId), FormatRecentGrid);
                }
                else
                {
                    var stats = Database.GetDashboardStats();

                    cardTotalBooks.Value = stats.TotalBooks.ToString("N0");
                    cardAvailableBooks.Value = stats.AvailableBooks.ToString("N0");
                    cardBorrowedBooks.Value = stats.BorrowedBooks.ToString("N0");
                    cardOverdueBooks.Value = stats.OverdueBooks.ToString("N0");
                    cardTotalMembers.Value = stats.TotalMembers.ToString("N0");

                    if (role == UserRole.Admin)
                    {
                        cardExtra.Value = stats.TotalUsers.ToString("N0");
                    }
                    else
                    {
                        cardExtra.Value = stats.TotalReturned.ToString("N0");
                    }

                    BindGrid(dgvRecent, Database.GetTransactions(), FormatRecentGrid);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error refreshing dashboard metrics: " + ex.Message, "Dashboard Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FormatRecentGrid()
        {
            try
            {
                if (dgvRecent.Columns.Count == 0) return;

                bool isStudent = Session.IsUser;

                foreach (DataGridViewColumn col in dgvRecent.Columns)
                {
                    string prop = col.DataPropertyName ?? col.Name ?? "";

                    if (string.Equals(prop, "Id", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(prop, "Status", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(prop, "FineAmount", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(prop, "IssuerName", StringComparison.OrdinalIgnoreCase))
                    {
                        col.Visible = false;
                    }
                    else if (isStudent && (string.Equals(prop, "MemberName", StringComparison.OrdinalIgnoreCase) ||
                                           string.Equals(prop, "MemberCode", StringComparison.OrdinalIgnoreCase)))
                    {
                        col.Visible = false;
                    }
                    else if (string.Equals(prop, "TransactionCode", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "Code";
                        col.FillWeight = 95;
                        col.MinimumWidth = 80;
                    }
                    else if (string.Equals(prop, "BookTitle", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "Book Title";
                        col.FillWeight = 185;
                        col.MinimumWidth = 140;
                    }
                    else if (string.Equals(prop, "ISBN", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "ISBN";
                        col.FillWeight = 105;
                        col.MinimumWidth = 90;
                    }
                    else if (string.Equals(prop, "MemberName", StringComparison.OrdinalIgnoreCase))
                    {
                        col.Visible = true;
                        col.HeaderText = "Borrower";
                        col.FillWeight = 125;
                        col.MinimumWidth = 100;
                    }
                    else if (string.Equals(prop, "MemberCode", StringComparison.OrdinalIgnoreCase))
                    {
                        col.Visible = true;
                        col.HeaderText = "Member ID";
                        col.FillWeight = 90;
                        col.MinimumWidth = 80;
                    }
                    else if (string.Equals(prop, "IssueDate", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = isStudent ? "Borrowed" : "Issued";
                        col.FillWeight = 100;
                        col.MinimumWidth = 85;
                    }
                    else if (string.Equals(prop, "DueDate", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "Overdue";
                        col.FillWeight = 100;
                        col.MinimumWidth = 85;
                    }
                    else if (string.Equals(prop, "ReturnDate", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "Returned";
                        col.FillWeight = 80;
                        col.MinimumWidth = 70;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error formatting recent grid: " + ex.Message);
            }
        }

        private void ShowView(AppView view)
        {
            var role = Session.CurrentUser?.Role ?? UserRole.User;

            if (view == AppView.Members && !Access.CanManageMembers(role))
            {
                MessageBox.Show("Access Denied: Only Library Personnel and Administrators can manage members.", "Security Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (view == AppView.BorrowReturn && !Access.CanIssueAndReturn(role))
            {
                MessageBox.Show("Access Denied: Only Library Staff can operate the circulation desk.", "Security Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (view == AppView.Users && !Access.CanManageUsers(role))
            {
                MessageBox.Show("Access Denied: Only Administrators can access User Account Management.", "Security Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_hasLoadedInitialView && _currentView == view)
            {
                RefreshCurrentView();
                return;
            }

            _hasLoadedInitialView = true;
            _currentView = view;

            UpdatePageTitle(view, role);
            UpdateSidebarHighlight(view);
            if (pnlTopBar.IsHandleCreated) pnlTopBar.Update();
            if (pnlSidebar.IsHandleCreated) pnlSidebar.Update();

            BeginControlRedraw(pnlContent);
            pnlContent.SuspendLayout();
            try
            {
                pnlDashboardView.Visible = view == AppView.Dashboard;
                pnlBooksView.Visible = view == AppView.Books;
                pnlBorrowReturnView.Visible = view == AppView.BorrowReturn;
                pnlMembersView.Visible = view == AppView.Members;
                pnlHistoryView.Visible = view == AppView.History;
                pnlUsersView.Visible = view == AppView.Users;
            }
            finally
            {
                pnlContent.ResumeLayout(true);
            }

            RefreshCurrentView();
            EndControlRedraw(pnlContent);
        }

        private void UpdatePageTitle(AppView view, UserRole role)
        {
            lblPageTitle.Text = view switch
            {
                AppView.Dashboard => role switch
                {
                    UserRole.User => "Student Library Portal",
                    UserRole.Librarian => "Circulation & Catalog Dashboard",
                    _ => "System Administrator Dashboard"
                },
                AppView.Books => role == UserRole.User ? "Borrow Books" : "Books Catalog",
                AppView.BorrowReturn => "Borrow & Return",
                AppView.Members => "Members & Digital ID Badges",
                AppView.History => role == UserRole.User ? "My Borrowed Books" : "Circulation History & Audit Trail",
                AppView.Users => "User Account Management (Admin Only)",
                _ => "Dashboard"
            };
        }

        private void UpdateSidebarHighlight(AppView activeView)
        {
            var navButtons = new (AppView View, Button Button)[]
            {
                (AppView.Dashboard, btnDashboard),
                (AppView.Books, btnBooks),
                (AppView.BorrowReturn, btnBorrowReturn),
                (AppView.Members, btnMembers),
                (AppView.History, btnHistory),
                (AppView.Users, btnUsers)
            };

            foreach (var (view, btn) in navButtons)
            {
                bool isActive = view == activeView;
                btn.UseVisualStyleBackColor = false;
                btn.BackColor = isActive ? Theme.PrimaryLight : Color.White;
                btn.ForeColor = isActive ? Theme.PrimaryDark : Theme.TextPrimary;
                btn.FlatAppearance.BorderColor = isActive ? Theme.Primary : Color.Maroon;
                btn.FlatAppearance.MouseOverBackColor = isActive ? Theme.PrimaryLight : Color.FromArgb(255, 245, 248);
                btn.FlatAppearance.MouseDownBackColor = Theme.PrimarySoft;
            }
        }

        private void RefreshCurrentView()
        {
            switch (_currentView)
            {
                case AppView.Dashboard:
                    LoadDashboard();
                    break;
                case AppView.Books:
                    EnsureBookCategoriesLoaded();
                    ApplyBooksRolePermissions();
                    LoadBooks();
                    break;
                case AppView.BorrowReturn:
                    UpdateDueDatePreview();
                    if (_isReturnTabActive)
                    {
                        LoadActiveLoans();
                    }
                    break;
                case AppView.Members:
                    ApplyMembersRolePermissions();
                    LoadMembers();
                    break;
                case AppView.History:
                    LoadHistory();
                    break;
                case AppView.Users:
                    LoadUsers();
                    break;
            }
        }

        private void WireNavigationEvents()
        {
            btnDashboard.Click += (s, e) => ShowView(AppView.Dashboard);
            btnBooks.Click += BtnBooks_Click;
            btnMembers.Click += BtnMembers_Click;
            btnBorrowReturn.Click += BtnBorrowReturn_Click;
            btnHistory.Click += BtnHistory_Click;
            btnUsers.Click += BtnUsers_Click;
            btnLogout.Click += BtnLogout_Click;
            btnRefreshStats.Click += (s, e) => RefreshCurrentView();

            // Interactive card navigation based on role
            cardTotalBooks.Click += (s, e) =>
            {
                if (Session.IsUser) BtnHistory_Click(s, e);
                else BtnBooks_Click(s, e);
            };
            cardAvailableBooks.Click += (s, e) =>
            {
                if (Session.IsUser) BtnHistory_Click(s, e);
                else BtnBooks_Click(s, e);
            };
            cardBorrowedBooks.Click += (s, e) =>
            {
                if (Session.IsUser) BtnHistory_Click(s, e);
                else BtnBorrowReturn_Click(s, e);
            };
            cardOverdueBooks.Click += (s, e) =>
            {
                if (Session.IsUser) BtnBooks_Click(s, e);
                else BtnHistory_Click(s, e);
            };
            cardTotalMembers.Click += (s, e) => { if (!Session.IsUser) BtnMembers_Click(s, e); };
            cardExtra.Click += (s, e) =>
            {
                if (Session.IsAdmin) BtnUsers_Click(s, e);
                else if (Session.IsLibrarian) BtnHistory_Click(s, e);
            };
        }

        private void BtnBooks_Click(object? sender, EventArgs e)
        {
            ShowView(AppView.Books);
        }

        private void BtnMembers_Click(object? sender, EventArgs e)
        {
            ShowView(AppView.Members);
        }

        private void BtnBorrowReturn_Click(object? sender, EventArgs e)
        {
            ShowView(AppView.BorrowReturn);
        }

        private void BtnHistory_Click(object? sender, EventArgs e)
        {
            ShowView(AppView.History);
        }

        private void BtnUsers_Click(object? sender, EventArgs e)
        {
            ShowView(AppView.Users);
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to sign out?", "Confirm Sign Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
