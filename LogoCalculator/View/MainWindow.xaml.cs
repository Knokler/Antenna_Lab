using System.Windows;
using LogoCalculator.ViewModel;

namespace LogoCalculator.View
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly PreviewRenderer _renderer;
        private readonly MainViewModel _viewModel;
        public MainWindow()
        {
            InitializeComponent();
            _renderer = new PreviewRenderer(PreviewCanvas);
            _viewModel = new MainViewModel();
            DataContext = _viewModel;

            _viewModel.Elements.CollectionChanged += Elements_CollectionChanged;
        }

        private void Elements_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            _renderer.RenderAntenna(_viewModel.Elements);
        }

        private void TextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
               
        }

        private void DataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }
    }
}