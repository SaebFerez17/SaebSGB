using SaebSMG.ViewModel.Bill;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SaebSMG.View.Bill
{
    public partial class BillCardView : UserControl
    {
        private Point _dragStart;

        public BillCardView()
        {
            InitializeComponent();
        }

        private void DragZone_MouseDown(object sender, MouseButtonEventArgs e)
        {
            _dragStart = e.GetPosition(null);
        }

        // ── Vista previa (mantener presionado) ──────────────────
        private void PreviewButton_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is BillCardViewModel card)
                card.LoadPreview();

            PreviewPopup.IsOpen = true;
            PreviewButton.CaptureMouse();
            e.Handled = true;
        }

        private void PreviewButton_MouseUp(object sender, MouseButtonEventArgs e)
        {
            PreviewButton.ReleaseMouseCapture();
            PreviewPopup.IsOpen = false;
            e.Handled = true;
        }

        private void PreviewButton_MouseLeave(object sender, MouseEventArgs e)
        {
            // Si no hay captura activa (mouse no presionado), cerrar.
            if (!PreviewButton.IsMouseCaptured)
                PreviewPopup.IsOpen = false;
        }

        private void DragZone_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;
            if (DataContext is not BillCardViewModel card) return;
            if (card.IsLocked || card.IsInTurn) return;

            Point current = e.GetPosition(null);
            Vector diff = _dragStart - current;

            if (Math.Abs(diff.X) < SystemParameters.MinimumHorizontalDragDistance &&
                Math.Abs(diff.Y) < SystemParameters.MinimumVerticalDragDistance) return;

            DragDrop.DoDragDrop(this, card, DragDropEffects.Move);
        }
    }
}
