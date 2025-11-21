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
   public class detallefactura_bc : GxSilentTrn, IGxSilentTrn
   {
      public detallefactura_bc( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("Farmacia", true);
      }

      public detallefactura_bc( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      protected void INITTRN( )
      {
      }

      public GXBCCollection<SdtDetalleFactura> GetAll( int Start ,
                                                       int Count )
      {
         GXPagingFrom9 = Start;
         GXPagingTo9 = Count;
         /* Using cursor BC00086 */
         pr_default.execute(4, new Object[] {GXPagingFrom9, GXPagingTo9});
         RcdFound9 = 0;
         if ( (pr_default.getStatus(4) != 101) )
         {
            RcdFound9 = 1;
            A32DetalleFacturaCodigo = BC00086_A32DetalleFacturaCodigo[0];
            A2productoNombre = BC00086_A2productoNombre[0];
            A35DetalleFacturaCantidad = BC00086_A35DetalleFacturaCantidad[0];
            A4ProductoCantidad = BC00086_A4ProductoCantidad[0];
            A29FacturasCodigo = BC00086_A29FacturasCodigo[0];
            A1ProductoCodigo = BC00086_A1ProductoCodigo[0];
         }
         bcDetalleFactura = new SdtDetalleFactura(context);
         gx_restcollection.Clear();
         while ( RcdFound9 != 0 )
         {
            OnLoadActions089( ) ;
            AddRow089( ) ;
            gx_sdt_item = (SdtDetalleFactura)(bcDetalleFactura.Clone());
            gx_restcollection.Add(gx_sdt_item, 0);
            pr_default.readNext(4);
            RcdFound9 = 0;
            sMode9 = Gx_mode;
            Gx_mode = "DSP";
            if ( (pr_default.getStatus(4) != 101) )
            {
               RcdFound9 = 1;
               A32DetalleFacturaCodigo = BC00086_A32DetalleFacturaCodigo[0];
               A2productoNombre = BC00086_A2productoNombre[0];
               A35DetalleFacturaCantidad = BC00086_A35DetalleFacturaCantidad[0];
               A4ProductoCantidad = BC00086_A4ProductoCantidad[0];
               A29FacturasCodigo = BC00086_A29FacturasCodigo[0];
               A1ProductoCodigo = BC00086_A1ProductoCodigo[0];
            }
            Gx_mode = sMode9;
         }
         pr_default.close(4);
         /* Load Subordinate Levels */
         return gx_restcollection ;
      }

      protected void SETSEUDOVARS( )
      {
         ZM089( 0) ;
      }

      public void GetInsDefault( )
      {
         ReadRow089( ) ;
         standaloneNotModal( ) ;
         InitializeNonKey089( ) ;
         standaloneModal( ) ;
         AddRow089( ) ;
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
            E11082 ();
            trnEnded = 0;
            standaloneNotModal( ) ;
            standaloneModal( ) ;
            if ( IsIns( )  )
            {
               Z32DetalleFacturaCodigo = A32DetalleFacturaCodigo;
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

      protected void CONFIRM_080( )
      {
         BeforeValidate089( ) ;
         if ( AnyError == 0 )
         {
            if ( IsDlt( ) )
            {
               OnDeleteControls089( ) ;
            }
            else
            {
               CheckExtendedTable089( ) ;
               if ( AnyError == 0 )
               {
                  ZM089( 6) ;
                  ZM089( 7) ;
               }
               CloseExtendedTableCursors089( ) ;
            }
         }
         if ( AnyError == 0 )
         {
         }
      }

      protected void E12082( )
      {
         /* Start Routine */
         returnInSub = false;
      }

      protected void E11082( )
      {
         /* After Trn Routine */
         returnInSub = false;
      }

      protected void ZM089( short GX_JID )
      {
         if ( ( GX_JID == 5 ) || ( GX_JID == 0 ) )
         {
            Z35DetalleFacturaCantidad = A35DetalleFacturaCantidad;
            Z29FacturasCodigo = A29FacturasCodigo;
            Z1ProductoCodigo = A1ProductoCodigo;
            Z37ProductoCantidadDisponible = A37ProductoCantidadDisponible;
         }
         if ( ( GX_JID == 6 ) || ( GX_JID == 0 ) )
         {
            Z37ProductoCantidadDisponible = A37ProductoCantidadDisponible;
         }
         if ( ( GX_JID == 7 ) || ( GX_JID == 0 ) )
         {
            Z2productoNombre = A2productoNombre;
            Z4ProductoCantidad = A4ProductoCantidad;
            Z37ProductoCantidadDisponible = A37ProductoCantidadDisponible;
         }
         if ( GX_JID == -5 )
         {
            Z32DetalleFacturaCodigo = A32DetalleFacturaCodigo;
            Z35DetalleFacturaCantidad = A35DetalleFacturaCantidad;
            Z29FacturasCodigo = A29FacturasCodigo;
            Z1ProductoCodigo = A1ProductoCodigo;
            Z2productoNombre = A2productoNombre;
            Z4ProductoCantidad = A4ProductoCantidad;
         }
      }

      protected void standaloneNotModal( )
      {
      }

      protected void standaloneModal( )
      {
      }

      protected void Load089( )
      {
         /* Using cursor BC00087 */
         pr_default.execute(5, new Object[] {A32DetalleFacturaCodigo});
         if ( (pr_default.getStatus(5) != 101) )
         {
            RcdFound9 = 1;
            A2productoNombre = BC00087_A2productoNombre[0];
            A35DetalleFacturaCantidad = BC00087_A35DetalleFacturaCantidad[0];
            A4ProductoCantidad = BC00087_A4ProductoCantidad[0];
            A29FacturasCodigo = BC00087_A29FacturasCodigo[0];
            A1ProductoCodigo = BC00087_A1ProductoCodigo[0];
            ZM089( -5) ;
         }
         pr_default.close(5);
         OnLoadActions089( ) ;
      }

      protected void OnLoadActions089( )
      {
         A37ProductoCantidadDisponible = A4ProductoCantidad;
      }

      protected void CheckExtendedTable089( )
      {
         standaloneModal( ) ;
         /* Using cursor BC00084 */
         pr_default.execute(2, new Object[] {A29FacturasCodigo});
         if ( (pr_default.getStatus(2) == 101) )
         {
            GX_msglist.addItem("No matching 'Facturas'.", "ForeignKeyNotFound", 1, "FACTURASCODIGO");
            AnyError = 1;
         }
         pr_default.close(2);
         /* Using cursor BC00085 */
         pr_default.execute(3, new Object[] {A1ProductoCodigo});
         if ( (pr_default.getStatus(3) == 101) )
         {
            GX_msglist.addItem("No matching 'Producto'.", "ForeignKeyNotFound", 1, "PRODUCTOCODIGO");
            AnyError = 1;
         }
         A2productoNombre = BC00085_A2productoNombre[0];
         A4ProductoCantidad = BC00085_A4ProductoCantidad[0];
         pr_default.close(3);
         A37ProductoCantidadDisponible = A4ProductoCantidad;
         if ( A35DetalleFacturaCantidad > A37ProductoCantidadDisponible )
         {
            GX_msglist.addItem("No hay suficiente cantidad en inventario para este producto", 1, "");
            AnyError = 1;
         }
         if ( (0==A35DetalleFacturaCantidad) )
         {
            GX_msglist.addItem("La cantidad no puede estar vacia", 1, "");
            AnyError = 1;
         }
         if ( A35DetalleFacturaCantidad <= 0 )
         {
            GX_msglist.addItem("La cantidad debe ser mayot a 0", 1, "");
            AnyError = 1;
         }
      }

      protected void CloseExtendedTableCursors089( )
      {
         pr_default.close(2);
         pr_default.close(3);
      }

      protected void enableDisable( )
      {
      }

      protected void GetKey089( )
      {
         /* Using cursor BC00088 */
         pr_default.execute(6, new Object[] {A32DetalleFacturaCodigo});
         if ( (pr_default.getStatus(6) != 101) )
         {
            RcdFound9 = 1;
         }
         else
         {
            RcdFound9 = 0;
         }
         pr_default.close(6);
      }

      protected void getByPrimaryKey( )
      {
         /* Using cursor BC00083 */
         pr_default.execute(1, new Object[] {A32DetalleFacturaCodigo});
         if ( (pr_default.getStatus(1) != 101) )
         {
            ZM089( 5) ;
            RcdFound9 = 1;
            A32DetalleFacturaCodigo = BC00083_A32DetalleFacturaCodigo[0];
            A35DetalleFacturaCantidad = BC00083_A35DetalleFacturaCantidad[0];
            A29FacturasCodigo = BC00083_A29FacturasCodigo[0];
            A1ProductoCodigo = BC00083_A1ProductoCodigo[0];
            Z32DetalleFacturaCodigo = A32DetalleFacturaCodigo;
            sMode9 = Gx_mode;
            Gx_mode = "DSP";
            standaloneModal( ) ;
            Load089( ) ;
            if ( AnyError == 1 )
            {
               RcdFound9 = 0;
               InitializeNonKey089( ) ;
            }
            Gx_mode = sMode9;
         }
         else
         {
            RcdFound9 = 0;
            InitializeNonKey089( ) ;
            sMode9 = Gx_mode;
            Gx_mode = "DSP";
            standaloneModal( ) ;
            Gx_mode = sMode9;
         }
         pr_default.close(1);
      }

      protected void getEqualNoModal( )
      {
         GetKey089( ) ;
         if ( RcdFound9 == 0 )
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
         CONFIRM_080( ) ;
      }

      protected void update_Check( )
      {
         insert_Check( ) ;
      }

      protected void delete_Check( )
      {
         insert_Check( ) ;
      }

      protected void CheckOptimisticConcurrency089( )
      {
         if ( ! IsIns( ) )
         {
            /* Using cursor BC00082 */
            pr_default.execute(0, new Object[] {A32DetalleFacturaCodigo});
            if ( (pr_default.getStatus(0) == 103) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"DetalleFactura"}), "RecordIsLocked", 1, "");
               AnyError = 1;
               return  ;
            }
            if ( (pr_default.getStatus(0) == 101) || ( Z35DetalleFacturaCantidad != BC00082_A35DetalleFacturaCantidad[0] ) || ( Z29FacturasCodigo != BC00082_A29FacturasCodigo[0] ) || ( Z1ProductoCodigo != BC00082_A1ProductoCodigo[0] ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_waschg", new   object[]  {"DetalleFactura"}), "RecordWasChanged", 1, "");
               AnyError = 1;
               return  ;
            }
         }
      }

      protected void Insert089( )
      {
         BeforeValidate089( ) ;
         if ( AnyError == 0 )
         {
            CheckExtendedTable089( ) ;
         }
         if ( AnyError == 0 )
         {
            ZM089( 0) ;
            CheckOptimisticConcurrency089( ) ;
            if ( AnyError == 0 )
            {
               AfterConfirm089( ) ;
               if ( AnyError == 0 )
               {
                  BeforeInsert089( ) ;
                  if ( AnyError == 0 )
                  {
                     /* Using cursor BC00089 */
                     pr_default.execute(7, new Object[] {A35DetalleFacturaCantidad, A29FacturasCodigo, A1ProductoCodigo});
                     A32DetalleFacturaCodigo = BC00089_A32DetalleFacturaCodigo[0];
                     pr_default.close(7);
                     pr_default.SmartCacheProvider.SetUpdated("DetalleFactura");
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
               Load089( ) ;
            }
            EndLevel089( ) ;
         }
         CloseExtendedTableCursors089( ) ;
      }

      protected void Update089( )
      {
         BeforeValidate089( ) ;
         if ( AnyError == 0 )
         {
            CheckExtendedTable089( ) ;
         }
         if ( AnyError == 0 )
         {
            CheckOptimisticConcurrency089( ) ;
            if ( AnyError == 0 )
            {
               AfterConfirm089( ) ;
               if ( AnyError == 0 )
               {
                  BeforeUpdate089( ) ;
                  if ( AnyError == 0 )
                  {
                     /* Using cursor BC000810 */
                     pr_default.execute(8, new Object[] {A35DetalleFacturaCantidad, A29FacturasCodigo, A1ProductoCodigo, A32DetalleFacturaCodigo});
                     pr_default.close(8);
                     pr_default.SmartCacheProvider.SetUpdated("DetalleFactura");
                     if ( (pr_default.getStatus(8) == 103) )
                     {
                        GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"DetalleFactura"}), "RecordIsLocked", 1, "");
                        AnyError = 1;
                     }
                     DeferredUpdate089( ) ;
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
            EndLevel089( ) ;
         }
         CloseExtendedTableCursors089( ) ;
      }

      protected void DeferredUpdate089( )
      {
      }

      protected void delete( )
      {
         Gx_mode = "DLT";
         BeforeValidate089( ) ;
         if ( AnyError == 0 )
         {
            CheckOptimisticConcurrency089( ) ;
         }
         if ( AnyError == 0 )
         {
            OnDeleteControls089( ) ;
            AfterConfirm089( ) ;
            if ( AnyError == 0 )
            {
               BeforeDelete089( ) ;
               if ( AnyError == 0 )
               {
                  /* No cascading delete specified. */
                  /* Using cursor BC000811 */
                  pr_default.execute(9, new Object[] {A32DetalleFacturaCodigo});
                  pr_default.close(9);
                  pr_default.SmartCacheProvider.SetUpdated("DetalleFactura");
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
         sMode9 = Gx_mode;
         Gx_mode = "DLT";
         EndLevel089( ) ;
         Gx_mode = sMode9;
      }

      protected void OnDeleteControls089( )
      {
         standaloneModal( ) ;
         if ( AnyError == 0 )
         {
            /* Delete mode formulas */
            /* Using cursor BC000812 */
            pr_default.execute(10, new Object[] {A1ProductoCodigo});
            A2productoNombre = BC000812_A2productoNombre[0];
            A4ProductoCantidad = BC000812_A4ProductoCantidad[0];
            pr_default.close(10);
            A37ProductoCantidadDisponible = A4ProductoCantidad;
         }
      }

      protected void EndLevel089( )
      {
         if ( ! IsIns( ) )
         {
            pr_default.close(0);
         }
         if ( AnyError == 0 )
         {
            BeforeComplete089( ) ;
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

      public void ScanKeyStart089( )
      {
         /* Scan By routine */
         /* Using cursor BC000813 */
         pr_default.execute(11, new Object[] {A32DetalleFacturaCodigo});
         RcdFound9 = 0;
         if ( (pr_default.getStatus(11) != 101) )
         {
            RcdFound9 = 1;
            A32DetalleFacturaCodigo = BC000813_A32DetalleFacturaCodigo[0];
            A2productoNombre = BC000813_A2productoNombre[0];
            A35DetalleFacturaCantidad = BC000813_A35DetalleFacturaCantidad[0];
            A4ProductoCantidad = BC000813_A4ProductoCantidad[0];
            A29FacturasCodigo = BC000813_A29FacturasCodigo[0];
            A1ProductoCodigo = BC000813_A1ProductoCodigo[0];
         }
         /* Load Subordinate Levels */
      }

      protected void ScanKeyNext089( )
      {
         /* Scan next routine */
         pr_default.readNext(11);
         RcdFound9 = 0;
         ScanKeyLoad089( ) ;
      }

      protected void ScanKeyLoad089( )
      {
         sMode9 = Gx_mode;
         Gx_mode = "DSP";
         if ( (pr_default.getStatus(11) != 101) )
         {
            RcdFound9 = 1;
            A32DetalleFacturaCodigo = BC000813_A32DetalleFacturaCodigo[0];
            A2productoNombre = BC000813_A2productoNombre[0];
            A35DetalleFacturaCantidad = BC000813_A35DetalleFacturaCantidad[0];
            A4ProductoCantidad = BC000813_A4ProductoCantidad[0];
            A29FacturasCodigo = BC000813_A29FacturasCodigo[0];
            A1ProductoCodigo = BC000813_A1ProductoCodigo[0];
         }
         Gx_mode = sMode9;
      }

      protected void ScanKeyEnd089( )
      {
         pr_default.close(11);
      }

      protected void AfterConfirm089( )
      {
         /* After Confirm Rules */
      }

      protected void BeforeInsert089( )
      {
         /* Before Insert Rules */
      }

      protected void BeforeUpdate089( )
      {
         /* Before Update Rules */
      }

      protected void BeforeDelete089( )
      {
         /* Before Delete Rules */
      }

      protected void BeforeComplete089( )
      {
         /* Before Complete Rules */
      }

      protected void BeforeValidate089( )
      {
         /* Before Validate Rules */
      }

      protected void DisableAttributes089( )
      {
      }

      protected void send_integrity_lvl_hashes089( )
      {
      }

      protected void AddRow089( )
      {
         VarsToRow9( bcDetalleFactura) ;
      }

      protected void ReadRow089( )
      {
         RowToVars9( bcDetalleFactura, 1) ;
      }

      protected void InitializeNonKey089( )
      {
         A29FacturasCodigo = 0;
         A1ProductoCodigo = 0;
         A2productoNombre = "";
         A35DetalleFacturaCantidad = 0;
         A37ProductoCantidadDisponible = 0;
         A4ProductoCantidad = 0;
         Z35DetalleFacturaCantidad = 0;
         Z29FacturasCodigo = 0;
         Z1ProductoCodigo = 0;
      }

      protected void InitAll089( )
      {
         A32DetalleFacturaCodigo = 0;
         InitializeNonKey089( ) ;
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

      public void VarsToRow9( SdtDetalleFactura obj9 )
      {
         obj9.gxTpr_Mode = Gx_mode;
         obj9.gxTpr_Facturascodigo = A29FacturasCodigo;
         obj9.gxTpr_Productocodigo = A1ProductoCodigo;
         obj9.gxTpr_Productonombre = A2productoNombre;
         obj9.gxTpr_Detallefacturacantidad = A35DetalleFacturaCantidad;
         obj9.gxTpr_Productocantidaddisponible = A37ProductoCantidadDisponible;
         obj9.gxTpr_Detallefacturacodigo = A32DetalleFacturaCodigo;
         obj9.gxTpr_Detallefacturacodigo_Z = Z32DetalleFacturaCodigo;
         obj9.gxTpr_Facturascodigo_Z = Z29FacturasCodigo;
         obj9.gxTpr_Productocodigo_Z = Z1ProductoCodigo;
         obj9.gxTpr_Productonombre_Z = Z2productoNombre;
         obj9.gxTpr_Detallefacturacantidad_Z = Z35DetalleFacturaCantidad;
         obj9.gxTpr_Productocantidaddisponible_Z = Z37ProductoCantidadDisponible;
         obj9.gxTpr_Mode = Gx_mode;
         return  ;
      }

      public void KeyVarsToRow9( SdtDetalleFactura obj9 )
      {
         obj9.gxTpr_Detallefacturacodigo = A32DetalleFacturaCodigo;
         return  ;
      }

      public void RowToVars9( SdtDetalleFactura obj9 ,
                              int forceLoad )
      {
         Gx_mode = obj9.gxTpr_Mode;
         A29FacturasCodigo = obj9.gxTpr_Facturascodigo;
         A1ProductoCodigo = obj9.gxTpr_Productocodigo;
         A2productoNombre = obj9.gxTpr_Productonombre;
         A35DetalleFacturaCantidad = obj9.gxTpr_Detallefacturacantidad;
         A37ProductoCantidadDisponible = obj9.gxTpr_Productocantidaddisponible;
         A32DetalleFacturaCodigo = obj9.gxTpr_Detallefacturacodigo;
         Z32DetalleFacturaCodigo = obj9.gxTpr_Detallefacturacodigo_Z;
         Z29FacturasCodigo = obj9.gxTpr_Facturascodigo_Z;
         Z1ProductoCodigo = obj9.gxTpr_Productocodigo_Z;
         Z2productoNombre = obj9.gxTpr_Productonombre_Z;
         Z35DetalleFacturaCantidad = obj9.gxTpr_Detallefacturacantidad_Z;
         Z37ProductoCantidadDisponible = obj9.gxTpr_Productocantidaddisponible_Z;
         Gx_mode = obj9.gxTpr_Mode;
         return  ;
      }

      public void LoadKey( Object[] obj )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         A32DetalleFacturaCodigo = (int)getParm(obj,0);
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         InitializeNonKey089( ) ;
         ScanKeyStart089( ) ;
         if ( RcdFound9 == 0 )
         {
            Gx_mode = "INS";
         }
         else
         {
            Gx_mode = "UPD";
            Z32DetalleFacturaCodigo = A32DetalleFacturaCodigo;
         }
         ZM089( -5) ;
         OnLoadActions089( ) ;
         AddRow089( ) ;
         ScanKeyEnd089( ) ;
         if ( RcdFound9 == 0 )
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
         RowToVars9( bcDetalleFactura, 0) ;
         ScanKeyStart089( ) ;
         if ( RcdFound9 == 0 )
         {
            Gx_mode = "INS";
         }
         else
         {
            Gx_mode = "UPD";
            Z32DetalleFacturaCodigo = A32DetalleFacturaCodigo;
         }
         ZM089( -5) ;
         OnLoadActions089( ) ;
         AddRow089( ) ;
         ScanKeyEnd089( ) ;
         if ( RcdFound9 == 0 )
         {
            GX_msglist.addItem(context.GetMessage( "GXM_keynfound", ""), "PrimaryKeyNotFound", 1, "");
            AnyError = 1;
         }
         context.GX_msglist = BackMsgLst;
      }

      protected void SaveImpl( )
      {
         GetKey089( ) ;
         if ( IsIns( ) )
         {
            /* Insert record */
            Insert089( ) ;
         }
         else
         {
            if ( RcdFound9 == 1 )
            {
               if ( A32DetalleFacturaCodigo != Z32DetalleFacturaCodigo )
               {
                  A32DetalleFacturaCodigo = Z32DetalleFacturaCodigo;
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
                  Update089( ) ;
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
                  if ( A32DetalleFacturaCodigo != Z32DetalleFacturaCodigo )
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
                        Insert089( ) ;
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
                        Insert089( ) ;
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
         RowToVars9( bcDetalleFactura, 1) ;
         SaveImpl( ) ;
         VarsToRow9( bcDetalleFactura) ;
         context.GX_msglist = BackMsgLst;
         return  ;
      }

      public bool Insert( )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         RowToVars9( bcDetalleFactura, 1) ;
         Gx_mode = "INS";
         /* Insert record */
         Insert089( ) ;
         AfterTrn( ) ;
         VarsToRow9( bcDetalleFactura) ;
         context.GX_msglist = BackMsgLst;
         return (AnyError==0) ;
      }

      protected void UpdateImpl( )
      {
         if ( IsUpd( ) )
         {
            SaveImpl( ) ;
            VarsToRow9( bcDetalleFactura) ;
         }
         else
         {
            SdtDetalleFactura auxBC = new SdtDetalleFactura(context);
            IGxSilentTrn auxTrn = auxBC.getTransaction();
            auxBC.Load(A32DetalleFacturaCodigo);
            if ( auxTrn.Errors() == 0 )
            {
               auxBC.UpdateDirties(bcDetalleFactura);
               auxBC.Save();
               bcDetalleFactura.Copy((GxSilentTrnSdt)(auxBC));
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
         RowToVars9( bcDetalleFactura, 1) ;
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
         RowToVars9( bcDetalleFactura, 1) ;
         Gx_mode = "INS";
         /* Insert record */
         Insert089( ) ;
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
               VarsToRow9( bcDetalleFactura) ;
            }
         }
         else
         {
            AfterTrn( ) ;
            VarsToRow9( bcDetalleFactura) ;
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
         RowToVars9( bcDetalleFactura, 0) ;
         GetKey089( ) ;
         if ( RcdFound9 == 1 )
         {
            if ( IsIns( ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_noupdate", ""), "DuplicatePrimaryKey", 1, "");
               AnyError = 1;
            }
            else if ( A32DetalleFacturaCodigo != Z32DetalleFacturaCodigo )
            {
               A32DetalleFacturaCodigo = Z32DetalleFacturaCodigo;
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
            if ( A32DetalleFacturaCodigo != Z32DetalleFacturaCodigo )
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
         pr_default.close(10);
         context.RollbackDataStores("detallefactura_bc",pr_default);
         VarsToRow9( bcDetalleFactura) ;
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
         Gx_mode = bcDetalleFactura.gxTpr_Mode;
         return Gx_mode ;
      }

      public void SetMode( string lMode )
      {
         Gx_mode = lMode;
         bcDetalleFactura.gxTpr_Mode = Gx_mode;
         return  ;
      }

      public void SetSDT( GxSilentTrnSdt sdt ,
                          short sdtToBc )
      {
         if ( sdt != bcDetalleFactura )
         {
            bcDetalleFactura = (SdtDetalleFactura)(sdt);
            if ( StringUtil.StrCmp(bcDetalleFactura.gxTpr_Mode, "") == 0 )
            {
               bcDetalleFactura.gxTpr_Mode = "INS";
            }
            if ( sdtToBc == 1 )
            {
               VarsToRow9( bcDetalleFactura) ;
            }
            else
            {
               RowToVars9( bcDetalleFactura, 1) ;
            }
         }
         else
         {
            if ( StringUtil.StrCmp(bcDetalleFactura.gxTpr_Mode, "") == 0 )
            {
               bcDetalleFactura.gxTpr_Mode = "INS";
            }
         }
         return  ;
      }

      public void ReloadFromSDT( )
      {
         RowToVars9( bcDetalleFactura, 1) ;
         return  ;
      }

      public void ForceCommitOnExit( )
      {
         return  ;
      }

      public SdtDetalleFactura DetalleFactura_BC
      {
         get {
            return bcDetalleFactura ;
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
         pr_default.close(10);
      }

      public override void initialize( )
      {
         BC00086_A32DetalleFacturaCodigo = new int[1] ;
         BC00086_A2productoNombre = new string[] {""} ;
         BC00086_A35DetalleFacturaCantidad = new short[1] ;
         BC00086_A4ProductoCantidad = new short[1] ;
         BC00086_A29FacturasCodigo = new int[1] ;
         BC00086_A1ProductoCodigo = new long[1] ;
         A2productoNombre = "";
         gx_restcollection = new GXBCCollection<SdtDetalleFactura>( context, "DetalleFactura", "Farmacia");
         sMode9 = "";
         Gx_mode = "";
         endTrnMsgTxt = "";
         endTrnMsgCod = "";
         Z2productoNombre = "";
         BC00087_A32DetalleFacturaCodigo = new int[1] ;
         BC00087_A2productoNombre = new string[] {""} ;
         BC00087_A35DetalleFacturaCantidad = new short[1] ;
         BC00087_A4ProductoCantidad = new short[1] ;
         BC00087_A29FacturasCodigo = new int[1] ;
         BC00087_A1ProductoCodigo = new long[1] ;
         BC00084_A29FacturasCodigo = new int[1] ;
         BC00085_A2productoNombre = new string[] {""} ;
         BC00085_A4ProductoCantidad = new short[1] ;
         BC00088_A32DetalleFacturaCodigo = new int[1] ;
         BC00083_A32DetalleFacturaCodigo = new int[1] ;
         BC00083_A35DetalleFacturaCantidad = new short[1] ;
         BC00083_A29FacturasCodigo = new int[1] ;
         BC00083_A1ProductoCodigo = new long[1] ;
         BC00082_A32DetalleFacturaCodigo = new int[1] ;
         BC00082_A35DetalleFacturaCantidad = new short[1] ;
         BC00082_A29FacturasCodigo = new int[1] ;
         BC00082_A1ProductoCodigo = new long[1] ;
         BC00089_A32DetalleFacturaCodigo = new int[1] ;
         BC000812_A2productoNombre = new string[] {""} ;
         BC000812_A4ProductoCantidad = new short[1] ;
         BC000813_A32DetalleFacturaCodigo = new int[1] ;
         BC000813_A2productoNombre = new string[] {""} ;
         BC000813_A35DetalleFacturaCantidad = new short[1] ;
         BC000813_A4ProductoCantidad = new short[1] ;
         BC000813_A29FacturasCodigo = new int[1] ;
         BC000813_A1ProductoCodigo = new long[1] ;
         BackMsgLst = new msglist();
         LclMsgLst = new msglist();
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.detallefactura_bc__default(),
            new Object[][] {
                new Object[] {
               BC00082_A32DetalleFacturaCodigo, BC00082_A35DetalleFacturaCantidad, BC00082_A29FacturasCodigo, BC00082_A1ProductoCodigo
               }
               , new Object[] {
               BC00083_A32DetalleFacturaCodigo, BC00083_A35DetalleFacturaCantidad, BC00083_A29FacturasCodigo, BC00083_A1ProductoCodigo
               }
               , new Object[] {
               BC00084_A29FacturasCodigo
               }
               , new Object[] {
               BC00085_A2productoNombre, BC00085_A4ProductoCantidad
               }
               , new Object[] {
               BC00086_A32DetalleFacturaCodigo, BC00086_A2productoNombre, BC00086_A35DetalleFacturaCantidad, BC00086_A4ProductoCantidad, BC00086_A29FacturasCodigo, BC00086_A1ProductoCodigo
               }
               , new Object[] {
               BC00087_A32DetalleFacturaCodigo, BC00087_A2productoNombre, BC00087_A35DetalleFacturaCantidad, BC00087_A4ProductoCantidad, BC00087_A29FacturasCodigo, BC00087_A1ProductoCodigo
               }
               , new Object[] {
               BC00088_A32DetalleFacturaCodigo
               }
               , new Object[] {
               BC00089_A32DetalleFacturaCodigo
               }
               , new Object[] {
               }
               , new Object[] {
               }
               , new Object[] {
               BC000812_A2productoNombre, BC000812_A4ProductoCantidad
               }
               , new Object[] {
               BC000813_A32DetalleFacturaCodigo, BC000813_A2productoNombre, BC000813_A35DetalleFacturaCantidad, BC000813_A4ProductoCantidad, BC000813_A29FacturasCodigo, BC000813_A1ProductoCodigo
               }
            }
         );
         INITTRN();
         /* Execute Start event if defined. */
         /* Execute user event: Start */
         E12082 ();
         standaloneNotModal( ) ;
      }

      private short AnyError ;
      private short RcdFound9 ;
      private short A35DetalleFacturaCantidad ;
      private short A4ProductoCantidad ;
      private short Z35DetalleFacturaCantidad ;
      private short Z37ProductoCantidadDisponible ;
      private short A37ProductoCantidadDisponible ;
      private short Z4ProductoCantidad ;
      private int trnEnded ;
      private int Start ;
      private int Count ;
      private int GXPagingFrom9 ;
      private int GXPagingTo9 ;
      private int A32DetalleFacturaCodigo ;
      private int A29FacturasCodigo ;
      private int Z32DetalleFacturaCodigo ;
      private int Z29FacturasCodigo ;
      private long A1ProductoCodigo ;
      private long Z1ProductoCodigo ;
      private string A2productoNombre ;
      private string sMode9 ;
      private string Gx_mode ;
      private string endTrnMsgTxt ;
      private string endTrnMsgCod ;
      private string Z2productoNombre ;
      private bool returnInSub ;
      private IGxDataStore dsDefault ;
      private SdtDetalleFactura bcDetalleFactura ;
      private IDataStoreProvider pr_default ;
      private int[] BC00086_A32DetalleFacturaCodigo ;
      private string[] BC00086_A2productoNombre ;
      private short[] BC00086_A35DetalleFacturaCantidad ;
      private short[] BC00086_A4ProductoCantidad ;
      private int[] BC00086_A29FacturasCodigo ;
      private long[] BC00086_A1ProductoCodigo ;
      private SdtDetalleFactura gx_sdt_item ;
      private GXBCCollection<SdtDetalleFactura> gx_restcollection ;
      private int[] BC00087_A32DetalleFacturaCodigo ;
      private string[] BC00087_A2productoNombre ;
      private short[] BC00087_A35DetalleFacturaCantidad ;
      private short[] BC00087_A4ProductoCantidad ;
      private int[] BC00087_A29FacturasCodigo ;
      private long[] BC00087_A1ProductoCodigo ;
      private int[] BC00084_A29FacturasCodigo ;
      private string[] BC00085_A2productoNombre ;
      private short[] BC00085_A4ProductoCantidad ;
      private int[] BC00088_A32DetalleFacturaCodigo ;
      private int[] BC00083_A32DetalleFacturaCodigo ;
      private short[] BC00083_A35DetalleFacturaCantidad ;
      private int[] BC00083_A29FacturasCodigo ;
      private long[] BC00083_A1ProductoCodigo ;
      private int[] BC00082_A32DetalleFacturaCodigo ;
      private short[] BC00082_A35DetalleFacturaCantidad ;
      private int[] BC00082_A29FacturasCodigo ;
      private long[] BC00082_A1ProductoCodigo ;
      private int[] BC00089_A32DetalleFacturaCodigo ;
      private string[] BC000812_A2productoNombre ;
      private short[] BC000812_A4ProductoCantidad ;
      private int[] BC000813_A32DetalleFacturaCodigo ;
      private string[] BC000813_A2productoNombre ;
      private short[] BC000813_A35DetalleFacturaCantidad ;
      private short[] BC000813_A4ProductoCantidad ;
      private int[] BC000813_A29FacturasCodigo ;
      private long[] BC000813_A1ProductoCodigo ;
      private msglist BackMsgLst ;
      private msglist LclMsgLst ;
   }

   public class detallefactura_bc__default : DataStoreHelperBase, IDataStoreHelper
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
         ,new ForEachCursor(def[10])
         ,new ForEachCursor(def[11])
       };
    }

    private static CursorDef[] def;
    private void cursorDefinitions( )
    {
       if ( def == null )
       {
          Object[] prmBC00082;
          prmBC00082 = new Object[] {
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          Object[] prmBC00083;
          prmBC00083 = new Object[] {
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          Object[] prmBC00084;
          prmBC00084 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00085;
          prmBC00085 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmBC00086;
          prmBC00086 = new Object[] {
          new ParDef("@GXPagingFrom9",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo9",GXType.Int32,9,0)
          };
          Object[] prmBC00087;
          prmBC00087 = new Object[] {
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          Object[] prmBC00088;
          prmBC00088 = new Object[] {
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          Object[] prmBC00089;
          prmBC00089 = new Object[] {
          new ParDef("@DetalleFacturaCantidad",GXType.Int16,4,0) ,
          new ParDef("@FacturasCodigo",GXType.Int32,8,0) ,
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmBC000810;
          prmBC000810 = new Object[] {
          new ParDef("@DetalleFacturaCantidad",GXType.Int16,4,0) ,
          new ParDef("@FacturasCodigo",GXType.Int32,8,0) ,
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0) ,
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          Object[] prmBC000811;
          prmBC000811 = new Object[] {
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          Object[] prmBC000812;
          prmBC000812 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmBC000813;
          prmBC000813 = new Object[] {
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          def= new CursorDef[] {
              new CursorDef("BC00082", "SELECT [DetalleFacturaCodigo], [DetalleFacturaCantidad], [FacturasCodigo], [ProductoCodigo] FROM [DetalleFactura] WITH (UPDLOCK) WHERE [DetalleFacturaCodigo] = @DetalleFacturaCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00082,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00083", "SELECT [DetalleFacturaCodigo], [DetalleFacturaCantidad], [FacturasCodigo], [ProductoCodigo] FROM [DetalleFactura] WHERE [DetalleFacturaCodigo] = @DetalleFacturaCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00083,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00084", "SELECT [FacturasCodigo] FROM [Facturas] WHERE [FacturasCodigo] = @FacturasCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00084,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00085", "SELECT [productoNombre], [ProductoCantidad] FROM [Producto] WHERE [ProductoCodigo] = @ProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00085,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00086", "SELECT TM1.[DetalleFacturaCodigo], T2.[productoNombre], TM1.[DetalleFacturaCantidad], T2.[ProductoCantidad], TM1.[FacturasCodigo], TM1.[ProductoCodigo] FROM ([DetalleFactura] TM1 INNER JOIN [Producto] T2 ON T2.[ProductoCodigo] = TM1.[ProductoCodigo]) ORDER BY TM1.[DetalleFacturaCodigo]  OFFSET @GXPagingFrom9 ROWS FETCH NEXT CAST((SELECT CASE WHEN @GXPagingTo9 > 0 THEN @GXPagingTo9 ELSE 1e9 END) AS INTEGER) ROWS ONLY",true, GxErrorMask.GX_NOMASK, false, this,prmBC00086,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00087", "SELECT TM1.[DetalleFacturaCodigo], T2.[productoNombre], TM1.[DetalleFacturaCantidad], T2.[ProductoCantidad], TM1.[FacturasCodigo], TM1.[ProductoCodigo] FROM ([DetalleFactura] TM1 INNER JOIN [Producto] T2 ON T2.[ProductoCodigo] = TM1.[ProductoCodigo]) WHERE TM1.[DetalleFacturaCodigo] = @DetalleFacturaCodigo ORDER BY TM1.[DetalleFacturaCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmBC00087,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00088", "SELECT [DetalleFacturaCodigo] FROM [DetalleFactura] WHERE [DetalleFacturaCodigo] = @DetalleFacturaCodigo  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmBC00088,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00089", "INSERT INTO [DetalleFactura]([DetalleFacturaCantidad], [FacturasCodigo], [ProductoCodigo]) VALUES(@DetalleFacturaCantidad, @FacturasCodigo, @ProductoCodigo); SELECT SCOPE_IDENTITY()",true, GxErrorMask.GX_NOMASK, false, this,prmBC00089,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("BC000810", "UPDATE [DetalleFactura] SET [DetalleFacturaCantidad]=@DetalleFacturaCantidad, [FacturasCodigo]=@FacturasCodigo, [ProductoCodigo]=@ProductoCodigo  WHERE [DetalleFacturaCodigo] = @DetalleFacturaCodigo", GxErrorMask.GX_NOMASK,prmBC000810)
             ,new CursorDef("BC000811", "DELETE FROM [DetalleFactura]  WHERE [DetalleFacturaCodigo] = @DetalleFacturaCodigo", GxErrorMask.GX_NOMASK,prmBC000811)
             ,new CursorDef("BC000812", "SELECT [productoNombre], [ProductoCantidad] FROM [Producto] WHERE [ProductoCodigo] = @ProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC000812,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC000813", "SELECT TM1.[DetalleFacturaCodigo], T2.[productoNombre], TM1.[DetalleFacturaCantidad], T2.[ProductoCantidad], TM1.[FacturasCodigo], TM1.[ProductoCodigo] FROM ([DetalleFactura] TM1 INNER JOIN [Producto] T2 ON T2.[ProductoCodigo] = TM1.[ProductoCodigo]) WHERE TM1.[DetalleFacturaCodigo] = @DetalleFacturaCodigo ORDER BY TM1.[DetalleFacturaCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmBC000813,100, GxCacheFrequency.OFF ,true,false )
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
                ((short[]) buf[1])[0] = rslt.getShort(2);
                ((int[]) buf[2])[0] = rslt.getInt(3);
                ((long[]) buf[3])[0] = rslt.getLong(4);
                return;
             case 1 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((short[]) buf[1])[0] = rslt.getShort(2);
                ((int[]) buf[2])[0] = rslt.getInt(3);
                ((long[]) buf[3])[0] = rslt.getLong(4);
                return;
             case 2 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 3 :
                ((string[]) buf[0])[0] = rslt.getString(1, 50);
                ((short[]) buf[1])[0] = rslt.getShort(2);
                return;
             case 4 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 50);
                ((short[]) buf[2])[0] = rslt.getShort(3);
                ((short[]) buf[3])[0] = rslt.getShort(4);
                ((int[]) buf[4])[0] = rslt.getInt(5);
                ((long[]) buf[5])[0] = rslt.getLong(6);
                return;
             case 5 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 50);
                ((short[]) buf[2])[0] = rslt.getShort(3);
                ((short[]) buf[3])[0] = rslt.getShort(4);
                ((int[]) buf[4])[0] = rslt.getInt(5);
                ((long[]) buf[5])[0] = rslt.getLong(6);
                return;
             case 6 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 7 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 10 :
                ((string[]) buf[0])[0] = rslt.getString(1, 50);
                ((short[]) buf[1])[0] = rslt.getShort(2);
                return;
             case 11 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 50);
                ((short[]) buf[2])[0] = rslt.getShort(3);
                ((short[]) buf[3])[0] = rslt.getShort(4);
                ((int[]) buf[4])[0] = rslt.getInt(5);
                ((long[]) buf[5])[0] = rslt.getLong(6);
                return;
       }
    }

 }

}
