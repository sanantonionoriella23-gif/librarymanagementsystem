using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class MainForm
    {
        private int _selectedUserId = 0;
        private string _selectedUsername = string.Empty;
        private bool _suppressUserSelectionChanged = false;

        private BufferedPanel pnlUsersView = null!;
        private DataGridView dgvUsers = null!;
        private SectionBox secUserDetails = null!;
        private TextBox txtUserUsername = null!;
        private TextBox txtUserFullName = null!;
        private TextBox txtUserEmail = null!;
        private ComboBox cmbUserRole = null!;
        private CheckBox chkUserIsActive = null!;
        private TextBox txtUserPassword = null!;
        private Button btnUserAdd = null!;
        private Button btnUserUpdate = null!;
        private Button btnUserResetPassword = null!;
        private Button btnUserDelete = null!;
        private Button btnUserClear = null!;

        private void InitializeUsersView()
        {
            pnlUsersView = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                Size = new Size(1371, 1098),
                Padding = new Padding(24, 20, 24, 24),
                BackColor = Theme.Background,
                BackdropImage = Theme.LibraryBackdrop,
                Visible = false,
                Name = "pnlUsersView"
            };

            dgvUsers = new DataGridView
            {
                Dock = DockStyle.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                Name = "dgvUsers",
                ReadOnly = true,
                RowHeadersWidth = 62,
                TabIndex = 0
            };
            Theme.StyleDataGridView(dgvUsers);

            var pnlUsersSpacer = new Panel
            {
                Dock = DockStyle.Right,
                Width = 20,
                BackColor = Color.Transparent
            };

            secUserDetails = new SectionBox
            {
                Dock = DockStyle.Right,
                Width = 550,
                AutoScroll = true,
                BackColor = Color.White,
                BorderRadius = 12,
                HeaderColor = Color.FromArgb(233, 30, 99),
                Padding = new Padding(23, 75, 23, 27),
                ShowHeaderBar = true,
                Title = "User Account Credentials & Roles",
                Name = "secUserDetails"
            };

            var lblUserUsername = CreateFieldLabel("Username:", new Point(29, 72));
            txtUserUsername = CreateFieldTextBox(new Point(29, 102), 491, 1, fontSize: 9.5F);

            var lblUserFullName = CreateFieldLabel("Full Name:", new Point(29, 150));
            txtUserFullName = CreateFieldTextBox(new Point(29, 180), 491, 3, fontSize: 9.5F);

            var lblUserEmail = CreateFieldLabel("Email:", new Point(29, 234));
            txtUserEmail = CreateFieldTextBox(new Point(29, 264), 491, 5, fontSize: 9.5F);

            var lblUserRole = CreateFieldLabel("Hierarchy Role:", new Point(29, 322));
            cmbUserRole = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                FormattingEnabled = true,
                Location = new Point(29, 355),
                Size = new Size(491, 33),
                TabIndex = 7
            };
            cmbUserRole.Items.AddRange(new object[] { "Admin", "Librarian", "User" });
            cmbUserRole.SelectedIndex = 1; // Default to Librarian

            var lblUserPassword = CreateFieldLabel("Password / New Pass:", new Point(29, 422));
            txtUserPassword = CreateFieldTextBox(new Point(29, 455), 491, 10, fontSize: 9.5F);

            chkUserIsActive = new CheckBox
            {
                AutoSize = true,
                Checked = true,
                CheckState = CheckState.Checked,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 125, 50),
                Location = new Point(29, 530),
                Text = "Account Active && Enabled",
                UseVisualStyleBackColor = true,
                TabIndex = 8
            };

            btnUserAdd = new Button
            {
                BackColor = Color.FromArgb(233, 30, 99),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(29, 597),
                Size = new Size(236, 60),
                Text = "+ Add User",
                UseVisualStyleBackColor = false,
                TabIndex = 11
            };

            btnUserUpdate = new Button
            {
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(233, 30, 99),
                Location = new Point(286, 597),
                Size = new Size(236, 60),
                Text = "Update User",
                UseVisualStyleBackColor = false,
                TabIndex = 12
            };

            btnUserResetPassword = new Button
            {
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(194, 24, 91),
                Location = new Point(29, 672),
                Size = new Size(236, 57),
                Text = "Reset Password",
                UseVisualStyleBackColor = false,
                TabIndex = 13
            };

            btnUserDelete = new Button
            {
                BackColor = Color.FromArgb(255, 235, 238),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(198, 40, 40),
                Location = new Point(286, 672),
                Size = new Size(236, 57),
                Text = "Delete User",
                UseVisualStyleBackColor = false,
                TabIndex = 14
            };

            btnUserClear = new Button
            {
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(108, 117, 125),
                Location = new Point(29, 747),
                Size = new Size(493, 50),
                Text = "Clear Fields",
                UseVisualStyleBackColor = false,
                TabIndex = 15
            };

            Theme.StylePrimaryButton(btnUserAdd);
            Theme.StyleSecondaryButton(btnUserUpdate);
            Theme.StyleSecondaryButton(btnUserResetPassword);
            Theme.StyleSecondaryButton(btnUserClear);

            secUserDetails.Controls.AddRange(new Control[]
            {
                btnUserClear, btnUserDelete, btnUserResetPassword, btnUserUpdate, btnUserAdd,
                txtUserPassword, lblUserPassword,
                chkUserIsActive,
                cmbUserRole, lblUserRole,
                txtUserEmail, lblUserEmail,
                txtUserFullName, lblUserFullName,
                txtUserUsername, lblUserUsername
            });

            pnlUsersView.Controls.Add(dgvUsers);
            pnlUsersView.Controls.Add(pnlUsersSpacer);
            pnlUsersView.Controls.Add(secUserDetails);
            pnlContent.Controls.Add(pnlUsersView);

            // Wire Users events
            dgvUsers.SelectionChanged += (s, e) =>
            {
                if (_suppressUserSelectionChanged) return;
                var row = dgvUsers.SelectedRows.Count > 0 ? dgvUsers.SelectedRows[0] : dgvUsers.CurrentRow;
                if (row != null && row.DataBoundItem is User user)
                {
                    PopulateUserFields(user);
                }
            };
            dgvUsers.CellClick += (s, e) =>
            {
                if (_suppressUserSelectionChanged || e.RowIndex < 0) return;
                if (dgvUsers.Rows[e.RowIndex].DataBoundItem is User user)
                {
                    PopulateUserFields(user);
                }
            };
            btnUserAdd.Click += (s, e) => PerformAddUser();
            btnUserUpdate.Click += (s, e) => PerformUpdateUser();
            btnUserResetPassword.Click += (s, e) => PerformResetPassword();
            btnUserDelete.Click += (s, e) => PerformDeleteUser();
            btnUserClear.Click += (s, e) => ClearUserFields();
        }

        private void LoadUsers()
        {
            try
            {
                int targetUserId = _selectedUserId;
                var list = Database.GetUsers();

                _suppressUserSelectionChanged = true;
                try
                {
                    BindGrid(dgvUsers, list, () =>
                    {
                        foreach (DataGridViewColumn col in dgvUsers.Columns)
                        {
                            string prop = col.DataPropertyName ?? col.Name ?? "";
                            if (string.Equals(prop, "PasswordHash", StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(prop, "CreatedAt", StringComparison.OrdinalIgnoreCase))
                            {
                                col.Visible = false;
                            }
                            else if (string.Equals(prop, "Id", StringComparison.OrdinalIgnoreCase))
                            {
                                col.HeaderText = "ID";
                                col.FillWeight = 40;
                            }
                            else if (string.Equals(prop, "Username", StringComparison.OrdinalIgnoreCase))
                            {
                                col.HeaderText = "Username";
                                col.FillWeight = 95;
                            }
                            else if (string.Equals(prop, "FullName", StringComparison.OrdinalIgnoreCase))
                            {
                                col.HeaderText = "Full Name";
                                col.FillWeight = 155;
                            }
                            else if (string.Equals(prop, "Email", StringComparison.OrdinalIgnoreCase))
                            {
                                col.HeaderText = "Email";
                                col.FillWeight = 155;
                            }
                            else if (string.Equals(prop, "Role", StringComparison.OrdinalIgnoreCase))
                            {
                                col.HeaderText = "Role";
                                col.FillWeight = 80;
                            }
                            else if (string.Equals(prop, "IsActive", StringComparison.OrdinalIgnoreCase))
                            {
                                col.HeaderText = "Active";
                                col.FillWeight = 60;
                            }
                        }
                    });

                    dgvUsers.ClearSelection();
                    dgvUsers.CurrentCell = null;

                    if (targetUserId > 0)
                    {
                        bool found = false;
                        foreach (DataGridViewRow row in dgvUsers.Rows)
                        {
                            if (row.DataBoundItem is User u && u.Id == targetUserId)
                            {
                                row.Selected = true;
                                foreach (DataGridViewCell cell in row.Cells)
                                {
                                    if (cell.Visible)
                                    {
                                        dgvUsers.CurrentCell = cell;
                                        break;
                                    }
                                }
                                PopulateUserFields(u);
                                found = true;
                                break;
                            }
                        }

                        if (!found)
                        {
                            ClearUserFields();
                        }
                    }
                    else
                    {
                        ClearUserFields();
                    }
                }
                finally
                {
                    _suppressUserSelectionChanged = false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in LoadUsers: " + ex.Message);
            }
        }

        private void PopulateUserFields(User user)
        {
            _selectedUserId = user.Id;
            _selectedUsername = user.Username;
            txtUserUsername.ReadOnly = false;
            txtUserUsername.Text = user.Username;
            txtUserFullName.Text = user.FullName;
            txtUserEmail.Text = user.Email;
            chkUserIsActive.Checked = user.IsActive;

            txtUserPassword.Clear();

            string roleStr = user.Role.ToString();
            if (cmbUserRole.Items.Contains(roleStr)) cmbUserRole.SelectedItem = roleStr;
        }

        private void ClearUserFields()
        {
            _selectedUserId = 0;
            _selectedUsername = string.Empty;
            if (dgvUsers != null)
            {
                bool prevSuppress = _suppressUserSelectionChanged;
                _suppressUserSelectionChanged = true;
                try
                {
                    dgvUsers.ClearSelection();
                    dgvUsers.CurrentCell = null;
                }
                finally
                {
                    _suppressUserSelectionChanged = prevSuppress;
                }
            }
            txtUserUsername.ReadOnly = false;
            txtUserUsername.Clear();
            txtUserFullName.Clear();
            txtUserEmail.Clear();
            txtUserPassword.Clear();
            chkUserIsActive.Checked = true;
            cmbUserRole.SelectedIndex = 1;
        }

        private void PerformAddUser()
        {
            string username = txtUserUsername.Text.Trim();
            string fullName = txtUserFullName.Text.Trim();
            string password = txtUserPassword.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Username cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Full Name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserFullName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Password is required for new accounts.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserPassword.Focus();
                return;
            }

            if (Database.UsernameExists(username))
            {
                MessageBox.Show($"Username '{username}' is already in use. Please choose a different username.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserUsername.Focus();
                return;
            }

            UserRole role = Enum.TryParse<UserRole>(cmbUserRole.SelectedItem?.ToString(), out var r) ? r : UserRole.User;

            var user = new User
            {
                Username = username,
                FullName = fullName,
                Email = txtUserEmail.Text.Trim(),
                Role = role,
                IsActive = chkUserIsActive.Checked
            };

            if (Database.AddUser(user, password))
            {
                MessageBox.Show($"User '{username}' created successfully as {role}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearUserFields();
                LoadUsers();
            }
            else
            {
                MessageBox.Show("Failed to create user. The username might already be in use.", "Creation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PerformUpdateUser()
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Please select a user to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string username = txtUserUsername.Text.Trim();
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Username cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserUsername.Focus();
                return;
            }

            string fullName = txtUserFullName.Text.Trim();
            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Full Name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserFullName.Focus();
                return;
            }

            if (Database.UsernameExists(username, _selectedUserId))
            {
                MessageBox.Show($"Username '{username}' is already in use by another account.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserUsername.Focus();
                return;
            }

            UserRole role = Enum.TryParse<UserRole>(cmbUserRole.SelectedItem?.ToString(), out var r) ? r : UserRole.User;

            if (_selectedUserId == Session.CurrentUser?.Id)
            {
                if (!chkUserIsActive.Checked)
                {
                    MessageBox.Show("You cannot deactivate your own currently logged-in account.", "Operation Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    chkUserIsActive.Checked = true;
                    return;
                }

                if (role != UserRole.Admin)
                {
                    MessageBox.Show("You cannot change the role of your own currently logged-in Admin account.", "Operation Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbUserRole.SelectedItem = UserRole.Admin.ToString();
                    return;
                }
            }

            var user = new User
            {
                Id = _selectedUserId,
                Username = username,
                FullName = fullName,
                Email = txtUserEmail.Text.Trim(),
                Role = role,
                IsActive = chkUserIsActive.Checked
            };

            if (Database.UpdateUser(user))
            {
                _selectedUsername = user.Username;
                if (Session.CurrentUser != null && Session.CurrentUser.Id == user.Id)
                {
                    Session.CurrentUser.Username = user.Username;
                    Session.CurrentUser.FullName = user.FullName;
                    Session.CurrentUser.Email = user.Email;
                    Session.CurrentUser.Role = user.Role;
                    Session.CurrentUser.IsActive = user.IsActive;
                    ShowCurrentUser();
                }

                MessageBox.Show("User profile updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            else
            {
                MessageBox.Show("Failed to update user profile.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PerformResetPassword()
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Please select a user to reset password.", "Selection required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string newPassword = txtUserPassword.Text.Trim();
            if (string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Please enter the new password in the password field.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserPassword.Focus();
                return;
            }

            string targetUsername = string.IsNullOrWhiteSpace(_selectedUsername) ? txtUserUsername.Text.Trim() : _selectedUsername;

            if (Database.ResetUserPassword(_selectedUserId, newPassword))
            {
                if (Session.CurrentUser != null && Session.CurrentUser.Id == _selectedUserId)
                {
                    Session.CurrentUser.PasswordHash = newPassword;
                }

                if (dgvUsers?.CurrentRow?.DataBoundItem is User rowUser && rowUser.Id == _selectedUserId)
                {
                    rowUser.PasswordHash = newPassword;
                }

                MessageBox.Show($"Password for '{targetUsername}' has been reset successfully!", "Password Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtUserPassword.Clear();
            }
            else
            {
                MessageBox.Show("Failed to reset password.", "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PerformDeleteUser()
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Please select a user to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string targetUsername = string.IsNullOrWhiteSpace(_selectedUsername) ? txtUserUsername.Text.Trim() : _selectedUsername;

            if (_selectedUserId == Session.CurrentUser?.Id)
            {
                MessageBox.Show("You cannot delete your own currently logged-in account.", "Operation Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int txCount = Database.GetUserTransactionCount(_selectedUserId);
            if (txCount > 0)
            {
                MessageBox.Show(
                    $"Cannot delete account '{targetUsername}' because it is referenced by {txCount} circulation transaction(s) in the audit trail.\n\nTo revoke access without removing history, uncheck 'Account Active & Enabled' and click Update User.",
                    "Deletion Blocked",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Are you sure you want to permanently delete account '{targetUsername}'?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var (success, message) = Database.TryDeleteUser(_selectedUserId);
                if (success)
                {
                    MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearUserFields();
                    LoadUsers();
                }
                else
                {
                    MessageBox.Show(message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
