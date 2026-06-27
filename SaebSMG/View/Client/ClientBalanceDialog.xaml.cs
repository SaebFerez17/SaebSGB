using SaebSMG.ViewModel.Bill;
using SaebSMG.ViewModel.Client;
using System.Windows;
using System.Windows.Input;

namespace SaebSMG.View.Client
{
    public partial class ClientBalanceDialog : Window
    {
        public ClientBalanceDialog(ClientBalanceDialogViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.CloseAction = success => { DialogResult = success; Close(); };
        }

        // ── Vista previa del historial (mantener presionado) ──
        private void HistoryPreview_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement fe && fe.DataContext is BillHistoryRowViewModel row)
                row.IsPreviewOpen = true;
            ((UIElement)sender).CaptureMouse();
            e.Handled = true;
        }

        private void HistoryPreview_MouseUp(object sender, MouseButtonEventArgs e)
        {
            ((UIElement)sender).ReleaseMouseCapture();
            if (sender is FrameworkElement fe && fe.DataContext is BillHistoryRowViewModel row)
                row.IsPreviewOpen = false;
            e.Handled = true;
        }

        private void HistoryPreview_MouseLeave(object sender, MouseEventArgs e)
        {
            if (!((UIElement)sender).IsMouseCaptured &&
                sender is FrameworkElement fe && fe.DataContext is BillHistoryRowViewModel row)
                row.IsPreviewOpen = false;
        }
    }
}
