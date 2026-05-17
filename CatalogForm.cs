using System;
using System.Drawing;
using System.Windows.Forms;

namespace BookCatalog
{
    public partial class CatalogForm : Form
    {
        private TextBox txtBookTitle;
        private Button btnAddBook;
        private ListBox listBoxBooks;
        private Button btnBackToMain;
        private Label lblTitle;
        private Label lblInstruction;

        public CatalogForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Каталог книг";
            this.Size = new Size(500, 450);
            this.BackColor = Color.Lavender;
            this.StartPosition = FormStartPosition.CenterScreen;

            lblTitle = new Label();
            lblTitle.Text = "Каталог книг";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkSlateBlue;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(160, 20);
            this.Controls.Add(lblTitle);

            lblInstruction = new Label();
            lblInstruction.Text = "Введите название книги и нажмите \"Добавить\":";
            lblInstruction.Font = new Font("Arial", 10);
            lblInstruction.AutoSize = true;
            lblInstruction.Location = new Point(30, 70);
            this.Controls.Add(lblInstruction);

            txtBookTitle = new TextBox();
            txtBookTitle.Font = new Font("Arial", 12);
            txtBookTitle.Size = new Size(300, 30);
            txtBookTitle.Location = new Point(30, 100);
            this.Controls.Add(txtBookTitle);

            btnAddBook = new Button();
            btnAddBook.Text = "Добавить книгу";
            btnAddBook.Font = new Font("Arial", 11, FontStyle.Bold);
            btnAddBook.Size = new Size(150, 35);
            btnAddBook.Location = new Point(340, 98);
            btnAddBook.BackColor = Color.MediumSeaGreen;
            btnAddBook.ForeColor = Color.White;
            btnAddBook.FlatStyle = FlatStyle.Flat;
            btnAddBook.Cursor = Cursors.Hand;
            btnAddBook.Click += BtnAddBook_Click;
            this.Controls.Add(btnAddBook);

            listBoxBooks = new ListBox();
            listBoxBooks.Font = new Font("Arial", 12);
            listBoxBooks.Size = new Size(420, 160);
            listBoxBooks.Location = new Point(30, 160);
            listBoxBooks.BackColor = Color.White;
            this.Controls.Add(listBoxBooks);

            btnBackToMain = new Button();
            btnBackToMain.Text = "← Вернуться на главную";
            btnBackToMain.Font = new Font("Arial", 11, FontStyle.Bold);
            btnBackToMain.Size = new Size(220, 40);
            btnBackToMain.Location = new Point(130, 340);
            btnBackToMain.BackColor = Color.IndianRed;
            btnBackToMain.ForeColor = Color.White;
            btnBackToMain.FlatStyle = FlatStyle.Flat;
            btnBackToMain.Cursor = Cursors.Hand;
            btnBackToMain.Click += BtnBackToMain_Click;
            this.Controls.Add(btnBackToMain);
        }

        private void BtnAddBook_Click(object sender, EventArgs e)
        {
            string bookTitle = txtBookTitle.Text.Trim();

            if (string.IsNullOrEmpty(bookTitle))
            {
                MessageBox.Show(
                    "Пожалуйста, введите название книги!",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            listBoxBooks.Items.Add(bookTitle);
            txtBookTitle.Clear();
            txtBookTitle.Focus();
        }

        private void BtnBackToMain_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
