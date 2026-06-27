using SaebSMG.ViewModel.SupplierBill;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SaebSMG.View.SupplierBill
{
    public partial class AddSupplierBillDialog : Window
    {
        public AddSupplierBillDialog(AddSupplierBillViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.CloseAction = success => { DialogResult = success; Close(); };

            AttachComboBoxHandlers(ItemComboBox, isItem: true);
            AttachComboBoxHandlers(SupplierComboBox, isItem: false);
        }

        private AddSupplierBillViewModel? VM => DataContext as AddSupplierBillViewModel;

        // ── Attach handlers ──────────────────────────────────────
        private void AttachComboBoxHandlers(ComboBox cb, bool isItem)
        {
            cb.AddHandler(TextBox.PreviewMouseUpEvent,
                new MouseButtonEventHandler(ComboBox_PreviewMouseUp));
            cb.AddHandler(TextBox.PreviewKeyDownEvent,
                new KeyEventHandler(ComboBox_PreviewKeyDown));
            cb.AddHandler(TextBox.KeyUpEvent,
                new KeyEventHandler((s, e) => ComboBox_KeyUp(s, e, isItem)));
            cb.AddHandler(TextBox.SelectionChangedEvent,
                new RoutedEventHandler(ComboBox_TextSelectionChanged));
        }

        // ── Prevent full text selection on click ─────────────────
        private void ComboBox_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is TextBox tb)
            {
                tb.SelectionLength = 0;
                tb.SelectionStart = tb.Text.Length;
            }
        }

        // ── Prevent text selection in any case ───────────────────
        private void ComboBox_TextSelectionChanged(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is TextBox tb && tb.SelectionLength > 0)
            {
                tb.SelectionStart = tb.Text.Length;
                tb.SelectionLength = 0;
            }
        }

        // ── Special keys ─────────────────────────────────────────
        private void ComboBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is not ComboBox cb) return;
            switch (e.Key)
            {
                case Key.Down:
                    if (!cb.IsDropDownOpen) { cb.IsDropDownOpen = true; e.Handled = true; }
                    break;
                case Key.Enter:
                    cb.IsDropDownOpen = false; e.Handled = true; MoveFocusToNext(); break;
                case Key.Escape:
                    // Solo consume Esc si hay desplegable abierto; si no, deja que burbujee
                    // para que el diálogo se cierre.
                    if (cb.IsDropDownOpen) { cb.IsDropDownOpen = false; e.Handled = true; }
                    break;
                case Key.Tab:
                    cb.IsDropDownOpen = false; break;
            }
        }

        // ── Filter while typing ───────────────────────────────────
        private void ComboBox_KeyUp(object sender, KeyEventArgs e, bool isItem)
        {
            if (sender is not ComboBox cb) return;
            if (e.Key == Key.Enter  || e.Key == Key.Escape ||
                e.Key == Key.Tab    || e.Key == Key.Up     ||
                e.Key == Key.Down   || e.Key == Key.Left   ||
                e.Key == Key.Right  || e.Key == Key.LeftShift  ||
                e.Key == Key.CapsLock) return;

            var tb = GetEditableTextBox(cb);
            if (tb == null) return;

            string text = tb.Text;

            if (isItem) VM?.FilterItems(text);
            else        VM?.FilterSuppliers(text);

            cb.IsDropDownOpen = !string.IsNullOrEmpty(text);
            tb.SelectionStart = tb.Text.Length;
            tb.SelectionLength = 0;
        }

        // ── Clear item ComboBox text after adding ─────────────────
        private void ItemComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox cb && cb.SelectedItem == null)
            {
                var tb = GetEditableTextBox(cb);
                if (tb != null) tb.Text = string.Empty;
            }
        }

        // ── Helpers ──────────────────────────────────────────────
        private static TextBox? GetEditableTextBox(ComboBox cb)
        {
            cb.ApplyTemplate();
            return cb.Template.FindName("PART_EditableTextBox", cb) as TextBox;
        }

        private void MoveFocusToNext()
        {
            var focused = Keyboard.FocusedElement as UIElement;
            focused?.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
        }
    }
}
