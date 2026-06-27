using SaebSMG.ViewModel.Inventory;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace SaebSMG.View.Item
{
    public partial class ItemView : UserControl
    {
        private static readonly string[] FixedCols = { "Código", "Nombre", "Peso / kg", "Presentación", "Total", "MinStock" };

        // ── Stock colors (dark bg + bright text, consistent with app theme) ───
        private static readonly SolidColorBrush GreenBg   = new(Color.FromRgb(10, 46, 26));    // #0A2E1A
        private static readonly SolidColorBrush YellowBg  = new(Color.FromRgb(46, 26, 0));     // #2E1A00
        private static readonly SolidColorBrush RedBg     = new(Color.FromRgb(46, 10, 10));    // #2E0A0A
        private static readonly SolidColorBrush GreenText  = new(Color.FromRgb(74, 222, 128)); // #4ADE80
        private static readonly SolidColorBrush YellowText = new(Color.FromRgb(251, 191, 36)); // #FBBF24
        private static readonly SolidColorBrush RedText    = new(Color.FromRgb(248, 113, 113));// #F87171

        private ItemViewModel? VM => DataContext as ItemViewModel;

        public ItemView()
        {
            InitializeComponent();
            DataContextChanged += (_, e) =>
            {
                if (e.OldValue is ItemViewModel old)
                    old.DataLoaded -= OnDataLoaded;
                if (e.NewValue is ItemViewModel nw)
                {
                    nw.DataLoaded += OnDataLoaded;
                    OnDataLoaded();
                }
            };
        }

        // ── Regenerate columns when data changes ─────────────────
        private void OnDataLoaded()
        {
            if (VM?.DataTable == null) return;

            ItemDataGrid.Columns.Clear();

            // Fixed columns
            ItemDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Código",
                Binding = new System.Windows.Data.Binding("[Código]"),
                Width = 90
            });
            ItemDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Nombre",
                Binding = new System.Windows.Data.Binding("[Nombre]"),
                Width = 200
            });
            ItemDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Peso / kg",
                Binding = new System.Windows.Data.Binding("[Peso / kg]"),
                Width = 90
            });
            ItemDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Presentación",
                Binding = new System.Windows.Data.Binding("[Presentación]"),
                Width = 100
            });
            ItemDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Total",
                Binding = new System.Windows.Data.Binding("[Total]"),
                Width = 70,
                CanUserSort = false
            });

            // Dynamic store columns
            var storeCols = VM.GetStoreColumns();
            foreach (var storeName in storeCols)
            {
                ItemDataGrid.Columns.Add(new DataGridTextColumn
                {
                    Header = storeName,
                    Binding = new System.Windows.Data.Binding($"[{storeName}]"),
                    Width = 90,
                    CanUserSort = false
                });
            }

            // Action columns
            var editCol = new DataGridTemplateColumn { Header = "Editar", Width = 70 };
            editCol.CellTemplate = CreateButtonTemplate("✏", "EditCommand", "color4");
            ItemDataGrid.Columns.Add(editCol);

            string toggleHeader = VM?.IsDeletedView == true ? "Restaurar" : "Eliminar";
            var toggleCol = new DataGridTemplateColumn { Header = toggleHeader, Width = 90 };
            toggleCol.CellTemplate = CreateToggleButtonTemplate();
            ItemDataGrid.Columns.Add(toggleCol);

            // Subscribe to formatting
            ItemDataGrid.LoadingRow -= ItemDataGrid_LoadingRow;
            ItemDataGrid.LoadingRow += ItemDataGrid_LoadingRow;
        }

        // ── Color formatting per row ─────────────────────────────
        private void ItemDataGrid_LoadingRow(object? sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is not DataRowView row) return;

            decimal minStock = 0;
            if (row.Row.Table.Columns.Contains("MinStock"))
                decimal.TryParse(row["MinStock"]?.ToString(), out minStock);

            // We need to apply colors after the row is rendered
            e.Row.Loaded -= Row_Loaded;
            e.Row.Loaded += Row_Loaded;
        }

        private void Row_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is not DataGridRow row) return;
            if (row.Item is not DataRowView drv) return;

            decimal minStock = 0;
            if (drv.Row.Table.Columns.Contains("MinStock"))
                decimal.TryParse(drv["MinStock"]?.ToString(), out minStock);

            var storeCols = VM?.GetStoreColumns() ?? new List<string>();

            for (int i = 0; i < ItemDataGrid.Columns.Count; i++)
            {
                var col = ItemDataGrid.Columns[i];
                string header = col.Header?.ToString() ?? "";

                // Color "Total" column and store columns
                bool isStockCol = storeCols.Contains(header) || header == "Total";
                if (!isStockCol) continue;

                var cell = GetCell(ItemDataGrid, row, i);
                if (cell == null) continue;

                decimal stock = 0;
                try { decimal.TryParse(drv[header]?.ToString(), out stock); } catch { }

                if (stock <= 0)
                {
                    cell.Background = RedBg;
                    cell.Foreground = RedText;
                }
                else if (stock <= minStock)
                {
                    cell.Background = YellowBg;
                    cell.Foreground = YellowText;
                }
                else
                {
                    cell.Background = GreenBg;
                    cell.Foreground = GreenText;
                }
            }
        }

        // ── Get DataGridCell helper ──────────────────────────────
        private static DataGridCell? GetCell(DataGrid grid, DataGridRow row, int columnIndex)
        {
            if (columnIndex < 0 || columnIndex >= grid.Columns.Count) return null;

            var presenter = FindVisualChild<DataGridCellsPresenter>(row);
            if (presenter == null)
            {
                grid.ScrollIntoView(row, grid.Columns[columnIndex]);
                presenter = FindVisualChild<DataGridCellsPresenter>(row);
            }
            if (presenter == null) return null;

            return presenter.ItemContainerGenerator.ContainerFromIndex(columnIndex) as DataGridCell;
        }

        private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T t) return t;
                var result = FindVisualChild<T>(child);
                if (result != null) return result;
            }
            return null;
        }

        // ── Create button templates ──────────────────────────────
        private DataTemplate CreateButtonTemplate(string content, string commandName, string foregroundKey)
        {
            var factory = new FrameworkElementFactory(typeof(Button));
            factory.SetResourceReference(Button.StyleProperty, "TableActionButtonStyle");
            factory.SetValue(Button.ContentProperty, content);
            factory.SetResourceReference(Button.ForegroundProperty, foregroundKey);
            factory.SetBinding(Button.CommandProperty,
                new System.Windows.Data.Binding($"DataContext.{commandName}")
                {
                    RelativeSource = new System.Windows.Data.RelativeSource(
                        System.Windows.Data.RelativeSourceMode.FindAncestor, typeof(DataGrid), 1)
                });
            factory.SetBinding(Button.CommandParameterProperty,
                new System.Windows.Data.Binding());
            return new DataTemplate { VisualTree = factory };
        }

        private DataTemplate CreateToggleButtonTemplate()
        {
            var factory = new FrameworkElementFactory(typeof(Button));
            factory.SetResourceReference(Button.StyleProperty, "TableActionButtonStyle");

            if (VM?.IsDeletedView == true)
            {
                factory.SetValue(Button.ContentProperty, "✅");
                factory.SetResourceReference(Button.ForegroundProperty, "color9");
                factory.SetValue(Button.ToolTipProperty, "Activar");
            }
            else
            {
                factory.SetValue(Button.ContentProperty, "🗑");
                factory.SetResourceReference(Button.ForegroundProperty, "color7");
                factory.SetValue(Button.ToolTipProperty, "Eliminar");
            }

            factory.SetBinding(Button.CommandProperty,
                new System.Windows.Data.Binding("DataContext.ToggleActiveCommand")
                {
                    RelativeSource = new System.Windows.Data.RelativeSource(
                        System.Windows.Data.RelativeSourceMode.FindAncestor, typeof(DataGrid), 1)
                });
            factory.SetBinding(Button.CommandParameterProperty,
                new System.Windows.Data.Binding());
            return new DataTemplate { VisualTree = factory };
        }

        // ── Search on Enter ──────────────────────────────────────
        private void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                VM?.SearchCommand.Execute(null);
        }
    }
}
