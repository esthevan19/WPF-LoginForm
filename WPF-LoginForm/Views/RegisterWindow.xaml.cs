using System;
using System.Text.RegularExpressions;
using System.Windows;

namespace UI
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            txtStatus.Visibility = Visibility.Collapsed;
            string name = txtName.Text?.Trim();
            string email = txtEmail.Text?.Trim();
            string password = pwdPassword.Password;
            string confirm = pwdConfirm.Password;

            // Validações básicas
            if (string.IsNullOrWhiteSpace(name))
            {
                ShowError("Informe o nome completo.");
                return;
            }
            if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
            {
                ShowError("Informe um email válido.");
                return;
            }
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                ShowError("Senha deve ter ao menos 6 caracteres.");
                return;
            }
            if (password != confirm)
            {
                ShowError("As senhas não coincidem.");
                return;
            }

            try
            {
                // TODO: Substitua este bloco pelo seu código real de gravação (ex: ADO.NET, Entity Framework, serviço, etc.)
                // Exemplo rápido (não executa aqui): gravar no banco
                // using (SqlConnection conn = new SqlConnection(connectionString)) {
                //     conn.Open();
                //     var cmd = new SqlCommand("INSERT INTO Users (Name, Email, PasswordHash) VALUES (@n,@e,@p)", conn);
                //     cmd.Parameters.AddWithValue("@n", name);
                //     cmd.Parameters.AddWithValue("@e", email);
                //     cmd.Parameters.AddWithValue("@p", HashPassword(password));
                //     cmd.ExecuteNonQuery();
                // }

                // Simulação de sucesso:
                MessageBox.Show("Conta registrada com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                ShowError("Erro ao registrar: " + ex.Message);
            }
        }

        private void ShowError(string message)
        {
            txtStatus.Text = message;
            txtStatus.Visibility = Visibility.Visible;
        }

        private bool IsValidEmail(string email)
        {
            // validação simples (suficiente para UI). Para validação robusta, use System.Net.Mail.MailAddress ou Regex mais completo.
            try
            {
                var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        // Exemplo: hashing (placeholder). Nunca salve senhas em texto puro em produção.
        // private string HashPassword(string plain) { ... }
    }
}