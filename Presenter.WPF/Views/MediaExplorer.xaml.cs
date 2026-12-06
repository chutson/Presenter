using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Presenter.WPF.ViewModels;

namespace Presenter.WPF.Views
{
    /// <summary>
    /// Interaction logic for MediaExplorer.xaml
    /// </summary>
    public partial class MediaExplorer : UserControl
    {
        private readonly MediaExplorerViewModel _viewModel;

        public MediaExplorer()
        {
            InitializeComponent();
        }

        public MediaExplorer(MediaExplorerViewModel viewModel)
        {
            DataContext = _viewModel = viewModel;
            InitializeComponent();
        }

        private void lvLibrary_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ((MediaExplorerViewModel)DataContext).AddSelectedItemToPlaylist();
            txtSearch.Focus();
        }

        private void txtSearch_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Down)
                return;

            e.Handled = true;

            if (lvLibrary.Items.Count == 0)
                return;

            lvLibrary.SelectedIndex = 0;
            FocusFirstLibraryItem();
        }

        private void FocusFirstLibraryItem()
        {
            lvLibrary.UpdateLayout();

            if (lvLibrary.ItemContainerGenerator.ContainerFromIndex(0) is ListViewItem firstItem)
            {
                firstItem.Focus();
                return;
            }

            Dispatcher.BeginInvoke(
                DispatcherPriority.Loaded,
                new Action(FocusFirstLibraryItem));
        }

        private void lvLibrary_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (lvLibrary.SelectedIndex == 0 && e.Key == Key.Up)
            {
                e.Handled = true;
                txtSearch.Focus();
                return;
            }

            if (lvLibrary.SelectedIndex >= 0 && e.Key == Key.Enter)
            {
                ((MediaExplorerViewModel)DataContext).AddSelectedItemToPlaylist();
            }
        }
    }
}
