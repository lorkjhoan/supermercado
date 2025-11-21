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
   public class facturas_bc : GxSilentTrn, IGxSilentTrn
   {
      public facturas_bc( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("Farmacia", true);
      }

      public facturas_bc( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      protected void INITTRN( )
      {
      }

      public GXBCCollection<SdtFacturas> GetAll( int Start ,
                                                 int Count )
      {
         GXPagingFrom8 = Start;
         GXPagingTo8 = Count;
         /* Using cursor BC00076 */
         pr_default.execute(4, new Object[] {GXPagingFrom8, GXPagingTo8});
         RcdFound8 = 0;
         if ( (pr_default.getStatus(4) != 101) )
         {
            RcdFound8 = 1;
            A29FacturasCodigo = BC00076_A29FacturasCodigo[0];
            A30FacturasFecha = BC00076_A30FacturasFecha[0];
            A31FacturasTotal = BC00076_A31FacturasTotal[0];
            A19ClientesNombres = BC00076_A19ClientesNombres[0];
            A13EmpleadosNombres = BC00076_A13EmpleadosNombres[0];
            A18ClientesDocumento = BC00076_A18ClientesDocumento[0];
            A12EmpleadosCodigo = BC00076_A12EmpleadosCodigo[0];
         }
         bcFacturas = new SdtFacturas(context);
         gx_restcollection.Clear();
         while ( RcdFound8 != 0 )
         {
            OnLoadActions078( ) ;
            AddRow078( ) ;
            gx_sdt_item = (SdtFacturas)(bcFacturas.Clone());
            gx_restcollection.Add(gx_sdt_item, 0);
            pr_default.readNext(4);
            RcdFound8 = 0;
            sMode8 = Gx_mode;
            Gx_mode = "DSP";
            if ( (pr_default.getStatus(4) != 101) )
            {
               RcdFound8 = 1;
               A29FacturasCodigo = BC00076_A29FacturasCodigo[0];
               A30FacturasFecha = BC00076_A30FacturasFecha[0];
               A31FacturasTotal = BC00076_A31FacturasTotal[0];
               A19ClientesNombres = BC00076_A19ClientesNombres[0];
               A13EmpleadosNombres = BC00076_A13EmpleadosNombres[0];
               A18ClientesDocumento = BC00076_A18ClientesDocumento[0];
               A12EmpleadosCodigo = BC00076_A12EmpleadosCodigo[0];
            }
            Gx_mode = sMode8;
         }
         pr_default.close(4);
         /* Load Subordinate Levels */
         return gx_restcollection ;
      }

      protected void SETSEUDOVARS( )
      {
         ZM078( 0) ;
      }

      public void GetInsDefault( )
      {
         ReadRow078( ) ;
         standaloneNotModal( ) ;
         InitializeNonKey078( ) ;
         standaloneModal( ) ;
         AddRow078( ) ;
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
            E11072 ();
            trnEnded = 0;
            standaloneNotModal( ) ;
            standaloneModal( ) ;
            if ( IsIns( )  )
            {
               Z29FacturasCodigo = A29FacturasCodigo;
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

      protected void CONFIRM_070( )
      {
         BeforeValidate078( ) ;
         if ( AnyError == 0 )
         {
            if ( IsDlt( ) )
            {
               OnDeleteControls078( ) ;
            }
            else
            {
               CheckExtendedTable078( ) ;
               if ( AnyError == 0 )
               {
                  ZM078( 4) ;
                  ZM078( 5) ;
               }
               CloseExtendedTableCursors078( ) ;
            }
         }
         if ( AnyError == 0 )
         {
         }
      }

      protected void E12072( )
      {
         /* Start Routine */
         returnInSub = false;
      }

      protected void E11072( )
      {
         /* After Trn Routine */
         returnInSub = false;
      }

      protected void ZM078( short GX_JID )
      {
         if ( ( GX_JID == 3 ) || ( GX_JID == 0 ) )
         {
            Z30FacturasFecha = A30FacturasFecha;
            Z31FacturasTotal = A31FacturasTotal;
            Z18ClientesDocumento = A18ClientesDocumento;
            Z12EmpleadosCodigo = A12EmpleadosCodigo;
         }
         if ( ( GX_JID == 4 ) || ( GX_JID == 0 ) )
         {
            Z19ClientesNombres = A19ClientesNombres;
         }
         if ( ( GX_JID == 5 ) || ( GX_JID == 0 ) )
         {
            Z13EmpleadosNombres = A13EmpleadosNombres;
         }
         if ( GX_JID == -3 )
         {
            Z29FacturasCodigo = A29FacturasCodigo;
            Z30FacturasFecha = A30FacturasFecha;
            Z31FacturasTotal = A31FacturasTotal;
            Z18ClientesDocumento = A18ClientesDocumento;
            Z12EmpleadosCodigo = A12EmpleadosCodigo;
            Z19ClientesNombres = A19ClientesNombres;
            Z13EmpleadosNombres = A13EmpleadosNombres;
         }
      }

      protected void standaloneNotModal( )
      {
      }

      protected void standaloneModal( )
      {
      }

      protected void Load078( )
      {
         /* Using cursor BC00077 */
         pr_default.execute(5, new Object[] {A29FacturasCodigo});
         if ( (pr_default.getStatus(5) != 101) )
         {
            RcdFound8 = 1;
            A30FacturasFecha = BC00077_A30FacturasFecha[0];
            A31FacturasTotal = BC00077_A31FacturasTotal[0];
            A19ClientesNombres = BC00077_A19ClientesNombres[0];
            A13EmpleadosNombres = BC00077_A13EmpleadosNombres[0];
            A18ClientesDocumento = BC00077_A18ClientesDocumento[0];
            A12EmpleadosCodigo = BC00077_A12EmpleadosCodigo[0];
            ZM078( -3) ;
         }
         pr_default.close(5);
         OnLoadActions078( ) ;
      }

      protected void OnLoadActions078( )
      {
      }

      protected void CheckExtendedTable078( )
      {
         standaloneModal( ) ;
         if ( ! ( (DateTime.MinValue==A30FacturasFecha) || ( DateTimeUtil.ResetTime ( A30FacturasFecha ) >= DateTimeUtil.ResetTime ( context.localUtil.YMDToD( 1753, 1, 1) ) ) ) )
         {
            GX_msglist.addItem("Field Facturas Fecha is out of range", "OutOfRange", 1, "");
            AnyError = 1;
         }
         if ( DateTimeUtil.ResetTime ( A30FacturasFecha ) < DateTimeUtil.ResetTime ( DateTimeUtil.Today( context) ) )
         {
            GX_msglist.addItem("La fecha no puede ser anterior a hoy", 1, "");
            AnyError = 1;
         }
         /* Using cursor BC00074 */
         pr_default.execute(2, new Object[] {A18ClientesDocumento});
         if ( (pr_default.getStatus(2) == 101) )
         {
            GX_msglist.addItem("No matching 'Clientes'.", "ForeignKeyNotFound", 1, "CLIENTESDOCUMENTO");
            AnyError = 1;
         }
         A19ClientesNombres = BC00074_A19ClientesNombres[0];
         pr_default.close(2);
         /* Using cursor BC00075 */
         pr_default.execute(3, new Object[] {A12EmpleadosCodigo});
         if ( (pr_default.getStatus(3) == 101) )
         {
            GX_msglist.addItem("No matching 'Empleados'.", "ForeignKeyNotFound", 1, "EMPLEADOSCODIGO");
            AnyError = 1;
         }
         A13EmpleadosNombres = BC00075_A13EmpleadosNombres[0];
         pr_default.close(3);
      }

      protected void CloseExtendedTableCursors078( )
      {
         pr_default.close(2);
         pr_default.close(3);
      }

      protected void enableDisable( )
      {
      }

      protected void GetKey078( )
      {
         /* Using cursor BC00078 */
         pr_default.execute(6, new Object[] {A29FacturasCodigo});
         if ( (pr_default.getStatus(6) != 101) )
         {
            RcdFound8 = 1;
         }
         else
         {
            RcdFound8 = 0;
         }
         pr_default.close(6);
      }

      protected void getByPrimaryKey( )
      {
         /* Using cursor BC00073 */
         pr_default.execute(1, new Object[] {A29FacturasCodigo});
         if ( (pr_default.getStatus(1) != 101) )
         {
            ZM078( 3) ;
            RcdFound8 = 1;
            A29FacturasCodigo = BC00073_A29FacturasCodigo[0];
            A30FacturasFecha = BC00073_A30FacturasFecha[0];
            A31FacturasTotal = BC00073_A31FacturasTotal[0];
            A18ClientesDocumento = BC00073_A18ClientesDocumento[0];
            A12EmpleadosCodigo = BC00073_A12EmpleadosCodigo[0];
            Z29FacturasCodigo = A29FacturasCodigo;
            sMode8 = Gx_mode;
            Gx_mode = "DSP";
            standaloneModal( ) ;
            Load078( ) ;
            if ( AnyError == 1 )
            {
               RcdFound8 = 0;
               InitializeNonKey078( ) ;
            }
            Gx_mode = sMode8;
         }
         else
         {
            RcdFound8 = 0;
            InitializeNonKey078( ) ;
            sMode8 = Gx_mode;
            Gx_mode = "DSP";
            standaloneModal( ) ;
            Gx_mode = sMode8;
         }
         pr_default.close(1);
      }

      protected void getEqualNoModal( )
      {
         GetKey078( ) ;
         if ( RcdFound8 == 0 )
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
         CONFIRM_070( ) ;
      }

      protected void update_Check( )
      {
         insert_Check( ) ;
      }

      protected void delete_Check( )
      {
         insert_Check( ) ;
      }

      protected void CheckOptimisticConcurrency078( )
      {
         if ( ! IsIns( ) )
         {
            /* Using cursor BC00072 */
            pr_default.execute(0, new Object[] {A29FacturasCodigo});
            if ( (pr_default.getStatus(0) == 103) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"Facturas"}), "RecordIsLocked", 1, "");
               AnyError = 1;
               return  ;
            }
            if ( (pr_default.getStatus(0) == 101) || ( DateTimeUtil.ResetTime ( Z30FacturasFecha ) != DateTimeUtil.ResetTime ( BC00072_A30FacturasFecha[0] ) ) || ( Z31FacturasTotal != BC00072_A31FacturasTotal[0] ) || ( Z18ClientesDocumento != BC00072_A18ClientesDocumento[0] ) || ( Z12EmpleadosCodigo != BC00072_A12EmpleadosCodigo[0] ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_waschg", new   object[]  {"Facturas"}), "RecordWasChanged", 1, "");
               AnyError = 1;
               return  ;
            }
         }
      }

      protected void Insert078( )
      {
         BeforeValidate078( ) ;
         if ( AnyError == 0 )
         {
            CheckExtendedTable078( ) ;
         }
         if ( AnyError == 0 )
         {
            ZM078( 0) ;
            CheckOptimisticConcurrency078( ) ;
            if ( AnyError == 0 )
            {
               AfterConfirm078( ) ;
               if ( AnyError == 0 )
               {
                  BeforeInsert078( ) ;
                  if ( AnyError == 0 )
                  {
                     /* Using cursor BC00079 */
                     pr_default.execute(7, new Object[] {A30FacturasFecha, A31FacturasTotal, A18ClientesDocumento, A12EmpleadosCodigo});
                     A29FacturasCodigo = BC00079_A29FacturasCodigo[0];
                     pr_default.close(7);
                     pr_default.SmartCacheProvider.SetUpdated("Facturas");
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
               Load078( ) ;
            }
            EndLevel078( ) ;
         }
         CloseExtendedTableCursors078( ) ;
      }

      protected void Update078( )
      {
         BeforeValidate078( ) ;
         if ( AnyError == 0 )
         {
            CheckExtendedTable078( ) ;
         }
         if ( AnyError == 0 )
         {
            CheckOptimisticConcurrency078( ) ;
            if ( AnyError == 0 )
            {
               AfterConfirm078( ) ;
               if ( AnyError == 0 )
               {
                  BeforeUpdate078( ) ;
                  if ( AnyError == 0 )
                  {
                     /* Using cursor BC000710 */
                     pr_default.execute(8, new Object[] {A30FacturasFecha, A31FacturasTotal, A18ClientesDocumento, A12EmpleadosCodigo, A29FacturasCodigo});
                     pr_default.close(8);
                     pr_default.SmartCacheProvider.SetUpdated("Facturas");
                     if ( (pr_default.getStatus(8) == 103) )
                     {
                        GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"Facturas"}), "RecordIsLocked", 1, "");
                        AnyError = 1;
                     }
                     DeferredUpdate078( ) ;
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
            EndLevel078( ) ;
         }
         CloseExtendedTableCursors078( ) ;
      }

      protected void DeferredUpdate078( )
      {
      }

      protected void delete( )
      {
         Gx_mode = "DLT";
         BeforeValidate078( ) ;
         if ( AnyError == 0 )
         {
            CheckOptimisticConcurrency078( ) ;
         }
         if ( AnyError == 0 )
         {
            OnDeleteControls078( ) ;
            AfterConfirm078( ) ;
            if ( AnyError == 0 )
            {
               BeforeDelete078( ) ;
               if ( AnyError == 0 )
               {
                  /* No cascading delete specified. */
                  /* Using cursor BC000711 */
                  pr_default.execute(9, new Object[] {A29FacturasCodigo});
                  pr_default.close(9);
                  pr_default.SmartCacheProvider.SetUpdated("Facturas");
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
         sMode8 = Gx_mode;
         Gx_mode = "DLT";
         EndLevel078( ) ;
         Gx_mode = sMode8;
      }

      protected void OnDeleteControls078( )
      {
         standaloneModal( ) ;
         if ( AnyError == 0 )
         {
            /* Delete mode formulas */
            /* Using cursor BC000712 */
            pr_default.execute(10, new Object[] {A18ClientesDocumento});
            A19ClientesNombres = BC000712_A19ClientesNombres[0];
            pr_default.close(10);
            /* Using cursor BC000713 */
            pr_default.execute(11, new Object[] {A12EmpleadosCodigo});
            A13EmpleadosNombres = BC000713_A13EmpleadosNombres[0];
            pr_default.close(11);
         }
         if ( AnyError == 0 )
         {
            /* Using cursor BC000714 */
            pr_default.execute(12, new Object[] {A29FacturasCodigo});
            if ( (pr_default.getStatus(12) != 101) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_del", new   object[]  {"Detalle Factura"}), "CannotDeleteReferencedRecord", 1, "");
               AnyError = 1;
            }
            pr_default.close(12);
         }
      }

      protected void EndLevel078( )
      {
         if ( ! IsIns( ) )
         {
            pr_default.close(0);
         }
         if ( AnyError == 0 )
         {
            BeforeComplete078( ) ;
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

      public void ScanKeyStart078( )
      {
         /* Scan By routine */
         /* Using cursor BC000715 */
         pr_default.execute(13, new Object[] {A29FacturasCodigo});
         RcdFound8 = 0;
         if ( (pr_default.getStatus(13) != 101) )
         {
            RcdFound8 = 1;
            A29FacturasCodigo = BC000715_A29FacturasCodigo[0];
            A30FacturasFecha = BC000715_A30FacturasFecha[0];
            A31FacturasTotal = BC000715_A31FacturasTotal[0];
            A19ClientesNombres = BC000715_A19ClientesNombres[0];
            A13EmpleadosNombres = BC000715_A13EmpleadosNombres[0];
            A18ClientesDocumento = BC000715_A18ClientesDocumento[0];
            A12EmpleadosCodigo = BC000715_A12EmpleadosCodigo[0];
         }
         /* Load Subordinate Levels */
      }

      protected void ScanKeyNext078( )
      {
         /* Scan next routine */
         pr_default.readNext(13);
         RcdFound8 = 0;
         ScanKeyLoad078( ) ;
      }

      protected void ScanKeyLoad078( )
      {
         sMode8 = Gx_mode;
         Gx_mode = "DSP";
         if ( (pr_default.getStatus(13) != 101) )
         {
            RcdFound8 = 1;
            A29FacturasCodigo = BC000715_A29FacturasCodigo[0];
            A30FacturasFecha = BC000715_A30FacturasFecha[0];
            A31FacturasTotal = BC000715_A31FacturasTotal[0];
            A19ClientesNombres = BC000715_A19ClientesNombres[0];
            A13EmpleadosNombres = BC000715_A13EmpleadosNombres[0];
            A18ClientesDocumento = BC000715_A18ClientesDocumento[0];
            A12EmpleadosCodigo = BC000715_A12EmpleadosCodigo[0];
         }
         Gx_mode = sMode8;
      }

      protected void ScanKeyEnd078( )
      {
         pr_default.close(13);
      }

      protected void AfterConfirm078( )
      {
         /* After Confirm Rules */
      }

      protected void BeforeInsert078( )
      {
         /* Before Insert Rules */
      }

      protected void BeforeUpdate078( )
      {
         /* Before Update Rules */
      }

      protected void BeforeDelete078( )
      {
         /* Before Delete Rules */
      }

      protected void BeforeComplete078( )
      {
         /* Before Complete Rules */
      }

      protected void BeforeValidate078( )
      {
         /* Before Validate Rules */
      }

      protected void DisableAttributes078( )
      {
      }

      protected void send_integrity_lvl_hashes078( )
      {
      }

      protected void AddRow078( )
      {
         VarsToRow8( bcFacturas) ;
      }

      protected void ReadRow078( )
      {
         RowToVars8( bcFacturas, 1) ;
      }

      protected void InitializeNonKey078( )
      {
         A30FacturasFecha = DateTime.MinValue;
         A31FacturasTotal = 0;
         A18ClientesDocumento = 0;
         A19ClientesNombres = "";
         A12EmpleadosCodigo = 0;
         A13EmpleadosNombres = "";
         Z30FacturasFecha = DateTime.MinValue;
         Z31FacturasTotal = 0;
         Z18ClientesDocumento = 0;
         Z12EmpleadosCodigo = 0;
      }

      protected void InitAll078( )
      {
         A29FacturasCodigo = 0;
         InitializeNonKey078( ) ;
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

      public void VarsToRow8( SdtFacturas obj8 )
      {
         obj8.gxTpr_Mode = Gx_mode;
         obj8.gxTpr_Facturasfecha = A30FacturasFecha;
         obj8.gxTpr_Facturastotal = A31FacturasTotal;
         obj8.gxTpr_Clientesdocumento = A18ClientesDocumento;
         obj8.gxTpr_Clientesnombres = A19ClientesNombres;
         obj8.gxTpr_Empleadoscodigo = A12EmpleadosCodigo;
         obj8.gxTpr_Empleadosnombres = A13EmpleadosNombres;
         obj8.gxTpr_Facturascodigo = A29FacturasCodigo;
         obj8.gxTpr_Facturascodigo_Z = Z29FacturasCodigo;
         obj8.gxTpr_Facturasfecha_Z = Z30FacturasFecha;
         obj8.gxTpr_Facturastotal_Z = Z31FacturasTotal;
         obj8.gxTpr_Clientesdocumento_Z = Z18ClientesDocumento;
         obj8.gxTpr_Clientesnombres_Z = Z19ClientesNombres;
         obj8.gxTpr_Empleadoscodigo_Z = Z12EmpleadosCodigo;
         obj8.gxTpr_Empleadosnombres_Z = Z13EmpleadosNombres;
         obj8.gxTpr_Mode = Gx_mode;
         return  ;
      }

      public void KeyVarsToRow8( SdtFacturas obj8 )
      {
         obj8.gxTpr_Facturascodigo = A29FacturasCodigo;
         return  ;
      }

      public void RowToVars8( SdtFacturas obj8 ,
                              int forceLoad )
      {
         Gx_mode = obj8.gxTpr_Mode;
         A30FacturasFecha = obj8.gxTpr_Facturasfecha;
         A31FacturasTotal = obj8.gxTpr_Facturastotal;
         A18ClientesDocumento = obj8.gxTpr_Clientesdocumento;
         A19ClientesNombres = obj8.gxTpr_Clientesnombres;
         A12EmpleadosCodigo = obj8.gxTpr_Empleadoscodigo;
         A13EmpleadosNombres = obj8.gxTpr_Empleadosnombres;
         A29FacturasCodigo = obj8.gxTpr_Facturascodigo;
         Z29FacturasCodigo = obj8.gxTpr_Facturascodigo_Z;
         Z30FacturasFecha = obj8.gxTpr_Facturasfecha_Z;
         Z31FacturasTotal = obj8.gxTpr_Facturastotal_Z;
         Z18ClientesDocumento = obj8.gxTpr_Clientesdocumento_Z;
         Z19ClientesNombres = obj8.gxTpr_Clientesnombres_Z;
         Z12EmpleadosCodigo = obj8.gxTpr_Empleadoscodigo_Z;
         Z13EmpleadosNombres = obj8.gxTpr_Empleadosnombres_Z;
         Gx_mode = obj8.gxTpr_Mode;
         return  ;
      }

      public void LoadKey( Object[] obj )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         A29FacturasCodigo = (int)getParm(obj,0);
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         InitializeNonKey078( ) ;
         ScanKeyStart078( ) ;
         if ( RcdFound8 == 0 )
         {
            Gx_mode = "INS";
         }
         else
         {
            Gx_mode = "UPD";
            Z29FacturasCodigo = A29FacturasCodigo;
         }
         ZM078( -3) ;
         OnLoadActions078( ) ;
         AddRow078( ) ;
         ScanKeyEnd078( ) ;
         if ( RcdFound8 == 0 )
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
         RowToVars8( bcFacturas, 0) ;
         ScanKeyStart078( ) ;
         if ( RcdFound8 == 0 )
         {
            Gx_mode = "INS";
         }
         else
         {
            Gx_mode = "UPD";
            Z29FacturasCodigo = A29FacturasCodigo;
         }
         ZM078( -3) ;
         OnLoadActions078( ) ;
         AddRow078( ) ;
         ScanKeyEnd078( ) ;
         if ( RcdFound8 == 0 )
         {
            GX_msglist.addItem(context.GetMessage( "GXM_keynfound", ""), "PrimaryKeyNotFound", 1, "");
            AnyError = 1;
         }
         context.GX_msglist = BackMsgLst;
      }

      protected void SaveImpl( )
      {
         GetKey078( ) ;
         if ( IsIns( ) )
         {
            /* Insert record */
            Insert078( ) ;
         }
         else
         {
            if ( RcdFound8 == 1 )
            {
               if ( A29FacturasCodigo != Z29FacturasCodigo )
               {
                  A29FacturasCodigo = Z29FacturasCodigo;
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
                  Update078( ) ;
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
                  if ( A29FacturasCodigo != Z29FacturasCodigo )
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
                        Insert078( ) ;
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
                        Insert078( ) ;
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
         RowToVars8( bcFacturas, 1) ;
         SaveImpl( ) ;
         VarsToRow8( bcFacturas) ;
         context.GX_msglist = BackMsgLst;
         return  ;
      }

      public bool Insert( )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         RowToVars8( bcFacturas, 1) ;
         Gx_mode = "INS";
         /* Insert record */
         Insert078( ) ;
         AfterTrn( ) ;
         VarsToRow8( bcFacturas) ;
         context.GX_msglist = BackMsgLst;
         return (AnyError==0) ;
      }

      protected void UpdateImpl( )
      {
         if ( IsUpd( ) )
         {
            SaveImpl( ) ;
            VarsToRow8( bcFacturas) ;
         }
         else
         {
            SdtFacturas auxBC = new SdtFacturas(context);
            IGxSilentTrn auxTrn = auxBC.getTransaction();
            auxBC.Load(A29FacturasCodigo);
            if ( auxTrn.Errors() == 0 )
            {
               auxBC.UpdateDirties(bcFacturas);
               auxBC.Save();
               bcFacturas.Copy((GxSilentTrnSdt)(auxBC));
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
         RowToVars8( bcFacturas, 1) ;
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
         RowToVars8( bcFacturas, 1) ;
         Gx_mode = "INS";
         /* Insert record */
         Insert078( ) ;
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
               VarsToRow8( bcFacturas) ;
            }
         }
         else
         {
            AfterTrn( ) ;
            VarsToRow8( bcFacturas) ;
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
         RowToVars8( bcFacturas, 0) ;
         GetKey078( ) ;
         if ( RcdFound8 == 1 )
         {
            if ( IsIns( ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_noupdate", ""), "DuplicatePrimaryKey", 1, "");
               AnyError = 1;
            }
            else if ( A29FacturasCodigo != Z29FacturasCodigo )
            {
               A29FacturasCodigo = Z29FacturasCodigo;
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
            if ( A29FacturasCodigo != Z29FacturasCodigo )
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
         pr_default.close(11);
         context.RollbackDataStores("facturas_bc",pr_default);
         VarsToRow8( bcFacturas) ;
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
         Gx_mode = bcFacturas.gxTpr_Mode;
         return Gx_mode ;
      }

      public void SetMode( string lMode )
      {
         Gx_mode = lMode;
         bcFacturas.gxTpr_Mode = Gx_mode;
         return  ;
      }

      public void SetSDT( GxSilentTrnSdt sdt ,
                          short sdtToBc )
      {
         if ( sdt != bcFacturas )
         {
            bcFacturas = (SdtFacturas)(sdt);
            if ( StringUtil.StrCmp(bcFacturas.gxTpr_Mode, "") == 0 )
            {
               bcFacturas.gxTpr_Mode = "INS";
            }
            if ( sdtToBc == 1 )
            {
               VarsToRow8( bcFacturas) ;
            }
            else
            {
               RowToVars8( bcFacturas, 1) ;
            }
         }
         else
         {
            if ( StringUtil.StrCmp(bcFacturas.gxTpr_Mode, "") == 0 )
            {
               bcFacturas.gxTpr_Mode = "INS";
            }
         }
         return  ;
      }

      public void ReloadFromSDT( )
      {
         RowToVars8( bcFacturas, 1) ;
         return  ;
      }

      public void ForceCommitOnExit( )
      {
         return  ;
      }

      public SdtFacturas Facturas_BC
      {
         get {
            return bcFacturas ;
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
         pr_default.close(11);
      }

      public override void initialize( )
      {
         BC00076_A29FacturasCodigo = new int[1] ;
         BC00076_A30FacturasFecha = new DateTime[] {DateTime.MinValue} ;
         BC00076_A31FacturasTotal = new decimal[1] ;
         BC00076_A19ClientesNombres = new string[] {""} ;
         BC00076_A13EmpleadosNombres = new string[] {""} ;
         BC00076_A18ClientesDocumento = new int[1] ;
         BC00076_A12EmpleadosCodigo = new int[1] ;
         A30FacturasFecha = DateTime.MinValue;
         A19ClientesNombres = "";
         A13EmpleadosNombres = "";
         gx_restcollection = new GXBCCollection<SdtFacturas>( context, "Facturas", "Farmacia");
         sMode8 = "";
         Gx_mode = "";
         endTrnMsgTxt = "";
         endTrnMsgCod = "";
         Z30FacturasFecha = DateTime.MinValue;
         Z19ClientesNombres = "";
         Z13EmpleadosNombres = "";
         BC00077_A29FacturasCodigo = new int[1] ;
         BC00077_A30FacturasFecha = new DateTime[] {DateTime.MinValue} ;
         BC00077_A31FacturasTotal = new decimal[1] ;
         BC00077_A19ClientesNombres = new string[] {""} ;
         BC00077_A13EmpleadosNombres = new string[] {""} ;
         BC00077_A18ClientesDocumento = new int[1] ;
         BC00077_A12EmpleadosCodigo = new int[1] ;
         BC00074_A19ClientesNombres = new string[] {""} ;
         BC00075_A13EmpleadosNombres = new string[] {""} ;
         BC00078_A29FacturasCodigo = new int[1] ;
         BC00073_A29FacturasCodigo = new int[1] ;
         BC00073_A30FacturasFecha = new DateTime[] {DateTime.MinValue} ;
         BC00073_A31FacturasTotal = new decimal[1] ;
         BC00073_A18ClientesDocumento = new int[1] ;
         BC00073_A12EmpleadosCodigo = new int[1] ;
         BC00072_A29FacturasCodigo = new int[1] ;
         BC00072_A30FacturasFecha = new DateTime[] {DateTime.MinValue} ;
         BC00072_A31FacturasTotal = new decimal[1] ;
         BC00072_A18ClientesDocumento = new int[1] ;
         BC00072_A12EmpleadosCodigo = new int[1] ;
         BC00079_A29FacturasCodigo = new int[1] ;
         BC000712_A19ClientesNombres = new string[] {""} ;
         BC000713_A13EmpleadosNombres = new string[] {""} ;
         BC000714_A32DetalleFacturaCodigo = new int[1] ;
         BC000715_A29FacturasCodigo = new int[1] ;
         BC000715_A30FacturasFecha = new DateTime[] {DateTime.MinValue} ;
         BC000715_A31FacturasTotal = new decimal[1] ;
         BC000715_A19ClientesNombres = new string[] {""} ;
         BC000715_A13EmpleadosNombres = new string[] {""} ;
         BC000715_A18ClientesDocumento = new int[1] ;
         BC000715_A12EmpleadosCodigo = new int[1] ;
         BackMsgLst = new msglist();
         LclMsgLst = new msglist();
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.facturas_bc__default(),
            new Object[][] {
                new Object[] {
               BC00072_A29FacturasCodigo, BC00072_A30FacturasFecha, BC00072_A31FacturasTotal, BC00072_A18ClientesDocumento, BC00072_A12EmpleadosCodigo
               }
               , new Object[] {
               BC00073_A29FacturasCodigo, BC00073_A30FacturasFecha, BC00073_A31FacturasTotal, BC00073_A18ClientesDocumento, BC00073_A12EmpleadosCodigo
               }
               , new Object[] {
               BC00074_A19ClientesNombres
               }
               , new Object[] {
               BC00075_A13EmpleadosNombres
               }
               , new Object[] {
               BC00076_A29FacturasCodigo, BC00076_A30FacturasFecha, BC00076_A31FacturasTotal, BC00076_A19ClientesNombres, BC00076_A13EmpleadosNombres, BC00076_A18ClientesDocumento, BC00076_A12EmpleadosCodigo
               }
               , new Object[] {
               BC00077_A29FacturasCodigo, BC00077_A30FacturasFecha, BC00077_A31FacturasTotal, BC00077_A19ClientesNombres, BC00077_A13EmpleadosNombres, BC00077_A18ClientesDocumento, BC00077_A12EmpleadosCodigo
               }
               , new Object[] {
               BC00078_A29FacturasCodigo
               }
               , new Object[] {
               BC00079_A29FacturasCodigo
               }
               , new Object[] {
               }
               , new Object[] {
               }
               , new Object[] {
               BC000712_A19ClientesNombres
               }
               , new Object[] {
               BC000713_A13EmpleadosNombres
               }
               , new Object[] {
               BC000714_A32DetalleFacturaCodigo
               }
               , new Object[] {
               BC000715_A29FacturasCodigo, BC000715_A30FacturasFecha, BC000715_A31FacturasTotal, BC000715_A19ClientesNombres, BC000715_A13EmpleadosNombres, BC000715_A18ClientesDocumento, BC000715_A12EmpleadosCodigo
               }
            }
         );
         INITTRN();
         /* Execute Start event if defined. */
         /* Execute user event: Start */
         E12072 ();
         standaloneNotModal( ) ;
      }

      private short AnyError ;
      private short RcdFound8 ;
      private int trnEnded ;
      private int Start ;
      private int Count ;
      private int GXPagingFrom8 ;
      private int GXPagingTo8 ;
      private int A29FacturasCodigo ;
      private int A18ClientesDocumento ;
      private int A12EmpleadosCodigo ;
      private int Z29FacturasCodigo ;
      private int Z18ClientesDocumento ;
      private int Z12EmpleadosCodigo ;
      private decimal A31FacturasTotal ;
      private decimal Z31FacturasTotal ;
      private string A19ClientesNombres ;
      private string A13EmpleadosNombres ;
      private string sMode8 ;
      private string Gx_mode ;
      private string endTrnMsgTxt ;
      private string endTrnMsgCod ;
      private string Z19ClientesNombres ;
      private string Z13EmpleadosNombres ;
      private DateTime A30FacturasFecha ;
      private DateTime Z30FacturasFecha ;
      private bool returnInSub ;
      private IGxDataStore dsDefault ;
      private SdtFacturas bcFacturas ;
      private IDataStoreProvider pr_default ;
      private int[] BC00076_A29FacturasCodigo ;
      private DateTime[] BC00076_A30FacturasFecha ;
      private decimal[] BC00076_A31FacturasTotal ;
      private string[] BC00076_A19ClientesNombres ;
      private string[] BC00076_A13EmpleadosNombres ;
      private int[] BC00076_A18ClientesDocumento ;
      private int[] BC00076_A12EmpleadosCodigo ;
      private SdtFacturas gx_sdt_item ;
      private GXBCCollection<SdtFacturas> gx_restcollection ;
      private int[] BC00077_A29FacturasCodigo ;
      private DateTime[] BC00077_A30FacturasFecha ;
      private decimal[] BC00077_A31FacturasTotal ;
      private string[] BC00077_A19ClientesNombres ;
      private string[] BC00077_A13EmpleadosNombres ;
      private int[] BC00077_A18ClientesDocumento ;
      private int[] BC00077_A12EmpleadosCodigo ;
      private string[] BC00074_A19ClientesNombres ;
      private string[] BC00075_A13EmpleadosNombres ;
      private int[] BC00078_A29FacturasCodigo ;
      private int[] BC00073_A29FacturasCodigo ;
      private DateTime[] BC00073_A30FacturasFecha ;
      private decimal[] BC00073_A31FacturasTotal ;
      private int[] BC00073_A18ClientesDocumento ;
      private int[] BC00073_A12EmpleadosCodigo ;
      private int[] BC00072_A29FacturasCodigo ;
      private DateTime[] BC00072_A30FacturasFecha ;
      private decimal[] BC00072_A31FacturasTotal ;
      private int[] BC00072_A18ClientesDocumento ;
      private int[] BC00072_A12EmpleadosCodigo ;
      private int[] BC00079_A29FacturasCodigo ;
      private string[] BC000712_A19ClientesNombres ;
      private string[] BC000713_A13EmpleadosNombres ;
      private int[] BC000714_A32DetalleFacturaCodigo ;
      private int[] BC000715_A29FacturasCodigo ;
      private DateTime[] BC000715_A30FacturasFecha ;
      private decimal[] BC000715_A31FacturasTotal ;
      private string[] BC000715_A19ClientesNombres ;
      private string[] BC000715_A13EmpleadosNombres ;
      private int[] BC000715_A18ClientesDocumento ;
      private int[] BC000715_A12EmpleadosCodigo ;
      private msglist BackMsgLst ;
      private msglist LclMsgLst ;
   }

   public class facturas_bc__default : DataStoreHelperBase, IDataStoreHelper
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
         ,new ForEachCursor(def[12])
         ,new ForEachCursor(def[13])
       };
    }

    private static CursorDef[] def;
    private void cursorDefinitions( )
    {
       if ( def == null )
       {
          Object[] prmBC00072;
          prmBC00072 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00073;
          prmBC00073 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00074;
          prmBC00074 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmBC00075;
          prmBC00075 = new Object[] {
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00076;
          prmBC00076 = new Object[] {
          new ParDef("@GXPagingFrom8",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo8",GXType.Int32,9,0)
          };
          Object[] prmBC00077;
          prmBC00077 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00078;
          prmBC00078 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00079;
          prmBC00079 = new Object[] {
          new ParDef("@FacturasFecha",GXType.Date,8,0) ,
          new ParDef("@FacturasTotal",GXType.Decimal,9,2) ,
          new ParDef("@ClientesDocumento",GXType.Int32,8,0) ,
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC000710;
          prmBC000710 = new Object[] {
          new ParDef("@FacturasFecha",GXType.Date,8,0) ,
          new ParDef("@FacturasTotal",GXType.Decimal,9,2) ,
          new ParDef("@ClientesDocumento",GXType.Int32,8,0) ,
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0) ,
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC000711;
          prmBC000711 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC000712;
          prmBC000712 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmBC000713;
          prmBC000713 = new Object[] {
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC000714;
          prmBC000714 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC000715;
          prmBC000715 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          def= new CursorDef[] {
              new CursorDef("BC00072", "SELECT [FacturasCodigo], [FacturasFecha], [FacturasTotal], [ClientesDocumento], [EmpleadosCodigo] FROM [Facturas] WITH (UPDLOCK) WHERE [FacturasCodigo] = @FacturasCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00072,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00073", "SELECT [FacturasCodigo], [FacturasFecha], [FacturasTotal], [ClientesDocumento], [EmpleadosCodigo] FROM [Facturas] WHERE [FacturasCodigo] = @FacturasCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00073,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00074", "SELECT [ClientesNombres] FROM [Clientes] WHERE [ClientesDocumento] = @ClientesDocumento ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00074,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00075", "SELECT [EmpleadosNombres] FROM [Empleados] WHERE [EmpleadosCodigo] = @EmpleadosCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00075,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00076", "SELECT TM1.[FacturasCodigo], TM1.[FacturasFecha], TM1.[FacturasTotal], T2.[ClientesNombres], T3.[EmpleadosNombres], TM1.[ClientesDocumento], TM1.[EmpleadosCodigo] FROM (([Facturas] TM1 INNER JOIN [Clientes] T2 ON T2.[ClientesDocumento] = TM1.[ClientesDocumento]) INNER JOIN [Empleados] T3 ON T3.[EmpleadosCodigo] = TM1.[EmpleadosCodigo]) ORDER BY TM1.[FacturasCodigo]  OFFSET @GXPagingFrom8 ROWS FETCH NEXT CAST((SELECT CASE WHEN @GXPagingTo8 > 0 THEN @GXPagingTo8 ELSE 1e9 END) AS INTEGER) ROWS ONLY",true, GxErrorMask.GX_NOMASK, false, this,prmBC00076,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00077", "SELECT TM1.[FacturasCodigo], TM1.[FacturasFecha], TM1.[FacturasTotal], T2.[ClientesNombres], T3.[EmpleadosNombres], TM1.[ClientesDocumento], TM1.[EmpleadosCodigo] FROM (([Facturas] TM1 INNER JOIN [Clientes] T2 ON T2.[ClientesDocumento] = TM1.[ClientesDocumento]) INNER JOIN [Empleados] T3 ON T3.[EmpleadosCodigo] = TM1.[EmpleadosCodigo]) WHERE TM1.[FacturasCodigo] = @FacturasCodigo ORDER BY TM1.[FacturasCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmBC00077,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00078", "SELECT [FacturasCodigo] FROM [Facturas] WHERE [FacturasCodigo] = @FacturasCodigo  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmBC00078,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00079", "INSERT INTO [Facturas]([FacturasFecha], [FacturasTotal], [ClientesDocumento], [EmpleadosCodigo]) VALUES(@FacturasFecha, @FacturasTotal, @ClientesDocumento, @EmpleadosCodigo); SELECT SCOPE_IDENTITY()",true, GxErrorMask.GX_NOMASK, false, this,prmBC00079,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("BC000710", "UPDATE [Facturas] SET [FacturasFecha]=@FacturasFecha, [FacturasTotal]=@FacturasTotal, [ClientesDocumento]=@ClientesDocumento, [EmpleadosCodigo]=@EmpleadosCodigo  WHERE [FacturasCodigo] = @FacturasCodigo", GxErrorMask.GX_NOMASK,prmBC000710)
             ,new CursorDef("BC000711", "DELETE FROM [Facturas]  WHERE [FacturasCodigo] = @FacturasCodigo", GxErrorMask.GX_NOMASK,prmBC000711)
             ,new CursorDef("BC000712", "SELECT [ClientesNombres] FROM [Clientes] WHERE [ClientesDocumento] = @ClientesDocumento ",true, GxErrorMask.GX_NOMASK, false, this,prmBC000712,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC000713", "SELECT [EmpleadosNombres] FROM [Empleados] WHERE [EmpleadosCodigo] = @EmpleadosCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC000713,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC000714", "SELECT TOP 1 [DetalleFacturaCodigo] FROM [DetalleFactura] WHERE [FacturasCodigo] = @FacturasCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC000714,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("BC000715", "SELECT TM1.[FacturasCodigo], TM1.[FacturasFecha], TM1.[FacturasTotal], T2.[ClientesNombres], T3.[EmpleadosNombres], TM1.[ClientesDocumento], TM1.[EmpleadosCodigo] FROM (([Facturas] TM1 INNER JOIN [Clientes] T2 ON T2.[ClientesDocumento] = TM1.[ClientesDocumento]) INNER JOIN [Empleados] T3 ON T3.[EmpleadosCodigo] = TM1.[EmpleadosCodigo]) WHERE TM1.[FacturasCodigo] = @FacturasCodigo ORDER BY TM1.[FacturasCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmBC000715,100, GxCacheFrequency.OFF ,true,false )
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
                ((DateTime[]) buf[1])[0] = rslt.getGXDate(2);
                ((decimal[]) buf[2])[0] = rslt.getDecimal(3);
                ((int[]) buf[3])[0] = rslt.getInt(4);
                ((int[]) buf[4])[0] = rslt.getInt(5);
                return;
             case 1 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((DateTime[]) buf[1])[0] = rslt.getGXDate(2);
                ((decimal[]) buf[2])[0] = rslt.getDecimal(3);
                ((int[]) buf[3])[0] = rslt.getInt(4);
                ((int[]) buf[4])[0] = rslt.getInt(5);
                return;
             case 2 :
                ((string[]) buf[0])[0] = rslt.getString(1, 30);
                return;
             case 3 :
                ((string[]) buf[0])[0] = rslt.getString(1, 30);
                return;
             case 4 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((DateTime[]) buf[1])[0] = rslt.getGXDate(2);
                ((decimal[]) buf[2])[0] = rslt.getDecimal(3);
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((string[]) buf[4])[0] = rslt.getString(5, 30);
                ((int[]) buf[5])[0] = rslt.getInt(6);
                ((int[]) buf[6])[0] = rslt.getInt(7);
                return;
             case 5 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((DateTime[]) buf[1])[0] = rslt.getGXDate(2);
                ((decimal[]) buf[2])[0] = rslt.getDecimal(3);
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((string[]) buf[4])[0] = rslt.getString(5, 30);
                ((int[]) buf[5])[0] = rslt.getInt(6);
                ((int[]) buf[6])[0] = rslt.getInt(7);
                return;
             case 6 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 7 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 10 :
                ((string[]) buf[0])[0] = rslt.getString(1, 30);
                return;
             case 11 :
                ((string[]) buf[0])[0] = rslt.getString(1, 30);
                return;
             case 12 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 13 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((DateTime[]) buf[1])[0] = rslt.getGXDate(2);
                ((decimal[]) buf[2])[0] = rslt.getDecimal(3);
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((string[]) buf[4])[0] = rslt.getString(5, 30);
                ((int[]) buf[5])[0] = rslt.getInt(6);
                ((int[]) buf[6])[0] = rslt.getInt(7);
                return;
       }
    }

 }

}
