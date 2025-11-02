USE Ferreteria502;
GO

-- =============================================
-- ROLES
-- =============================================
INSERT INTO Roles (NombreRol, Descripcion, Pantalla, TipoPermiso, Estado, UsuarioAuditoria)
VALUES
('Administrador', 'Control total del sistema', 'Todas', 'Full Access', 1, 'admin'),
('Vendedor', 'Gestión de ventas y clientes', 'Ventas', 'Lectura/Escritura', 1, 'admin'),
('Bodeguero', 'Gestión de inventario', 'Inventario', 'Lectura/Escritura', 1, 'admin'),
('Contador', 'Control de pagos y reportes', 'Pagos', 'Lectura/Escritura', 1, 'admin');

-- =============================================
-- SUCURSALES
-- =============================================
INSERT INTO Sucursales (NombreSucursal, Direccion, Telefono, Correo, CodigoPostal, Estado, UsuarioAuditoria)
VALUES
('Sucursal Central', 'Zona 1, Ciudad de Guatemala', '5555-1111', 'central@ferre502.com', '01001', 1, 'admin'),
('Sucursal Antigua', 'Calle del Arco #5, Antigua Guatemala', '5555-2222', 'antigua@ferre502.com', '03001', 1, 'admin'),
('Sucursal Escuintla', 'Km 57 CA-9, Escuintla', '5555-3333', 'escuintla@ferre502.com', '05001', 1, 'admin');

-- =============================================
-- DISTRIBUIDORES
-- =============================================
INSERT INTO Distribuidores (Nombre, Telefono, Correo, Direccion, Estado, UsuarioAuditoria)
VALUES
('Materiales del Sur', '4444-1111', 'contacto@matersur.com', 'Calzada Aguilar Batres, Guatemala', 1, 'admin'),
('Cementos Nacionales', '4444-2222', 'ventas@cementosnac.com', 'Km 22 Carretera al Pacífico', 1, 'admin'),
('AceroGuate', '4444-3333', 'info@aceroguate.com', 'Zona 6, Guatemala', 1, 'admin');

-- =============================================
-- EMPLEADOS
-- =============================================
INSERT INTO Empleados (Nombres, Telefono, Correo, Cargo, SalarioBase, FechaIngreso, Estado, UsuarioAuditoria)
VALUES
('Carlos López', '5010-1234', 'clopez@ferre502.com', 'Gerente General', 7500.00, '2022-05-10', 1, 'admin'),
('Ana Martínez', '5020-2345', 'amartinez@ferre502.com', 'Vendedor', 3500.00, '2023-01-15', 1, 'admin'),
('Luis Ramírez', '5030-3456', 'lramirez@ferre502.com', 'Bodeguero', 3000.00, '2023-03-01', 1, 'admin');

-- =============================================
-- USUARIOS
-- =============================================
INSERT INTO Usuarios (IdEmpleado, IdRol, NombreUsuario, Clave, Estado, UsuarioAuditoria)
VALUES
(1, 1, 'admin', '12345', 1, 'admin'),
(2, 2, 'ana_m', '12345', 1, 'admin'),
(3, 3, 'luis_r', '12345', 1, 'admin');

-- =============================================
-- CLIENTES
-- =============================================
INSERT INTO Clientes (Nombres, Nit, Telefono, Direccion, Departamento, TipoCliente, Estado, UsuarioAuditoria)
VALUES
('Juan Pérez', '1234567-8', '5100-1111', 'Zona 5, Guatemala', 'Guatemala', 'Particular', 1, 'ana_m'),
('Construcciones SRL', '7654321-0', '5200-2222', 'Zona 12, Guatemala', 'Guatemala', 'Empresa', 1, 'ana_m'),
('María Gómez', '8888888-8', '5300-3333', 'Antigua Guatemala', 'Sacatepéquez', 'Particular', 1, 'ana_m');

-- =============================================
-- MATERIALES
-- =============================================
INSERT INTO Materiales (IdDistribuidor, CodigoBarra, Nombre, Precio, Stock, Categoria, Estado, UsuarioAuditoria)
VALUES
(1, 'MAT-001', 'Cemento Gris 50kg', 80.00, 200, 'Construcción', 1, 'luis_r'),
(2, 'MAT-002', 'Varilla de acero 3/8"', 45.00, 150, 'Construcción', 1, 'luis_r'),
(3, 'MAT-003', 'Pintura blanca 1 gl', 120.00, 90, 'Pinturas', 1, 'luis_r'),
(1, 'MAT-004', 'Arena gruesa m³', 250.00, 60, 'Agregados', 1, 'luis_r');

-- =============================================
-- INVENTARIOS
-- =============================================
INSERT INTO Inventarios (IdSucursal, IdMaterial, Cantidad, FechaUltimaActualizacion, StockMinimo, Estado, UsuarioAuditoria)
VALUES
(1, 1, 120, GETDATE(), 20, 1, 'luis_r'),
(1, 2, 100, GETDATE(), 15, 1, 'luis_r'),
(2, 3, 60, GETDATE(), 10, 1, 'luis_r'),
(3, 4, 40, GETDATE(), 5, 1, 'luis_r');

-- =============================================
-- VENTAS
-- =============================================
INSERT INTO Ventas (IdCliente, IdSucursal, FechaVenta, TotalVenta, MetodoPago, Estado, UsuarioAuditoria)
VALUES
(1, 1, GETDATE(), 500.00, 'Efectivo', 1, 'ana_m'),
(2, 2, GETDATE(), 1200.00, 'Transferencia', 1, 'ana_m'),
(3, 3, GETDATE(), 300.00, 'Tarjeta', 1, 'ana_m');

-- =============================================
-- DETALLE VENTAS
-- =============================================
INSERT INTO DetalleVentas (IdVenta, IdMaterial, Cantidad, PrecioUnitario, Descuento, Impuesto, Total, Estado, UsuarioAuditoria)
VALUES
(1, 1, 5, 80.00, 20.00, 48.00, 460.00, 1, 'ana_m'),
(2, 2, 20, 45.00, 90.00, 108.00, 810.00, 1, 'ana_m'),
(3, 3, 2, 120.00, 0.00, 28.80, 268.80, 1, 'ana_m');

-- =============================================
-- ENVIOS
-- =============================================
INSERT INTO Envios (IdVenta, FechaEnvio, DireccionEnvio, VehiculoAsignado, CostoEnvio, Estado, UsuarioAuditoria)
VALUES
(1, GETDATE(), 'Zona 5, Guatemala', 'Pick-Up Toyota', 50.00, 1, 'luis_r'),
(2, GETDATE(), 'Zona 12, Guatemala', 'Camión Isuzu', 120.00, 1, 'luis_r');

-- =============================================
-- DETALLE ENVIOS
-- =============================================
INSERT INTO DetalleEnvios (IdEnvio, IdMaterial, Cantidad, CostoUnitario, CostoTotal, Estado, UsuarioAuditoria)
VALUES
(1, 1, 5, 80.00, 400.00, 1, 'luis_r'),
(2, 2, 20, 45.00, 900.00, 1, 'luis_r');

-- =============================================
-- PAGOS
-- =============================================

-- Pagos Clientes
INSERT INTO PagosClientes (IdVenta, FechaPago, Monto, MetodoPago, Referencia, Estado, UsuarioAuditoria)
VALUES
(1, GETDATE(), 500.00, 'Efectivo', 'Caja01', 1, 'ana_m'),
(2, GETDATE(), 1200.00, 'Transferencia', 'TRX123', 1, 'ana_m');

-- Pagos Distribuidores
INSERT INTO PagosDistribuidores (IdDistribuidor, FechaPago, Monto, MetodoPago, Referencia, Estado, UsuarioAuditoria)
VALUES
(1, GETDATE(), 2000.00, 'Transferencia', 'PD001', 1, 'conta'),
(2, GETDATE(), 3500.00, 'Cheque', 'PD002', 1, 'conta');

-- Pagos Empleados
INSERT INTO PagosEmpleados (IdEmpleado, Anio, Mes, SalarioBase, HorasExtras, Bonos, Descuentos, PagoTotal, FechaPago, MetodoPago, Estado, UsuarioAuditoria)
VALUES
(1, 2025, 10, 7500.00, 5, 500.00, 0.00, 8250.00, GETDATE(), 'Transferencia', 1, 'conta'),
(2, 2025, 10, 3500.00, 10, 300.00, 50.00, 3950.00, GETDATE(), 'Efectivo', 1, 'conta'),
(3, 2025, 10, 3000.00, 8, 200.00, 0.00, 3320.00, GETDATE(), 'Efectivo', 1, 'conta');
