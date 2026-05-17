using System;
using System.Drawing;
using System.Windows.Forms;

namespace BookCatalog
{
    public partial class Form1 : Form
    {
        private Button btnOpenCatalog;
        private Label lblTitle;

        public Form1()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Главное меню";
            this.Size = new Size(500, 350);
            this.BackColor = Color.LightSteelBlue;
            this.StartPosition = FormStartPosition.CenterScreen;

            lblTitle = new Label();
            lblTitle.Text = "Добро пожаловать в библиотеку!";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(80, 60);
            this.Controls.Add(lblTitle);

            btnOpenCatalog = new Button();
            btnOpenCatalog.Text = "Открыть каталог книг";
            btnOpenCatalog.Font = new Font("Arial", 12, FontStyle.Bold);
            btnOpenCatalog.Size = new Size(250, 50);
            btnOpenCatalog.Location = new Point(110, 150);
            btnOpenCatalog.BackColor = Color.DodgerBlue;
            btnOpenCatalog.ForeColor = Color.White;
            btnOpenCatalog.FlatStyle = FlatStyle.Flat;
            btnOpenCatalog.Cursor = Cursors.Hand;
            btnOpenCatalog.Click += BtnOpenCatalog_Click;
            this.Controls.Add(btnOpenCatalog);
        }

        private void BtnOpenCatalog_Click(object sender, EventArgs e)
        {
            this.Hide();
            CatalogForm catalogForm = new CatalogForm();
            catalogForm.FormClosed += (s, args) => this.Show();
            catalogForm.Show();
        }
    }
}
