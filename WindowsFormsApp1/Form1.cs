using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        // Объявляем поля для элементов формы
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnLogin;

        public Form1()
        {
            // Настройка окна
            this.Text = "Вход в викторину";
            this.Size = new Size(800, 480);
            this.StartPosition = FormStartPosition.CenterScreen;

            // СОЗДАЁМ ЭЛЕМЕНТЫ ФОРМЫ

            // Надпись "Логин:"
            Label lblLogin = new Label();
            lblLogin.Text = "Логин:";
            lblLogin.Location = new Point(50, 50);
            lblLogin.Size = new Size(80, 25);

            // Поле для логина
            txtLogin = new TextBox();
            txtLogin.Location = new Point(140, 50);
            txtLogin.Size = new Size(180, 25);

            // Надпись "Пароль:"
            Label lblPassword = new Label();
            lblPassword.Text = "Пароль:";
            lblPassword.Location = new Point(50, 100);
            lblPassword.Size = new Size(80, 25);

            // Поле для пароля
            txtPassword = new TextBox();
            txtPassword.Location = new Point(140, 100);
            txtPassword.Size = new Size(180, 25);
            txtPassword.PasswordChar = '*';

            // Кнопка "Войти"
            btnLogin = new Button();
            btnLogin.Text = "Войти";
            btnLogin.Location = new Point(140, 150);
            btnLogin.Size = new Size(180, 40);
            btnLogin.BackColor = Color.LightGreen;
            btnLogin.Click += BtnLogin_Click; // Подключаем обработчик

            // Добавляем все элементы на форму
            this.Controls.Add(lblLogin);
            this.Controls.Add(txtLogin);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
        }

        // ОБРАБОТЧИК КНОПКИ "Войти"
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            // Берём текст из полей ввода
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Проверяем
            if (login == "admin" && password == "123")
            {
                MessageBox.Show("Добро пожаловать, " + login + "! ✅", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль! ❌", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
