using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class MainForm
    {
        private int _selectedMemberId = 0;

        private BufferedPanel pnlMembersView = null!;
        private Label lblMembersSearchRef = null!;
        private TextBox txtMembersSearch = null!;
        private DataGridView dgvMembers = null!;
        private SectionBox secMemberDetails = null!;
        private TextBox txtMemberCode = null!;
        private Button btnGenerateMemberCode = null!;
        private TextBox txtMemberFullName = null!;
        private TextBox txtMemberEmail = null!;
        private TextBox txtMemberPhone = null!;
        private TextBox txtMemberAddress = null!;
        private ComboBox cmbMemberType = null!;
        private ComboBox cmbMemberStatus = null!;
        private Button btnMemberAdd = null!;
        private Button btnMemberUpdate = null!;
        private Button btnMemberDelete = null!;
        private Button btnMemberClear = null!;

        private void InitializeMembersView()
        {
            pnlMembersView = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                Size = new Size(1371, 1098),
                BackColor = Theme.Background,
                Visible = false,
                Name = "pnlMembersView"
            };

            var pnlMembersFilter = new BufferedPanel
            {
                Dock = DockStyle.Top,
                Size = new Size(1371, 83),
                BackColor = Color.White,
                Name = "pnlMembersFilter"
            };
            AttachBorderLine(pnlMembersFilter, BorderSide.Bottom);

            lblMembersSearchRef = CreateFieldLabel("🔍 Search Members:", new Point(24, 27), 9F);
            txtMembersSearch = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(198, 21),
                Size = new Size(460, 33),
                PlaceholderText = "Search by code, full name, or email...",
                Name = "txtMembersSearch",
                TabIndex = 1
            };

            pnlMembersFilter.Controls.Add(txtMembersSearch);
            pnlMembersFilter.Controls.Add(lblMembersSearchRef);

            var pnlMembersBody = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 20, 24, 24),
                BackColor = Theme.Background,
                BackdropImage = Theme.LibraryBackdrop
            };

            dgvMembers = new DataGridView
            {
                Dock = DockStyle.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                Name = "dgvMembers",
                RowHeadersWidth = 62,
                TabIndex = 0
            };
            Theme.StyleDataGridView(dgvMembers);

            var pnlMembersSpacer = new Panel
            {
                Dock = DockStyle.Right,
                Width = 20,
                BackColor = Color.Transparent
            };

            secMemberDetails = new SectionBox
            {
                Dock = DockStyle.Right,
                Width = 550,
                AutoScroll = true,
                BackColor = Color.White,
                BorderRadius = 12,
                HeaderColor = Color.FromArgb(233, 30, 99),
                Padding = new Padding(23, 75, 23, 27),
                ShowHeaderBar = true,
                Title = "Member Profile & Details",
                Name = "secMemberDetails"
            };

            var lblMemberCode = CreateFieldLabel("Member Code:", new Point(29, 72));
            txtMemberCode = CreateFieldTextBox(new Point(29, 102), 352, 1);

            btnGenerateMemberCode = new Button
            {
                BackColor = Color.FromArgb(252, 228, 236),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(194, 24, 91),
                Location = new Point(394, 100),
                Size = new Size(126, 35),
                Text = "Auto Code",
                UseVisualStyleBackColor = false,
                TabIndex = 2
            };

            var lblMemberFullName = CreateFieldLabel("Full Name:", new Point(29, 151));
            txtMemberFullName = CreateFieldTextBox(new Point(29, 181), 491, 4);

            var lblMemberEmail = CreateFieldLabel("Email Address:", new Point(29, 230));
            txtMemberEmail = CreateFieldTextBox(new Point(29, 260), 491, 6);

            var lblMemberPhone = CreateFieldLabel("Phone:", new Point(29, 309));
            txtMemberPhone = CreateFieldTextBox(new Point(29, 339), 491, 8);

            var lblMemberAddress = CreateFieldLabel("Address:", new Point(29, 388));
            txtMemberAddress = new TextBox
            {
                Font = new Font("Segoe UI", 9F),
                Location = new Point(29, 418),
                Multiline = true,
                Size = new Size(491, 80),
                TabIndex = 10
            };

            var lblMemberType = CreateFieldLabel("Member Type:", new Point(29, 515));
            cmbMemberType = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F),
                FormattingEnabled = true,
                Location = new Point(29, 545),
                Size = new Size(236, 33),
                TabIndex = 12
            };
            cmbMemberType.Items.AddRange(new object[] { "Student", "Faculty", "Public" });
            cmbMemberType.SelectedIndex = 0;

            var lblMemberStatus = CreateFieldLabel("Membership Status:", new Point(284, 515));
            cmbMemberStatus = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F),
                FormattingEnabled = true,
                Location = new Point(284, 545),
                Size = new Size(236, 33),
                TabIndex = 14
            };
            cmbMemberStatus.Items.AddRange(new object[] { "Active", "Suspended", "Expired" });
            cmbMemberStatus.SelectedIndex = 0;

            btnMemberAdd = new Button
            {
                BackColor = Color.FromArgb(233, 30, 99),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(29, 617),
                Size = new Size(150, 58),
                Text = "+ Register",
                UseVisualStyleBackColor = false,
                TabIndex = 15
            };

            btnMemberUpdate = new Button
            {
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(233, 30, 99),
                Location = new Point(193, 617),
                Size = new Size(155, 58),
                Text = "Update",
                UseVisualStyleBackColor = false,
                TabIndex = 16
            };

            btnMemberDelete = new Button
            {
                BackColor = Color.FromArgb(255, 235, 238),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(198, 40, 40),
                Location = new Point(362, 617),
                Size = new Size(158, 58),
                Text = "Delete",
                UseVisualStyleBackColor = false,
                TabIndex = 17
            };

            btnMemberClear = new Button
            {
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(108, 117, 125),
                Location = new Point(29, 693),
                Size = new Size(491, 52),
                Text = "Clear Fields",
                UseVisualStyleBackColor = false,
                TabIndex = 18
            };

            Theme.StylePrimaryButton(btnMemberAdd);
            Theme.StyleSecondaryButton(btnMemberUpdate);
            Theme.StyleSecondaryButton(btnMemberClear);
            Theme.StyleSecondaryButton(btnGenerateMemberCode);

            secMemberDetails.Controls.AddRange(new Control[]
            {
                btnMemberClear, btnMemberDelete, btnMemberUpdate, btnMemberAdd,
                cmbMemberStatus, lblMemberStatus,
                cmbMemberType, lblMemberType,
                txtMemberAddress, lblMemberAddress,
                txtMemberPhone, lblMemberPhone,
                txtMemberEmail, lblMemberEmail,
                txtMemberFullName, lblMemberFullName,
                btnGenerateMemberCode, txtMemberCode, lblMemberCode
            });

            pnlMembersBody.Controls.Add(dgvMembers);
            pnlMembersBody.Controls.Add(pnlMembersSpacer);
            pnlMembersBody.Controls.Add(secMemberDetails);

            pnlMembersView.Controls.Add(pnlMembersBody);
            pnlMembersView.Controls.Add(pnlMembersFilter);
            pnlContent.Controls.Add(pnlMembersView);

            // Wire Members events
            txtMembersSearch.TextChanged += (s, e) => LoadMembers();
            dgvMembers.SelectionChanged += (s, e) =>
            {
                if (dgvMembers.CurrentRow != null && dgvMembers.CurrentRow.DataBoundItem is Member member)
                {
                    PopulateMemberFields(member);
                }
            };
            btnMemberAdd.Click += (s, e) => PerformAddMember();
            btnMemberUpdate.Click += (s, e) => PerformUpdateMember();
            btnMemberDelete.Click += (s, e) => PerformDeleteMember();
            btnMemberClear.Click += (s, e) => ClearMemberFields();
            btnGenerateMemberCode.Click += (s, e) =>
            {
                txtMemberCode.Text = $"LIB-M{DateTime.Now:MMddHHmm}";
            };
        }

        private void ApplyMembersRolePermissions()
        {
            var role = Session.CurrentUser?.Role ?? UserRole.User;
            bool canManage = Access.CanManageMembers(role);
            bool canDelete = Access.CanManageUsers(role);

            btnMemberAdd.Visible = canManage;
            btnMemberUpdate.Visible = canManage;
            btnMemberClear.Visible = canManage;
            btnMemberDelete.Visible = canDelete;
        }

        private void LoadMembers()
        {
            try
            {
                string search = txtMembersSearch.Text.Trim();
                var members = Database.GetMembers(search);
                BindGrid(dgvMembers, members, () =>
                {
                    foreach (DataGridViewColumn col in dgvMembers.Columns)
                    {
                        string prop = col.DataPropertyName ?? col.Name ?? "";
                        if (string.Equals(prop, "Id", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(prop, "Address", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(prop, "RegisteredAt", StringComparison.OrdinalIgnoreCase))
                        {
                            col.Visible = false;
                        }
                        else if (string.Equals(prop, "MemberCode", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Code";
                            col.FillWeight = 85;
                        }
                        else if (string.Equals(prop, "FullName", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Full Name";
                            col.FillWeight = 135;
                        }
                        else if (string.Equals(prop, "Email", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Email";
                            col.FillWeight = 135;
                        }
                        else if (string.Equals(prop, "Phone", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Phone";
                            col.FillWeight = 95;
                        }
                        else if (string.Equals(prop, "MemberType", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Type";
                            col.FillWeight = 70;
                        }
                        else if (string.Equals(prop, "Status", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Status";
                            col.FillWeight = 65;
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in LoadMembers: " + ex.Message);
            }
        }

        private void PopulateMemberFields(Member member)
        {
            _selectedMemberId = member.Id;
            txtMemberCode.Text = member.MemberCode;
            txtMemberFullName.Text = member.FullName;
            txtMemberEmail.Text = member.Email;
            txtMemberPhone.Text = member.Phone;
            txtMemberAddress.Text = member.Address;

            if (cmbMemberType.Items.Contains(member.MemberType)) cmbMemberType.SelectedItem = member.MemberType;
            if (cmbMemberStatus.Items.Contains(member.Status)) cmbMemberStatus.SelectedItem = member.Status;
        }

        private void ClearMemberFields()
        {
            _selectedMemberId = 0;
            dgvMembers?.ClearSelection();
            txtMemberCode.Clear();
            txtMemberFullName.Clear();
            txtMemberEmail.Clear();
            txtMemberPhone.Clear();
            txtMemberAddress.Clear();
            cmbMemberType.SelectedIndex = 0;
            cmbMemberStatus.SelectedIndex = 0;
        }

        private void PerformAddMember()
        {
            if (!ValidateMemberInputs()) return;

            var existing = Database.GetMemberByCode(txtMemberCode.Text.Trim());
            if (existing != null)
            {
                MessageBox.Show("A member with this code already exists in student records.", "Duplicate Code", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var member = BuildMemberFromInputs();
            if (Database.AddMember(member))
            {
                MessageBox.Show("Student/Faculty member registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMembers();
                ClearMemberFields();
            }
            else
            {
                MessageBox.Show("Failed to register member.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PerformUpdateMember()
        {
            if (_selectedMemberId <= 0)
            {
                MessageBox.Show("Please select a member to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateMemberInputs()) return;

            var member = BuildMemberFromInputs();
            member.Id = _selectedMemberId;

            if (Database.UpdateMember(member))
            {
                MessageBox.Show("Member details updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMembers();
            }
            else
            {
                MessageBox.Show("Failed to update member.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Member BuildMemberFromInputs()
        {
            return new Member
            {
                MemberCode = txtMemberCode.Text.Trim(),
                FullName = txtMemberFullName.Text.Trim(),
                Email = txtMemberEmail.Text.Trim(),
                Phone = txtMemberPhone.Text.Trim(),
                Address = txtMemberAddress.Text.Trim(),
                MemberType = cmbMemberType.SelectedItem?.ToString() ?? "Student",
                Status = cmbMemberStatus.SelectedItem?.ToString() ?? "Active"
            };
        }

        private void PerformDeleteMember()
        {
            if (_selectedMemberId <= 0)
            {
                MessageBox.Show("Please select a member to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var (activeCount, returnedCount) = Database.GetMemberTransactionCounts(_selectedMemberId);
            if (activeCount > 0)
            {
                MessageBox.Show(
                    $"Cannot delete member '{txtMemberFullName.Text}' because they currently have {activeCount} active borrowed or overdue book(s).\n\nPlease process all pending returns in Borrow & Return first.",
                    "Deletion Blocked",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string confirmPrompt = returnedCount > 0
                ? $"Member '{txtMemberFullName.Text}' has {returnedCount} completed transaction record(s) in circulation history.\nDeleting this member will also remove those past history records.\n\nAre you sure you want to permanently remove this member?"
                : $"Are you sure you want to remove member '{txtMemberFullName.Text}'?";

            if (MessageBox.Show(confirmPrompt, "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var (success, message) = Database.TryDeleteMember(_selectedMemberId);
                if (success)
                {
                    MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMembers();
                    ClearMemberFields();
                }
                else
                {
                    MessageBox.Show(message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateMemberInputs()
        {
            if (string.IsNullOrWhiteSpace(txtMemberCode.Text))
            {
                MessageBox.Show("Member code cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMemberCode.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtMemberFullName.Text))
            {
                MessageBox.Show("Member full name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMemberFullName.Focus();
                return false;
            }
            return true;
        }
    }
}
