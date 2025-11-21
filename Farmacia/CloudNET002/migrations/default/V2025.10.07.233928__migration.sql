CREATE TABLE [Proveedores] ([ProveedoresCodigo] int NOT NULL , [ProveedoresNombre] nchar(30) NOT NULL , [ProveedoresTelefono] nchar(30) NOT NULL , [ProveedoresCorreo] nchar(30) NOT NULL , [ProveedoresDireccion] nchar(30) NOT NULL , PRIMARY KEY([ProveedoresCodigo]));

ALTER TABLE [Producto] ADD [ProductoCodigoBarras] nchar(30) NOT NULL CONSTRAINT ProductoCodigoBarrasProducto_DEFAULT DEFAULT '', [ProveedoresCodigo] int NOT NULL CONSTRAINT ProveedoresCodigoProducto_DEFAULT DEFAULT convert(int, 0);
ALTER TABLE [Producto] DROP CONSTRAINT ProductoCodigoBarrasProducto_DEFAULT;
ALTER TABLE [Producto] DROP CONSTRAINT ProveedoresCodigoProducto_DEFAULT;
INSERT INTO [Proveedores] ([ProveedoresCodigo], [ProveedoresNombre], [ProveedoresTelefono], [ProveedoresCorreo], [ProveedoresDireccion]) SELECT TOP 1 convert(int, 0), ' ', ' ', ' ', ' ' FROM [Producto];
CREATE NONCLUSTERED INDEX [IPRODUCTO2] ON [Producto] ([ProveedoresCodigo] );

CREATE TABLE [Facturas] ([FacturasCodigo] int NOT NULL , [FacturasFecha] datetime NOT NULL , [FacturasTotal] money NOT NULL , [ClientesDocumento] int NOT NULL , [EmpleadosCodigo] int NOT NULL , PRIMARY KEY([FacturasCodigo]));
CREATE NONCLUSTERED INDEX [IFACTURAS1] ON [Facturas] ([EmpleadosCodigo] );
CREATE NONCLUSTERED INDEX [IFACTURAS2] ON [Facturas] ([ClientesDocumento] );

CREATE TABLE [DetalleFactura] ([DetalleFacturaCodigo] int NOT NULL , [FacturasCodigo] int NOT NULL , [ProductoCodigo] decimal( 10) NOT NULL , [cantidad] int NOT NULL , PRIMARY KEY([DetalleFacturaCodigo]));
CREATE NONCLUSTERED INDEX [IDETALLEFACTURA1] ON [DetalleFactura] ([ProductoCodigo] );
CREATE NONCLUSTERED INDEX [IDETALLEFACTURA2] ON [DetalleFactura] ([FacturasCodigo] );

CREATE TABLE [Clientes] ([ClientesDocumento] int NOT NULL , [ClientesNombres] nchar(30) NOT NULL , [ClientesApellidos] nchar(30) NOT NULL , [ClientesCorreo] nchar(30) NOT NULL , [ClientesTelefono] nchar(30) NOT NULL , PRIMARY KEY([ClientesDocumento]));

CREATE TABLE [Cargos] ([CargosCodigo] int NOT NULL , [CargosCargo] nchar(30) NOT NULL , PRIMARY KEY([CargosCodigo]));

CREATE TABLE [Empleados] ([EmpleadosCodigo] int NOT NULL , [EmpleadosNombres] nchar(30) NOT NULL , [EmpleadosApellidos] nchar(30) NOT NULL , [CargosCodigo] int NOT NULL , PRIMARY KEY([EmpleadosCodigo]));
CREATE NONCLUSTERED INDEX [IEMPLEADOS1] ON [Empleados] ([CargosCodigo] );

ALTER TABLE [Empleados] ADD CONSTRAINT [IEMPLEADOS1] FOREIGN KEY ([CargosCodigo]) REFERENCES [Cargos] ([CargosCodigo]);

ALTER TABLE [Facturas] ADD CONSTRAINT [IFACTURAS2] FOREIGN KEY ([ClientesDocumento]) REFERENCES [Clientes] ([ClientesDocumento]);
ALTER TABLE [Facturas] ADD CONSTRAINT [IFACTURAS1] FOREIGN KEY ([EmpleadosCodigo]) REFERENCES [Empleados] ([EmpleadosCodigo]);

ALTER TABLE [DetalleFactura] ADD CONSTRAINT [IDETALLEFACTURA2] FOREIGN KEY ([FacturasCodigo]) REFERENCES [Facturas] ([FacturasCodigo]);
ALTER TABLE [DetalleFactura] ADD CONSTRAINT [IDETALLEFACTURA1] FOREIGN KEY ([ProductoCodigo]) REFERENCES [Producto] ([ProductoCodigo]);

ALTER TABLE [Producto] ADD CONSTRAINT [IPRODUCTO2] FOREIGN KEY ([ProveedoresCodigo]) REFERENCES [Proveedores] ([ProveedoresCodigo]);

