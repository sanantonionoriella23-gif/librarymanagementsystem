using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class MainForm
    {
        private int _selectedBookId = 0;
        private bool _suppressBookFilterEvents = false;
        private bool _bookCategoriesLoaded = false;

        private BufferedPanel pnlBooksView = null!;
        private BufferedPanel pnlBooksFilter = null!;
        private Label lblBooksSearchRef = null!;
        private TextBox txtBooksSearch = null!;
        private Label lblBooksCatFilterRef = null!;
        private ComboBox cmbBooksCategoryFilter = null!;
        private DataGridView dgvBooks = null!;
        private SectionBox secBookDetails = null!;
        private TextBox txtBookIsbn = null!;
        private TextBox txtBookTitle = null!;
        private TextBox txtBookAuthor = null!;
        private ComboBox cmbBookCategory = null!;
        private TextBox txtBookPublisher = null!;
        private NumericUpDown numBookYear = null!;
        private NumericUpDown numBookTotalCopies = null!;
        private NumericUpDown numBookAvailableCopies = null!;
        private TextBox txtBookShelf = null!;
        private Button btnBookAdd = null!;
        private Button btnBookBorrow = null!;
        private Button btnBookUpdate = null!;
        private Button btnBookDelete = null!;
        private Button btnBookClear = null!;
        private Button btnBookPrintSpine = null!;

        private void InitializeBooksView()
        {
            pnlBooksView = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                Size = new Size(1371, 1098),
                BackColor = Theme.Background,
                Visible = false,
                Name = "pnlBooksView"
            };

            pnlBooksFilter = new BufferedPanel
            {
                Dock = DockStyle.Top,
                Size = new Size(1371, 83),
                BackColor = Color.White,
                Name = "pnlBooksFilter"
            };
            AttachBorderLine(pnlBooksFilter, BorderSide.Bottom);

            lblBooksSearchRef = CreateFieldLabel("🔍 Search Books:", new Point(24, 27), 9F);
            txtBooksSearch = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(176, 21),
                Size = new Size(400, 33),
                PlaceholderText = "Search by title, author, or ISBN...",
                Name = "txtBooksSearch",
                TabIndex = 1
            };

            lblBooksCatFilterRef = CreateFieldLabel("Category:", new Point(600, 27), 9F);
            cmbBooksCategoryFilter = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                FormattingEnabled = true,
                Location = new Point(698, 21),
                Size = new Size(300, 33),
                Name = "cmbBooksCategoryFilter",
                TabIndex = 3
            };

            pnlBooksFilter.Controls.Add(cmbBooksCategoryFilter);
            pnlBooksFilter.Controls.Add(lblBooksCatFilterRef);
            pnlBooksFilter.Controls.Add(txtBooksSearch);
            pnlBooksFilter.Controls.Add(lblBooksSearchRef);

            var pnlBooksBody = new BufferedPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 20, 24, 24),
                BackColor = Theme.Background,
                BackdropImage = Theme.LibraryBackdrop
            };

            dgvBooks = new DataGridView
            {
                Dock = DockStyle.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                Name = "dgvBooks",
                RowHeadersWidth = 62,
                TabIndex = 0
            };
            Theme.StyleDataGridView(dgvBooks);

            var pnlBooksSpacer = new Panel
            {
                Dock = DockStyle.Right,
                Width = 20,
                BackColor = Color.Transparent
            };

            secBookDetails = new SectionBox
            {
                Dock = DockStyle.Right,
                Width = 550,
                AutoScroll = true,
                BackColor = Color.White,
                BorderRadius = 12,
                HeaderColor = Color.FromArgb(233, 30, 99),
                Padding = new Padding(23, 75, 23, 27),
                ShowHeaderBar = true,
                Title = "Book Details & Shelf Location",
                Name = "secBookDetails"
            };

            var lblIsbn = CreateFieldLabel("ISBN:", new Point(29, 64));
            txtBookIsbn = CreateFieldTextBox(new Point(29, 92), 491, 1);

            var lblBookTitle = CreateFieldLabel("Book Title:", new Point(29, 136));
            txtBookTitle = CreateFieldTextBox(new Point(29, 164), 491, 3);

            var lblAuthor = CreateFieldLabel("Author(s):", new Point(29, 210));
            txtBookAuthor = CreateFieldTextBox(new Point(29, 238), 491, 5);

            var lblCategory = CreateFieldLabel("Category:", new Point(29, 284));
            cmbBookCategory = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F),
                FormattingEnabled = true,
                Location = new Point(29, 312),
                Size = new Size(491, 33),
                TabIndex = 7
            };

            var lblPublisher = CreateFieldLabel("Publisher:", new Point(29, 360));
            txtBookPublisher = CreateFieldTextBox(new Point(29, 388), 313, 9);

            var lblYear = CreateFieldLabel("Publish Year:", new Point(29, 434));
            numBookYear = new NumericUpDown
            {
                Font = new Font("Segoe UI", 9F),
                Location = new Point(29, 462),
                Size = new Size(314, 31),
                Minimum = 1800,
                Maximum = 2100,
                Value = 2024,
                TabIndex = 11
            };

            var lblTotal = CreateFieldLabel("Total Copies:", new Point(29, 508));
            numBookTotalCopies = new NumericUpDown
            {
                Font = new Font("Segoe UI", 9F),
                Location = new Point(29, 536),
                Size = new Size(150, 31),
                Minimum = 0,
                Maximum = 10000,
                TabIndex = 13
            };

            var lblAvailable = CreateFieldLabel("Available:", new Point(193, 508));
            numBookAvailableCopies = new NumericUpDown
            {
                Font = new Font("Segoe UI", 9F),
                Location = new Point(193, 536),
                Size = new Size(150, 31),
                Minimum = 0,
                Maximum = 10000,
                TabIndex = 15
            };

            btnBookPrintSpine = new Button
            {
                BackColor = Color.FromArgb(255, 247, 250),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(194, 24, 91),
                Location = new Point(364, 532),
                Size = new Size(157, 40),
                Text = "🖨️ Spine Label",
                UseVisualStyleBackColor = false,
                TabIndex = 25
            };

            var lblShelf = CreateFieldLabel("Shelf Location:", new Point(29, 582));
            txtBookShelf = CreateFieldTextBox(new Point(29, 610), 313, 17);

            btnBookAdd = new Button
            {
                BackColor = Color.FromArgb(233, 30, 99),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(29, 670),
                Size = new Size(143, 56),
                Text = "+ Add Book",
                UseVisualStyleBackColor = false,
                TabIndex = 18
            };

            btnBookUpdate = new Button
            {
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(233, 30, 99),
                Location = new Point(186, 670),
                Size = new Size(150, 56),
                Text = "Update",
                UseVisualStyleBackColor = false,
                TabIndex = 19
            };

            btnBookDelete = new Button
            {
                BackColor = Color.FromArgb(255, 235, 238),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(198, 40, 40),
                Location = new Point(350, 670),
                Size = new Size(171, 56),
                Text = "Delete Book",
                UseVisualStyleBackColor = false,
                TabIndex = 20
            };

            btnBookClear = new Button
            {
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(108, 117, 125),
                Location = new Point(29, 742),
                Size = new Size(493, 50),
                Text = "Clear Fields",
                UseVisualStyleBackColor = false,
                TabIndex = 21
            };

            btnBookBorrow = new Button
            {
                BackColor = Color.FromArgb(216, 27, 96),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(29, 670),
                Size = new Size(493, 66),
                Text = "📖 Borrow This Book (14 Days)",
                UseVisualStyleBackColor = false,
                TabIndex = 26
            };

            Theme.StylePrimaryButton(btnBookAdd);
            Theme.StylePrimaryButton(btnBookBorrow);
            Theme.StyleSecondaryButton(btnBookUpdate);
            Theme.StyleSecondaryButton(btnBookClear);
            Theme.StyleSecondaryButton(btnBookPrintSpine);

            secBookDetails.Controls.AddRange(new Control[]
            {
                btnBookPrintSpine, btnBookClear, btnBookDelete, btnBookUpdate, btnBookAdd, btnBookBorrow,
                txtBookShelf, lblShelf,
                numBookAvailableCopies, lblAvailable,
                numBookTotalCopies, lblTotal,
                numBookYear, lblYear,
                txtBookPublisher, lblPublisher,
                cmbBookCategory, lblCategory,
                txtBookAuthor, lblAuthor,
                txtBookTitle, lblBookTitle,
                txtBookIsbn, lblIsbn
            });

            pnlBooksBody.Controls.Add(dgvBooks);
            pnlBooksBody.Controls.Add(pnlBooksSpacer);
            pnlBooksBody.Controls.Add(secBookDetails);

            pnlBooksView.Controls.Add(pnlBooksBody);
            pnlBooksView.Controls.Add(pnlBooksFilter);
            pnlContent.Controls.Add(pnlBooksView);

            // Wire Books View events
            txtBooksSearch.TextChanged += (s, e) => { if (!_suppressBookFilterEvents) LoadBooks(); };
            cmbBooksCategoryFilter.SelectedIndexChanged += (s, e) => { if (!_suppressBookFilterEvents) LoadBooks(); };
            dgvBooks.SelectionChanged += (s, e) =>
            {
                if (dgvBooks.CurrentRow != null && dgvBooks.CurrentRow.DataBoundItem is Book book)
                {
                    PopulateBookFields(book);
                }
            };
            btnBookAdd.Click += (s, e) => PerformAddBook();
            btnBookBorrow.Click += BtnBorrowBook_Click;
            btnBookUpdate.Click += (s, e) => PerformUpdateBook();
            btnBookDelete.Click += (s, e) => PerformDeleteBook();
            btnBookClear.Click += (s, e) => ClearBookFields();
            btnBookPrintSpine.Click += (s, e) => PrintSpineLabel();
        }

        private void EnsureBookCategoriesLoaded()
        {
            if (_bookCategoriesLoaded) return;
            _bookCategoriesLoaded = true;
            LoadBookCategories();
        }

        private void ApplyBooksRolePermissions()
        {
            var role = Session.CurrentUser?.Role ?? UserRole.User;
            bool canManage = Access.CanManageBooks(role);
            bool canDelete = Access.CanDeleteBooks(role);

            if (role == UserRole.User)
            {
                btnBookAdd.Visible = false;
                btnBookUpdate.Visible = false;
                btnBookDelete.Visible = false;
                btnBookClear.Visible = false;
                btnBookBorrow.Visible = true;

                txtBookIsbn.ReadOnly = true;
                txtBookTitle.ReadOnly = true;
                txtBookAuthor.ReadOnly = true;
                txtBookPublisher.ReadOnly = true;
                txtBookShelf.ReadOnly = true;
                numBookYear.Enabled = false;
                numBookTotalCopies.Enabled = false;
                numBookAvailableCopies.Enabled = false;
                cmbBookCategory.Enabled = false;
                secBookDetails.Title = "Select a Book to Borrow";
            }
            else
            {
                btnBookAdd.Visible = canManage;
                btnBookUpdate.Visible = canManage;
                btnBookClear.Visible = canManage;
                btnBookDelete.Visible = canDelete;
                btnBookBorrow.Visible = false;

                txtBookIsbn.ReadOnly = false;
                txtBookTitle.ReadOnly = false;
                txtBookAuthor.ReadOnly = false;
                txtBookPublisher.ReadOnly = false;
                txtBookShelf.ReadOnly = false;
                numBookYear.Enabled = true;
                numBookTotalCopies.Enabled = true;
                numBookAvailableCopies.Enabled = true;
                cmbBookCategory.Enabled = true;
                secBookDetails.Title = "Book Details & Shelf Location";
            }
        }

        private void LoadBookCategories()
        {
            var categories = Database.GetCategories();
            _suppressBookFilterEvents = true;
            try
            {
                cmbBooksCategoryFilter.Items.Clear();
                cmbBooksCategoryFilter.Items.Add("All Categories");
                foreach (var cat in categories)
                {
                    cmbBooksCategoryFilter.Items.Add(cat);
                }
                cmbBooksCategoryFilter.SelectedIndex = 0;

                cmbBookCategory.Items.Clear();
                foreach (var cat in categories)
                {
                    cmbBookCategory.Items.Add(cat);
                }
                if (cmbBookCategory.Items.Count > 0) cmbBookCategory.SelectedIndex = 0;
            }
            finally
            {
                _suppressBookFilterEvents = false;
            }
        }

        private void LoadBooks()
        {
            try
            {
                string search = txtBooksSearch.Text.Trim();
                string category = cmbBooksCategoryFilter.SelectedItem?.ToString() ?? "All Categories";

                var books = Database.GetBooks(search, category);
                BindGrid(dgvBooks, books, () =>
                {
                    foreach (DataGridViewColumn col in dgvBooks.Columns)
                    {
                        string prop = col.DataPropertyName ?? col.Name ?? "";
                        if (string.Equals(prop, "Id", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(prop, "CreatedAt", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(prop, "Publisher", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(prop, "PublishYear", StringComparison.OrdinalIgnoreCase))
                        {
                            col.Visible = false;
                        }
                        else if (string.Equals(prop, "ISBN", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "ISBN";
                            col.FillWeight = 95;
                        }
                        else if (string.Equals(prop, "Title", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Title";
                            col.FillWeight = 175;
                        }
                        else if (string.Equals(prop, "Author", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Author";
                            col.FillWeight = 115;
                        }
                        else if (string.Equals(prop, "Category", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Category";
                            col.FillWeight = 100;
                        }
                        else if (string.Equals(prop, "AvailableCopies", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Avail";
                            col.FillWeight = 55;
                        }
                        else if (string.Equals(prop, "TotalCopies", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Total";
                            col.FillWeight = 55;
                        }
                        else if (string.Equals(prop, "ShelfLocation", StringComparison.OrdinalIgnoreCase))
                        {
                            col.HeaderText = "Shelf";
                            col.FillWeight = 65;
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in LoadBooks: " + ex.Message);
            }
        }

        private void PopulateBookFields(Book book)
        {
            _selectedBookId = book.Id;
            txtBookIsbn.Text = book.ISBN;
            txtBookTitle.Text = book.Title;
            txtBookAuthor.Text = book.Author;
            txtBookPublisher.Text = book.Publisher;
            txtBookShelf.Text = book.ShelfLocation;
            numBookYear.Value = Math.Min(Math.Max(book.PublishYear, numBookYear.Minimum), numBookYear.Maximum);
            numBookTotalCopies.Value = Math.Min(Math.Max(book.TotalCopies, numBookTotalCopies.Minimum), numBookTotalCopies.Maximum);
            numBookAvailableCopies.Value = Math.Min(Math.Max(book.AvailableCopies, numBookAvailableCopies.Minimum), numBookAvailableCopies.Maximum);

            if (cmbBookCategory.Items.Contains(book.Category))
            {
                cmbBookCategory.SelectedItem = book.Category;
            }
            else
            {
                cmbBookCategory.Items.Add(book.Category);
                cmbBookCategory.SelectedItem = book.Category;
            }

            if (Session.IsUser)
            {
                if (book.AvailableCopies > 0)
                {
                    btnBookBorrow.Enabled = true;
                    btnBookBorrow.Text = $"📖 Borrow \"{book.Title}\"";
                    btnBookBorrow.BackColor = Theme.Primary;
                }
                else
                {
                    btnBookBorrow.Enabled = false;
                    btnBookBorrow.Text = "✗ All Copies Checked Out";
                    btnBookBorrow.BackColor = Color.FromArgb(156, 163, 175);
                }
            }
        }

        private void PrintSpineLabel()
        {
            if (string.IsNullOrWhiteSpace(txtBookIsbn.Text) || string.IsNullOrWhiteSpace(txtBookTitle.Text))
            {
                MessageBox.Show("Please select or enter book information before creating a spine label.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int width = 360;
            int height = 500;
            using Bitmap label = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(label))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (Pen borderPen = new Pen(Theme.PrimaryDark, 3))
                {
                    g.DrawRectangle(borderPen, 6, 6, width - 12, height - 12);
                }

                using (SolidBrush headerBg = new SolidBrush(Theme.PrimaryLight))
                {
                    g.FillRectangle(headerBg, 8, 8, width - 16, 50);
                }

                using (Font schoolFont = new Font("Segoe UI", 9F, FontStyle.Bold))
                using (SolidBrush pinkBrush = new SolidBrush(Theme.PrimaryDark))
                {
                    g.DrawString("ATHENA STATE UNIVERSITY", schoolFont, pinkBrush, new PointF(18, 14));
                }

                using (Font subFont = new Font("Segoe UI", 7.5F))
                using (SolidBrush subBrush = new SolidBrush(Theme.TextSecondary))
                {
                    g.DrawString("LIBRARY & LEARNING RESOURCE CENTER", subFont, subBrush, new PointF(18, 32));
                }

                using (Font titleFont = new Font("Segoe UI", 10F, FontStyle.Bold))
                using (SolidBrush darkBrush = new SolidBrush(Theme.TextPrimary))
                {
                    g.DrawString(txtBookTitle.Text, titleFont, darkBrush, new RectangleF(18, 68, width - 36, 45));
                }

                using (Font authFont = new Font("Segoe UI", 8.5F))
                using (SolidBrush authBrush = new SolidBrush(Theme.TextSecondary))
                {
                    g.DrawString($"By: {txtBookAuthor.Text}", authFont, authBrush, new PointF(18, 118));
                }

                using (SolidBrush boxBg = new SolidBrush(Color.FromArgb(255, 247, 250)))
                using (Pen boxPen = new Pen(Theme.BorderSubtle, 1.5f))
                {
                    Rectangle box = new Rectangle(18, 145, width - 36, 60);
                    g.FillRectangle(boxBg, box);
                    g.DrawRectangle(boxPen, box);
                }

                using (Font callHeaderFont = new Font("Segoe UI", 7.5F, FontStyle.Bold))
                using (SolidBrush callHeaderBrush = new SolidBrush(Theme.PrimaryDark))
                {
                    g.DrawString("CALL NO. / ACCESSION LOCATION:", callHeaderFont, callHeaderBrush, new PointF(26, 152));
                }

                using (Font callFont = new Font("Segoe UI", 12F, FontStyle.Bold))
                using (SolidBrush callBrush = new SolidBrush(Theme.TextPrimary))
                {
                    g.DrawString(string.IsNullOrWhiteSpace(txtBookShelf.Text) ? "CIRC-GENERAL" : txtBookShelf.Text, callFont, callBrush, new PointF(26, 170));
                }

                using (SolidBrush tagBg = new SolidBrush(Color.FromArgb(245, 247, 250)))
                using (Pen tagPen = new Pen(Theme.BorderSubtle, 1.5f))
                {
                    Rectangle tagBox = new Rectangle(18, 230, width - 36, 120);
                    g.FillRectangle(tagBg, tagBox);
                    g.DrawRectangle(tagPen, tagBox);
                }

                using (Font isbnFont = new Font("Segoe UI", 12F, FontStyle.Bold))
                using (SolidBrush isbnBrush = new SolidBrush(Theme.TextPrimary))
                {
                    string isbnStr = $"ISBN: {txtBookIsbn.Text.Trim()}";
                    SizeF sz = g.MeasureString(isbnStr, isbnFont);
                    g.DrawString(isbnStr, isbnFont, isbnBrush, (width - sz.Width) / 2, 275);
                }

                using (Font footFont = new Font("Segoe UI", 7.5F))
                using (SolidBrush footBrush = new SolidBrush(Theme.TextSecondary))
                {
                    g.DrawString("PROPERTY OF UNIVERSITY LIBRARY • DO NOT REMOVE", footFont, footBrush, new PointF(24, 455));
                }
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image (*.png)|*.png";
                sfd.FileName = $"SPINE_LABEL_{txtBookIsbn.Text.Trim().Replace("-", "_")}.png";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    label.Save(sfd.FileName, ImageFormat.Png);
                    MessageBox.Show("Official Library Book Spine Label created and saved to:\n" + sfd.FileName, "Spine Label Ready", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void ClearBookFields()
        {
            _selectedBookId = 0;
            dgvBooks?.ClearSelection();
            txtBookIsbn.Clear();
            txtBookTitle.Clear();
            txtBookAuthor.Clear();
            txtBookPublisher.Clear();
            txtBookShelf.Clear();
            numBookYear.Value = DateTime.Now.Year;
            numBookTotalCopies.Value = 1;
            numBookAvailableCopies.Value = 1;
            if (cmbBookCategory.Items.Count > 0) cmbBookCategory.SelectedIndex = 0;

            if (Session.IsUser)
            {
                btnBookBorrow.Enabled = false;
                btnBookBorrow.Text = "📖 Select a Book to Borrow";
            }
        }

        private void BtnBorrowBook_Click(object? sender, EventArgs e)
        {
            if (_selectedBookId <= 0)
            {
                MessageBox.Show("Please select a book from the catalog list to borrow.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var book = Database.GetBookById(_selectedBookId);
            if (book == null)
            {
                MessageBox.Show("Book record not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (book.AvailableCopies <= 0)
            {
                MessageBox.Show($"Sorry! All copies of '{book.Title}' are currently borrowed by other students.\n\nPlease check back once a copy is returned to shelf {book.ShelfLocation}.", "Zero Copies Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string email = Session.CurrentUser?.Email ?? "";
            var member = Database.GetMemberByEmail(email) ?? Database.GetMemberByCode("LIB-M1001");
            if (member == null)
            {
                MessageBox.Show("Member account not found in system.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show($"Confirm borrow request:\n\n📖 \"{book.Title}\"\nAuthor: {book.Author}\nISBN: {book.ISBN}\nShelf Location: {book.ShelfLocation}\n\nOverdue Date: {DateTime.Now.AddDays(14):MMMM dd, yyyy}\n\nWould you like to borrow this book?", "Confirm Book Borrowing", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            int userId = Session.CurrentUser?.Id ?? 1;
            var (success, msg) = Database.IssueBook(book.Id, member.Id, userId, 14, "Student Self-Service Borrow");

            if (success)
            {
                MessageBox.Show($"Success! You have borrowed \"{book.Title}\".\n\nOverdue Date: {DateTime.Now.AddDays(14):MMMM dd, yyyy}\n\nThis book is now listed in 'My Borrowed Books' on your dashboard.", "Book Borrowed Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBooks();
                var updated = Database.GetBookById(book.Id);
                if (updated != null) PopulateBookFields(updated);
            }
            else
            {
                MessageBox.Show(msg, "Borrow Request Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PerformAddBook()
        {
            if (!Access.CanAddBooks(Session.CurrentUser?.Role ?? UserRole.User))
            {
                MessageBox.Show("Access Denied: You do not have permission to add books.", "Security Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateBookInputs()) return;

            var existing = Database.GetBookByIsbn(txtBookIsbn.Text.Trim());
            if (existing != null)
            {
                MessageBox.Show("A book with this ISBN already exists in the catalog.", "Duplicate ISBN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var book = BuildBookFromInputs();
            if (Database.AddBook(book))
            {
                MessageBox.Show("Book added successfully to academic catalog!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBooks();
                ClearBookFields();
            }
            else
            {
                MessageBox.Show("Failed to add book.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PerformUpdateBook()
        {
            if (!Access.CanManageBooks(Session.CurrentUser?.Role ?? UserRole.User))
            {
                MessageBox.Show("Access Denied: Only Library Staff and Administrators can update book records.", "Security Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedBookId <= 0)
            {
                MessageBox.Show("Please select a book from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateBookInputs()) return;

            var book = BuildBookFromInputs();
            book.Id = _selectedBookId;

            if (Database.UpdateBook(book))
            {
                MessageBox.Show("Book details updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBooks();
            }
            else
            {
                MessageBox.Show("Failed to update book.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Book BuildBookFromInputs()
        {
            return new Book
            {
                ISBN = txtBookIsbn.Text.Trim(),
                Title = txtBookTitle.Text.Trim(),
                Author = txtBookAuthor.Text.Trim(),
                Category = cmbBookCategory.SelectedItem?.ToString() ?? "General",
                Publisher = txtBookPublisher.Text.Trim(),
                PublishYear = (int)numBookYear.Value,
                TotalCopies = (int)numBookTotalCopies.Value,
                AvailableCopies = (int)numBookAvailableCopies.Value,
                ShelfLocation = txtBookShelf.Text.Trim()
            };
        }

        private void PerformDeleteBook()
        {
            if (!Access.CanDeleteBooks(Session.CurrentUser?.Role ?? UserRole.User))
            {
                MessageBox.Show("Access Denied: Only System Administrators can permanently delete books from the catalog.", "Security Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedBookId <= 0)
            {
                MessageBox.Show("Please select a book to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var (activeCount, returnedCount) = Database.GetBookTransactionCounts(_selectedBookId);
            if (activeCount > 0)
            {
                MessageBox.Show(
                    $"Cannot delete '{txtBookTitle.Text}' because {activeCount} copy/copies are currently borrowed or overdue.\n\nPlease process all pending returns in Borrow & Return before deleting this book.",
                    "Deletion Blocked",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string confirmPrompt = returnedCount > 0
                ? $"'{txtBookTitle.Text}' has {returnedCount} completed transaction record(s) in circulation history.\nDeleting this book will also remove those past history records.\n\nAre you sure you want to permanently delete this book?"
                : $"Are you sure you want to delete '{txtBookTitle.Text}' from the university catalog?";

            if (MessageBox.Show(confirmPrompt, "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var (success, message) = Database.TryDeleteBook(_selectedBookId);
                if (success)
                {
                    MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBooks();
                    ClearBookFields();
                }
                else
                {
                    MessageBox.Show(message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateBookInputs()
        {
            if (string.IsNullOrWhiteSpace(txtBookIsbn.Text))
            {
                MessageBox.Show("ISBN cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBookIsbn.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtBookTitle.Text))
            {
                MessageBox.Show("Book title cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBookTitle.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtBookAuthor.Text))
            {
                MessageBox.Show("Author cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBookAuthor.Focus();
                return false;
            }
            if (numBookAvailableCopies.Value > numBookTotalCopies.Value)
            {
                MessageBox.Show("Available copies cannot exceed total copies.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numBookAvailableCopies.Focus();
                return false;
            }
            return true;
        }
    }
}
