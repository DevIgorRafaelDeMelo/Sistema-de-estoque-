using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MeuSistemaDesktop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Conteúdo inicial
            MainContent.Content = new TextBlock
            {
                Text = "Bem-vindo ao Sistema de Estoque",
                FontSize = 30,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(25, 118, 210)),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
        }

        private void BtnProdutos_Click(object sender, RoutedEventArgs e)
        {
            // Grid principal com duas linhas
            var grid = new Grid
            {
                Background = Brushes.White,
                Margin = new Thickness(10),
            };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // barra superior
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // lista

            // Barra superior: filtro + botão
            var topPanel = new DockPanel
            {
                Margin = new Thickness(0, 0, 0, 15),
                LastChildFill = false
            };

            // Caixa de filtro
            var txtFiltro = new TextBox
            {
                Width = 300,
                Height = 35,
                Margin = new Thickness(0, 0, 15, 0),
                VerticalAlignment = VerticalAlignment.Center,
                FontSize = 14,
                Foreground = Brushes.Black,
                Background = new SolidColorBrush(Color.FromRgb(240, 240, 240)),
                BorderThickness = new Thickness(0),
                Padding = new Thickness(10),
                Text = "Filtrar produtos..."
            };
            txtFiltro.GotFocus += (s, ev) =>
            {
                if (txtFiltro.Text == "Filtrar produtos...")
                    txtFiltro.Text = "";
            };
            DockPanel.SetDock(txtFiltro, Dock.Left);
            topPanel.Children.Add(txtFiltro);

            // Botão de cadastro
            var btnCadastrar = new Button
            {
                Content = "➕ Cadastrar Produto",
                Height = 35,
                Style = (Style)FindResource("ModernButtonStyle")

            };
            btnCadastrar.Click += BtnCadastrarProduto_Click;
            DockPanel.SetDock(btnCadastrar, Dock.Right);
            topPanel.Children.Add(btnCadastrar);

            Grid.SetRow(topPanel, 0);
            grid.Children.Add(topPanel);

            var listView = new ListView
            {
                Margin = new Thickness(0, 10, 0, 0),
                Background = Brushes.White,
                BorderThickness = new Thickness(0)
            };

            var gridView = new GridView();
            gridView.Columns.Add(new GridViewColumn { Header = "ID", DisplayMemberBinding = new System.Windows.Data.Binding("Id") });
            gridView.Columns.Add(new GridViewColumn { Header = "Nome", DisplayMemberBinding = new System.Windows.Data.Binding("Nome") });
            gridView.Columns.Add(new GridViewColumn { Header = "Preço", DisplayMemberBinding = new System.Windows.Data.Binding("Preco") });

            listView.View = gridView;

            listView.Items.Add(new { Id = 1, Nome = "Produto A", Preco = "R$ 10,00" });
            listView.Items.Add(new { Id = 2, Nome = "Produto B", Preco = "R$ 20,00" });

            Grid.SetRow(listView, 1);
            grid.Children.Add(listView);

            MainContent.Content = grid;

            txtFiltro.TextChanged += (s, ev) =>
            {
                string filtro = txtFiltro.Text.ToLower();
                listView.Items.Clear();

                if ("produto a".Contains(filtro))
                    listView.Items.Add(new { Id = 1, Nome = "Produto A", Preco = "R$ 10,00" });
                if ("produto b".Contains(filtro))
                    listView.Items.Add(new { Id = 2, Nome = "Produto B", Preco = "R$ 20,00" });
            };
        }
        private void BtnCadastrarProduto_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Abrir tela de cadastro de produto...");
        }

        private void BtnCategorias_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new TextBlock { Text = "Seção de Categorias", FontSize = 24 };
        }

        private void BtnFornecedores_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new TextBlock { Text = "Seção de Fornecedores", FontSize = 24 };
        }

        private void BtnEntrada_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new TextBlock { Text = "Entrada de Estoque", FontSize = 24 };
        }

        private void BtnSaida_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new TextBlock { Text = "Saída de Estoque", FontSize = 24 };
        }

        private void BtnRelatorios_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new TextBlock { Text = "Relatórios", FontSize = 24 };
        }
    }
}