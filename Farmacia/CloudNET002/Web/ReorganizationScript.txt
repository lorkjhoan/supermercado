CREATE TABLE [GXA0001] ([ProductoCodigo] decimal( 10) NOT NULL IDENTITY(1,1), [productoNombre] nchar(50) NOT NULL , [ProductoPrecio] money NOT NULL , [ProductoCantidad] smallint NOT NULL , [CategoriaProductoCodigo] smallint NOT NULL , [ProductoCodigoBarras] nchar(30) NOT NULL , [ProveedoresCodigo] int NOT NULL , [ProductoImagen] VARBINARY(MAX) NOT NULL , [ProductoImagen_GXI] varchar(2048) NOT NULL );
SET IDENTITY_INSERT [GXA0001] ON;
INSERT INTO [GXA0001] ([ProductoCodigo], [productoNombre], [ProductoPrecio], [ProductoCantidad], [CategoriaProductoCodigo], [ProductoCodigoBarras], [ProveedoresCodigo], [ProductoImagen], [ProductoImagen_GXI]) SELECT [ProductoCodigo], [productoNombre], [ProductoPrecio], [ProductoCantidad], [CategoriaProductoCodigo], [ProductoCodigoBarras], [ProveedoresCodigo], [ProductoImagen], [ProductoImagen_GXI] FROM [Producto] T1;
SET IDENTITY_INSERT [GXA0001] OFF;
DROP TABLE [Producto];
sp_rename '[GXA0001]', 'Producto';
ALTER TABLE [Producto] ADD PRIMARY KEY([ProductoCodigo]);
CREATE NONCLUSTERED INDEX [IPRODUCTO1] ON [Producto] ([CategoriaProductoCodigo] );
CREATE NONCLUSTERED INDEX [IPRODUCTO2] ON [Producto] ([ProveedoresCodigo] );

CREATE TABLE [GXA0004] ([EmpleadosCodigo] int NOT NULL IDENTITY(1,1), [EmpleadosNombres] nchar(30) NOT NULL , [EmpleadosApellidos] nchar(30) NOT NULL , [CargosCodigo] int NOT NULL );
SET IDENTITY_INSERT [GXA0004] ON;
INSERT INTO [GXA0004] ([EmpleadosCodigo], [EmpleadosNombres], [EmpleadosApellidos], [CargosCodigo]) SELECT [EmpleadosCodigo], [EmpleadosNombres], [EmpleadosApellidos], [CargosCodigo] FROM [Empleados] T1;
SET IDENTITY_INSERT [GXA0004] OFF;
DROP TABLE [Empleados];
sp_rename '[GXA0004]', 'Empleados';
ALTER TABLE [Empleados] ADD PRIMARY KEY([EmpleadosCodigo]);
CREATE NONCLUSTERED INDEX [IEMPLEADOS1] ON [Empleados] ([CargosCodigo] );

CREATE TABLE [GXA0005] ([CargosCodigo] int NOT NULL IDENTITY(1,1), [CargosCargo] nchar(30) NOT NULL );
SET IDENTITY_INSERT [GXA0005] ON;
INSERT INTO [GXA0005] ([CargosCodigo], [CargosCargo]) SELECT [CargosCodigo], [CargosCargo] FROM [Cargos] T1;
SET IDENTITY_INSERT [GXA0005] OFF;
DROP TABLE [Cargos];
sp_rename '[GXA0005]', 'Cargos';
ALTER TABLE [Cargos] ADD PRIMARY KEY([CargosCodigo]);

CREATE TABLE [GXA0007] ([ProveedoresCodigo] int NOT NULL IDENTITY(1,1), [ProveedoresNombre] nchar(30) NOT NULL , [ProveedoresTelefono] nchar(30) NOT NULL , [ProveedoresCorreo] nchar(30) NOT NULL , [ProveedoresDireccion] nchar(30) NOT NULL );
SET IDENTITY_INSERT [GXA0007] ON;
INSERT INTO [GXA0007] ([ProveedoresCodigo], [ProveedoresNombre], [ProveedoresTelefono], [ProveedoresCorreo], [ProveedoresDireccion]) SELECT [ProveedoresCodigo], [ProveedoresNombre], [ProveedoresTelefono], [ProveedoresCorreo], [ProveedoresDireccion] FROM [Proveedores] T1;
SET IDENTITY_INSERT [GXA0007] OFF;
DROP TABLE [Proveedores];
sp_rename '[GXA0007]', 'Proveedores';
ALTER TABLE [Proveedores] ADD PRIMARY KEY([ProveedoresCodigo]);

CREATE TABLE [GXA0008] ([FacturasCodigo] int NOT NULL IDENTITY(1,1), [FacturasFecha] datetime NOT NULL , [FacturasTotal] money NOT NULL , [ClientesDocumento] int NOT NULL , [EmpleadosCodigo] int NOT NULL );
SET IDENTITY_INSERT [GXA0008] ON;
INSERT INTO [GXA0008] ([FacturasCodigo], [FacturasFecha], [FacturasTotal], [ClientesDocumento], [EmpleadosCodigo]) SELECT [FacturasCodigo], [FacturasFecha], [FacturasTotal], [ClientesDocumento], [EmpleadosCodigo] FROM [Facturas] T1;
SET IDENTITY_INSERT [GXA0008] OFF;
DROP TABLE [Facturas];
sp_rename '[GXA0008]', 'Facturas';
ALTER TABLE [Facturas] ADD PRIMARY KEY([FacturasCodigo]);
CREATE NONCLUSTERED INDEX [IFACTURAS1] ON [Facturas] ([EmpleadosCodigo] );
CREATE NONCLUSTERED INDEX [IFACTURAS2] ON [Facturas] ([ClientesDocumento] );

CREATE TABLE [GXA0009] ([DetalleFacturaCodigo] int NOT NULL IDENTITY(1,1), [FacturasCodigo] int NOT NULL , [ProductoCodigo] decimal( 10) NOT NULL , [DetalleFacturaCantidad] smallint NOT NULL );
SET IDENTITY_INSERT [GXA0009] ON;
INSERT INTO [GXA0009] ([DetalleFacturaCodigo], [FacturasCodigo], [ProductoCodigo], [DetalleFacturaCantidad]) SELECT [DetalleFacturaCodigo], [FacturasCodigo], [ProductoCodigo], convert(int, 0) FROM [DetalleFactura] T1;
SET IDENTITY_INSERT [GXA0009] OFF;
DROP TABLE [DetalleFactura];
sp_rename '[GXA0009]', 'DetalleFactura';
ALTER TABLE [DetalleFactura] ADD PRIMARY KEY([DetalleFacturaCodigo]);
CREATE NONCLUSTERED INDEX [IDETALLEFACTURA1] ON [DetalleFactura] ([ProductoCodigo] );
CREATE NONCLUSTERED INDEX [IDETALLEFACTURA2] ON [DetalleFactura] ([FacturasCodigo] );

ALTER TABLE [DetalleFactura] ADD CONSTRAINT [IDETALLEFACTURA2] FOREIGN KEY ([FacturasCodigo]) REFERENCES [Facturas] ([FacturasCodigo]);
ALTER TABLE [DetalleFactura] ADD CONSTRAINT [IDETALLEFACTURA1] FOREIGN KEY ([ProductoCodigo]) REFERENCES [Producto] ([ProductoCodigo]);

ALTER TABLE [Facturas] ADD CONSTRAINT [IFACTURAS2] FOREIGN KEY ([ClientesDocumento]) REFERENCES [Clientes] ([ClientesDocumento]);
ALTER TABLE [Facturas] ADD CONSTRAINT [IFACTURAS1] FOREIGN KEY ([EmpleadosCodigo]) REFERENCES [Empleados] ([EmpleadosCodigo]);

ALTER TABLE [Empleados] ADD CONSTRAINT [IEMPLEADOS1] FOREIGN KEY ([CargosCodigo]) REFERENCES [Cargos] ([CargosCodigo]);

ALTER TABLE [Producto] ADD CONSTRAINT [IPRODUCTO1] FOREIGN KEY ([CategoriaProductoCodigo]) REFERENCES [CategoriaProducto] ([CategoriaProductoCodigo]);
ALTER TABLE [Producto] ADD CONSTRAINT [IPRODUCTO2] FOREIGN KEY ([ProveedoresCodigo]) REFERENCES [Proveedores] ([ProveedoresCodigo]);

