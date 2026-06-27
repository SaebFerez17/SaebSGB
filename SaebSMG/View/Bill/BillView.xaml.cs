using SaebSMG.ViewModel.Bill;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SaebSMG.View.Bill
{
    public partial class BillView : UserControl
    {
        private Point _dragStart;
        private BillCardViewModel? _draggingTurnCard;

        public BillView()
        {
            InitializeComponent();
        }

        private BillViewModel? VM => DataContext as BillViewModel;

        // ── Drop en zona de turno ────────────────────────────────
        private void TurnZone_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = DragDropEffects.Move;
            e.Handled = true;
        }

        private void TurnZone_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(typeof(BillCardViewModel)) is BillCardViewModel card && !card.IsInTurn)
                VM?.MoveToTurnCommand.Execute(card);
            e.Handled = true;
        }

        // ── Drag de tarjetas del turno ───────────────────────────
        private void TurnCard_MouseDown(object sender, MouseButtonEventArgs e)
        {
            _dragStart = e.GetPosition(null);
            if (sender is FrameworkElement fe && fe.DataContext is BillCardViewModel card)
                _draggingTurnCard = card;
        }

        private void TurnCard_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed || _draggingTurnCard == null) return;

            Point current = e.GetPosition(null);
            Vector diff = _dragStart - current;

            if (Math.Abs(diff.X) < SystemParameters.MinimumHorizontalDragDistance &&
                Math.Abs(diff.Y) < SystemParameters.MinimumVerticalDragDistance) return;

            var card = _draggingTurnCard;
            _draggingTurnCard = null;
            DragDrop.DoDragDrop((DependencyObject)sender, card, DragDropEffects.Move);
        }

        private void TurnCard_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = DragDropEffects.Move;
            e.Handled = true;
        }

        private void TurnCard_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(typeof(BillCardViewModel)) is not BillCardViewModel dragged) return;
            if (sender is FrameworkElement fe && fe.DataContext is BillCardViewModel target && dragged != target)
                VM?.ReorderTurnCommand.Execute((dragged, target));
            e.Handled = true;
        }

        // ── Vista previa de tarjeta de turno (mantener presionado) ──
        private void TurnPreview_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement fe && fe.DataContext is BillCardViewModel card)
            {
                card.LoadPreview();
                card.IsPreviewOpen = true;
            }
            ((UIElement)sender).CaptureMouse();
            e.Handled = true;
        }

        private void TurnPreview_MouseUp(object sender, MouseButtonEventArgs e)
        {
            ((UIElement)sender).ReleaseMouseCapture();
            if (sender is FrameworkElement fe && fe.DataContext is BillCardViewModel card)
                card.IsPreviewOpen = false;
            e.Handled = true;
        }

        private void TurnPreview_MouseLeave(object sender, MouseEventArgs e)
        {
            if (!((UIElement)sender).IsMouseCaptured &&
                sender is FrameworkElement fe && fe.DataContext is BillCardViewModel card)
                card.IsPreviewOpen = false;
        }

        // ── Vista previa en el historial (mantener presionado) ──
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

        // ── Drop de vuelta en zona de facturas ───────────────────
        private void BillsZone_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = DragDropEffects.Move;
            e.Handled = true;
        }

        private void BillsZone_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(typeof(BillCardViewModel)) is BillCardViewModel card && card.IsInTurn)
                card.RemoveFromTurnCommand.Execute(null);
            e.Handled = true;
        }

        // ── Reordenar dentro de la lista de abajo ───────────────
        private void ListCard_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = DragDropEffects.Move;
            e.Handled = true;
        }

        private void ListCard_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(typeof(BillCardViewModel)) is not BillCardViewModel dragged) return;

            if (dragged.IsInTurn)
            {
                dragged.RemoveFromTurnCommand.Execute(null);
                e.Handled = true;
                return;
            }

            if (sender is FrameworkElement fe && fe.DataContext is BillCardViewModel target && dragged != target)
                VM?.ReorderListCommand.Execute((dragged, target));

            e.Handled = true;
        }
    }
}
