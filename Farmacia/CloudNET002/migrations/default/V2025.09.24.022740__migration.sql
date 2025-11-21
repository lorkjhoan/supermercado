CREATE TABLE [CategoriaProducto] ([CategoriaProductoCodigo] smallint NOT NULL IDENTITY(1,1), [CategoriaProductoNombre] nchar(50) NOT NULL , PRIMARY KEY([CategoriaProductoCodigo]));

CREATE TABLE [Producto] ([ProductoCodigo] decimal( 10) NOT NULL , [productoNombre] nchar(50) NOT NULL , [ProductoPrecio] money NOT NULL , [ProductoCantidad] smallint NOT NULL , [CategoriaProductoCodigo] smallint NOT NULL , PRIMARY KEY([ProductoCodigo]));
CREATE NONCLUSTERED INDEX [IPRODUCTO1] ON [Producto] ([CategoriaProductoCodigo] );

ALTER TABLE [Producto] ADD CONSTRAINT [IPRODUCTO1] FOREIGN KEY ([CategoriaProductoCodigo]) REFERENCES [CategoriaProducto] ([CategoriaProductoCodigo]);

