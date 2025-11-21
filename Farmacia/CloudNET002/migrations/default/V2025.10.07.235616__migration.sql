ALTER TABLE [Producto] ADD [ProductoImagen] VARBINARY(MAX) NOT NULL CONSTRAINT ProductoImagenProducto_DEFAULT DEFAULT CONVERT(varbinary(1), ''), [ProductoImagen_GXI] varchar(2048) NOT NULL CONSTRAINT ProductoImagen_GXIProducto_DEFAULT DEFAULT '';
ALTER TABLE [Producto] DROP CONSTRAINT ProductoImagenProducto_DEFAULT;
ALTER TABLE [Producto] DROP CONSTRAINT ProductoImagen_GXIProducto_DEFAULT;

