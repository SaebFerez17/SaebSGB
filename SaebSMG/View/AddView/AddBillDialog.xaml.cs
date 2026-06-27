using SaebSMG.ViewModel.Bill;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace SaebSMG.View.Bill
{
    public partial class AddBillDialog : Window
    {
        public AddBillDialog(AddBillViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.CloseAction = success => { DialogResult = success; Close(); };

            AttachComboBoxHandlers(ItemComboBox);
            AttachComboBoxHandlers(ClientComboBox);
        }

        private AddBillViewModel? VM => DataContext as AddBillViewModel;

        private void AttachComboBoxHandlers(ComboBox cb)
        {
            cb.AddHandler(TextBox.PreviewMouseUpEvent,
                new MouseButtonEventHandler(ComboBox_PreviewMouseUp));
            cb.AddHandler(TextBox.PreviewKeyDownEvent,
                new KeyEventHandler(ComboBox_PreviewKeyDown));
            cb.AddHandler(TextBox.KeyUpEvent,
                new KeyEventHandler(ComboBox_KeyUp));
            cb.AddHandler(TextBox.SelectionChangedEvent,
                new RoutedEventHandler(ComboBox_TextSelectionChanged));
        }
        private void ComboBox_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is TextBox tb)
            {
                tb.SelectionLength = 0;
                tb.SelectionStart = tb.Text.Length;
            }
        }
        private void ComboBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is not ComboBox cb) return;
            var tb = GetEditableTextBox(cb);
            if (tb == null) return;

            switch (e.Key)
            {
                case Key.Down:
                    if (!cb.IsDropDownOpen)
                    {
                        cb.IsDropDownOpen = true;
                        e.Handled = true;
                    }
                    break;

                case Key.Up:
                    break;

                case Key.Enter:
                    cb.IsDropDownOpen = false;
                    e.Handled = true;
                    MoveFocusToNext();
                    break;

                case Key.Escape:
                    // Solo consume Esc si hay desplegable abierto; si no, deja que burbujee
                    // para que el diálogo se cierre.
                    if (cb.IsDropDownOpen) { cb.IsDropDownOpen = false; e.Handled = true; }
                    break;

                case Key.Tab:
                    cb.IsDropDownOpen = false;
                    break;
            }
        }

        private void ComboBox_KeyUp(object sender, KeyEventArgs e)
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

            if (cb.Name == nameof(ItemComboBox))
                VM?.FilterItems(text);
            else if (cb.Name == nameof(ClientComboBox))
                VM?.FilterClients(text);

            cb.IsDropDownOpen = !string.IsNullOrEmpty(text);
            tb.SelectionStart = tb.Text.Length;
            tb.SelectionLength = 0;
        }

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
        private void ComboBox_TextSelectionChanged(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is TextBox tb && tb.SelectionLength > 0)
            {
                tb.SelectionStart = tb.Text.Length;
                tb.SelectionLength = 0;
            }
        }
    }
}
