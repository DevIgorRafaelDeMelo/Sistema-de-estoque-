using System.Windows;

namespace MeuSistemaDesktop
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txtUser.Text;
            string senha = txtPass.Password;

            if (usuario == "admin" && senha == "123")
            {
                MainWindow main = new MainWindow();
                main.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Usuário ou senha inválidos!", "Erro",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}