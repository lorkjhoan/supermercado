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
   public class clientes_bc : GxSilentTrn, IGxSilentTrn
   {
      public clientes_bc( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("Farmacia", true);
      }

      public clientes_bc( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      protected void INITTRN( )
      {
      }

      public GXBCCollection<SdtClientes> GetAll( int Start ,
                                                 int Count )
      {
         GXPagingFrom6 = Start;
         GXPagingTo6 = Count;
         /* Using cursor BC00034 */
         pr_default.execute(2, new Object[] {GXPagingFrom6, GXPagingTo6});
         RcdFound6 = 0;
         if ( (pr_default.getStatus(2) != 101) )
         {
            RcdFound6 = 1;
            A18ClientesDocumento = BC00034_A18ClientesDocumento[0];
            A19ClientesNombres = BC00034_A19ClientesNombres[0];
            A20ClientesApellidos = BC00034_A20ClientesApellidos[0];
            A21ClientesCorreo = BC00034_A21ClientesCorreo[0];
            A22ClientesTelefono = BC00034_A22ClientesTelefono[0];
         }
         bcClientes = new SdtClientes(context);
         gx_restcollection.Clear();
         while ( RcdFound6 != 0 )
         {
            OnLoadActions036( ) ;
            AddRow036( ) ;
            gx_sdt_item = (SdtClientes)(bcClientes.Clone());
            gx_restcollection.Add(gx_sdt_item, 0);
            pr_default.readNext(2);
            RcdFound6 = 0;
            sMode6 = Gx_mode;
            Gx_mode = "DSP";
            if ( (pr_default.getStatus(2) != 101) )
            {
               RcdFound6 = 1;
               A18ClientesDocumento = BC00034_A18ClientesDocumento[0];
               A19ClientesNombres = BC00034_A19ClientesNombres[0];
               A20ClientesApellidos = BC00034_A20ClientesApellidos[0];
               A21ClientesCorreo = BC00034_A21ClientesCorreo[0];
               A22ClientesTelefono = BC00034_A22ClientesTelefono[0];
            }
            Gx_mode = sMode6;
         }
         pr_default.close(2);
         /* Load Subordinate Levels */
         return gx_restcollection ;
      }

      protected void SETSEUDOVARS( )
      {
         ZM036( 0) ;
      }

      public void GetInsDefault( )
      {
         ReadRow036( ) ;
         standaloneNotModal( ) ;
         InitializeNonKey036( ) ;
         standaloneModal( ) ;
         AddRow036( ) ;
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
            E11032 ();
            trnEnded = 0;
            standaloneNotModal( ) ;
            standaloneModal( ) ;
            if ( IsIns( )  )
            {
               Z18ClientesDocumento = A18ClientesDocumento;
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

      protected void CONFIRM_030( )
      {
         BeforeValidate036( ) ;
         if ( AnyError == 0 )
         {
            if ( IsDlt( ) )
            {
               OnDeleteControls036( ) ;
            }
            else
            {
               CheckExtendedTable036( ) ;
               if ( AnyError == 0 )
               {
               }
               CloseExtendedTableCursors036( ) ;
            }
         }
         if ( AnyError == 0 )
         {
         }
      }

      protected void E12032( )
      {
         /* Start Routine */
         returnInSub = false;
      }

      protected void E11032( )
      {
         /* After Trn Routine */
         returnInSub = false;
      }

      protected void ZM036( short GX_JID )
      {
         if ( ( GX_JID == 3 ) || ( GX_JID == 0 ) )
         {
            Z19ClientesNombres = A19ClientesNombres;
            Z20ClientesApellidos = A20ClientesApellidos;
            Z21ClientesCorreo = A21ClientesCorreo;
            Z22ClientesTelefono = A22ClientesTelefono;
         }
         if ( GX_JID == -3 )
         {
            Z18ClientesDocumento = A18ClientesDocumento;
            Z19ClientesNombres = A19ClientesNombres;
            Z20ClientesApellidos = A20ClientesApellidos;
            Z21ClientesCorreo = A21ClientesCorreo;
            Z22ClientesTelefono = A22ClientesTelefono;
         }
      }

      protected void standaloneNotModal( )
      {
      }

      protected void standaloneModal( )
      {
      }

      protected void Load036( )
      {
         /* Using cursor BC00035 */
         pr_default.execute(3, new Object[] {A18ClientesDocumento});
         if ( (pr_default.getStatus(3) != 101) )
         {
            RcdFound6 = 1;
            A19ClientesNombres = BC00035_A19ClientesNombres[0];
            A20ClientesApellidos = BC00035_A20ClientesApellidos[0];
            A21ClientesCorreo = BC00035_A21ClientesCorreo[0];
            A22ClientesTelefono = BC00035_A22ClientesTelefono[0];
            ZM036( -3) ;
         }
         pr_default.close(3);
         OnLoadActions036( ) ;
      }

      protected void OnLoadActions036( )
      {
      }

      protected void CheckExtendedTable036( )
      {
         standaloneModal( ) ;
         if ( (0==A18ClientesDocumento) )
         {
            GX_msglist.addItem("El documento no puede estar vacio", 1, "");
            AnyError = 1;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( A19ClientesNombres)) )
         {
            GX_msglist.addItem("El nombre no puede estar vacio", 1, "");
            AnyError = 1;
         }
      }

      protected void CloseExtendedTableCursors036( )
      {
      }

      protected void enableDisable( )
      {
      }

      protected void GetKey036( )
      {
         /* Using cursor BC00036 */
         pr_default.execute(4, new Object[] {A18ClientesDocumento});
         if ( (pr_default.getStatus(4) != 101) )
         {
            RcdFound6 = 1;
         }
         else
         {
            RcdFound6 = 0;
         }
         pr_default.close(4);
      }

      protected void getByPrimaryKey( )
      {
         /* Using cursor BC00033 */
         pr_default.execute(1, new Object[] {A18ClientesDocumento});
         if ( (pr_default.getStatus(1) != 101) )
         {
            ZM036( 3) ;
            RcdFound6 = 1;
            A18ClientesDocumento = BC00033_A18ClientesDocumento[0];
            A19ClientesNombres = BC00033_A19ClientesNombres[0];
            A20ClientesApellidos = BC00033_A20ClientesApellidos[0];
            A21ClientesCorreo = BC00033_A21ClientesCorreo[0];
            A22ClientesTelefono = BC00033_A22ClientesTelefono[0];
            Z18ClientesDocumento = A18ClientesDocumento;
            sMode6 = Gx_mode;
            Gx_mode = "DSP";
            standaloneModal( ) ;
            Load036( ) ;
            if ( AnyError == 1 )
            {
               RcdFound6 = 0;
               InitializeNonKey036( ) ;
            }
            Gx_mode = sMode6;
         }
         else
         {
            RcdFound6 = 0;
            InitializeNonKey036( ) ;
            sMode6 = Gx_mode;
            Gx_mode = "DSP";
            standaloneModal( ) ;
            Gx_mode = sMode6;
         }
         pr_default.close(1);
      }

      protected void getEqualNoModal( )
      {
         GetKey036( ) ;
         if ( RcdFound6 == 0 )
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
         CONFIRM_030( ) ;
      }

      protected void update_Check( )
      {
         insert_Check( ) ;
      }

      protected void delete_Check( )
      {
         insert_Check( ) ;
      }

      protected void CheckOptimisticConcurrency036( )
      {
         if ( ! IsIns( ) )
         {
            /* Using cursor BC00032 */
            pr_default.execute(0, new Object[] {A18ClientesDocumento});
            if ( (pr_default.getStatus(0) == 103) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"Clientes"}), "RecordIsLocked", 1, "");
               AnyError = 1;
               return  ;
            }
            if ( (pr_default.getStatus(0) == 101) || ( StringUtil.StrCmp(Z19ClientesNombres, BC00032_A19ClientesNombres[0]) != 0 ) || ( StringUtil.StrCmp(Z20ClientesApellidos, BC00032_A20ClientesApellidos[0]) != 0 ) || ( StringUtil.StrCmp(Z21ClientesCorreo, BC00032_A21ClientesCorreo[0]) != 0 ) || ( StringUtil.StrCmp(Z22ClientesTelefono, BC00032_A22ClientesTelefono[0]) != 0 ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_waschg", new   object[]  {"Clientes"}), "RecordWasChanged", 1, "");
               AnyError = 1;
               return  ;
            }
         }
      }

      protected void Insert036( )
      {
         BeforeValidate036( ) ;
         if ( AnyError == 0 )
         {
            CheckExtendedTable036( ) ;
         }
         if ( AnyError == 0 )
         {
            ZM036( 0) ;
            CheckOptimisticConcurrency036( ) ;
            if ( AnyError == 0 )
            {
               AfterConfirm036( ) ;
               if ( AnyError == 0 )
               {
                  BeforeInsert036( ) ;
                  if ( AnyError == 0 )
                  {
                     /* Using cursor BC00037 */
                     pr_default.execute(5, new Object[] {A18ClientesDocumento, A19ClientesNombres, A20ClientesApellidos, A21ClientesCorreo, A22ClientesTelefono});
                     pr_default.close(5);
                     pr_default.SmartCacheProvider.SetUpdated("Clientes");
                     if ( (pr_default.getStatus(5) == 1) )
                     {
                        GX_msglist.addItem(context.GetMessage( "GXM_noupdate", ""), "DuplicatePrimaryKey", 1, "");
                        AnyError = 1;
                     }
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
               Load036( ) ;
            }
            EndLevel036( ) ;
         }
         CloseExtendedTableCursors036( ) ;
      }

      protected void Update036( )
      {
         BeforeValidate036( ) ;
         if ( AnyError == 0 )
         {
            CheckExtendedTable036( ) ;
         }
         if ( AnyError == 0 )
         {
            CheckOptimisticConcurrency036( ) ;
            if ( AnyError == 0 )
            {
               AfterConfirm036( ) ;
               if ( AnyError == 0 )
               {
                  BeforeUpdate036( ) ;
                  if ( AnyError == 0 )
                  {
                     /* Using cursor BC00038 */
                     pr_default.execute(6, new Object[] {A19ClientesNombres, A20ClientesApellidos, A21ClientesCorreo, A22ClientesTelefono, A18ClientesDocumento});
                     pr_default.close(6);
                     pr_default.SmartCacheProvider.SetUpdated("Clientes");
                     if ( (pr_default.getStatus(6) == 103) )
                     {
                        GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"Clientes"}), "RecordIsLocked", 1, "");
                        AnyError = 1;
                     }
                     DeferredUpdate036( ) ;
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
            EndLevel036( ) ;
         }
         CloseExtendedTableCursors036( ) ;
      }

      protected void DeferredUpdate036( )
      {
      }

      protected void delete( )
      {
         Gx_mode = "DLT";
         BeforeValidate036( ) ;
         if ( AnyError == 0 )
         {
            CheckOptimisticConcurrency036( ) ;
         }
         if ( AnyError == 0 )
         {
            OnDeleteControls036( ) ;
            AfterConfirm036( ) ;
            if ( AnyError == 0 )
            {
               BeforeDelete036( ) ;
               if ( AnyError == 0 )
               {
                  /* No cascading delete specified. */
                  /* Using cursor BC00039 */
                  pr_default.execute(7, new Object[] {A18ClientesDocumento});
                  pr_default.close(7);
                  pr_default.SmartCacheProvider.SetUpdated("Clientes");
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
         sMode6 = Gx_mode;
         Gx_mode = "DLT";
         EndLevel036( ) ;
         Gx_mode = sMode6;
      }

      protected void OnDeleteControls036( )
      {
         standaloneModal( ) ;
         /* No delete mode formulas found. */
         if ( AnyError == 0 )
         {
            /* Using cursor BC000310 */
            pr_default.execute(8, new Object[] {A18ClientesDocumento});
            if ( (pr_default.getStatus(8) != 101) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_del", new   object[]  {"Facturas"}), "CannotDeleteReferencedRecord", 1, "");
               AnyError = 1;
            }
            pr_default.close(8);
         }
      }

      protected void EndLevel036( )
      {
         if ( ! IsIns( ) )
         {
            pr_default.close(0);
         }
         if ( AnyError == 0 )
         {
            BeforeComplete036( ) ;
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

      public void ScanKeyStart036( )
      {
         /* Scan By routine */
         /* Using cursor BC000311 */
         pr_default.execute(9, new Object[] {A18ClientesDocumento});
         RcdFound6 = 0;
         if ( (pr_default.getStatus(9) != 101) )
         {
            RcdFound6 = 1;
            A18ClientesDocumento = BC000311_A18ClientesDocumento[0];
            A19ClientesNombres = BC000311_A19ClientesNombres[0];
            A20ClientesApellidos = BC000311_A20ClientesApellidos[0];
            A21ClientesCorreo = BC000311_A21ClientesCorreo[0];
            A22ClientesTelefono = BC000311_A22ClientesTelefono[0];
         }
         /* Load Subordinate Levels */
      }

      protected void ScanKeyNext036( )
      {
         /* Scan next routine */
         pr_default.readNext(9);
         RcdFound6 = 0;
         ScanKeyLoad036( ) ;
      }

      protected void ScanKeyLoad036( )
      {
         sMode6 = Gx_mode;
         Gx_mode = "DSP";
         if ( (pr_default.getStatus(9) != 101) )
         {
            RcdFound6 = 1;
            A18ClientesDocumento = BC000311_A18ClientesDocumento[0];
            A19ClientesNombres = BC000311_A19ClientesNombres[0];
            A20ClientesApellidos = BC000311_A20ClientesApellidos[0];
            A21ClientesCorreo = BC000311_A21ClientesCorreo[0];
            A22ClientesTelefono = BC000311_A22ClientesTelefono[0];
         }
         Gx_mode = sMode6;
      }

      protected void ScanKeyEnd036( )
      {
         pr_default.close(9);
      }

      protected void AfterConfirm036( )
      {
         /* After Confirm Rules */
      }

      protected void BeforeInsert036( )
      {
         /* Before Insert Rules */
      }

      protected void BeforeUpdate036( )
      {
         /* Before Update Rules */
      }

      protected void BeforeDelete036( )
      {
         /* Before Delete Rules */
      }

      protected void BeforeComplete036( )
      {
         /* Before Complete Rules */
      }

      protected void BeforeValidate036( )
      {
         /* Before Validate Rules */
      }

      protected void DisableAttributes036( )
      {
      }

      protected void send_integrity_lvl_hashes036( )
      {
      }

      protected void AddRow036( )
      {
         VarsToRow6( bcClientes) ;
      }

      protected void ReadRow036( )
      {
         RowToVars6( bcClientes, 1) ;
      }

      protected void InitializeNonKey036( )
      {
         A19ClientesNombres = "";
         A20ClientesApellidos = "";
         A21ClientesCorreo = "";
         A22ClientesTelefono = "";
         Z19ClientesNombres = "";
         Z20ClientesApellidos = "";
         Z21ClientesCorreo = "";
         Z22ClientesTelefono = "";
      }

      protected void InitAll036( )
      {
         A18ClientesDocumento = 0;
         InitializeNonKey036( ) ;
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

      public void VarsToRow6( SdtClientes obj6 )
      {
         obj6.gxTpr_Mode = Gx_mode;
         obj6.gxTpr_Clientesnombres = A19ClientesNombres;
         obj6.gxTpr_Clientesapellidos = A20ClientesApellidos;
         obj6.gxTpr_Clientescorreo = A21ClientesCorreo;
         obj6.gxTpr_Clientestelefono = A22ClientesTelefono;
         obj6.gxTpr_Clientesdocumento = A18ClientesDocumento;
         obj6.gxTpr_Clientesdocumento_Z = Z18ClientesDocumento;
         obj6.gxTpr_Clientesnombres_Z = Z19ClientesNombres;
         obj6.gxTpr_Clientesapellidos_Z = Z20ClientesApellidos;
         obj6.gxTpr_Clientescorreo_Z = Z21ClientesCorreo;
         obj6.gxTpr_Clientestelefono_Z = Z22ClientesTelefono;
         obj6.gxTpr_Mode = Gx_mode;
         return  ;
      }

      public void KeyVarsToRow6( SdtClientes obj6 )
      {
         obj6.gxTpr_Clientesdocumento = A18ClientesDocumento;
         return  ;
      }

      public void RowToVars6( SdtClientes obj6 ,
                              int forceLoad )
      {
         Gx_mode = obj6.gxTpr_Mode;
         A19ClientesNombres = obj6.gxTpr_Clientesnombres;
         A20ClientesApellidos = obj6.gxTpr_Clientesapellidos;
         A21ClientesCorreo = obj6.gxTpr_Clientescorreo;
         A22ClientesTelefono = obj6.gxTpr_Clientestelefono;
         A18ClientesDocumento = obj6.gxTpr_Clientesdocumento;
         Z18ClientesDocumento = obj6.gxTpr_Clientesdocumento_Z;
         Z19ClientesNombres = obj6.gxTpr_Clientesnombres_Z;
         Z20ClientesApellidos = obj6.gxTpr_Clientesapellidos_Z;
         Z21ClientesCorreo = obj6.gxTpr_Clientescorreo_Z;
         Z22ClientesTelefono = obj6.gxTpr_Clientestelefono_Z;
         Gx_mode = obj6.gxTpr_Mode;
         return  ;
      }

      public void LoadKey( Object[] obj )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         A18ClientesDocumento = (int)getParm(obj,0);
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         InitializeNonKey036( ) ;
         ScanKeyStart036( ) ;
         if ( RcdFound6 == 0 )
         {
            Gx_mode = "INS";
         }
         else
         {
            Gx_mode = "UPD";
            Z18ClientesDocumento = A18ClientesDocumento;
         }
         ZM036( -3) ;
         OnLoadActions036( ) ;
         AddRow036( ) ;
         ScanKeyEnd036( ) ;
         if ( RcdFound6 == 0 )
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
         RowToVars6( bcClientes, 0) ;
         ScanKeyStart036( ) ;
         if ( RcdFound6 == 0 )
         {
            Gx_mode = "INS";
         }
         else
         {
            Gx_mode = "UPD";
            Z18ClientesDocumento = A18ClientesDocumento;
         }
         ZM036( -3) ;
         OnLoadActions036( ) ;
         AddRow036( ) ;
         ScanKeyEnd036( ) ;
         if ( RcdFound6 == 0 )
         {
            GX_msglist.addItem(context.GetMessage( "GXM_keynfound", ""), "PrimaryKeyNotFound", 1, "");
            AnyError = 1;
         }
         context.GX_msglist = BackMsgLst;
      }

      protected void SaveImpl( )
      {
         GetKey036( ) ;
         if ( IsIns( ) )
         {
            /* Insert record */
            Insert036( ) ;
         }
         else
         {
            if ( RcdFound6 == 1 )
            {
               if ( A18ClientesDocumento != Z18ClientesDocumento )
               {
                  A18ClientesDocumento = Z18ClientesDocumento;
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
                  Update036( ) ;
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
                  if ( A18ClientesDocumento != Z18ClientesDocumento )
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
                        Insert036( ) ;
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
                        Insert036( ) ;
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
         RowToVars6( bcClientes, 1) ;
         SaveImpl( ) ;
         VarsToRow6( bcClientes) ;
         context.GX_msglist = BackMsgLst;
         return  ;
      }

      public bool Insert( )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         RowToVars6( bcClientes, 1) ;
         Gx_mode = "INS";
         /* Insert record */
         Insert036( ) ;
         AfterTrn( ) ;
         VarsToRow6( bcClientes) ;
         context.GX_msglist = BackMsgLst;
         return (AnyError==0) ;
      }

      protected void UpdateImpl( )
      {
         if ( IsUpd( ) )
         {
            SaveImpl( ) ;
            VarsToRow6( bcClientes) ;
         }
         else
         {
            SdtClientes auxBC = new SdtClientes(context);
            IGxSilentTrn auxTrn = auxBC.getTransaction();
            auxBC.Load(A18ClientesDocumento);
            if ( auxTrn.Errors() == 0 )
            {
               auxBC.UpdateDirties(bcClientes);
               auxBC.Save();
               bcClientes.Copy((GxSilentTrnSdt)(auxBC));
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
         RowToVars6( bcClientes, 1) ;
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
         RowToVars6( bcClientes, 1) ;
         Gx_mode = "INS";
         /* Insert record */
         Insert036( ) ;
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
               VarsToRow6( bcClientes) ;
            }
         }
         else
         {
            AfterTrn( ) ;
            VarsToRow6( bcClientes) ;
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
         RowToVars6( bcClientes, 0) ;
         GetKey036( ) ;
         if ( RcdFound6 == 1 )
         {
            if ( IsIns( ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_noupdate", ""), "DuplicatePrimaryKey", 1, "");
               AnyError = 1;
            }
            else if ( A18ClientesDocumento != Z18ClientesDocumento )
            {
               A18ClientesDocumento = Z18ClientesDocumento;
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
            if ( A18ClientesDocumento != Z18ClientesDocumento )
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
         context.RollbackDataStores("clientes_bc",pr_default);
         VarsToRow6( bcClientes) ;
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
         Gx_mode = bcClientes.gxTpr_Mode;
         return Gx_mode ;
      }

      public void SetMode( string lMode )
      {
         Gx_mode = lMode;
         bcClientes.gxTpr_Mode = Gx_mode;
         return  ;
      }

      public void SetSDT( GxSilentTrnSdt sdt ,
                          short sdtToBc )
      {
         if ( sdt != bcClientes )
         {
            bcClientes = (SdtClientes)(sdt);
            if ( StringUtil.StrCmp(bcClientes.gxTpr_Mode, "") == 0 )
            {
               bcClientes.gxTpr_Mode = "INS";
            }
            if ( sdtToBc == 1 )
            {
               VarsToRow6( bcClientes) ;
            }
            else
            {
               RowToVars6( bcClientes, 1) ;
            }
         }
         else
         {
            if ( StringUtil.StrCmp(bcClientes.gxTpr_Mode, "") == 0 )
            {
               bcClientes.gxTpr_Mode = "INS";
            }
         }
         return  ;
      }

      public void ReloadFromSDT( )
      {
         RowToVars6( bcClientes, 1) ;
         return  ;
      }

      public void ForceCommitOnExit( )
      {
         return  ;
      }

      public SdtClientes Clientes_BC
      {
         get {
            return bcClientes ;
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
      }

      public override void initialize( )
      {
         BC00034_A18ClientesDocumento = new int[1] ;
         BC00034_A19ClientesNombres = new string[] {""} ;
         BC00034_A20ClientesApellidos = new string[] {""} ;
         BC00034_A21ClientesCorreo = new string[] {""} ;
         BC00034_A22ClientesTelefono = new string[] {""} ;
         A19ClientesNombres = "";
         A20ClientesApellidos = "";
         A21ClientesCorreo = "";
         A22ClientesTelefono = "";
         gx_restcollection = new GXBCCollection<SdtClientes>( context, "Clientes", "Farmacia");
         sMode6 = "";
         Gx_mode = "";
         endTrnMsgTxt = "";
         endTrnMsgCod = "";
         Z19ClientesNombres = "";
         Z20ClientesApellidos = "";
         Z21ClientesCorreo = "";
         Z22ClientesTelefono = "";
         BC00035_A18ClientesDocumento = new int[1] ;
         BC00035_A19ClientesNombres = new string[] {""} ;
         BC00035_A20ClientesApellidos = new string[] {""} ;
         BC00035_A21ClientesCorreo = new string[] {""} ;
         BC00035_A22ClientesTelefono = new string[] {""} ;
         BC00036_A18ClientesDocumento = new int[1] ;
         BC00033_A18ClientesDocumento = new int[1] ;
         BC00033_A19ClientesNombres = new string[] {""} ;
         BC00033_A20ClientesApellidos = new string[] {""} ;
         BC00033_A21ClientesCorreo = new string[] {""} ;
         BC00033_A22ClientesTelefono = new string[] {""} ;
         BC00032_A18ClientesDocumento = new int[1] ;
         BC00032_A19ClientesNombres = new string[] {""} ;
         BC00032_A20ClientesApellidos = new string[] {""} ;
         BC00032_A21ClientesCorreo = new string[] {""} ;
         BC00032_A22ClientesTelefono = new string[] {""} ;
         BC000310_A29FacturasCodigo = new int[1] ;
         BC000311_A18ClientesDocumento = new int[1] ;
         BC000311_A19ClientesNombres = new string[] {""} ;
         BC000311_A20ClientesApellidos = new string[] {""} ;
         BC000311_A21ClientesCorreo = new string[] {""} ;
         BC000311_A22ClientesTelefono = new string[] {""} ;
         BackMsgLst = new msglist();
         LclMsgLst = new msglist();
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.clientes_bc__default(),
            new Object[][] {
                new Object[] {
               BC00032_A18ClientesDocumento, BC00032_A19ClientesNombres, BC00032_A20ClientesApellidos, BC00032_A21ClientesCorreo, BC00032_A22ClientesTelefono
               }
               , new Object[] {
               BC00033_A18ClientesDocumento, BC00033_A19ClientesNombres, BC00033_A20ClientesApellidos, BC00033_A21ClientesCorreo, BC00033_A22ClientesTelefono
               }
               , new Object[] {
               BC00034_A18ClientesDocumento, BC00034_A19ClientesNombres, BC00034_A20ClientesApellidos, BC00034_A21ClientesCorreo, BC00034_A22ClientesTelefono
               }
               , new Object[] {
               BC00035_A18ClientesDocumento, BC00035_A19ClientesNombres, BC00035_A20ClientesApellidos, BC00035_A21ClientesCorreo, BC00035_A22ClientesTelefono
               }
               , new Object[] {
               BC00036_A18ClientesDocumento
               }
               , new Object[] {
               }
               , new Object[] {
               }
               , new Object[] {
               }
               , new Object[] {
               BC000310_A29FacturasCodigo
               }
               , new Object[] {
               BC000311_A18ClientesDocumento, BC000311_A19ClientesNombres, BC000311_A20ClientesApellidos, BC000311_A21ClientesCorreo, BC000311_A22ClientesTelefono
               }
            }
         );
         INITTRN();
         /* Execute Start event if defined. */
         /* Execute user event: Start */
         E12032 ();
         standaloneNotModal( ) ;
      }

      private short AnyError ;
      private short RcdFound6 ;
      private int trnEnded ;
      private int Start ;
      private int Count ;
      private int GXPagingFrom6 ;
      private int GXPagingTo6 ;
      private int A18ClientesDocumento ;
      private int Z18ClientesDocumento ;
      private string A19ClientesNombres ;
      private string A20ClientesApellidos ;
      private string A21ClientesCorreo ;
      private string A22ClientesTelefono ;
      private string sMode6 ;
      private string Gx_mode ;
      private string endTrnMsgTxt ;
      private string endTrnMsgCod ;
      private string Z19ClientesNombres ;
      private string Z20ClientesApellidos ;
      private string Z21ClientesCorreo ;
      private string Z22ClientesTelefono ;
      private bool returnInSub ;
      private IGxDataStore dsDefault ;
      private SdtClientes bcClientes ;
      private IDataStoreProvider pr_default ;
      private int[] BC00034_A18ClientesDocumento ;
      private string[] BC00034_A19ClientesNombres ;
      private string[] BC00034_A20ClientesApellidos ;
      private string[] BC00034_A21ClientesCorreo ;
      private string[] BC00034_A22ClientesTelefono ;
      private SdtClientes gx_sdt_item ;
      private GXBCCollection<SdtClientes> gx_restcollection ;
      private int[] BC00035_A18ClientesDocumento ;
      private string[] BC00035_A19ClientesNombres ;
      private string[] BC00035_A20ClientesApellidos ;
      private string[] BC00035_A21ClientesCorreo ;
      private string[] BC00035_A22ClientesTelefono ;
      private int[] BC00036_A18ClientesDocumento ;
      private int[] BC00033_A18ClientesDocumento ;
      private string[] BC00033_A19ClientesNombres ;
      private string[] BC00033_A20ClientesApellidos ;
      private string[] BC00033_A21ClientesCorreo ;
      private string[] BC00033_A22ClientesTelefono ;
      private int[] BC00032_A18ClientesDocumento ;
      private string[] BC00032_A19ClientesNombres ;
      private string[] BC00032_A20ClientesApellidos ;
      private string[] BC00032_A21ClientesCorreo ;
      private string[] BC00032_A22ClientesTelefono ;
      private int[] BC000310_A29FacturasCodigo ;
      private int[] BC000311_A18ClientesDocumento ;
      private string[] BC000311_A19ClientesNombres ;
      private string[] BC000311_A20ClientesApellidos ;
      private string[] BC000311_A21ClientesCorreo ;
      private string[] BC000311_A22ClientesTelefono ;
      private msglist BackMsgLst ;
      private msglist LclMsgLst ;
   }

   public class clientes_bc__default : DataStoreHelperBase, IDataStoreHelper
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
         ,new UpdateCursor(def[5])
         ,new UpdateCursor(def[6])
         ,new UpdateCursor(def[7])
         ,new ForEachCursor(def[8])
         ,new ForEachCursor(def[9])
       };
    }

    private static CursorDef[] def;
    private void cursorDefinitions( )
    {
       if ( def == null )
       {
          Object[] prmBC00032;
          prmBC00032 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmBC00033;
          prmBC00033 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmBC00034;
          prmBC00034 = new Object[] {
          new ParDef("@GXPagingFrom6",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo6",GXType.Int32,9,0)
          };
          Object[] prmBC00035;
          prmBC00035 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmBC00036;
          prmBC00036 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmBC00037;
          prmBC00037 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0) ,
          new ParDef("@ClientesNombres",GXType.NChar,30,0) ,
          new ParDef("@ClientesApellidos",GXType.NChar,30,0) ,
          new ParDef("@ClientesCorreo",GXType.NChar,30,0) ,
          new ParDef("@ClientesTelefono",GXType.NChar,30,0)
          };
          Object[] prmBC00038;
          prmBC00038 = new Object[] {
          new ParDef("@ClientesNombres",GXType.NChar,30,0) ,
          new ParDef("@ClientesApellidos",GXType.NChar,30,0) ,
          new ParDef("@ClientesCorreo",GXType.NChar,30,0) ,
          new ParDef("@ClientesTelefono",GXType.NChar,30,0) ,
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmBC00039;
          prmBC00039 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmBC000310;
          prmBC000310 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmBC000311;
          prmBC000311 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          def= new CursorDef[] {
              new CursorDef("BC00032", "SELECT [ClientesDocumento], [ClientesNombres], [ClientesApellidos], [ClientesCorreo], [ClientesTelefono] FROM [Clientes] WITH (UPDLOCK) WHERE [ClientesDocumento] = @ClientesDocumento ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00032,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00033", "SELECT [ClientesDocumento], [ClientesNombres], [ClientesApellidos], [ClientesCorreo], [ClientesTelefono] FROM [Clientes] WHERE [ClientesDocumento] = @ClientesDocumento ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00033,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00034", "SELECT TM1.[ClientesDocumento], TM1.[ClientesNombres], TM1.[ClientesApellidos], TM1.[ClientesCorreo], TM1.[ClientesTelefono] FROM [Clientes] TM1 ORDER BY TM1.[ClientesDocumento]  OFFSET @GXPagingFrom6 ROWS FETCH NEXT CAST((SELECT CASE WHEN @GXPagingTo6 > 0 THEN @GXPagingTo6 ELSE 1e9 END) AS INTEGER) ROWS ONLY",true, GxErrorMask.GX_NOMASK, false, this,prmBC00034,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00035", "SELECT TM1.[ClientesDocumento], TM1.[ClientesNombres], TM1.[ClientesApellidos], TM1.[ClientesCorreo], TM1.[ClientesTelefono] FROM [Clientes] TM1 WHERE TM1.[ClientesDocumento] = @ClientesDocumento ORDER BY TM1.[ClientesDocumento]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmBC00035,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00036", "SELECT [ClientesDocumento] FROM [Clientes] WHERE [ClientesDocumento] = @ClientesDocumento  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmBC00036,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00037", "INSERT INTO [Clientes]([ClientesDocumento], [ClientesNombres], [ClientesApellidos], [ClientesCorreo], [ClientesTelefono]) VALUES(@ClientesDocumento, @ClientesNombres, @ClientesApellidos, @ClientesCorreo, @ClientesTelefono)", GxErrorMask.GX_NOMASK,prmBC00037)
             ,new CursorDef("BC00038", "UPDATE [Clientes] SET [ClientesNombres]=@ClientesNombres, [ClientesApellidos]=@ClientesApellidos, [ClientesCorreo]=@ClientesCorreo, [ClientesTelefono]=@ClientesTelefono  WHERE [ClientesDocumento] = @ClientesDocumento", GxErrorMask.GX_NOMASK,prmBC00038)
             ,new CursorDef("BC00039", "DELETE FROM [Clientes]  WHERE [ClientesDocumento] = @ClientesDocumento", GxErrorMask.GX_NOMASK,prmBC00039)
             ,new CursorDef("BC000310", "SELECT TOP 1 [FacturasCodigo] FROM [Facturas] WHERE [ClientesDocumento] = @ClientesDocumento ",true, GxErrorMask.GX_NOMASK, false, this,prmBC000310,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("BC000311", "SELECT TM1.[ClientesDocumento], TM1.[ClientesNombres], TM1.[ClientesApellidos], TM1.[ClientesCorreo], TM1.[ClientesTelefono] FROM [Clientes] TM1 WHERE TM1.[ClientesDocumento] = @ClientesDocumento ORDER BY TM1.[ClientesDocumento]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmBC000311,100, GxCacheFrequency.OFF ,true,false )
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
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((string[]) buf[4])[0] = rslt.getString(5, 30);
                return;
             case 1 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((string[]) buf[4])[0] = rslt.getString(5, 30);
                return;
             case 2 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((string[]) buf[4])[0] = rslt.getString(5, 30);
                return;
             case 3 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((string[]) buf[4])[0] = rslt.getString(5, 30);
                return;
             case 4 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 8 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 9 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((string[]) buf[4])[0] = rslt.getString(5, 30);
                return;
       }
    }

 }

}
