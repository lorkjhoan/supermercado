using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using GeneXus.Reorg;
using System.Threading;
using GeneXus.Programs;
using System.Data;
using GeneXus.Data;
using GeneXus.Data.ADO;
using GeneXus.Data.NTier;
using GeneXus.Data.NTier.ADO;
using GeneXus.XML;
using GeneXus.Search;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Xml.Serialization;
namespace GeneXus.Programs {
   public class reorg : GXReorganization
   {
      public reorg( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("Farmacia", false);
      }

      public reorg( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( )
      {
         initialize();
         ExecuteImpl();
      }

      protected override void ExecutePrivate( )
      {
         if ( PreviousCheck() )
         {
            ExecuteReorganization( ) ;
         }
      }

      private void FirstActions( )
      {
         /* Load data into tables. */
      }

      public void ReorganizeProducto( )
      {
         string cmdBuffer = "";
         /* Indices for table Producto */
         try
         {
            cmdBuffer=" CREATE TABLE [GXA0001] ([ProductoCodigo] decimal( 10) NOT NULL IDENTITY(1,1), [productoNombre] nchar(50) NOT NULL , [ProductoPrecio] money NOT NULL , [ProductoCantidad] smallint NOT NULL , [CategoriaProductoCodigo] smallint NOT NULL , [ProductoCodigoBarras] nchar(30) NOT NULL , [ProveedoresCodigo] int NOT NULL , [ProductoImagen] VARBINARY(MAX) NOT NULL , [ProductoImagen_GXI] varchar(2048) NOT NULL )  "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               DropTableConstraints( "[GXA0001]") ;
               cmdBuffer=" DROP TABLE [GXA0001] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
               try
               {
                  DropTableConstraints( "[GXA0001]") ;
                  cmdBuffer=" DROP VIEW [GXA0001] "
                  ;
                  RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                  RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
                  RGZ.ExecuteStmt() ;
                  RGZ.Drop();
               }
               catch
               {
                  try
                  {
                     DropTableConstraints( "[GXA0001]") ;
                     cmdBuffer=" DROP FUNCTION [GXA0001] "
                     ;
                     RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                     RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
                     RGZ.ExecuteStmt() ;
                     RGZ.Drop();
                  }
                  catch
                  {
                  }
               }
            }
            cmdBuffer=" CREATE TABLE [GXA0001] ([ProductoCodigo] decimal( 10) NOT NULL IDENTITY(1,1), [productoNombre] nchar(50) NOT NULL , [ProductoPrecio] money NOT NULL , [ProductoCantidad] smallint NOT NULL , [CategoriaProductoCodigo] smallint NOT NULL , [ProductoCodigoBarras] nchar(30) NOT NULL , [ProveedoresCodigo] int NOT NULL , [ProductoImagen] VARBINARY(MAX) NOT NULL , [ProductoImagen_GXI] varchar(2048) NOT NULL )  "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         cmdBuffer=" SET IDENTITY_INSERT [GXA0001] ON "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         cmdBuffer=" INSERT INTO [GXA0001] ([ProductoCodigo], [productoNombre], [ProductoPrecio], [ProductoCantidad], [CategoriaProductoCodigo], [ProductoCodigoBarras], [ProveedoresCodigo], [ProductoImagen], [ProductoImagen_GXI]) SELECT [ProductoCodigo], [productoNombre], [ProductoPrecio], [ProductoCantidad], [CategoriaProductoCodigo], [ProductoCodigoBarras], [ProveedoresCodigo], [ProductoImagen], [ProductoImagen_GXI] FROM [Producto] T1 "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         cmdBuffer=" SET IDENTITY_INSERT [GXA0001] OFF "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         try
         {
            DropTableConstraints( "[Producto]") ;
            cmdBuffer=" DROP TABLE [Producto] "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               DropTableConstraints( "[Producto]") ;
               cmdBuffer=" DROP VIEW [Producto] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
               try
               {
                  DropTableConstraints( "[Producto]") ;
                  cmdBuffer=" DROP FUNCTION [Producto] "
                  ;
                  RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                  RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
                  RGZ.ExecuteStmt() ;
                  RGZ.Drop();
               }
               catch
               {
               }
            }
         }
         RGZ = new GxCommand(dsDefault.Db, "sp_rename", dsDefault,0,true,false,null);
         RGZ.CommandType = CommandType.StoredProcedure;
         RGZ.AddParameter("@objname","[GXA0001]");
         RGZ.AddParameter("@newname","Producto");
         RGZ.ExecuteStmt();
         cmdBuffer=" ALTER TABLE [Producto] ADD PRIMARY KEY([ProductoCodigo]) "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         try
         {
            cmdBuffer=" CREATE NONCLUSTERED INDEX [IPRODUCTO1] ON [Producto] ([CategoriaProductoCodigo] ) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            cmdBuffer=" DROP INDEX [IPRODUCTO1] ON [Producto] "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
            cmdBuffer=" CREATE NONCLUSTERED INDEX [IPRODUCTO1] ON [Producto] ([CategoriaProductoCodigo] ) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         try
         {
            cmdBuffer=" CREATE NONCLUSTERED INDEX [IPRODUCTO2] ON [Producto] ([ProveedoresCodigo] ) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            cmdBuffer=" DROP INDEX [IPRODUCTO2] ON [Producto] "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
            cmdBuffer=" CREATE NONCLUSTERED INDEX [IPRODUCTO2] ON [Producto] ([ProveedoresCodigo] ) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
      }

      public void ReorganizeEmpleados( )
      {
         string cmdBuffer = "";
         /* Indices for table Empleados */
         try
         {
            cmdBuffer=" CREATE TABLE [GXA0004] ([EmpleadosCodigo] int NOT NULL IDENTITY(1,1), [EmpleadosNombres] nchar(30) NOT NULL , [EmpleadosApellidos] nchar(30) NOT NULL , [CargosCodigo] int NOT NULL )  "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               DropTableConstraints( "[GXA0004]") ;
               cmdBuffer=" DROP TABLE [GXA0004] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
               try
               {
                  DropTableConstraints( "[GXA0004]") ;
                  cmdBuffer=" DROP VIEW [GXA0004] "
                  ;
                  RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                  RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
                  RGZ.ExecuteStmt() ;
                  RGZ.Drop();
               }
               catch
               {
                  try
                  {
                     DropTableConstraints( "[GXA0004]") ;
                     cmdBuffer=" DROP FUNCTION [GXA0004] "
                     ;
                     RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                     RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
                     RGZ.ExecuteStmt() ;
                     RGZ.Drop();
                  }
                  catch
                  {
                  }
               }
            }
            cmdBuffer=" CREATE TABLE [GXA0004] ([EmpleadosCodigo] int NOT NULL IDENTITY(1,1), [EmpleadosNombres] nchar(30) NOT NULL , [EmpleadosApellidos] nchar(30) NOT NULL , [CargosCodigo] int NOT NULL )  "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         cmdBuffer=" SET IDENTITY_INSERT [GXA0004] ON "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         cmdBuffer=" INSERT INTO [GXA0004] ([EmpleadosCodigo], [EmpleadosNombres], [EmpleadosApellidos], [CargosCodigo]) SELECT [EmpleadosCodigo], [EmpleadosNombres], [EmpleadosApellidos], [CargosCodigo] FROM [Empleados] T1 "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         cmdBuffer=" SET IDENTITY_INSERT [GXA0004] OFF "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         try
         {
            DropTableConstraints( "[Empleados]") ;
            cmdBuffer=" DROP TABLE [Empleados] "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               DropTableConstraints( "[Empleados]") ;
               cmdBuffer=" DROP VIEW [Empleados] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
               try
               {
                  DropTableConstraints( "[Empleados]") ;
                  cmdBuffer=" DROP FUNCTION [Empleados] "
                  ;
                  RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                  RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
                  RGZ.ExecuteStmt() ;
                  RGZ.Drop();
               }
               catch
               {
               }
            }
         }
         RGZ = new GxCommand(dsDefault.Db, "sp_rename", dsDefault,0,true,false,null);
         RGZ.CommandType = CommandType.StoredProcedure;
         RGZ.AddParameter("@objname","[GXA0004]");
         RGZ.AddParameter("@newname","Empleados");
         RGZ.ExecuteStmt();
         cmdBuffer=" ALTER TABLE [Empleados] ADD PRIMARY KEY([EmpleadosCodigo]) "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         try
         {
            cmdBuffer=" CREATE NONCLUSTERED INDEX [IEMPLEADOS1] ON [Empleados] ([CargosCodigo] ) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            cmdBuffer=" DROP INDEX [IEMPLEADOS1] ON [Empleados] "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
            cmdBuffer=" CREATE NONCLUSTERED INDEX [IEMPLEADOS1] ON [Empleados] ([CargosCodigo] ) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
      }

      public void ReorganizeCargos( )
      {
         string cmdBuffer = "";
         /* Indices for table Cargos */
         try
         {
            cmdBuffer=" CREATE TABLE [GXA0005] ([CargosCodigo] int NOT NULL IDENTITY(1,1), [CargosCargo] nchar(30) NOT NULL )  "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               DropTableConstraints( "[GXA0005]") ;
               cmdBuffer=" DROP TABLE [GXA0005] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
               try
               {
                  DropTableConstraints( "[GXA0005]") ;
                  cmdBuffer=" DROP VIEW [GXA0005] "
                  ;
                  RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                  RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
                  RGZ.ExecuteStmt() ;
                  RGZ.Drop();
               }
               catch
               {
                  try
                  {
                     DropTableConstraints( "[GXA0005]") ;
                     cmdBuffer=" DROP FUNCTION [GXA0005] "
                     ;
                     RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                     RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
                     RGZ.ExecuteStmt() ;
                     RGZ.Drop();
                  }
                  catch
                  {
                  }
               }
            }
            cmdBuffer=" CREATE TABLE [GXA0005] ([CargosCodigo] int NOT NULL IDENTITY(1,1), [CargosCargo] nchar(30) NOT NULL )  "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         cmdBuffer=" SET IDENTITY_INSERT [GXA0005] ON "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         cmdBuffer=" INSERT INTO [GXA0005] ([CargosCodigo], [CargosCargo]) SELECT [CargosCodigo], [CargosCargo] FROM [Cargos] T1 "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         cmdBuffer=" SET IDENTITY_INSERT [GXA0005] OFF "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         try
         {
            DropTableConstraints( "[Cargos]") ;
            cmdBuffer=" DROP TABLE [Cargos] "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               DropTableConstraints( "[Cargos]") ;
               cmdBuffer=" DROP VIEW [Cargos] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
               try
               {
                  DropTableConstraints( "[Cargos]") ;
                  cmdBuffer=" DROP FUNCTION [Cargos] "
                  ;
                  RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                  RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
                  RGZ.ExecuteStmt() ;
                  RGZ.Drop();
               }
               catch
               {
               }
            }
         }
         RGZ = new GxCommand(dsDefault.Db, "sp_rename", dsDefault,0,true,false,null);
         RGZ.CommandType = CommandType.StoredProcedure;
         RGZ.AddParameter("@objname","[GXA0005]");
         RGZ.AddParameter("@newname","Cargos");
         RGZ.ExecuteStmt();
         cmdBuffer=" ALTER TABLE [Cargos] ADD PRIMARY KEY([CargosCodigo]) "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
      }

      public void ReorganizeProveedores( )
      {
         string cmdBuffer = "";
         /* Indices for table Proveedores */
         try
         {
            cmdBuffer=" CREATE TABLE [GXA0007] ([ProveedoresCodigo] int NOT NULL IDENTITY(1,1), [ProveedoresNombre] nchar(30) NOT NULL , [ProveedoresTelefono] nchar(30) NOT NULL , [ProveedoresCorreo] nchar(30) NOT NULL , [ProveedoresDireccion] nchar(30) NOT NULL )  "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               DropTableConstraints( "[GXA0007]") ;
               cmdBuffer=" DROP TABLE [GXA0007] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
               try
               {
                  DropTableConstraints( "[GXA0007]") ;
                  cmdBuffer=" DROP VIEW [GXA0007] "
                  ;
                  RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                  RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
                  RGZ.ExecuteStmt() ;
                  RGZ.Drop();
               }
               catch
               {
                  try
                  {
                     DropTableConstraints( "[GXA0007]") ;
                     cmdBuffer=" DROP FUNCTION [GXA0007] "
                     ;
                     RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                     RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
                     RGZ.ExecuteStmt() ;
                     RGZ.Drop();
                  }
                  catch
                  {
                  }
               }
            }
            cmdBuffer=" CREATE TABLE [GXA0007] ([ProveedoresCodigo] int NOT NULL IDENTITY(1,1), [ProveedoresNombre] nchar(30) NOT NULL , [ProveedoresTelefono] nchar(30) NOT NULL , [ProveedoresCorreo] nchar(30) NOT NULL , [ProveedoresDireccion] nchar(30) NOT NULL )  "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         cmdBuffer=" SET IDENTITY_INSERT [GXA0007] ON "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         cmdBuffer=" INSERT INTO [GXA0007] ([ProveedoresCodigo], [ProveedoresNombre], [ProveedoresTelefono], [ProveedoresCorreo], [ProveedoresDireccion]) SELECT [ProveedoresCodigo], [ProveedoresNombre], [ProveedoresTelefono], [ProveedoresCorreo], [ProveedoresDireccion] FROM [Proveedores] T1 "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         cmdBuffer=" SET IDENTITY_INSERT [GXA0007] OFF "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         try
         {
            DropTableConstraints( "[Proveedores]") ;
            cmdBuffer=" DROP TABLE [Proveedores] "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               DropTableConstraints( "[Proveedores]") ;
               cmdBuffer=" DROP VIEW [Proveedores] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
               try
               {
                  DropTableConstraints( "[Proveedores]") ;
                  cmdBuffer=" DROP FUNCTION [Proveedores] "
                  ;
                  RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                  RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
                  RGZ.ExecuteStmt() ;
                  RGZ.Drop();
               }
               catch
               {
               }
            }
         }
         RGZ = new GxCommand(dsDefault.Db, "sp_rename", dsDefault,0,true,false,null);
         RGZ.CommandType = CommandType.StoredProcedure;
         RGZ.AddParameter("@objname","[GXA0007]");
         RGZ.AddParameter("@newname","Proveedores");
         RGZ.ExecuteStmt();
         cmdBuffer=" ALTER TABLE [Proveedores] ADD PRIMARY KEY([ProveedoresCodigo]) "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
      }

      public void ReorganizeFacturas( )
      {
         string cmdBuffer = "";
         /* Indices for table Facturas */
         try
         {
            cmdBuffer=" CREATE TABLE [GXA0008] ([FacturasCodigo] int NOT NULL IDENTITY(1,1), [FacturasFecha] datetime NOT NULL , [FacturasTotal] money NOT NULL , [ClientesDocumento] int NOT NULL , [EmpleadosCodigo] int NOT NULL )  "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               DropTableConstraints( "[GXA0008]") ;
               cmdBuffer=" DROP TABLE [GXA0008] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
               try
               {
                  DropTableConstraints( "[GXA0008]") ;
                  cmdBuffer=" DROP VIEW [GXA0008] "
                  ;
                  RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                  RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
                  RGZ.ExecuteStmt() ;
                  RGZ.Drop();
               }
               catch
               {
                  try
                  {
                     DropTableConstraints( "[GXA0008]") ;
                     cmdBuffer=" DROP FUNCTION [GXA0008] "
                     ;
                     RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                     RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
                     RGZ.ExecuteStmt() ;
                     RGZ.Drop();
                  }
                  catch
                  {
                  }
               }
            }
            cmdBuffer=" CREATE TABLE [GXA0008] ([FacturasCodigo] int NOT NULL IDENTITY(1,1), [FacturasFecha] datetime NOT NULL , [FacturasTotal] money NOT NULL , [ClientesDocumento] int NOT NULL , [EmpleadosCodigo] int NOT NULL )  "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         cmdBuffer=" SET IDENTITY_INSERT [GXA0008] ON "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         cmdBuffer=" INSERT INTO [GXA0008] ([FacturasCodigo], [FacturasFecha], [FacturasTotal], [ClientesDocumento], [EmpleadosCodigo]) SELECT [FacturasCodigo], [FacturasFecha], [FacturasTotal], [ClientesDocumento], [EmpleadosCodigo] FROM [Facturas] T1 "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         cmdBuffer=" SET IDENTITY_INSERT [GXA0008] OFF "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         try
         {
            DropTableConstraints( "[Facturas]") ;
            cmdBuffer=" DROP TABLE [Facturas] "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               DropTableConstraints( "[Facturas]") ;
               cmdBuffer=" DROP VIEW [Facturas] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
               try
               {
                  DropTableConstraints( "[Facturas]") ;
                  cmdBuffer=" DROP FUNCTION [Facturas] "
                  ;
                  RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                  RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
                  RGZ.ExecuteStmt() ;
                  RGZ.Drop();
               }
               catch
               {
               }
            }
         }
         RGZ = new GxCommand(dsDefault.Db, "sp_rename", dsDefault,0,true,false,null);
         RGZ.CommandType = CommandType.StoredProcedure;
         RGZ.AddParameter("@objname","[GXA0008]");
         RGZ.AddParameter("@newname","Facturas");
         RGZ.ExecuteStmt();
         cmdBuffer=" ALTER TABLE [Facturas] ADD PRIMARY KEY([FacturasCodigo]) "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         try
         {
            cmdBuffer=" CREATE NONCLUSTERED INDEX [IFACTURAS1] ON [Facturas] ([EmpleadosCodigo] ) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            cmdBuffer=" DROP INDEX [IFACTURAS1] ON [Facturas] "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
            cmdBuffer=" CREATE NONCLUSTERED INDEX [IFACTURAS1] ON [Facturas] ([EmpleadosCodigo] ) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         try
         {
            cmdBuffer=" CREATE NONCLUSTERED INDEX [IFACTURAS2] ON [Facturas] ([ClientesDocumento] ) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            cmdBuffer=" DROP INDEX [IFACTURAS2] ON [Facturas] "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
            cmdBuffer=" CREATE NONCLUSTERED INDEX [IFACTURAS2] ON [Facturas] ([ClientesDocumento] ) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
      }

      public void ReorganizeDetalleFactura( )
      {
         string cmdBuffer = "";
         /* Indices for table DetalleFactura */
         try
         {
            cmdBuffer=" CREATE TABLE [GXA0009] ([DetalleFacturaCodigo] int NOT NULL IDENTITY(1,1), [FacturasCodigo] int NOT NULL , [ProductoCodigo] decimal( 10) NOT NULL , [DetalleFacturaCantidad] smallint NOT NULL )  "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               DropTableConstraints( "[GXA0009]") ;
               cmdBuffer=" DROP TABLE [GXA0009] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
               try
               {
                  DropTableConstraints( "[GXA0009]") ;
                  cmdBuffer=" DROP VIEW [GXA0009] "
                  ;
                  RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                  RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
                  RGZ.ExecuteStmt() ;
                  RGZ.Drop();
               }
               catch
               {
                  try
                  {
                     DropTableConstraints( "[GXA0009]") ;
                     cmdBuffer=" DROP FUNCTION [GXA0009] "
                     ;
                     RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                     RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
                     RGZ.ExecuteStmt() ;
                     RGZ.Drop();
                  }
                  catch
                  {
                  }
               }
            }
            cmdBuffer=" CREATE TABLE [GXA0009] ([DetalleFacturaCodigo] int NOT NULL IDENTITY(1,1), [FacturasCodigo] int NOT NULL , [ProductoCodigo] decimal( 10) NOT NULL , [DetalleFacturaCantidad] smallint NOT NULL )  "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         cmdBuffer=" SET IDENTITY_INSERT [GXA0009] ON "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         cmdBuffer=" INSERT INTO [GXA0009] ([DetalleFacturaCodigo], [FacturasCodigo], [ProductoCodigo], [DetalleFacturaCantidad]) SELECT [DetalleFacturaCodigo], [FacturasCodigo], [ProductoCodigo], convert(int, 0) FROM [DetalleFactura] T1 "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         cmdBuffer=" SET IDENTITY_INSERT [GXA0009] OFF "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         try
         {
            DropTableConstraints( "[DetalleFactura]") ;
            cmdBuffer=" DROP TABLE [DetalleFactura] "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               DropTableConstraints( "[DetalleFactura]") ;
               cmdBuffer=" DROP VIEW [DetalleFactura] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
               try
               {
                  DropTableConstraints( "[DetalleFactura]") ;
                  cmdBuffer=" DROP FUNCTION [DetalleFactura] "
                  ;
                  RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
                  RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
                  RGZ.ExecuteStmt() ;
                  RGZ.Drop();
               }
               catch
               {
               }
            }
         }
         RGZ = new GxCommand(dsDefault.Db, "sp_rename", dsDefault,0,true,false,null);
         RGZ.CommandType = CommandType.StoredProcedure;
         RGZ.AddParameter("@objname","[GXA0009]");
         RGZ.AddParameter("@newname","DetalleFactura");
         RGZ.ExecuteStmt();
         cmdBuffer=" ALTER TABLE [DetalleFactura] ADD PRIMARY KEY([DetalleFacturaCodigo]) "
         ;
         RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
         RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
         RGZ.ExecuteStmt() ;
         RGZ.Drop();
         try
         {
            cmdBuffer=" CREATE NONCLUSTERED INDEX [IDETALLEFACTURA1] ON [DetalleFactura] ([ProductoCodigo] ) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            cmdBuffer=" DROP INDEX [IDETALLEFACTURA1] ON [DetalleFactura] "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
            cmdBuffer=" CREATE NONCLUSTERED INDEX [IDETALLEFACTURA1] ON [DetalleFactura] ([ProductoCodigo] ) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         try
         {
            cmdBuffer=" CREATE NONCLUSTERED INDEX [IDETALLEFACTURA2] ON [DetalleFactura] ([FacturasCodigo] ) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            cmdBuffer=" DROP INDEX [IDETALLEFACTURA2] ON [DetalleFactura] "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
            cmdBuffer=" CREATE NONCLUSTERED INDEX [IDETALLEFACTURA2] ON [DetalleFactura] ([FacturasCodigo] ) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
      }

      public void RIDetalleFacturaFacturas( )
      {
         string cmdBuffer;
         try
         {
            cmdBuffer=" ALTER TABLE [DetalleFactura] ADD CONSTRAINT [IDETALLEFACTURA2] FOREIGN KEY ([FacturasCodigo]) REFERENCES [Facturas] ([FacturasCodigo]) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               cmdBuffer=" ALTER TABLE [DetalleFactura] DROP CONSTRAINT [IDETALLEFACTURA2] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
            }
            cmdBuffer=" ALTER TABLE [DetalleFactura] ADD CONSTRAINT [IDETALLEFACTURA2] FOREIGN KEY ([FacturasCodigo]) REFERENCES [Facturas] ([FacturasCodigo]) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
      }

      public void RIDetalleFacturaProducto( )
      {
         string cmdBuffer;
         try
         {
            cmdBuffer=" ALTER TABLE [DetalleFactura] ADD CONSTRAINT [IDETALLEFACTURA1] FOREIGN KEY ([ProductoCodigo]) REFERENCES [Producto] ([ProductoCodigo]) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               cmdBuffer=" ALTER TABLE [DetalleFactura] DROP CONSTRAINT [IDETALLEFACTURA1] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
            }
            cmdBuffer=" ALTER TABLE [DetalleFactura] ADD CONSTRAINT [IDETALLEFACTURA1] FOREIGN KEY ([ProductoCodigo]) REFERENCES [Producto] ([ProductoCodigo]) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
      }

      public void RIFacturasClientes( )
      {
         string cmdBuffer;
         try
         {
            cmdBuffer=" ALTER TABLE [Facturas] ADD CONSTRAINT [IFACTURAS2] FOREIGN KEY ([ClientesDocumento]) REFERENCES [Clientes] ([ClientesDocumento]) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               cmdBuffer=" ALTER TABLE [Facturas] DROP CONSTRAINT [IFACTURAS2] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
            }
            cmdBuffer=" ALTER TABLE [Facturas] ADD CONSTRAINT [IFACTURAS2] FOREIGN KEY ([ClientesDocumento]) REFERENCES [Clientes] ([ClientesDocumento]) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
      }

      public void RIFacturasEmpleados( )
      {
         string cmdBuffer;
         try
         {
            cmdBuffer=" ALTER TABLE [Facturas] ADD CONSTRAINT [IFACTURAS1] FOREIGN KEY ([EmpleadosCodigo]) REFERENCES [Empleados] ([EmpleadosCodigo]) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               cmdBuffer=" ALTER TABLE [Facturas] DROP CONSTRAINT [IFACTURAS1] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
            }
            cmdBuffer=" ALTER TABLE [Facturas] ADD CONSTRAINT [IFACTURAS1] FOREIGN KEY ([EmpleadosCodigo]) REFERENCES [Empleados] ([EmpleadosCodigo]) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
      }

      public void RIEmpleadosCargos( )
      {
         string cmdBuffer;
         try
         {
            cmdBuffer=" ALTER TABLE [Empleados] ADD CONSTRAINT [IEMPLEADOS1] FOREIGN KEY ([CargosCodigo]) REFERENCES [Cargos] ([CargosCodigo]) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               cmdBuffer=" ALTER TABLE [Empleados] DROP CONSTRAINT [IEMPLEADOS1] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
            }
            cmdBuffer=" ALTER TABLE [Empleados] ADD CONSTRAINT [IEMPLEADOS1] FOREIGN KEY ([CargosCodigo]) REFERENCES [Cargos] ([CargosCodigo]) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
      }

      public void RIProductoCategoriaProducto( )
      {
         string cmdBuffer;
         try
         {
            cmdBuffer=" ALTER TABLE [Producto] ADD CONSTRAINT [IPRODUCTO1] FOREIGN KEY ([CategoriaProductoCodigo]) REFERENCES [CategoriaProducto] ([CategoriaProductoCodigo]) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               cmdBuffer=" ALTER TABLE [Producto] DROP CONSTRAINT [IPRODUCTO1] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
            }
            cmdBuffer=" ALTER TABLE [Producto] ADD CONSTRAINT [IPRODUCTO1] FOREIGN KEY ([CategoriaProductoCodigo]) REFERENCES [CategoriaProducto] ([CategoriaProductoCodigo]) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
      }

      public void RIProductoProveedores( )
      {
         string cmdBuffer;
         try
         {
            cmdBuffer=" ALTER TABLE [Producto] ADD CONSTRAINT [IPRODUCTO2] FOREIGN KEY ([ProveedoresCodigo]) REFERENCES [Proveedores] ([ProveedoresCodigo]) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
         catch
         {
            try
            {
               cmdBuffer=" ALTER TABLE [Producto] DROP CONSTRAINT [IPRODUCTO2] "
               ;
               RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
               RGZ.ErrorMask = GxErrorMask.GX_MASKNOTFOUND | GxErrorMask.GX_MASKLOOPLOCK;
               RGZ.ExecuteStmt() ;
               RGZ.Drop();
            }
            catch
            {
            }
            cmdBuffer=" ALTER TABLE [Producto] ADD CONSTRAINT [IPRODUCTO2] FOREIGN KEY ([ProveedoresCodigo]) REFERENCES [Proveedores] ([ProveedoresCodigo]) "
            ;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
         }
      }

      private void TablesCount( )
      {
         if ( ! IsResumeMode( ) )
         {
            /* Using cursor P00012 */
            pr_default.execute(0);
            ProductoCount = P00012_AProductoCount[0];
            pr_default.close(0);
            PrintRecordCount ( "Producto" ,  ProductoCount );
            /* Using cursor P00023 */
            pr_default.execute(1);
            EmpleadosCount = P00023_AEmpleadosCount[0];
            pr_default.close(1);
            PrintRecordCount ( "Empleados" ,  EmpleadosCount );
            /* Using cursor P00034 */
            pr_default.execute(2);
            CargosCount = P00034_ACargosCount[0];
            pr_default.close(2);
            PrintRecordCount ( "Cargos" ,  CargosCount );
            /* Using cursor P00045 */
            pr_default.execute(3);
            ProveedoresCount = P00045_AProveedoresCount[0];
            pr_default.close(3);
            PrintRecordCount ( "Proveedores" ,  ProveedoresCount );
            /* Using cursor P00056 */
            pr_default.execute(4);
            FacturasCount = P00056_AFacturasCount[0];
            pr_default.close(4);
            PrintRecordCount ( "Facturas" ,  FacturasCount );
            /* Using cursor P00067 */
            pr_default.execute(5);
            DetalleFacturaCount = P00067_ADetalleFacturaCount[0];
            pr_default.close(5);
            PrintRecordCount ( "DetalleFactura" ,  DetalleFacturaCount );
         }
      }

      private bool PreviousCheck( )
      {
         if ( ! IsResumeMode( ) )
         {
            if ( GXUtil.DbmsVersion( context, "DEFAULT") < 10 )
            {
               SetCheckError ( GXResourceManager.GetMessage("GXM_bad_DBMS_version", new   object[]  {"2012"}) ) ;
               return false ;
            }
         }
         if ( ! MustRunCheck( ) )
         {
            return true ;
         }
         if ( GXUtil.IsSQLSERVER2005( context, "DEFAULT") )
         {
            /* Using cursor P00078 */
            pr_default.execute(6);
            while ( (pr_default.getStatus(6) != 101) )
            {
               sSchemaVar = P00078_AsSchemaVar[0];
               nsSchemaVar = P00078_nsSchemaVar[0];
               pr_default.readNext(6);
            }
            pr_default.close(6);
         }
         else
         {
            /* Using cursor P00089 */
            pr_default.execute(7);
            while ( (pr_default.getStatus(7) != 101) )
            {
               sSchemaVar = P00089_AsSchemaVar[0];
               nsSchemaVar = P00089_nsSchemaVar[0];
               pr_default.readNext(7);
            }
            pr_default.close(7);
         }
         if ( ! tableexist("Producto",sSchemaVar) )
         {
            SetCheckError ( GXResourceManager.GetMessage("GXM_table_not_exist", new   object[]  {"Producto"}) ) ;
            return false ;
         }
         if ( ! tableexist("Empleados",sSchemaVar) )
         {
            SetCheckError ( GXResourceManager.GetMessage("GXM_table_not_exist", new   object[]  {"Empleados"}) ) ;
            return false ;
         }
         if ( ! tableexist("Cargos",sSchemaVar) )
         {
            SetCheckError ( GXResourceManager.GetMessage("GXM_table_not_exist", new   object[]  {"Cargos"}) ) ;
            return false ;
         }
         if ( ! tableexist("Proveedores",sSchemaVar) )
         {
            SetCheckError ( GXResourceManager.GetMessage("GXM_table_not_exist", new   object[]  {"Proveedores"}) ) ;
            return false ;
         }
         if ( ! tableexist("Facturas",sSchemaVar) )
         {
            SetCheckError ( GXResourceManager.GetMessage("GXM_table_not_exist", new   object[]  {"Facturas"}) ) ;
            return false ;
         }
         if ( ColumnExist("DetalleFactura",sSchemaVar,"DetalleFacturaCantidad") )
         {
            SetCheckError ( GXResourceManager.GetMessage("GXM_column_exist", new   object[]  {"DetalleFacturaCantidad", "DetalleFactura"}) ) ;
            return false ;
         }
         if ( ! ColumnExist("DetalleFactura",sSchemaVar,"cantidad") )
         {
            SetCheckError ( GXResourceManager.GetMessage("GXM_column_not_exist", new   object[]  {"cantidad", "DetalleFactura"}) ) ;
            return false ;
         }
         if ( ! tableexist("DetalleFactura",sSchemaVar) )
         {
            SetCheckError ( GXResourceManager.GetMessage("GXM_table_not_exist", new   object[]  {"DetalleFactura"}) ) ;
            return false ;
         }
         return true ;
      }

      private bool tableexist( string sTableName ,
                               string sMySchemaName )
      {
         bool result;
         result = false;
         /* Using cursor P000910 */
         pr_default.execute(8, new Object[] {sTableName, sMySchemaName});
         while ( (pr_default.getStatus(8) != 101) )
         {
            tablename = P000910_Atablename[0];
            ntablename = P000910_ntablename[0];
            schemaname = P000910_Aschemaname[0];
            nschemaname = P000910_nschemaname[0];
            result = true;
            pr_default.readNext(8);
         }
         pr_default.close(8);
         return result ;
      }

      private bool ColumnExist( string sTableName ,
                                string sMySchemaName ,
                                string sMyColumnName )
      {
         bool result;
         result = false;
         /* Using cursor P000A11 */
         pr_default.execute(9, new Object[] {sTableName, sMySchemaName, sMyColumnName});
         while ( (pr_default.getStatus(9) != 101) )
         {
            tablename = P000A11_Atablename[0];
            ntablename = P000A11_ntablename[0];
            schemaname = P000A11_Aschemaname[0];
            nschemaname = P000A11_nschemaname[0];
            columnname = P000A11_Acolumnname[0];
            ncolumnname = P000A11_ncolumnname[0];
            result = true;
            pr_default.readNext(9);
         }
         pr_default.close(9);
         return result ;
      }

      private void ExecuteOnlyTablesReorganization( )
      {
         ReorgExecute.RegisterBlockForSubmit( 1 ,  "ReorganizeProducto" , new Object[]{ });
         ReorgExecute.RegisterBlockForSubmit( 2 ,  "ReorganizeEmpleados" , new Object[]{ });
         ReorgExecute.RegisterBlockForSubmit( 3 ,  "ReorganizeCargos" , new Object[]{ });
         ReorgExecute.RegisterBlockForSubmit( 4 ,  "ReorganizeProveedores" , new Object[]{ });
         ReorgExecute.RegisterBlockForSubmit( 5 ,  "ReorganizeFacturas" , new Object[]{ });
         ReorgExecute.RegisterBlockForSubmit( 6 ,  "ReorganizeDetalleFactura" , new Object[]{ });
      }

      private void ExecuteOnlyRisReorganization( )
      {
         ReorgExecute.RegisterBlockForSubmit( 7 ,  "RIDetalleFacturaFacturas" , new Object[]{ });
         ReorgExecute.RegisterBlockForSubmit( 8 ,  "RIDetalleFacturaProducto" , new Object[]{ });
         ReorgExecute.RegisterBlockForSubmit( 9 ,  "RIFacturasClientes" , new Object[]{ });
         ReorgExecute.RegisterBlockForSubmit( 10 ,  "RIFacturasEmpleados" , new Object[]{ });
         ReorgExecute.RegisterBlockForSubmit( 11 ,  "RIEmpleadosCargos" , new Object[]{ });
         ReorgExecute.RegisterBlockForSubmit( 12 ,  "RIProductoCategoriaProducto" , new Object[]{ });
         ReorgExecute.RegisterBlockForSubmit( 13 ,  "RIProductoProveedores" , new Object[]{ });
      }

      private void ExecuteTablesReorganization( )
      {
         ExecuteOnlyTablesReorganization( ) ;
         ExecuteOnlyRisReorganization( ) ;
         ReorgExecute.SubmitAll() ;
      }

      private void SetPrecedence( )
      {
         SetPrecedencetables( ) ;
         SetPrecedenceris( ) ;
      }

      private void SetPrecedencetables( )
      {
         GXReorganization.SetMsg( 1 ,  GXResourceManager.GetMessage("GXM_fileupdate", new   object[]  {"Producto", ""}) );
         GXReorganization.SetMsg( 2 ,  GXResourceManager.GetMessage("GXM_fileupdate", new   object[]  {"Empleados", ""}) );
         GXReorganization.SetMsg( 3 ,  GXResourceManager.GetMessage("GXM_fileupdate", new   object[]  {"Cargos", ""}) );
         GXReorganization.SetMsg( 4 ,  GXResourceManager.GetMessage("GXM_fileupdate", new   object[]  {"Proveedores", ""}) );
         GXReorganization.SetMsg( 5 ,  GXResourceManager.GetMessage("GXM_fileupdate", new   object[]  {"Facturas", ""}) );
         GXReorganization.SetMsg( 6 ,  GXResourceManager.GetMessage("GXM_fileupdate", new   object[]  {"DetalleFactura", ""}) );
      }

      private void SetPrecedenceris( )
      {
         GXReorganization.SetMsg( 7 ,  GXResourceManager.GetMessage("GXM_refintcrea", new   object[]  {"[IDETALLEFACTURA2]"}) );
         ReorgExecute.RegisterPrecedence( "RIDetalleFacturaFacturas" ,  "ReorganizeDetalleFactura" );
         ReorgExecute.RegisterPrecedence( "RIDetalleFacturaFacturas" ,  "ReorganizeFacturas" );
         GXReorganization.SetMsg( 8 ,  GXResourceManager.GetMessage("GXM_refintcrea", new   object[]  {"[IDETALLEFACTURA1]"}) );
         ReorgExecute.RegisterPrecedence( "RIDetalleFacturaProducto" ,  "ReorganizeDetalleFactura" );
         ReorgExecute.RegisterPrecedence( "RIDetalleFacturaProducto" ,  "ReorganizeProducto" );
         GXReorganization.SetMsg( 9 ,  GXResourceManager.GetMessage("GXM_refintcrea", new   object[]  {"[IFACTURAS2]"}) );
         ReorgExecute.RegisterPrecedence( "RIFacturasClientes" ,  "ReorganizeFacturas" );
         GXReorganization.SetMsg( 10 ,  GXResourceManager.GetMessage("GXM_refintcrea", new   object[]  {"[IFACTURAS1]"}) );
         ReorgExecute.RegisterPrecedence( "RIFacturasEmpleados" ,  "ReorganizeFacturas" );
         ReorgExecute.RegisterPrecedence( "RIFacturasEmpleados" ,  "ReorganizeEmpleados" );
         GXReorganization.SetMsg( 11 ,  GXResourceManager.GetMessage("GXM_refintcrea", new   object[]  {"[IEMPLEADOS1]"}) );
         ReorgExecute.RegisterPrecedence( "RIEmpleadosCargos" ,  "ReorganizeEmpleados" );
         ReorgExecute.RegisterPrecedence( "RIEmpleadosCargos" ,  "ReorganizeCargos" );
         GXReorganization.SetMsg( 12 ,  GXResourceManager.GetMessage("GXM_refintcrea", new   object[]  {"[IPRODUCTO1]"}) );
         ReorgExecute.RegisterPrecedence( "RIProductoCategoriaProducto" ,  "ReorganizeProducto" );
         GXReorganization.SetMsg( 13 ,  GXResourceManager.GetMessage("GXM_refintcrea", new   object[]  {"[IPRODUCTO2]"}) );
         ReorgExecute.RegisterPrecedence( "RIProductoProveedores" ,  "ReorganizeProducto" );
         ReorgExecute.RegisterPrecedence( "RIProductoProveedores" ,  "ReorganizeProveedores" );
      }

      private void ExecuteReorganization( )
      {
         if ( ErrCode == 0 )
         {
            TablesCount( ) ;
            if ( ! PrintOnlyRecordCount( ) )
            {
               FirstActions( ) ;
               SetPrecedence( ) ;
               ExecuteTablesReorganization( ) ;
            }
         }
      }

      public void DropTableConstraints( string sTableName )
      {
         string cmdBuffer;
         /* Using cursor P000B12 */
         pr_default.execute(10, new Object[] {sTableName});
         while ( (pr_default.getStatus(10) != 101) )
         {
            constid = P000B12_Aconstid[0];
            nconstid = P000B12_nconstid[0];
            fkeyid = P000B12_Afkeyid[0];
            nfkeyid = P000B12_nfkeyid[0];
            rkeyid = P000B12_Arkeyid[0];
            nrkeyid = P000B12_nrkeyid[0];
            cmdBuffer = "ALTER TABLE " + "[" + fkeyid + "] DROP CONSTRAINT " + constid;
            RGZ = new GxCommand(dsDefault.Db, cmdBuffer, dsDefault,0,true,false,null);
            RGZ.ErrorMask = GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK;
            RGZ.ExecuteStmt() ;
            RGZ.Drop();
            pr_default.readNext(10);
         }
         pr_default.close(10);
      }

      public void UtilsCleanup( )
      {
         cleanup();
      }

      public override void cleanup( )
      {
         CloseCursors();
      }

      public override void initialize( )
      {
         P00012_AProductoCount = new int[1] ;
         P00023_AEmpleadosCount = new int[1] ;
         P00034_ACargosCount = new int[1] ;
         P00045_AProveedoresCount = new int[1] ;
         P00056_AFacturasCount = new int[1] ;
         P00067_ADetalleFacturaCount = new int[1] ;
         sSchemaVar = "";
         nsSchemaVar = false;
         P00078_AsSchemaVar = new string[] {""} ;
         P00078_nsSchemaVar = new bool[] {false} ;
         P00089_AsSchemaVar = new string[] {""} ;
         P00089_nsSchemaVar = new bool[] {false} ;
         sTableName = "";
         sMySchemaName = "";
         tablename = "";
         ntablename = false;
         schemaname = "";
         nschemaname = false;
         P000910_Atablename = new string[] {""} ;
         P000910_ntablename = new bool[] {false} ;
         P000910_Aschemaname = new string[] {""} ;
         P000910_nschemaname = new bool[] {false} ;
         sMyColumnName = "";
         columnname = "";
         ncolumnname = false;
         P000A11_Atablename = new string[] {""} ;
         P000A11_ntablename = new bool[] {false} ;
         P000A11_Aschemaname = new string[] {""} ;
         P000A11_nschemaname = new bool[] {false} ;
         P000A11_Acolumnname = new string[] {""} ;
         P000A11_ncolumnname = new bool[] {false} ;
         constid = "";
         nconstid = false;
         fkeyid = "";
         nfkeyid = false;
         P000B12_Aconstid = new string[] {""} ;
         P000B12_nconstid = new bool[] {false} ;
         P000B12_Afkeyid = new string[] {""} ;
         P000B12_nfkeyid = new bool[] {false} ;
         P000B12_Arkeyid = new int[1] ;
         P000B12_nrkeyid = new bool[] {false} ;
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.reorg__default(),
            new Object[][] {
                new Object[] {
               P00012_AProductoCount
               }
               , new Object[] {
               P00023_AEmpleadosCount
               }
               , new Object[] {
               P00034_ACargosCount
               }
               , new Object[] {
               P00045_AProveedoresCount
               }
               , new Object[] {
               P00056_AFacturasCount
               }
               , new Object[] {
               P00067_ADetalleFacturaCount
               }
               , new Object[] {
               P00078_AsSchemaVar
               }
               , new Object[] {
               P00089_AsSchemaVar
               }
               , new Object[] {
               P000910_Atablename, P000910_Aschemaname
               }
               , new Object[] {
               P000A11_Atablename, P000A11_Aschemaname, P000A11_Acolumnname
               }
               , new Object[] {
               P000B12_Aconstid, P000B12_Afkeyid, P000B12_Arkeyid
               }
            }
         );
         /* GeneXus formulas. */
      }

      protected short ErrCode ;
      protected int ProductoCount ;
      protected int EmpleadosCount ;
      protected int CargosCount ;
      protected int ProveedoresCount ;
      protected int FacturasCount ;
      protected int DetalleFacturaCount ;
      protected int rkeyid ;
      protected string sSchemaVar ;
      protected string sTableName ;
      protected string sMySchemaName ;
      protected string sMyColumnName ;
      protected bool nsSchemaVar ;
      protected bool ntablename ;
      protected bool nschemaname ;
      protected bool ncolumnname ;
      protected bool nconstid ;
      protected bool nfkeyid ;
      protected bool nrkeyid ;
      protected string tablename ;
      protected string schemaname ;
      protected string columnname ;
      protected string constid ;
      protected string fkeyid ;
      protected IGxDataStore dsDefault ;
      protected GxCommand RGZ ;
      protected IDataStoreProvider pr_default ;
      protected int[] P00012_AProductoCount ;
      protected int[] P00023_AEmpleadosCount ;
      protected int[] P00034_ACargosCount ;
      protected int[] P00045_AProveedoresCount ;
      protected int[] P00056_AFacturasCount ;
      protected int[] P00067_ADetalleFacturaCount ;
      protected string[] P00078_AsSchemaVar ;
      protected bool[] P00078_nsSchemaVar ;
      protected string[] P00089_AsSchemaVar ;
      protected bool[] P00089_nsSchemaVar ;
      protected string[] P000910_Atablename ;
      protected bool[] P000910_ntablename ;
      protected string[] P000910_Aschemaname ;
      protected bool[] P000910_nschemaname ;
      protected string[] P000A11_Atablename ;
      protected bool[] P000A11_ntablename ;
      protected string[] P000A11_Aschemaname ;
      protected bool[] P000A11_nschemaname ;
      protected string[] P000A11_Acolumnname ;
      protected bool[] P000A11_ncolumnname ;
      protected string[] P000B12_Aconstid ;
      protected bool[] P000B12_nconstid ;
      protected string[] P000B12_Afkeyid ;
      protected bool[] P000B12_nfkeyid ;
      protected int[] P000B12_Arkeyid ;
      protected bool[] P000B12_nrkeyid ;
   }

   public class reorg__default : DataStoreHelperBase, IDataStoreHelper
   {
      public ICursor[] getCursors( )
      {
         cursorDefinitions();
         return new Cursor[] {
          new ForEachCursor(def[0])
         ,new ForEachCursor(def[1])
         ,new ForEachCursor(def[2])
         ,new ForEachCursor(def[3])
         ,new ForEachCursor(def[4])
         ,new ForEachCursor(def[5])
         ,new ForEachCursor(def[6])
         ,new ForEachCursor(def[7])
         ,new ForEachCursor(def[8])
         ,new ForEachCursor(def[9])
         ,new ForEachCursor(def[10])
       };
    }

    private static CursorDef[] def;
    private void cursorDefinitions( )
    {
       if ( def == null )
       {
          Object[] prmP00012;
          prmP00012 = new Object[] {
          };
          Object[] prmP00023;
          prmP00023 = new Object[] {
          };
          Object[] prmP00034;
          prmP00034 = new Object[] {
          };
          Object[] prmP00045;
          prmP00045 = new Object[] {
          };
          Object[] prmP00056;
          prmP00056 = new Object[] {
          };
          Object[] prmP00067;
          prmP00067 = new Object[] {
          };
          Object[] prmP00078;
          prmP00078 = new Object[] {
          };
          Object[] prmP00089;
          prmP00089 = new Object[] {
          };
          Object[] prmP000910;
          prmP000910 = new Object[] {
          new ParDef("@sTableName",GXType.Char,255,0) ,
          new ParDef("@sMySchemaName",GXType.Char,255,0)
          };
          Object[] prmP000A11;
          prmP000A11 = new Object[] {
          new ParDef("@sTableName",GXType.Char,255,0) ,
          new ParDef("@sMySchemaName",GXType.Char,255,0) ,
          new ParDef("@sMyColumnName",GXType.Char,255,0)
          };
          Object[] prmP000B12;
          prmP000B12 = new Object[] {
          new ParDef("@sTableName",GXType.Char,255,0)
          };
          def= new CursorDef[] {
              new CursorDef("P00012", "SELECT COUNT(*) FROM [Producto] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00012,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("P00023", "SELECT COUNT(*) FROM [Empleados] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00023,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("P00034", "SELECT COUNT(*) FROM [Cargos] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00034,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("P00045", "SELECT COUNT(*) FROM [Proveedores] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00045,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("P00056", "SELECT COUNT(*) FROM [Facturas] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00056,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("P00067", "SELECT COUNT(*) FROM [DetalleFactura] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00067,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("P00078", "SELECT SCHEMA_NAME() ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00078,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("P00089", "SELECT USER_NAME() ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00089,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("P000910", "SELECT TABLE_NAME, TABLE_SCHEMA FROM INFORMATION_SCHEMA.TABLES WHERE (TABLE_NAME = @sTableName) AND (TABLE_SCHEMA = @sMySchemaName) ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP000910,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("P000A11", "SELECT TABLE_NAME, TABLE_SCHEMA, COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE (TABLE_NAME = @sTableName) AND (TABLE_SCHEMA = @sMySchemaName) AND (COLUMN_NAME = @sMyColumnName) ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP000A11,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("P000B12", "SELECT OBJECT_NAME(object_id), OBJECT_NAME(parent_object_id), referenced_object_id FROM sys.foreign_keys WHERE referenced_object_id = OBJECT_ID(RTRIM(LTRIM(@sTableName))) ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP000B12,100, GxCacheFrequency.OFF ,true,false )
          };
       }
    }

    public void getResults( int cursor ,
                            IFieldGetter rslt ,
                            Object[] buf )
    {
       switch ( cursor )
       {
             case 0 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 1 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 2 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 3 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 4 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 5 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 6 :
                ((string[]) buf[0])[0] = rslt.getString(1, 255);
                return;
             case 7 :
                ((string[]) buf[0])[0] = rslt.getString(1, 255);
                return;
             case 8 :
                ((string[]) buf[0])[0] = rslt.getVarchar(1);
                ((string[]) buf[1])[0] = rslt.getVarchar(2);
                return;
             case 9 :
                ((string[]) buf[0])[0] = rslt.getVarchar(1);
                ((string[]) buf[1])[0] = rslt.getVarchar(2);
                ((string[]) buf[2])[0] = rslt.getVarchar(3);
                return;
             case 10 :
                ((string[]) buf[0])[0] = rslt.getVarchar(1);
                ((string[]) buf[1])[0] = rslt.getVarchar(2);
                ((int[]) buf[2])[0] = rslt.getInt(3);
                return;
       }
    }

 }

}
