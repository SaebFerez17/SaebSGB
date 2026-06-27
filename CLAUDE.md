# SaebSMG - Sistema de Gestión de Bodega

Migración de WinForms MVC → WPF MVVM. Sistema de inventario, facturación, envíos y proveedores.

## Convenciones estrictas

- **Código en inglés** (clases, métodos, variables, propiedades)
- **UI en español** (labels, botones, mensajes, títulos de ventanas)
- **Patrón:** Service → ViewModel → View
- **Base de datos SQL Server** con tablas nombradas en español/mixto
- **Todos los métodos de repositorio retornan `Result`** con parámetros `out` para datos
- **No usar librerías externas para ComboBox** — el filtrado se hace en code-behind
- **Code-behind solo para interacciones visuales** (ComboBox editable, drag & drop, colores de celdas). Lógica de negocio SIEMPRE en ViewModel/Service

## Arquitectura

```
SaebSMG/
├── Modelo/              # Modelos de datos
│   ├── Persona/         # Person (base), Cliente, Supplier, Freighter
│   ├── Factura/         # Bill, BillDetail, SupplierBill, SupplierBillDetail
│   ├── Inventory/       # Item, Store, InventoryStock, LowStockAlert
│   └── Entregas/        # Shipment
├── Repository/          # Acceso a datos con Dapper
│   ├── Person/          # ClientRepository, SupplierRepository, FreighterRepository, UserRepository
│   ├── Factura/         # BillRepository, SupplierBillRepository, SupplierBillDetailRepository
│   ├── Inventory/       # ItemRepository, StoreRepository, InventoryStockRepository
│   ├── Entregas/        # ShipmentRepository, ShipmentDetailRepository
│   └── Kardex/          # ItemMovementsRepository
├── Services/            # Capa de servicios (lógica de negocio)
│   ├── ShipmentService.cs
│   ├── SupplierBillService.cs
│   └── ItemService.cs
├── ViewModel/           # ViewModels
│   ├── MainViewModel.cs, HomeViewModel.cs, LoginViewModel.cs
│   ├── TablaViewModel.cs, ClientViewModel.cs, FreighterViewModel.cs
│   ├── CrudViewModel.cs (base genérica), AddPersonViewModel.cs (base)
│   ├── AddClientViewModel.cs, AddSupplierViewModel.cs, AddFreighterViewModel.cs
│   ├── Bill/            # BillViewModel, AddBillViewModel
│   ├── Kardex/          # KardexViewModel
│   ├── Shipment/        # ShipmentViewModel, ShipmentDetailViewModel
│   ├── SupplierBill/    # SupplierBillViewModel, AddSupplierBillViewModel
│   └── Inventory/       # ItemViewModel, AddItemViewModel, StoreViewModel, AddStoreViewModel
├── View/                # Vistas XAML
│   ├── MainView, HomeView, LoginView
│   ├── TablaView, ClientView, SupplierView, FreighterView, StoreView, CrudView
│   ├── KardexView
│   ├── Dialogs/         # AddPersonDialog, AddStoreDialog, AddSupplierDialog, AddFreighterDialog
│   ├── Bill/            # BillView, AddBillDialog
│   ├── Shipment/        # ShipmentView, ShipmentDetailDialog
│   ├── SupplierBill/    # SupplierBillView, AddSupplierBillDialog
│   └── Inventory/       # ItemView, AddItemDialog
└── Tools/
    ├── ConnectionDB.cs, Result.cs, ViewModelBase.cs, ViewModelCommand.cs
    └── Enums/           # EnumTypeStates, EnumBillState, EnumMovementType, EnumPresentation
```

## Namespaces completos

### Modelos
- `SaebSMG.Modelo.Persona` → Person (base), Cliente, Supplier, Freighter
- `SaebSMG.Modelo.Factura` → Bill, BillDetail, SupplierBill, SupplierBillDetail
- `SaebSMG.Modelo.Inventory` → Item, Store, InventoryStock, LowStockAlert
- `SaebSMG.Modelo.Entregas` → Shipment
- `SaebSMG.Model.Persona` → User, UserAccount (ojo: `Model` sin `o`)
- **Sin namespace:** ShipmentDetail, ItemMovements (archivos sueltos en raíz)

### Repositorios
- `SaebSMG.Repository.Person` → ClientRepository, SupplierRepository, FreighterRepository, UserRepository, IUserReposirty
- `SaebSMG.Repository.Factura` → BillRepository, SupplierBillRepository, SupplierBillDetailRepository
- `SaebSMG.Repository` → BillDetailRepository (ojo: está en namespace raíz)
- `SaebSMG.Repository.Inventory` → ItemRepository, StoreRepository, InventoryStockRepository
- `SaebSMG.Repository.Entregas` → ShipmentRepository, ShipmentDetailRepository
- `SaebSMG.Repository.Kardex` → ItemMovementsRepository

### ViewModels
- `SaebSMG.ViewModel` → MainViewModel, HomeViewModel, LoginViewModel, TablaViewModel, ClientViewModel, FreighterViewModel, CrudViewModel<T>, AddPersonViewModel, AddClientViewModel, AddSupplierViewModel, AddFreighterViewModel
- `SaebSMG.ViewModel.Bill` → BillViewModel, AddBillViewModel
- `SaebSMG.ViewModel.Kardex` → KardexViewModel
- `SaebSMG.ViewModel.Shipment` → ShipmentViewModel, ShipmentDetailViewModel
- `SaebSMG.ViewModel.SupplierBill` → SupplierBillViewModel, AddSupplierBillViewModel
- `SaebSMG.ViewModel.Inventory` → ItemViewModel, AddItemViewModel, StoreViewModel, AddStoreViewModel

### Views
- `SaebSMG.View` → MainView, HomeView, LoginView, TablaView, ClientView, SupplierView, FreighterView, StoreView, CrudView, KardexView
- `SaebSMG.View.Dialogs` → AddPersonDialog, AddStoreDialog, AddSupplierDialog, AddFreighterDialog
- `SaebSMG.View.Bill` → BillView, AddBillDialog
- `SaebSMG.View.Shipment` → ShipmentView, ShipmentDetailDialog
- `SaebSMG.View.SupplierBill` → SupplierBillView, AddSupplierBillDialog
- `SaebSMG.View.Inventory` → ItemView, AddItemDialog

### Services
- `SaebSMG.Services` → ShipmentService, SupplierBillService, ItemService

### Tools/Enums
- `SaebSMG.Tools` → ConnectionDB, Result, ViewModelBase, ViewModelCommand
- `SaebSMG.Tools.Enums` → EnumTypeStates, EnumBillState, EnumMovementType, EnumPresentation

## IMPORTANTE: Colisión de nombres

**NUNCA usar `SaebSMG.ViewModel.Item` como namespace** — colisiona con la clase `Item` de `SaebSMG.Modelo.Inventory`. Por eso se usa `SaebSMG.ViewModel.Inventory`.

## Modelos de datos

### Person (base) → Cliente, Freighter heredan
```
Id (int), Cc (string), Name, LastName, LastName2?, Phone, Address, CreationDate, IsActive
FullName => "{Name} {LastName} {LastName2}"
```

### Supplier (NO hereda de Person)
```
Nit (int), Name, Address, IsActive
```

### Item
```
Id, Code (int), Name, IsActive, Weight (decimal), MinStock (decimal), Presentation (EnumPresentation)
DisplayByCode => "{Code} - {Name}"
DisplayByName => "{Name} - {Code}"
```

### Store
```
Id, Name, Location, IsActive
```

### Bill
```
Id, BillNumber (int), CreationDate, ClientId (int), Address, State (EnumBillState)
Position (int?), Place (string, default "List"), IsBlock (bool, default false)
```
**ClientId referencia Clientes.Id, NO Nit**

### BillDetail
```
Id, BillId, ProductId, Quantity (decimal)
```

### SupplierBill
```
Id, BillNumber (int), NitSupplier (int), CreationDate
```

### SupplierBillDetail
```
Id, BillId, ProductId, StoreId, Quantity (decimal)
```

### Shipment
```
Id, FreighterId, BillId, TotalWeight (decimal), CreationDate, DeliveryDate (DateTime?), IsDelivered (bool)
```

### ShipmentDetail (SIN namespace)
```
Id, ShipmentId, ItemId, StoreId, Quantity (decimal)
```

### ItemMovements (SIN namespace)
```
Id, ItemId, StoreId, Quantity (decimal), MovementType (EnumMovementType), MovementDate, Reference (string), ReferenceId (int)
```

### InventoryStock
```
ItemId, StoreId, Stock (decimal)
```

### LowStockAlert
```
ItemId, StoreId, Stock (decimal)
```

## Enums

```csharp
EnumBillState: Canceled=0, Pending=1, Delivered=2, Frozen=3
EnumMovementType: Entrada, Salida
EnumPresentation: Unidad=0, Caja=1, Bolsa=2, Saco=3, Metro=4, MetroCuadrado=5, MetroCubico=6, Kilogramo=7, Litro=8, Galon=9, Rollo=10, Paquete=11
EnumTypeStates: Success, Created, Updated, Activated, Deactivated, AlreadyExists, NotFound, InvalidData, DbError, Error
```

## Result pattern

Todos los repositorios y servicios retornan `Result`:
```csharp
Result.Ok(EnumTypeStates.Success, "message")
Result.Fail(EnumTypeStates.Error, "message")
// Propiedades: Success (bool), OperationState (EnumTypeStates), Message (string)
```

Los datos se retornan vía parámetros `out`:
```csharp
public Result GetAll(out List<Item> items) { ... }
public Result GetById(int id, out Shipment shipment) { shipment = null; ... }
```

**SIEMPRE inicializar parámetros `out` antes de cualquier return temprano.**

## Tablas de base de datos (nombres reales)

- `Clientes` (NO "Clients")
- `Bills`
- `BillDetails`
- `Shipments`
- `ShipmentDetails`
- `Freighters`
- `SupplierBills`
- `SupplierBillDetails`
- `Items`
- `Stores`
- `InventoryStock`
- `ItemMovements`
- `Suppliers`
- `Users`

## Navegación principal (MainViewModel)

MainViewModel usa `CurrentViewModel` con `ContentControl` + `DataTemplate` para navegación:
```csharp
ShowHomeViewCommand → HomeViewModel, Caption="Inicio", Icon=IconChar.Home
ShowTablaViewCommand → TablaViewModel, Caption="Tablas", Icon=IconChar.Table
ShowBillViewCommand → BillViewModel, Caption="Facturas", Icon=IconChar.File
ShowSupplierBillViewCommand → SupplierBillViewModel, Caption="Ingresos", Icon=IconChar.Truck
ShowShipmentViewCommand → ShipmentViewModel, Caption="Envíos", Icon=IconChar.TruckFast
ShowItemViewCommand → ItemViewModel, Caption="Inventario", Icon=IconChar.BoxesStacked
ShowKardexViewCommand → KardexViewModel, Caption="Kardex", Icon=IconChar.TableList
```

## TablaViewModel (sub-navegación)

TablaView tiene tabs horizontales con su propio `CurrentTableViewModel`:
- ClientViewModel, SupplierViewModel, FreighterViewModel, StoreViewModel (ahora en ViewModel.Inventory)

## Patrón de Dialog (crear/editar)

```csharp
// ViewModel del dialog:
public Action<bool>? CloseAction { get; set; }
// Para cerrar: CloseAction?.Invoke(true) // éxito, o false para cancelar

// Code-behind del dialog:
public AddXxxDialog(AddXxxViewModel viewModel) {
    InitializeComponent();
    DataContext = viewModel;
    viewModel.CloseAction = success => { DialogResult = success; Close(); };
}

// Desde el ViewModel padre:
var vm = new AddXxxViewModel();
var dialog = new AddXxxDialog(vm) { Owner = Application.Current.MainWindow };
if (dialog.ShowDialog() == true) LoadData();
```

## Patrón de ComboBox editable con filtrado

Sin librerías externas. El filtrado se hace en code-behind (excepción válida a MVVM):

**ViewModel:**
```csharp
private List<Item> _allItems = new();
public ObservableCollection<Item> FilteredItems { get; } = new();

public void FilterItems(string search) {
    FilteredItems.Clear();
    var filtered = string.IsNullOrWhiteSpace(search) ? _allItems
        : _allItems.Where(i => i.Code.ToString().Contains(search) || i.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
    foreach (var i in filtered) FilteredItems.Add(i);
}
```

**XAML:** ComboBox con `Style="{StaticResource EditableComboBoxStyle}"` definido en `Window.Resources` del dialog. El style incluye `IsEditable=True`, `IsTextSearchEnabled=False`, template con `PART_EditableTextBox`.

**Code-behind:**
```csharp
AttachComboBoxHandlers(ComboBox cb, bool isItem) {
    cb.AddHandler(TextBox.PreviewMouseUpEvent, ...);   // Deseleccionar texto al click
    cb.AddHandler(TextBox.PreviewKeyDownEvent, ...);   // Enter=cerrar+foco siguiente, Escape=cerrar, Down=abrir
    cb.AddHandler(TextBox.KeyUpEvent, ...);            // Filtrar llamando VM.FilterItems/FilterSuppliers
    cb.AddHandler(TextBox.SelectionChangedEvent, ...); // Limpiar texto si SelectedItem==null
}
```

## Módulos completados

### Login
- LoginViewModel con autenticación por Thread.CurrentPrincipal

### Home
- Solo imagen placeholder. Pendiente: dashboard con resúmenes

### Tablas (TablaView con tabs)
- Clientes, Proveedores, Fleteros, Bodegas
- CrudViewModel<T> base genérica con Search, Activate, Deactivate, OpenCreate, OpenUpdate
- Toggle activos/eliminados

### Kardex
- KardexViewModel con filtros: fecha desde/hasta, bodega, ítem
- Muestra movimientos de inventario

### Facturas (Bill)
- BillView con tarjetas drag & drop
- Sistema de turnos y posiciones
- Bloqueo de facturas (IsBlock)
- AddBillDialog con ComboBox editables filtrados para cliente e ítems
- Estados: Pending, Delivered, Canceled, Frozen

### Ingresos de Proveedor (SupplierBill)
- Lista con búsqueda por código/proveedor/ítem
- Crear ingreso: proveedor + ítems con bodega por ítem
- Cancelación con reversión automática de stock (movimientos Salida)
- Al crear: movimientos Entrada automáticos
- Reference: "Supplier Bill {id}" o "Cancelled Supplier Bill {id}"

### Envíos (Shipment)
- Vista con 2 pestañas: "En proceso" (tarjetas) + "Historial" (tabla)
- Tarjetas muestran: Envío #, Peso, Factura, Fletero, Cliente, Dirección (NO fecha)
- Los envíos NO se crean aquí — se crean desde BillView
- ShipmentDetailDialog: ver detalles + botón "Marcar como entregado"
- Historial con filtros: fecha desde/hasta, búsqueda por cliente/fletero/factura
- SQL JOINs: Shipments → Bills → Clientes (via b.ClientId = c.Id)

### Inventario (Items)
- Tabla con columnas fijas (Código, Nombre, Peso/kg, Presentación, Total) + columnas dinámicas por bodega
- MinStock oculta pero usada para colores
- Colores de stock: verde (stock > minStock), amarillo (0 < stock ≤ minStock), rojo (stock ≤ 0)
- Columnas dinámicas y colores se aplican en code-behind (ItemView.xaml.cs)
- CRUD: crear, editar, activar/desactivar
- AddItemDialog: Código, Nombre, Peso, Presentación (enum), Stock mínimo

## Pendiente

- HomeView dashboard (envíos pendientes, alertas stock bajo, facturas del día)
- Integración de LowStockAlert (modelo y repo existen, sin vista)
- Botón ⚠️ en barra superior (ya existe en MainView, sin funcionalidad)

## Estilos globales usados en XAML

- `{StaticResource Montserrat}` — font family principal
- `{StaticResource SearchBoxStyle}` — TextBox de búsqueda
- `{StaticResource ActionButtonStyle}` — botones de acción
- `{StaticResource TableActionButtonStyle}` — botones dentro de DataGrid
- `{StaticResource CrudDataGridStyle}` — estilo base de DataGrid
- `{StaticResource DialogPrimaryButton}` — botón principal de dialogs
- `{StaticResource DialogGhostButton}` — botón secundario/cancelar de dialogs
- `{StaticResource panelColor}`, `{StaticResource buttonBackground}` — colores de fondo
- `{StaticResource titleColor1}`, `titleColor2`, `titleColor3` — colores de texto
- `{StaticResource color1}` a `{StaticResource color9}` — paleta de colores para tags
- `{StaticResource StringToVisibility}` — converter para mostrar/ocultar con strings vacíos
- `{StaticResource BoolToVisibility}` — converter bool a Visibility
- `{StaticResource panelActiveColor}`, `{StaticResource panelOverColor}` — estados de panel

## Dependencias NuGet

- FontAwesome.Sharp (iconos)
- Dapper (ORM para repositorios)
- Microsoft.Data.SqlClient (conexión SQL Server)
