using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using System.Data;
using GeneXus.Data;
using com.genexus;
using GeneXus.Data.ADO;
using GeneXus.Data.NTier;
using GeneXus.Data.NTier.ADO;
using GeneXus.WebControls;
using GeneXus.Http;
using GeneXus.XML;
using GeneXus.Search;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Xml.Serialization;
using System.Runtime.Serialization;
namespace GeneXus.Programs {
   public class producto_bc : GxSilentTrn, IGxSilentTrn
   {
      public producto_bc( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("Farmacia", true);
      }

      public producto_bc( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      protected void INITTRN( )
      {
      }

      public GXBCCollection<SdtProducto> GetAll( int Start ,
                                                 int Count )
      {
         GXPagingFrom1 = Start;
         GXPagingTo1 = Count;
         /* Using cursor BC00016 */
         pr_default.execute(4, new Object[] {GXPagingFrom1, GXPagingTo1});
         RcdFound1 = 0;
         if ( (pr_default.getStatus(4) != 101) )
         {
            RcdFound1 = 1;
            A1ProductoCodigo = BC00016_A1ProductoCodigo[0];
            A2productoNombre = BC00016_A2productoNombre[0];
            A28ProductoCodigoBarras = BC00016_A28ProductoCodigoBarras[0];
            A3ProductoPrecio = BC00016_A3ProductoPrecio[0];
            A4ProductoCantidad = BC00016_A4ProductoCantidad[0];
            A6CategoriaProductoNombre = BC00016_A6CategoriaProductoNombre[0];
            A40000ProductoImagen_GXI = BC00016_A40000ProductoImagen_GXI[0];
            A24ProveedoresNombre = BC00016_A24ProveedoresNombre[0];
            A5CategoriaProductoCodigo = BC00016_A5CategoriaProductoCodigo[0];
            A23ProveedoresCodigo = BC00016_A23ProveedoresCodigo[0];
            A34ProductoImagen = BC00016_A34ProductoImagen[0];
         }
         bcProducto = new SdtProducto(context);
         gx_restcollection.Clear();
         while ( RcdFound1 != 0 )
         {
            OnLoadActions011( ) ;
            AddRow011( ) ;
            gx_sdt_item = (SdtProducto)(bcProducto.Clone());
            gx_restcollection.Add(gx_sdt_item, 0);
            pr_default.readNext(4);
            RcdFound1 = 0;
            sMode1 = Gx_mode;
            Gx_mode = "DSP";
            if ( (pr_default.getStatus(4) != 101) )
            {
               RcdFound1 = 1;
               A1ProductoCodigo = BC00016_A1ProductoCodigo[0];
               A2productoNombre = BC00016_A2productoNombre[0];
               A28ProductoCodigoBarras = BC00016_A28ProductoCodigoBarras[0];
               A3ProductoPrecio = BC00016_A3ProductoPrecio[0];
               A4ProductoCantidad = BC00016_A4ProductoCantidad[0];
               A6CategoriaProductoNombre = BC00016_A6CategoriaProductoNombre[0];
               A40000ProductoImagen_GXI = BC00016_A40000ProductoImagen_GXI[0];
               A24ProveedoresNombre = BC00016_A24ProveedoresNombre[0];
               A5CategoriaProductoCodigo = BC00016_A5CategoriaProductoCodigo[0];
               A23ProveedoresCodigo = BC00016_A23ProveedoresCodigo[0];
               A34ProductoImagen = BC00016_A34ProductoImagen[0];
            }
            Gx_mode = sMode1;
         }
         pr_default.close(4);
         /* Load Subordinate Levels */
         return gx_restcollection ;
      }

      protected void SETSEUDOVARS( )
      {
         ZM011( 0) ;
      }

      public void GetInsDefault( )
      {
         ReadRow011( ) ;
         standaloneNotModal( ) ;
         InitializeNonKey011( ) ;
         standaloneModal( ) ;
         AddRow011( ) ;
         Gx_mode = "INS";
         return  ;
      }

      protected void AfterTrn( )
      {
         if ( trnEnded == 1 )
         {
            if ( ! String.IsNullOrEmpty(StringUtil.RTrim( endTrnMsgTxt)) )
            {
               GX_msglist.addItem(endTrnMsgTxt, endTrnMsgCod, 0, "", true);
            }
            /* Execute user event: After Trn */
            E11012 ();
            trnEnded = 0;
            standaloneNotModal( ) ;
            standaloneModal( ) ;
            if ( IsIns( )  )
            {
               Z1ProductoCodigo = A1ProductoCodigo;
               SetMode( "UPD") ;
            }
         }
         endTrnMsgTxt = "";
      }

      public override string ToString( )
      {
         return "" ;
      }

      public GxContentInfo GetContentInfo( )
      {
         return (GxContentInfo)(null) ;
      }

      public bool Reindex( )
      {
         return true ;
      }

      protected void CONFIRM_010( )
      {
         BeforeValidate011( ) ;
         if ( AnyError == 0 )
         {
            if ( IsDlt( ) )
            {
               OnDeleteControls011( ) ;
            }
            else
            {
               CheckExtendedTable011( ) ;
               if ( AnyError == 0 )
               {
                  ZM011( 7) ;
                  ZM011( 8) ;
               }
               CloseExtendedTableCursors011( ) ;
            }
         }
         if ( AnyError == 0 )
         {
         }
      }

      protected void E12012( )
      {
         /* Start Routine */
         returnInSub = false;
      }

      protected void E11012( )
      {
         /* After Trn Routine */
         returnInSub = false;
      }

      protected void ZM011( short GX_JID )
      {
         if ( ( GX_JID == 6 ) || ( GX_JID == 0 ) )
         {
            Z2productoNombre = A2productoNombre;
            Z28ProductoCodigoBarras = A28ProductoCodigoBarras;
            Z3ProductoPrecio = A3ProductoPrecio;
            Z4ProductoCantidad = A4ProductoCantidad;
            Z5CategoriaProductoCodigo = A5CategoriaProductoCodigo;
            Z23ProveedoresCodigo = A23ProveedoresCodigo;
         }
         if ( ( GX_JID == 7 ) || ( GX_JID == 0 ) )
         {
            Z6CategoriaProductoNombre = A6CategoriaProductoNombre;
         }
         if ( ( GX_JID == 8 ) || ( GX_JID == 0 ) )
         {
            Z24ProveedoresNombre = A24ProveedoresNombre;
         }
         if ( GX_JID == -6 )
         {
            Z1ProductoCodigo = A1ProductoCodigo;
            Z2productoNombre = A2productoNombre;
            Z28ProductoCodigoBarras = A28ProductoCodigoBarras;
            Z3ProductoPrecio = A3ProductoPrecio;
            Z4ProductoCantidad = A4ProductoCantidad;
            Z34ProductoImagen = A34ProductoImagen;
            Z40000ProductoImagen_GXI = A40000ProductoImagen_GXI;
            Z5CategoriaProductoCodigo = A5CategoriaProductoCodigo;
            Z23ProveedoresCodigo = A23ProveedoresCodigo;
            Z6CategoriaProductoNombre = A6CategoriaProductoNombre;
            Z24ProveedoresNombre = A24ProveedoresNombre;
         }
      }

      protected void standaloneNotModal( )
      {
      }

      protected void standaloneModal( )
      {
      }

      protected void Load011( )
      {
         /* Using cursor BC00017 */
         pr_default.execute(5, new Object[] {A1ProductoCodigo});
         if ( (pr_default.getStatus(5) != 101) )
         {
            RcdFound1 = 1;
            A2productoNombre = BC00017_A2productoNombre[0];
            A28ProductoCodigoBarras = BC00017_A28ProductoCodigoBarras[0];
            A3ProductoPrecio = BC00017_A3ProductoPrecio[0];
            A4ProductoCantidad = BC00017_A4ProductoCantidad[0];
            A6CategoriaProductoNombre = BC00017_A6CategoriaProductoNombre[0];
            A40000ProductoImagen_GXI = BC00017_A40000ProductoImagen_GXI[0];
            A24ProveedoresNombre = BC00017_A24ProveedoresNombre[0];
            A5CategoriaProductoCodigo = BC00017_A5CategoriaProductoCodigo[0];
            A23ProveedoresCodigo = BC00017_A23ProveedoresCodigo[0];
            A34ProductoImagen = BC00017_A34ProductoImagen[0];
            ZM011( -6) ;
         }
         pr_default.close(5);
         OnLoadActions011( ) ;
      }

      protected void OnLoadActions011( )
      {
      }

      protected void CheckExtendedTable011( )
      {
         standaloneModal( ) ;
         new existeproductocodigobarras(context ).execute(  A28ProductoCodigoBarras,  A1ProductoCodigo, out  AV7ExisteProducto) ;
         if ( AV7ExisteProducto > 0 )
         {
            GX_msglist.addItem("El código de barras ya existe", 1, "");
            AnyError = 1;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( A2productoNombre)) )
         {
            GX_msglist.addItem("El nombre del producto no puede estar vacio", 1, "");
            AnyError = 1;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( A28ProductoCodigoBarras)) )
         {
            GX_msglist.addItem("El codigo de barras no puede estar vacio", 1, "");
            AnyError = 1;
         }
         if ( (Convert.ToDecimal(0)==A3ProductoPrecio) )
         {
            GX_msglist.addItem("El precio del producto no puede estar vacio", 1, "");
            AnyError = 1;
         }
         /* Using cursor BC00014 */
         pr_default.execute(2, new Object[] {A5CategoriaProductoCodigo});
         if ( (pr_default.getStatus(2) == 101) )
         {
            GX_msglist.addItem("No matching 'Categoria Producto'.", "ForeignKeyNotFound", 1, "CATEGORIAPRODUCTOCODIGO");
            AnyError = 1;
         }
         A6CategoriaProductoNombre = BC00014_A6CategoriaProductoNombre[0];
         pr_default.close(2);
         /* Using cursor BC00015 */
         pr_default.execute(3, new Object[] {A23ProveedoresCodigo});
         if ( (pr_default.getStatus(3) == 101) )
         {
            GX_msglist.addItem("No matching 'Proveedores'.", "ForeignKeyNotFound", 1, "PROVEEDORESCODIGO");
            AnyError = 1;
         }
         A24ProveedoresNombre = BC00015_A24ProveedoresNombre[0];
         pr_default.close(3);
      }

      protected void CloseExtendedTableCursors011( )
      {
         pr_default.close(2);
         pr_default.close(3);
      }

      protected void enableDisable( )
      {
      }

      protected void GetKey011( )
      {
         /* Using cursor BC00018 */
         pr_default.execute(6, new Object[] {A1ProductoCodigo});
         if ( (pr_default.getStatus(6) != 101) )
         {
            RcdFound1 = 1;
         }
         else
         {
            RcdFound1 = 0;
         }
         pr_default.close(6);
      }

      protected void getByPrimaryKey( )
      {
         /* Using cursor BC00013 */
         pr_default.execute(1, new Object[] {A1ProductoCodigo});
         if ( (pr_default.getStatus(1) != 101) )
         {
            ZM011( 6) ;
            RcdFound1 = 1;
            A1ProductoCodigo = BC00013_A1ProductoCodigo[0];
            A2productoNombre = BC00013_A2productoNombre[0];
            A28ProductoCodigoBarras = BC00013_A28ProductoCodigoBarras[0];
            A3ProductoPrecio = BC00013_A3ProductoPrecio[0];
            A4ProductoCantidad = BC00013_A4ProductoCantidad[0];
            A40000ProductoImagen_GXI = BC00013_A40000ProductoImagen_GXI[0];
            A5CategoriaProductoCodigo = BC00013_A5CategoriaProductoCodigo[0];
            A23ProveedoresCodigo = BC00013_A23ProveedoresCodigo[0];
            A34ProductoImagen = BC00013_A34ProductoImagen[0];
            Z1ProductoCodigo = A1ProductoCodigo;
            sMode1 = Gx_mode;
            Gx_mode = "DSP";
            standaloneModal( ) ;
            Load011( ) ;
            if ( AnyError == 1 )
            {
               RcdFound1 = 0;
               InitializeNonKey011( ) ;
            }
            Gx_mode = sMode1;
         }
         else
         {
            RcdFound1 = 0;
            InitializeNonKey011( ) ;
            sMode1 = Gx_mode;
            Gx_mode = "DSP";
            standaloneModal( ) ;
            Gx_mode = sMode1;
         }
         pr_default.close(1);
      }

      protected void getEqualNoModal( )
      {
         GetKey011( ) ;
         if ( RcdFound1 == 0 )
         {
            Gx_mode = "INS";
         }
         else
         {
            Gx_mode = "UPD";
         }
         getByPrimaryKey( ) ;
      }

      protected void insert_Check( )
      {
         CONFIRM_010( ) ;
      }

      protected void update_Check( )
      {
         insert_Check( ) ;
      }

      protected void delete_Check( )
      {
         insert_Check( ) ;
      }

      protected void CheckOptimisticConcurrency011( )
      {
         if ( ! IsIns( ) )
         {
            /* Using cursor BC00012 */
            pr_default.execute(0, new Object[] {A1ProductoCodigo});
            if ( (pr_default.getStatus(0) == 103) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"Producto"}), "RecordIsLocked", 1, "");
               AnyError = 1;
               return  ;
            }
            Gx_longc = false;
            if ( (pr_default.getStatus(0) == 101) || ( StringUtil.StrCmp(Z2productoNombre, BC00012_A2productoNombre[0]) != 0 ) || ( StringUtil.StrCmp(Z28ProductoCodigoBarras, BC00012_A28ProductoCodigoBarras[0]) != 0 ) || ( Z3ProductoPrecio != BC00012_A3ProductoPrecio[0] ) || ( Z4ProductoCantidad != BC00012_A4ProductoCantidad[0] ) || ( Z5CategoriaProductoCodigo != BC00012_A5CategoriaProductoCodigo[0] ) )
            {
               Gx_longc = true;
            }
            if ( Gx_longc || ( Z23ProveedoresCodigo != BC00012_A23ProveedoresCodigo[0] ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_waschg", new   object[]  {"Producto"}), "RecordWasChanged", 1, "");
               AnyError = 1;
               return  ;
            }
         }
      }

      protected void Insert011( )
      {
         BeforeValidate011( ) ;
         if ( AnyError == 0 )
         {
            CheckExtendedTable011( ) ;
         }
         if ( AnyError == 0 )
         {
            ZM011( 0) ;
            CheckOptimisticConcurrency011( ) ;
            if ( AnyError == 0 )
            {
               AfterConfirm011( ) ;
               if ( AnyError == 0 )
               {
                  BeforeInsert011( ) ;
                  if ( AnyError == 0 )
                  {
                     /* Using cursor BC00019 */
                     pr_default.execute(7, new Object[] {A2productoNombre, A28ProductoCodigoBarras, A3ProductoPrecio, A4ProductoCantidad, A34ProductoImagen, A40000ProductoImagen_GXI, A5CategoriaProductoCodigo, A23ProveedoresCodigo});
                     A1ProductoCodigo = BC00019_A1ProductoCodigo[0];
                     pr_default.close(7);
                     pr_default.SmartCacheProvider.SetUpdated("Producto");
                     if ( AnyError == 0 )
                     {
                        /* Start of After( Insert) rules */
                        /* End of After( Insert) rules */
                        if ( AnyError == 0 )
                        {
                           /* Save values for previous() function. */
                           endTrnMsgTxt = context.GetMessage( "GXM_sucadded", "");
                           endTrnMsgCod = "SuccessfullyAdded";
                        }
                     }
                  }
                  else
                  {
                     GX_msglist.addItem(context.GetMessage( "GXM_unexp", ""), 1, "");
                     AnyError = 1;
                  }
               }
            }
            else
            {
               Load011( ) ;
            }
            EndLevel011( ) ;
         }
         CloseExtendedTableCursors011( ) ;
      }

      protected void Update011( )
      {
         BeforeValidate011( ) ;
         if ( AnyError == 0 )
         {
            CheckExtendedTable011( ) ;
         }
         if ( AnyError == 0 )
         {
            CheckOptimisticConcurrency011( ) ;
            if ( AnyError == 0 )
            {
               AfterConfirm011( ) ;
               if ( AnyError == 0 )
               {
                  BeforeUpdate011( ) ;
                  if ( AnyError == 0 )
                  {
                     /* Using cursor BC000110 */
                     pr_default.execute(8, new Object[] {A2productoNombre, A28ProductoCodigoBarras, A3ProductoPrecio, A4ProductoCantidad, A5CategoriaProductoCodigo, A23ProveedoresCodigo, A1ProductoCodigo});
                     pr_default.close(8);
                     pr_default.SmartCacheProvider.SetUpdated("Producto");
                     if ( (pr_default.getStatus(8) == 103) )
                     {
                        GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"Producto"}), "RecordIsLocked", 1, "");
                        AnyError = 1;
                     }
                     DeferredUpdate011( ) ;
                     if ( AnyError == 0 )
                     {
                        /* Start of After( update) rules */
                        /* End of After( update) rules */
                        if ( AnyError == 0 )
                        {
                           getByPrimaryKey( ) ;
                           endTrnMsgTxt = context.GetMessage( "GXM_sucupdated", "");
                           endTrnMsgCod = "SuccessfullyUpdated";
                        }
                     }
                     else
                     {
                        GX_msglist.addItem(context.GetMessage( "GXM_unexp", ""), 1, "");
                        AnyError = 1;
                     }
                  }
               }
            }
            EndLevel011( ) ;
         }
         CloseExtendedTableCursors011( ) ;
      }

      protected void DeferredUpdate011( )
      {
         if ( AnyError == 0 )
         {
            /* Using cursor BC000111 */
            pr_default.execute(9, new Object[] {A34ProductoImagen, A40000ProductoImagen_GXI, A1ProductoCodigo});
            pr_default.close(9);
            pr_default.SmartCacheProvider.SetUpdated("Producto");
         }
      }

      protected void delete( )
      {
         Gx_mode = "DLT";
         BeforeValidate011( ) ;
         if ( AnyError == 0 )
         {
            CheckOptimisticConcurrency011( ) ;
         }
         if ( AnyError == 0 )
         {
            OnDeleteControls011( ) ;
            AfterConfirm011( ) ;
            if ( AnyError == 0 )
            {
               BeforeDelete011( ) ;
               if ( AnyError == 0 )
               {
                  /* No cascading delete specified. */
                  /* Using cursor BC000112 */
                  pr_default.execute(10, new Object[] {A1ProductoCodigo});
                  pr_default.close(10);
                  pr_default.SmartCacheProvider.SetUpdated("Producto");
                  if ( AnyError == 0 )
                  {
                     /* Start of After( delete) rules */
                     /* End of After( delete) rules */
                     if ( AnyError == 0 )
                     {
                        endTrnMsgTxt = context.GetMessage( "GXM_sucdeleted", "");
                        endTrnMsgCod = "SuccessfullyDeleted";
                     }
                  }
                  else
                  {
                     GX_msglist.addItem(context.GetMessage( "GXM_unexp", ""), 1, "");
                     AnyError = 1;
                  }
               }
            }
         }
         sMode1 = Gx_mode;
         Gx_mode = "DLT";
         EndLevel011( ) ;
         Gx_mode = sMode1;
      }

      protected void OnDeleteControls011( )
      {
         standaloneModal( ) ;
         if ( AnyError == 0 )
         {
            /* Delete mode formulas */
            /* Using cursor BC000113 */
            pr_default.execute(11, new Object[] {A5CategoriaProductoCodigo});
            A6CategoriaProductoNombre = BC000113_A6CategoriaProductoNombre[0];
            pr_default.close(11);
            /* Using cursor BC000114 */
            pr_default.execute(12, new Object[] {A23ProveedoresCodigo});
            A24ProveedoresNombre = BC000114_A24ProveedoresNombre[0];
            pr_default.close(12);
         }
         if ( AnyError == 0 )
         {
            /* Using cursor BC000115 */
            pr_default.execute(13, new Object[] {A1ProductoCodigo});
            if ( (pr_default.getStatus(13) != 101) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_del", new   object[]  {"Detalle Factura"}), "CannotDeleteReferencedRecord", 1, "");
               AnyError = 1;
            }
            pr_default.close(13);
         }
      }

      protected void EndLevel011( )
      {
         if ( ! IsIns( ) )
         {
            pr_default.close(0);
         }
         if ( AnyError == 0 )
         {
            BeforeComplete011( ) ;
         }
         if ( AnyError == 0 )
         {
            /* After transaction rules */
            /* Execute 'After Trn' event if defined. */
            trnEnded = 1;
         }
         else
         {
         }
         if ( AnyError != 0 )
         {
            context.wjLoc = "";
            context.nUserReturn = 0;
         }
      }

      public void ScanKeyStart011( )
      {
         /* Scan By routine */
         /* Using cursor BC000116 */
         pr_default.execute(14, new Object[] {A1ProductoCodigo});
         RcdFound1 = 0;
         if ( (pr_default.getStatus(14) != 101) )
         {
            RcdFound1 = 1;
            A1ProductoCodigo = BC000116_A1ProductoCodigo[0];
            A2productoNombre = BC000116_A2productoNombre[0];
            A28ProductoCodigoBarras = BC000116_A28ProductoCodigoBarras[0];
            A3ProductoPrecio = BC000116_A3ProductoPrecio[0];
            A4ProductoCantidad = BC000116_A4ProductoCantidad[0];
            A6CategoriaProductoNombre = BC000116_A6CategoriaProductoNombre[0];
            A40000ProductoImagen_GXI = BC000116_A40000ProductoImagen_GXI[0];
            A24ProveedoresNombre = BC000116_A24ProveedoresNombre[0];
            A5CategoriaProductoCodigo = BC000116_A5CategoriaProductoCodigo[0];
            A23ProveedoresCodigo = BC000116_A23ProveedoresCodigo[0];
            A34ProductoImagen = BC000116_A34ProductoImagen[0];
         }
         /* Load Subordinate Levels */
      }

      protected void ScanKeyNext011( )
      {
         /* Scan next routine */
         pr_default.readNext(14);
         RcdFound1 = 0;
         ScanKeyLoad011( ) ;
      }

      protected void ScanKeyLoad011( )
      {
         sMode1 = Gx_mode;
         Gx_mode = "DSP";
         if ( (pr_default.getStatus(14) != 101) )
         {
            RcdFound1 = 1;
            A1ProductoCodigo = BC000116_A1ProductoCodigo[0];
            A2productoNombre = BC000116_A2productoNombre[0];
            A28ProductoCodigoBarras = BC000116_A28ProductoCodigoBarras[0];
            A3ProductoPrecio = BC000116_A3ProductoPrecio[0];
            A4ProductoCantidad = BC000116_A4ProductoCantidad[0];
            A6CategoriaProductoNombre = BC000116_A6CategoriaProductoNombre[0];
            A40000ProductoImagen_GXI = BC000116_A40000ProductoImagen_GXI[0];
            A24ProveedoresNombre = BC000116_A24ProveedoresNombre[0];
            A5CategoriaProductoCodigo = BC000116_A5CategoriaProductoCodigo[0];
            A23ProveedoresCodigo = BC000116_A23ProveedoresCodigo[0];
            A34ProductoImagen = BC000116_A34ProductoImagen[0];
         }
         Gx_mode = sMode1;
      }

      protected void ScanKeyEnd011( )
      {
         pr_default.close(14);
      }

      protected void AfterConfirm011( )
      {
         /* After Confirm Rules */
      }

      protected void BeforeInsert011( )
      {
         /* Before Insert Rules */
      }

      protected void BeforeUpdate011( )
      {
         /* Before Update Rules */
      }

      protected void BeforeDelete011( )
      {
         /* Before Delete Rules */
      }

      protected void BeforeComplete011( )
      {
         /* Before Complete Rules */
      }

      protected void BeforeValidate011( )
      {
         /* Before Validate Rules */
      }

      protected void DisableAttributes011( )
      {
      }

      protected void send_integrity_lvl_hashes011( )
      {
      }

      protected void AddRow011( )
      {
         VarsToRow1( bcProducto) ;
      }

      protected void ReadRow011( )
      {
         RowToVars1( bcProducto, 1) ;
      }

      protected void InitializeNonKey011( )
      {
         AV7ExisteProducto = 0;
         A2productoNombre = "";
         A28ProductoCodigoBarras = "";
         A3ProductoPrecio = 0;
         A4ProductoCantidad = 0;
         A5CategoriaProductoCodigo = 0;
         A6CategoriaProductoNombre = "";
         A34ProductoImagen = "";
         A40000ProductoImagen_GXI = "";
         A23ProveedoresCodigo = 0;
         A24ProveedoresNombre = "";
         Z2productoNombre = "";
         Z28ProductoCodigoBarras = "";
         Z3ProductoPrecio = 0;
         Z4ProductoCantidad = 0;
         Z5CategoriaProductoCodigo = 0;
         Z23ProveedoresCodigo = 0;
      }

      protected void InitAll011( )
      {
         A1ProductoCodigo = 0;
         InitializeNonKey011( ) ;
      }

      protected void StandaloneModalInsert( )
      {
      }

      protected bool IsIns( )
      {
         return ((StringUtil.StrCmp(Gx_mode, "INS")==0) ? true : false) ;
      }

      protected bool IsDlt( )
      {
         return ((StringUtil.StrCmp(Gx_mode, "DLT")==0) ? true : false) ;
      }

      protected bool IsUpd( )
      {
         return ((StringUtil.StrCmp(Gx_mode, "UPD")==0) ? true : false) ;
      }

      protected bool IsDsp( )
      {
         return ((StringUtil.StrCmp(Gx_mode, "DSP")==0) ? true : false) ;
      }

      public void VarsToRow1( SdtProducto obj1 )
      {
         obj1.gxTpr_Mode = Gx_mode;
         obj1.gxTpr_Productonombre = A2productoNombre;
         obj1.gxTpr_Productocodigobarras = A28ProductoCodigoBarras;
         obj1.gxTpr_Productoprecio = A3ProductoPrecio;
         obj1.gxTpr_Productocantidad = A4ProductoCantidad;
         obj1.gxTpr_Categoriaproductocodigo = A5CategoriaProductoCodigo;
         obj1.gxTpr_Categoriaproductonombre = A6CategoriaProductoNombre;
         obj1.gxTpr_Productoimagen = A34ProductoImagen;
         obj1.gxTpr_Productoimagen_gxi = A40000ProductoImagen_GXI;
         obj1.gxTpr_Proveedorescodigo = A23ProveedoresCodigo;
         obj1.gxTpr_Proveedoresnombre = A24ProveedoresNombre;
         obj1.gxTpr_Productocodigo = A1ProductoCodigo;
         obj1.gxTpr_Productocodigo_Z = Z1ProductoCodigo;
         obj1.gxTpr_Productonombre_Z = Z2productoNombre;
         obj1.gxTpr_Productocodigobarras_Z = Z28ProductoCodigoBarras;
         obj1.gxTpr_Productoprecio_Z = Z3ProductoPrecio;
         obj1.gxTpr_Productocantidad_Z = Z4ProductoCantidad;
         obj1.gxTpr_Categoriaproductocodigo_Z = Z5CategoriaProductoCodigo;
         obj1.gxTpr_Categoriaproductonombre_Z = Z6CategoriaProductoNombre;
         obj1.gxTpr_Proveedorescodigo_Z = Z23ProveedoresCodigo;
         obj1.gxTpr_Proveedoresnombre_Z = Z24ProveedoresNombre;
         obj1.gxTpr_Productoimagen_gxi_Z = Z40000ProductoImagen_GXI;
         obj1.gxTpr_Mode = Gx_mode;
         return  ;
      }

      public void KeyVarsToRow1( SdtProducto obj1 )
      {
         obj1.gxTpr_Productocodigo = A1ProductoCodigo;
         return  ;
      }

      public void RowToVars1( SdtProducto obj1 ,
                              int forceLoad )
      {
         Gx_mode = obj1.gxTpr_Mode;
         A2productoNombre = obj1.gxTpr_Productonombre;
         A28ProductoCodigoBarras = obj1.gxTpr_Productocodigobarras;
         A3ProductoPrecio = obj1.gxTpr_Productoprecio;
         A4ProductoCantidad = obj1.gxTpr_Productocantidad;
         A5CategoriaProductoCodigo = obj1.gxTpr_Categoriaproductocodigo;
         A6CategoriaProductoNombre = obj1.gxTpr_Categoriaproductonombre;
         A34ProductoImagen = obj1.gxTpr_Productoimagen;
         A40000ProductoImagen_GXI = obj1.gxTpr_Productoimagen_gxi;
         A23ProveedoresCodigo = obj1.gxTpr_Proveedorescodigo;
         A24ProveedoresNombre = obj1.gxTpr_Proveedoresnombre;
         A1ProductoCodigo = obj1.gxTpr_Productocodigo;
         Z1ProductoCodigo = obj1.gxTpr_Productocodigo_Z;
         Z2productoNombre = obj1.gxTpr_Productonombre_Z;
         Z28ProductoCodigoBarras = obj1.gxTpr_Productocodigobarras_Z;
         Z3ProductoPrecio = obj1.gxTpr_Productoprecio_Z;
         Z4ProductoCantidad = obj1.gxTpr_Productocantidad_Z;
         Z5CategoriaProductoCodigo = obj1.gxTpr_Categoriaproductocodigo_Z;
         Z6CategoriaProductoNombre = obj1.gxTpr_Categoriaproductonombre_Z;
         Z23ProveedoresCodigo = obj1.gxTpr_Proveedorescodigo_Z;
         Z24ProveedoresNombre = obj1.gxTpr_Proveedoresnombre_Z;
         Z40000ProductoImagen_GXI = obj1.gxTpr_Productoimagen_gxi_Z;
         Gx_mode = obj1.gxTpr_Mode;
         return  ;
      }

      public void LoadKey( Object[] obj )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         A1ProductoCodigo = (long)getParm(obj,0);
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         InitializeNonKey011( ) ;
         ScanKeyStart011( ) ;
         if ( RcdFound1 == 0 )
         {
            Gx_mode = "INS";
         }
         else
         {
            Gx_mode = "UPD";
            Z1ProductoCodigo = A1ProductoCodigo;
         }
         ZM011( -6) ;
         OnLoadActions011( ) ;
         AddRow011( ) ;
         ScanKeyEnd011( ) ;
         if ( RcdFound1 == 0 )
         {
            GX_msglist.addItem(context.GetMessage( "GXM_keynfound", ""), "PrimaryKeyNotFound", 1, "");
            AnyError = 1;
         }
         context.GX_msglist = BackMsgLst;
      }

      public void Load( )
      {
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         RowToVars1( bcProducto, 0) ;
         ScanKeyStart011( ) ;
         if ( RcdFound1 == 0 )
         {
            Gx_mode = "INS";
         }
         else
         {
            Gx_mode = "UPD";
            Z1ProductoCodigo = A1ProductoCodigo;
         }
         ZM011( -6) ;
         OnLoadActions011( ) ;
         AddRow011( ) ;
         ScanKeyEnd011( ) ;
         if ( RcdFound1 == 0 )
         {
            GX_msglist.addItem(context.GetMessage( "GXM_keynfound", ""), "PrimaryKeyNotFound", 1, "");
            AnyError = 1;
         }
         context.GX_msglist = BackMsgLst;
      }

      protected void SaveImpl( )
      {
         GetKey011( ) ;
         if ( IsIns( ) )
         {
            /* Insert record */
            Insert011( ) ;
         }
         else
         {
            if ( RcdFound1 == 1 )
            {
               if ( A1ProductoCodigo != Z1ProductoCodigo )
               {
                  A1ProductoCodigo = Z1ProductoCodigo;
                  GX_msglist.addItem(context.GetMessage( "GXM_getbeforeupd", ""), "CandidateKeyNotFound", 1, "");
                  AnyError = 1;
               }
               else if ( IsDlt( ) )
               {
                  delete( ) ;
                  AfterTrn( ) ;
               }
               else
               {
                  Gx_mode = "UPD";
                  /* Update record */
                  Update011( ) ;
               }
            }
            else
            {
               if ( IsDlt( ) )
               {
                  GX_msglist.addItem(context.GetMessage( "GXM_getbeforeupd", ""), "CandidateKeyNotFound", 1, "");
                  AnyError = 1;
               }
               else
               {
                  if ( A1ProductoCodigo != Z1ProductoCodigo )
                  {
                     if ( IsUpd( ) )
                     {
                        GX_msglist.addItem(context.GetMessage( "GXM_getbeforeupd", ""), "DuplicatePrimaryKey", 1, "");
                        AnyError = 1;
                     }
                     else
                     {
                        Gx_mode = "INS";
                        /* Insert record */
                        Insert011( ) ;
                     }
                  }
                  else
                  {
                     if ( StringUtil.StrCmp(Gx_mode, "UPD") == 0 )
                     {
                        GX_msglist.addItem(context.GetMessage( "GXM_recdeleted", ""), 1, "");
                        AnyError = 1;
                     }
                     else
                     {
                        Gx_mode = "INS";
                        /* Insert record */
                        Insert011( ) ;
                     }
                  }
               }
            }
         }
         AfterTrn( ) ;
      }

      public void Save( )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         RowToVars1( bcProducto, 1) ;
         SaveImpl( ) ;
         VarsToRow1( bcProducto) ;
         context.GX_msglist = BackMsgLst;
         return  ;
      }

      public bool Insert( )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         RowToVars1( bcProducto, 1) ;
         Gx_mode = "INS";
         /* Insert record */
         Insert011( ) ;
         AfterTrn( ) ;
         VarsToRow1( bcProducto) ;
         context.GX_msglist = BackMsgLst;
         return (AnyError==0) ;
      }

      protected void UpdateImpl( )
      {
         if ( IsUpd( ) )
         {
            SaveImpl( ) ;
            VarsToRow1( bcProducto) ;
         }
         else
         {
            SdtProducto auxBC = new SdtProducto(context);
            IGxSilentTrn auxTrn = auxBC.getTransaction();
            auxBC.Load(A1ProductoCodigo);
            if ( auxTrn.Errors() == 0 )
            {
               auxBC.UpdateDirties(bcProducto);
               auxBC.Save();
               bcProducto.Copy((GxSilentTrnSdt)(auxBC));
            }
            LclMsgLst = (msglist)(auxTrn.GetMessages());
            AnyError = (short)(auxTrn.Errors());
            context.GX_msglist = LclMsgLst;
            if ( auxTrn.Errors() == 0 )
            {
               Gx_mode = auxTrn.GetMode();
               AfterTrn( ) ;
            }
         }
      }

      public bool Update( )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         RowToVars1( bcProducto, 1) ;
         UpdateImpl( ) ;
         context.GX_msglist = BackMsgLst;
         return (AnyError==0) ;
      }

      public bool InsertOrUpdate( )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         RowToVars1( bcProducto, 1) ;
         Gx_mode = "INS";
         /* Insert record */
         Insert011( ) ;
         if ( AnyError == 1 )
         {
            if ( StringUtil.StrCmp(context.GX_msglist.getItemValue(1), "DuplicatePrimaryKey") == 0 )
            {
               AnyError = 0;
               context.GX_msglist.removeAllItems();
               UpdateImpl( ) ;
            }
            else
            {
               VarsToRow1( bcProducto) ;
            }
         }
         else
         {
            AfterTrn( ) ;
            VarsToRow1( bcProducto) ;
         }
         context.GX_msglist = BackMsgLst;
         return (AnyError==0) ;
      }

      public void Check( )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         RowToVars1( bcProducto, 0) ;
         GetKey011( ) ;
         if ( RcdFound1 == 1 )
         {
            if ( IsIns( ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_noupdate", ""), "DuplicatePrimaryKey", 1, "");
               AnyError = 1;
            }
            else if ( A1ProductoCodigo != Z1ProductoCodigo )
            {
               A1ProductoCodigo = Z1ProductoCodigo;
               GX_msglist.addItem(context.GetMessage( "GXM_getbeforeupd", ""), "DuplicatePrimaryKey", 1, "");
               AnyError = 1;
            }
            else if ( IsDlt( ) )
            {
               delete_Check( ) ;
            }
            else
            {
               Gx_mode = "UPD";
               update_Check( ) ;
            }
         }
         else
         {
            if ( A1ProductoCodigo != Z1ProductoCodigo )
            {
               Gx_mode = "INS";
               insert_Check( ) ;
            }
            else
            {
               if ( IsUpd( ) )
               {
                  GX_msglist.addItem(context.GetMessage( "GXM_recdeleted", ""), 1, "");
                  AnyError = 1;
               }
               else
               {
                  Gx_mode = "INS";
                  insert_Check( ) ;
               }
            }
         }
         pr_default.close(1);
         pr_default.close(11);
         pr_default.close(12);
         context.RollbackDataStores("producto_bc",pr_default);
         VarsToRow1( bcProducto) ;
         context.GX_msglist = BackMsgLst;
         return  ;
      }

      public int Errors( )
      {
         if ( AnyError == 0 )
         {
            return (int)(0) ;
         }
         return (int)(1) ;
      }

      public msglist GetMessages( )
      {
         return LclMsgLst ;
      }

      public string GetMode( )
      {
         Gx_mode = bcProducto.gxTpr_Mode;
         return Gx_mode ;
      }

      public void SetMode( string lMode )
      {
         Gx_mode = lMode;
         bcProducto.gxTpr_Mode = Gx_mode;
         return  ;
      }

      public void SetSDT( GxSilentTrnSdt sdt ,
                          short sdtToBc )
      {
         if ( sdt != bcProducto )
         {
            bcProducto = (SdtProducto)(sdt);
            if ( StringUtil.StrCmp(bcProducto.gxTpr_Mode, "") == 0 )
            {
               bcProducto.gxTpr_Mode = "INS";
            }
            if ( sdtToBc == 1 )
            {
               VarsToRow1( bcProducto) ;
            }
            else
            {
               RowToVars1( bcProducto, 1) ;
            }
         }
         else
         {
            if ( StringUtil.StrCmp(bcProducto.gxTpr_Mode, "") == 0 )
            {
               bcProducto.gxTpr_Mode = "INS";
            }
         }
         return  ;
      }

      public void ReloadFromSDT( )
      {
         RowToVars1( bcProducto, 1) ;
         return  ;
      }

      public void ForceCommitOnExit( )
      {
         return  ;
      }

      public SdtProducto Producto_BC
      {
         get {
            return bcProducto ;
         }

      }

      public void webExecute( )
      {
         createObjects();
         initialize();
      }

      public bool isMasterPage( )
      {
         return false;
      }

      protected void createObjects( )
      {
      }

      protected void Process( )
      {
      }

      public override void cleanup( )
      {
         CloseCursors();
         if ( IsMain )
         {
            context.CloseConnections();
         }
      }

      protected override void CloseCursors( )
      {
         pr_default.close(1);
         pr_default.close(11);
         pr_default.close(12);
      }

      public override bool UploadEnabled( )
      {
         return true ;
      }

      public override void initialize( )
      {
         BC00016_A1ProductoCodigo = new long[1] ;
         BC00016_A2productoNombre = new string[] {""} ;
         BC00016_A28ProductoCodigoBarras = new string[] {""} ;
         BC00016_A3ProductoPrecio = new decimal[1] ;
         BC00016_A4ProductoCantidad = new short[1] ;
         BC00016_A6CategoriaProductoNombre = new string[] {""} ;
         BC00016_A40000ProductoImagen_GXI = new string[] {""} ;
         BC00016_A24ProveedoresNombre = new string[] {""} ;
         BC00016_A5CategoriaProductoCodigo = new short[1] ;
         BC00016_A23ProveedoresCodigo = new int[1] ;
         BC00016_A34ProductoImagen = new string[] {""} ;
         A2productoNombre = "";
         A28ProductoCodigoBarras = "";
         A6CategoriaProductoNombre = "";
         A40000ProductoImagen_GXI = "";
         A24ProveedoresNombre = "";
         A34ProductoImagen = "";
         gx_restcollection = new GXBCCollection<SdtProducto>( context, "Producto", "Farmacia");
         sMode1 = "";
         Gx_mode = "";
         endTrnMsgTxt = "";
         endTrnMsgCod = "";
         Z2productoNombre = "";
         Z28ProductoCodigoBarras = "";
         Z6CategoriaProductoNombre = "";
         Z24ProveedoresNombre = "";
         Z34ProductoImagen = "";
         Z40000ProductoImagen_GXI = "";
         BC00017_A1ProductoCodigo = new long[1] ;
         BC00017_A2productoNombre = new string[] {""} ;
         BC00017_A28ProductoCodigoBarras = new string[] {""} ;
         BC00017_A3ProductoPrecio = new decimal[1] ;
         BC00017_A4ProductoCantidad = new short[1] ;
         BC00017_A6CategoriaProductoNombre = new string[] {""} ;
         BC00017_A40000ProductoImagen_GXI = new string[] {""} ;
         BC00017_A24ProveedoresNombre = new string[] {""} ;
         BC00017_A5CategoriaProductoCodigo = new short[1] ;
         BC00017_A23ProveedoresCodigo = new int[1] ;
         BC00017_A34ProductoImagen = new string[] {""} ;
         BC00014_A6CategoriaProductoNombre = new string[] {""} ;
         BC00015_A24ProveedoresNombre = new string[] {""} ;
         BC00018_A1ProductoCodigo = new long[1] ;
         BC00013_A1ProductoCodigo = new long[1] ;
         BC00013_A2productoNombre = new string[] {""} ;
         BC00013_A28ProductoCodigoBarras = new string[] {""} ;
         BC00013_A3ProductoPrecio = new decimal[1] ;
         BC00013_A4ProductoCantidad = new short[1] ;
         BC00013_A40000ProductoImagen_GXI = new string[] {""} ;
         BC00013_A5CategoriaProductoCodigo = new short[1] ;
         BC00013_A23ProveedoresCodigo = new int[1] ;
         BC00013_A34ProductoImagen = new string[] {""} ;
         BC00012_A1ProductoCodigo = new long[1] ;
         BC00012_A2productoNombre = new string[] {""} ;
         BC00012_A28ProductoCodigoBarras = new string[] {""} ;
         BC00012_A3ProductoPrecio = new decimal[1] ;
         BC00012_A4ProductoCantidad = new short[1] ;
         BC00012_A40000ProductoImagen_GXI = new string[] {""} ;
         BC00012_A5CategoriaProductoCodigo = new short[1] ;
         BC00012_A23ProveedoresCodigo = new int[1] ;
         BC00012_A34ProductoImagen = new string[] {""} ;
         BC00019_A1ProductoCodigo = new long[1] ;
         BC000113_A6CategoriaProductoNombre = new string[] {""} ;
         BC000114_A24ProveedoresNombre = new string[] {""} ;
         BC000115_A32DetalleFacturaCodigo = new int[1] ;
         BC000116_A1ProductoCodigo = new long[1] ;
         BC000116_A2productoNombre = new string[] {""} ;
         BC000116_A28ProductoCodigoBarras = new string[] {""} ;
         BC000116_A3ProductoPrecio = new decimal[1] ;
         BC000116_A4ProductoCantidad = new short[1] ;
         BC000116_A6CategoriaProductoNombre = new string[] {""} ;
         BC000116_A40000ProductoImagen_GXI = new string[] {""} ;
         BC000116_A24ProveedoresNombre = new string[] {""} ;
         BC000116_A5CategoriaProductoCodigo = new short[1] ;
         BC000116_A23ProveedoresCodigo = new int[1] ;
         BC000116_A34ProductoImagen = new string[] {""} ;
         BackMsgLst = new msglist();
         LclMsgLst = new msglist();
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.producto_bc__default(),
            new Object[][] {
                new Object[] {
               BC00012_A1ProductoCodigo, BC00012_A2productoNombre, BC00012_A28ProductoCodigoBarras, BC00012_A3ProductoPrecio, BC00012_A4ProductoCantidad, BC00012_A40000ProductoImagen_GXI, BC00012_A5CategoriaProductoCodigo, BC00012_A23ProveedoresCodigo, BC00012_A34ProductoImagen
               }
               , new Object[] {
               BC00013_A1ProductoCodigo, BC00013_A2productoNombre, BC00013_A28ProductoCodigoBarras, BC00013_A3ProductoPrecio, BC00013_A4ProductoCantidad, BC00013_A40000ProductoImagen_GXI, BC00013_A5CategoriaProductoCodigo, BC00013_A23ProveedoresCodigo, BC00013_A34ProductoImagen
               }
               , new Object[] {
               BC00014_A6CategoriaProductoNombre
               }
               , new Object[] {
               BC00015_A24ProveedoresNombre
               }
               , new Object[] {
               BC00016_A1ProductoCodigo, BC00016_A2productoNombre, BC00016_A28ProductoCodigoBarras, BC00016_A3ProductoPrecio, BC00016_A4ProductoCantidad, BC00016_A6CategoriaProductoNombre, BC00016_A40000ProductoImagen_GXI, BC00016_A24ProveedoresNombre, BC00016_A5CategoriaProductoCodigo, BC00016_A23ProveedoresCodigo,
               BC00016_A34ProductoImagen
               }
               , new Object[] {
               BC00017_A1ProductoCodigo, BC00017_A2productoNombre, BC00017_A28ProductoCodigoBarras, BC00017_A3ProductoPrecio, BC00017_A4ProductoCantidad, BC00017_A6CategoriaProductoNombre, BC00017_A40000ProductoImagen_GXI, BC00017_A24ProveedoresNombre, BC00017_A5CategoriaProductoCodigo, BC00017_A23ProveedoresCodigo,
               BC00017_A34ProductoImagen
               }
               , new Object[] {
               BC00018_A1ProductoCodigo
               }
               , new Object[] {
               BC00019_A1ProductoCodigo
               }
               , new Object[] {
               }
               , new Object[] {
               }
               , new Object[] {
               }
               , new Object[] {
               BC000113_A6CategoriaProductoNombre
               }
               , new Object[] {
               BC000114_A24ProveedoresNombre
               }
               , new Object[] {
               BC000115_A32DetalleFacturaCodigo
               }
               , new Object[] {
               BC000116_A1ProductoCodigo, BC000116_A2productoNombre, BC000116_A28ProductoCodigoBarras, BC000116_A3ProductoPrecio, BC000116_A4ProductoCantidad, BC000116_A6CategoriaProductoNombre, BC000116_A40000ProductoImagen_GXI, BC000116_A24ProveedoresNombre, BC000116_A5CategoriaProductoCodigo, BC000116_A23ProveedoresCodigo,
               BC000116_A34ProductoImagen
               }
            }
         );
         INITTRN();
         /* Execute Start event if defined. */
         /* Execute user event: Start */
         E12012 ();
         standaloneNotModal( ) ;
      }

      private short AnyError ;
      private short RcdFound1 ;
      private short A4ProductoCantidad ;
      private short A5CategoriaProductoCodigo ;
      private short Z4ProductoCantidad ;
      private short Z5CategoriaProductoCodigo ;
      private short AV7ExisteProducto ;
      private int trnEnded ;
      private int Start ;
      private int Count ;
      private int GXPagingFrom1 ;
      private int GXPagingTo1 ;
      private int A23ProveedoresCodigo ;
      private int Z23ProveedoresCodigo ;
      private long A1ProductoCodigo ;
      private long Z1ProductoCodigo ;
      private decimal A3ProductoPrecio ;
      private decimal Z3ProductoPrecio ;
      private string A2productoNombre ;
      private string A28ProductoCodigoBarras ;
      private string A6CategoriaProductoNombre ;
      private string A24ProveedoresNombre ;
      private string sMode1 ;
      private string Gx_mode ;
      private string endTrnMsgTxt ;
      private string endTrnMsgCod ;
      private string Z2productoNombre ;
      private string Z28ProductoCodigoBarras ;
      private string Z6CategoriaProductoNombre ;
      private string Z24ProveedoresNombre ;
      private bool returnInSub ;
      private bool Gx_longc ;
      private string A40000ProductoImagen_GXI ;
      private string Z40000ProductoImagen_GXI ;
      private string A34ProductoImagen ;
      private string Z34ProductoImagen ;
      private IGxDataStore dsDefault ;
      private SdtProducto bcProducto ;
      private IDataStoreProvider pr_default ;
      private long[] BC00016_A1ProductoCodigo ;
      private string[] BC00016_A2productoNombre ;
      private string[] BC00016_A28ProductoCodigoBarras ;
      private decimal[] BC00016_A3ProductoPrecio ;
      private short[] BC00016_A4ProductoCantidad ;
      private string[] BC00016_A6CategoriaProductoNombre ;
      private string[] BC00016_A40000ProductoImagen_GXI ;
      private string[] BC00016_A24ProveedoresNombre ;
      private short[] BC00016_A5CategoriaProductoCodigo ;
      private int[] BC00016_A23ProveedoresCodigo ;
      private string[] BC00016_A34ProductoImagen ;
      private SdtProducto gx_sdt_item ;
      private GXBCCollection<SdtProducto> gx_restcollection ;
      private long[] BC00017_A1ProductoCodigo ;
      private string[] BC00017_A2productoNombre ;
      private string[] BC00017_A28ProductoCodigoBarras ;
      private decimal[] BC00017_A3ProductoPrecio ;
      private short[] BC00017_A4ProductoCantidad ;
      private string[] BC00017_A6CategoriaProductoNombre ;
      private string[] BC00017_A40000ProductoImagen_GXI ;
      private string[] BC00017_A24ProveedoresNombre ;
      private short[] BC00017_A5CategoriaProductoCodigo ;
      private int[] BC00017_A23ProveedoresCodigo ;
      private string[] BC00017_A34ProductoImagen ;
      private string[] BC00014_A6CategoriaProductoNombre ;
      private string[] BC00015_A24ProveedoresNombre ;
      private long[] BC00018_A1ProductoCodigo ;
      private long[] BC00013_A1ProductoCodigo ;
      private string[] BC00013_A2productoNombre ;
      private string[] BC00013_A28ProductoCodigoBarras ;
      private decimal[] BC00013_A3ProductoPrecio ;
      private short[] BC00013_A4ProductoCantidad ;
      private string[] BC00013_A40000ProductoImagen_GXI ;
      private short[] BC00013_A5CategoriaProductoCodigo ;
      private int[] BC00013_A23ProveedoresCodigo ;
      private string[] BC00013_A34ProductoImagen ;
      private long[] BC00012_A1ProductoCodigo ;
      private string[] BC00012_A2productoNombre ;
      private string[] BC00012_A28ProductoCodigoBarras ;
      private decimal[] BC00012_A3ProductoPrecio ;
      private short[] BC00012_A4ProductoCantidad ;
      private string[] BC00012_A40000ProductoImagen_GXI ;
      private short[] BC00012_A5CategoriaProductoCodigo ;
      private int[] BC00012_A23ProveedoresCodigo ;
      private string[] BC00012_A34ProductoImagen ;
      private long[] BC00019_A1ProductoCodigo ;
      private string[] BC000113_A6CategoriaProductoNombre ;
      private string[] BC000114_A24ProveedoresNombre ;
      private int[] BC000115_A32DetalleFacturaCodigo ;
      private long[] BC000116_A1ProductoCodigo ;
      private string[] BC000116_A2productoNombre ;
      private string[] BC000116_A28ProductoCodigoBarras ;
      private decimal[] BC000116_A3ProductoPrecio ;
      private short[] BC000116_A4ProductoCantidad ;
      private string[] BC000116_A6CategoriaProductoNombre ;
      private string[] BC000116_A40000ProductoImagen_GXI ;
      private string[] BC000116_A24ProveedoresNombre ;
      private short[] BC000116_A5CategoriaProductoCodigo ;
      private int[] BC000116_A23ProveedoresCodigo ;
      private string[] BC000116_A34ProductoImagen ;
      private msglist BackMsgLst ;
      private msglist LclMsgLst ;
   }

   public class producto_bc__default : DataStoreHelperBase, IDataStoreHelper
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
         ,new UpdateCursor(def[8])
         ,new UpdateCursor(def[9])
         ,new UpdateCursor(def[10])
         ,new ForEachCursor(def[11])
         ,new ForEachCursor(def[12])
         ,new ForEachCursor(def[13])
         ,new ForEachCursor(def[14])
       };
    }

    private static CursorDef[] def;
    private void cursorDefinitions( )
    {
       if ( def == null )
       {
          Object[] prmBC00012;
          prmBC00012 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmBC00013;
          prmBC00013 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmBC00014;
          prmBC00014 = new Object[] {
          new ParDef("@CategoriaProductoCodigo",GXType.Int16,4,0)
          };
          Object[] prmBC00015;
          prmBC00015 = new Object[] {
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00016;
          prmBC00016 = new Object[] {
          new ParDef("@GXPagingFrom1",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo1",GXType.Int32,9,0)
          };
          Object[] prmBC00017;
          prmBC00017 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmBC00018;
          prmBC00018 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmBC00019;
          prmBC00019 = new Object[] {
          new ParDef("@productoNombre",GXType.NChar,50,0) ,
          new ParDef("@ProductoCodigoBarras",GXType.NChar,30,0) ,
          new ParDef("@ProductoPrecio",GXType.Decimal,9,2) ,
          new ParDef("@ProductoCantidad",GXType.Int16,4,0) ,
          new ParDef("@ProductoImagen",GXType.Blob,1024,0){InDB=false} ,
          new ParDef("@ProductoImagen_GXI",GXType.VarChar,2048,0){AddAtt=true, ImgIdx=4, Tbl="Producto", Fld="ProductoImagen"} ,
          new ParDef("@CategoriaProductoCodigo",GXType.Int16,4,0) ,
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC000110;
          prmBC000110 = new Object[] {
          new ParDef("@productoNombre",GXType.NChar,50,0) ,
          new ParDef("@ProductoCodigoBarras",GXType.NChar,30,0) ,
          new ParDef("@ProductoPrecio",GXType.Decimal,9,2) ,
          new ParDef("@ProductoCantidad",GXType.Int16,4,0) ,
          new ParDef("@CategoriaProductoCodigo",GXType.Int16,4,0) ,
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0) ,
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmBC000111;
          prmBC000111 = new Object[] {
          new ParDef("@ProductoImagen",GXType.Blob,1024,0){InDB=false} ,
          new ParDef("@ProductoImagen_GXI",GXType.VarChar,2048,0){AddAtt=true, ImgIdx=0, Tbl="Producto", Fld="ProductoImagen"} ,
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmBC000112;
          prmBC000112 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmBC000113;
          prmBC000113 = new Object[] {
          new ParDef("@CategoriaProductoCodigo",GXType.Int16,4,0)
          };
          Object[] prmBC000114;
          prmBC000114 = new Object[] {
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC000115;
          prmBC000115 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmBC000116;
          prmBC000116 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          def= new CursorDef[] {
              new CursorDef("BC00012", "SELECT [ProductoCodigo], [productoNombre], [ProductoCodigoBarras], [ProductoPrecio], [ProductoCantidad], [ProductoImagen_GXI], [CategoriaProductoCodigo], [ProveedoresCodigo], [ProductoImagen] FROM [Producto] WITH (UPDLOCK) WHERE [ProductoCodigo] = @ProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00012,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00013", "SELECT [ProductoCodigo], [productoNombre], [ProductoCodigoBarras], [ProductoPrecio], [ProductoCantidad], [ProductoImagen_GXI], [CategoriaProductoCodigo], [ProveedoresCodigo], [ProductoImagen] FROM [Producto] WHERE [ProductoCodigo] = @ProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00013,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00014", "SELECT [CategoriaProductoNombre] FROM [CategoriaProducto] WHERE [CategoriaProductoCodigo] = @CategoriaProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00014,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00015", "SELECT [ProveedoresNombre] FROM [Proveedores] WHERE [ProveedoresCodigo] = @ProveedoresCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00015,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00016", "SELECT TM1.[ProductoCodigo], TM1.[productoNombre], TM1.[ProductoCodigoBarras], TM1.[ProductoPrecio], TM1.[ProductoCantidad], T2.[CategoriaProductoNombre], TM1.[ProductoImagen_GXI], T3.[ProveedoresNombre], TM1.[CategoriaProductoCodigo], TM1.[ProveedoresCodigo], TM1.[ProductoImagen] FROM (([Producto] TM1 INNER JOIN [CategoriaProducto] T2 ON T2.[CategoriaProductoCodigo] = TM1.[CategoriaProductoCodigo]) INNER JOIN [Proveedores] T3 ON T3.[ProveedoresCodigo] = TM1.[ProveedoresCodigo]) ORDER BY TM1.[ProductoCodigo]  OFFSET @GXPagingFrom1 ROWS FETCH NEXT CAST((SELECT CASE WHEN @GXPagingTo1 > 0 THEN @GXPagingTo1 ELSE 1e9 END) AS INTEGER) ROWS ONLY",true, GxErrorMask.GX_NOMASK, false, this,prmBC00016,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00017", "SELECT TM1.[ProductoCodigo], TM1.[productoNombre], TM1.[ProductoCodigoBarras], TM1.[ProductoPrecio], TM1.[ProductoCantidad], T2.[CategoriaProductoNombre], TM1.[ProductoImagen_GXI], T3.[ProveedoresNombre], TM1.[CategoriaProductoCodigo], TM1.[ProveedoresCodigo], TM1.[ProductoImagen] FROM (([Producto] TM1 INNER JOIN [CategoriaProducto] T2 ON T2.[CategoriaProductoCodigo] = TM1.[CategoriaProductoCodigo]) INNER JOIN [Proveedores] T3 ON T3.[ProveedoresCodigo] = TM1.[ProveedoresCodigo]) WHERE TM1.[ProductoCodigo] = @ProductoCodigo ORDER BY TM1.[ProductoCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmBC00017,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00018", "SELECT [ProductoCodigo] FROM [Producto] WHERE [ProductoCodigo] = @ProductoCodigo  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmBC00018,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00019", "INSERT INTO [Producto]([productoNombre], [ProductoCodigoBarras], [ProductoPrecio], [ProductoCantidad], [ProductoImagen], [ProductoImagen_GXI], [CategoriaProductoCodigo], [ProveedoresCodigo]) VALUES(@productoNombre, @ProductoCodigoBarras, @ProductoPrecio, @ProductoCantidad, @ProductoImagen, @ProductoImagen_GXI, @CategoriaProductoCodigo, @ProveedoresCodigo); SELECT SCOPE_IDENTITY()",true, GxErrorMask.GX_NOMASK, false, this,prmBC00019,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("BC000110", "UPDATE [Producto] SET [productoNombre]=@productoNombre, [ProductoCodigoBarras]=@ProductoCodigoBarras, [ProductoPrecio]=@ProductoPrecio, [ProductoCantidad]=@ProductoCantidad, [CategoriaProductoCodigo]=@CategoriaProductoCodigo, [ProveedoresCodigo]=@ProveedoresCodigo  WHERE [ProductoCodigo] = @ProductoCodigo", GxErrorMask.GX_NOMASK,prmBC000110)
             ,new CursorDef("BC000111", "UPDATE [Producto] SET [ProductoImagen]=@ProductoImagen, [ProductoImagen_GXI]=@ProductoImagen_GXI  WHERE [ProductoCodigo] = @ProductoCodigo", GxErrorMask.GX_NOMASK,prmBC000111)
             ,new CursorDef("BC000112", "DELETE FROM [Producto]  WHERE [ProductoCodigo] = @ProductoCodigo", GxErrorMask.GX_NOMASK,prmBC000112)
             ,new CursorDef("BC000113", "SELECT [CategoriaProductoNombre] FROM [CategoriaProducto] WHERE [CategoriaProductoCodigo] = @CategoriaProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC000113,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC000114", "SELECT [ProveedoresNombre] FROM [Proveedores] WHERE [ProveedoresCodigo] = @ProveedoresCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC000114,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC000115", "SELECT TOP 1 [DetalleFacturaCodigo] FROM [DetalleFactura] WHERE [ProductoCodigo] = @ProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC000115,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("BC000116", "SELECT TM1.[ProductoCodigo], TM1.[productoNombre], TM1.[ProductoCodigoBarras], TM1.[ProductoPrecio], TM1.[ProductoCantidad], T2.[CategoriaProductoNombre], TM1.[ProductoImagen_GXI], T3.[ProveedoresNombre], TM1.[CategoriaProductoCodigo], TM1.[ProveedoresCodigo], TM1.[ProductoImagen] FROM (([Producto] TM1 INNER JOIN [CategoriaProducto] T2 ON T2.[CategoriaProductoCodigo] = TM1.[CategoriaProductoCodigo]) INNER JOIN [Proveedores] T3 ON T3.[ProveedoresCodigo] = TM1.[ProveedoresCodigo]) WHERE TM1.[ProductoCodigo] = @ProductoCodigo ORDER BY TM1.[ProductoCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmBC000116,100, GxCacheFrequency.OFF ,true,false )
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
                ((long[]) buf[0])[0] = rslt.getLong(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 50);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((decimal[]) buf[3])[0] = rslt.getDecimal(4);
                ((short[]) buf[4])[0] = rslt.getShort(5);
                ((string[]) buf[5])[0] = rslt.getMultimediaUri(6);
                ((short[]) buf[6])[0] = rslt.getShort(7);
                ((int[]) buf[7])[0] = rslt.getInt(8);
                ((string[]) buf[8])[0] = rslt.getMultimediaFile(9, rslt.getVarchar(6));
                return;
             case 1 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 50);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((decimal[]) buf[3])[0] = rslt.getDecimal(4);
                ((short[]) buf[4])[0] = rslt.getShort(5);
                ((string[]) buf[5])[0] = rslt.getMultimediaUri(6);
                ((short[]) buf[6])[0] = rslt.getShort(7);
                ((int[]) buf[7])[0] = rslt.getInt(8);
                ((string[]) buf[8])[0] = rslt.getMultimediaFile(9, rslt.getVarchar(6));
                return;
             case 2 :
                ((string[]) buf[0])[0] = rslt.getString(1, 50);
                return;
             case 3 :
                ((string[]) buf[0])[0] = rslt.getString(1, 30);
                return;
             case 4 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 50);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((decimal[]) buf[3])[0] = rslt.getDecimal(4);
                ((short[]) buf[4])[0] = rslt.getShort(5);
                ((string[]) buf[5])[0] = rslt.getString(6, 50);
                ((string[]) buf[6])[0] = rslt.getMultimediaUri(7);
                ((string[]) buf[7])[0] = rslt.getString(8, 30);
                ((short[]) buf[8])[0] = rslt.getShort(9);
                ((int[]) buf[9])[0] = rslt.getInt(10);
                ((string[]) buf[10])[0] = rslt.getMultimediaFile(11, rslt.getVarchar(7));
                return;
             case 5 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 50);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((decimal[]) buf[3])[0] = rslt.getDecimal(4);
                ((short[]) buf[4])[0] = rslt.getShort(5);
                ((string[]) buf[5])[0] = rslt.getString(6, 50);
                ((string[]) buf[6])[0] = rslt.getMultimediaUri(7);
                ((string[]) buf[7])[0] = rslt.getString(8, 30);
                ((short[]) buf[8])[0] = rslt.getShort(9);
                ((int[]) buf[9])[0] = rslt.getInt(10);
                ((string[]) buf[10])[0] = rslt.getMultimediaFile(11, rslt.getVarchar(7));
                return;
             case 6 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
             case 7 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
             case 11 :
                ((string[]) buf[0])[0] = rslt.getString(1, 50);
                return;
             case 12 :
                ((string[]) buf[0])[0] = rslt.getString(1, 30);
                return;
             case 13 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 14 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 50);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((decimal[]) buf[3])[0] = rslt.getDecimal(4);
                ((short[]) buf[4])[0] = rslt.getShort(5);
                ((string[]) buf[5])[0] = rslt.getString(6, 50);
                ((string[]) buf[6])[0] = rslt.getMultimediaUri(7);
                ((string[]) buf[7])[0] = rslt.getString(8, 30);
                ((short[]) buf[8])[0] = rslt.getShort(9);
                ((int[]) buf[9])[0] = rslt.getInt(10);
                ((string[]) buf[10])[0] = rslt.getMultimediaFile(11, rslt.getVarchar(7));
                return;
       }
    }

 }

}
