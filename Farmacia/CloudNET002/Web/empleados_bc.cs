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
   public class empleados_bc : GxSilentTrn, IGxSilentTrn
   {
      public empleados_bc( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("Farmacia", true);
      }

      public empleados_bc( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      protected void INITTRN( )
      {
      }

      public GXBCCollection<SdtEmpleados> GetAll( int Start ,
                                                  int Count )
      {
         GXPagingFrom4 = Start;
         GXPagingTo4 = Count;
         /* Using cursor BC00045 */
         pr_default.execute(3, new Object[] {GXPagingFrom4, GXPagingTo4});
         RcdFound4 = 0;
         if ( (pr_default.getStatus(3) != 101) )
         {
            RcdFound4 = 1;
            A12EmpleadosCodigo = BC00045_A12EmpleadosCodigo[0];
            A13EmpleadosNombres = BC00045_A13EmpleadosNombres[0];
            A14EmpleadosApellidos = BC00045_A14EmpleadosApellidos[0];
            A16CargosCargo = BC00045_A16CargosCargo[0];
            A17CargosCodigo = BC00045_A17CargosCodigo[0];
         }
         bcEmpleados = new SdtEmpleados(context);
         gx_restcollection.Clear();
         while ( RcdFound4 != 0 )
         {
            OnLoadActions044( ) ;
            AddRow044( ) ;
            gx_sdt_item = (SdtEmpleados)(bcEmpleados.Clone());
            gx_restcollection.Add(gx_sdt_item, 0);
            pr_default.readNext(3);
            RcdFound4 = 0;
            sMode4 = Gx_mode;
            Gx_mode = "DSP";
            if ( (pr_default.getStatus(3) != 101) )
            {
               RcdFound4 = 1;
               A12EmpleadosCodigo = BC00045_A12EmpleadosCodigo[0];
               A13EmpleadosNombres = BC00045_A13EmpleadosNombres[0];
               A14EmpleadosApellidos = BC00045_A14EmpleadosApellidos[0];
               A16CargosCargo = BC00045_A16CargosCargo[0];
               A17CargosCodigo = BC00045_A17CargosCodigo[0];
            }
            Gx_mode = sMode4;
         }
         pr_default.close(3);
         /* Load Subordinate Levels */
         return gx_restcollection ;
      }

      protected void SETSEUDOVARS( )
      {
         ZM044( 0) ;
      }

      public void GetInsDefault( )
      {
         ReadRow044( ) ;
         standaloneNotModal( ) ;
         InitializeNonKey044( ) ;
         standaloneModal( ) ;
         AddRow044( ) ;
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
            E11042 ();
            trnEnded = 0;
            standaloneNotModal( ) ;
            standaloneModal( ) ;
            if ( IsIns( )  )
            {
               Z12EmpleadosCodigo = A12EmpleadosCodigo;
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

      protected void CONFIRM_040( )
      {
         BeforeValidate044( ) ;
         if ( AnyError == 0 )
         {
            if ( IsDlt( ) )
            {
               OnDeleteControls044( ) ;
            }
            else
            {
               CheckExtendedTable044( ) ;
               if ( AnyError == 0 )
               {
                  ZM044( 2) ;
               }
               CloseExtendedTableCursors044( ) ;
            }
         }
         if ( AnyError == 0 )
         {
         }
      }

      protected void E12042( )
      {
         /* Start Routine */
         returnInSub = false;
      }

      protected void E11042( )
      {
         /* After Trn Routine */
         returnInSub = false;
      }

      protected void ZM044( short GX_JID )
      {
         if ( ( GX_JID == 1 ) || ( GX_JID == 0 ) )
         {
            Z13EmpleadosNombres = A13EmpleadosNombres;
            Z14EmpleadosApellidos = A14EmpleadosApellidos;
            Z17CargosCodigo = A17CargosCodigo;
         }
         if ( ( GX_JID == 2 ) || ( GX_JID == 0 ) )
         {
            Z16CargosCargo = A16CargosCargo;
         }
         if ( GX_JID == -1 )
         {
            Z12EmpleadosCodigo = A12EmpleadosCodigo;
            Z13EmpleadosNombres = A13EmpleadosNombres;
            Z14EmpleadosApellidos = A14EmpleadosApellidos;
            Z17CargosCodigo = A17CargosCodigo;
            Z16CargosCargo = A16CargosCargo;
         }
      }

      protected void standaloneNotModal( )
      {
      }

      protected void standaloneModal( )
      {
      }

      protected void Load044( )
      {
         /* Using cursor BC00046 */
         pr_default.execute(4, new Object[] {A12EmpleadosCodigo});
         if ( (pr_default.getStatus(4) != 101) )
         {
            RcdFound4 = 1;
            A13EmpleadosNombres = BC00046_A13EmpleadosNombres[0];
            A14EmpleadosApellidos = BC00046_A14EmpleadosApellidos[0];
            A16CargosCargo = BC00046_A16CargosCargo[0];
            A17CargosCodigo = BC00046_A17CargosCodigo[0];
            ZM044( -1) ;
         }
         pr_default.close(4);
         OnLoadActions044( ) ;
      }

      protected void OnLoadActions044( )
      {
      }

      protected void CheckExtendedTable044( )
      {
         standaloneModal( ) ;
         /* Using cursor BC00044 */
         pr_default.execute(2, new Object[] {A17CargosCodigo});
         if ( (pr_default.getStatus(2) == 101) )
         {
            GX_msglist.addItem("No matching 'Cargos'.", "ForeignKeyNotFound", 1, "CARGOSCODIGO");
            AnyError = 1;
         }
         A16CargosCargo = BC00044_A16CargosCargo[0];
         pr_default.close(2);
      }

      protected void CloseExtendedTableCursors044( )
      {
         pr_default.close(2);
      }

      protected void enableDisable( )
      {
      }

      protected void GetKey044( )
      {
         /* Using cursor BC00047 */
         pr_default.execute(5, new Object[] {A12EmpleadosCodigo});
         if ( (pr_default.getStatus(5) != 101) )
         {
            RcdFound4 = 1;
         }
         else
         {
            RcdFound4 = 0;
         }
         pr_default.close(5);
      }

      protected void getByPrimaryKey( )
      {
         /* Using cursor BC00043 */
         pr_default.execute(1, new Object[] {A12EmpleadosCodigo});
         if ( (pr_default.getStatus(1) != 101) )
         {
            ZM044( 1) ;
            RcdFound4 = 1;
            A12EmpleadosCodigo = BC00043_A12EmpleadosCodigo[0];
            A13EmpleadosNombres = BC00043_A13EmpleadosNombres[0];
            A14EmpleadosApellidos = BC00043_A14EmpleadosApellidos[0];
            A17CargosCodigo = BC00043_A17CargosCodigo[0];
            Z12EmpleadosCodigo = A12EmpleadosCodigo;
            sMode4 = Gx_mode;
            Gx_mode = "DSP";
            standaloneModal( ) ;
            Load044( ) ;
            if ( AnyError == 1 )
            {
               RcdFound4 = 0;
               InitializeNonKey044( ) ;
            }
            Gx_mode = sMode4;
         }
         else
         {
            RcdFound4 = 0;
            InitializeNonKey044( ) ;
            sMode4 = Gx_mode;
            Gx_mode = "DSP";
            standaloneModal( ) ;
            Gx_mode = sMode4;
         }
         pr_default.close(1);
      }

      protected void getEqualNoModal( )
      {
         GetKey044( ) ;
         if ( RcdFound4 == 0 )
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
         CONFIRM_040( ) ;
      }

      protected void update_Check( )
      {
         insert_Check( ) ;
      }

      protected void delete_Check( )
      {
         insert_Check( ) ;
      }

      protected void CheckOptimisticConcurrency044( )
      {
         if ( ! IsIns( ) )
         {
            /* Using cursor BC00042 */
            pr_default.execute(0, new Object[] {A12EmpleadosCodigo});
            if ( (pr_default.getStatus(0) == 103) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"Empleados"}), "RecordIsLocked", 1, "");
               AnyError = 1;
               return  ;
            }
            if ( (pr_default.getStatus(0) == 101) || ( StringUtil.StrCmp(Z13EmpleadosNombres, BC00042_A13EmpleadosNombres[0]) != 0 ) || ( StringUtil.StrCmp(Z14EmpleadosApellidos, BC00042_A14EmpleadosApellidos[0]) != 0 ) || ( Z17CargosCodigo != BC00042_A17CargosCodigo[0] ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_waschg", new   object[]  {"Empleados"}), "RecordWasChanged", 1, "");
               AnyError = 1;
               return  ;
            }
         }
      }

      protected void Insert044( )
      {
         BeforeValidate044( ) ;
         if ( AnyError == 0 )
         {
            CheckExtendedTable044( ) ;
         }
         if ( AnyError == 0 )
         {
            ZM044( 0) ;
            CheckOptimisticConcurrency044( ) ;
            if ( AnyError == 0 )
            {
               AfterConfirm044( ) ;
               if ( AnyError == 0 )
               {
                  BeforeInsert044( ) ;
                  if ( AnyError == 0 )
                  {
                     /* Using cursor BC00048 */
                     pr_default.execute(6, new Object[] {A13EmpleadosNombres, A14EmpleadosApellidos, A17CargosCodigo});
                     A12EmpleadosCodigo = BC00048_A12EmpleadosCodigo[0];
                     pr_default.close(6);
                     pr_default.SmartCacheProvider.SetUpdated("Empleados");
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
               Load044( ) ;
            }
            EndLevel044( ) ;
         }
         CloseExtendedTableCursors044( ) ;
      }

      protected void Update044( )
      {
         BeforeValidate044( ) ;
         if ( AnyError == 0 )
         {
            CheckExtendedTable044( ) ;
         }
         if ( AnyError == 0 )
         {
            CheckOptimisticConcurrency044( ) ;
            if ( AnyError == 0 )
            {
               AfterConfirm044( ) ;
               if ( AnyError == 0 )
               {
                  BeforeUpdate044( ) ;
                  if ( AnyError == 0 )
                  {
                     /* Using cursor BC00049 */
                     pr_default.execute(7, new Object[] {A13EmpleadosNombres, A14EmpleadosApellidos, A17CargosCodigo, A12EmpleadosCodigo});
                     pr_default.close(7);
                     pr_default.SmartCacheProvider.SetUpdated("Empleados");
                     if ( (pr_default.getStatus(7) == 103) )
                     {
                        GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"Empleados"}), "RecordIsLocked", 1, "");
                        AnyError = 1;
                     }
                     DeferredUpdate044( ) ;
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
            EndLevel044( ) ;
         }
         CloseExtendedTableCursors044( ) ;
      }

      protected void DeferredUpdate044( )
      {
      }

      protected void delete( )
      {
         Gx_mode = "DLT";
         BeforeValidate044( ) ;
         if ( AnyError == 0 )
         {
            CheckOptimisticConcurrency044( ) ;
         }
         if ( AnyError == 0 )
         {
            OnDeleteControls044( ) ;
            AfterConfirm044( ) ;
            if ( AnyError == 0 )
            {
               BeforeDelete044( ) ;
               if ( AnyError == 0 )
               {
                  /* No cascading delete specified. */
                  /* Using cursor BC000410 */
                  pr_default.execute(8, new Object[] {A12EmpleadosCodigo});
                  pr_default.close(8);
                  pr_default.SmartCacheProvider.SetUpdated("Empleados");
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
         sMode4 = Gx_mode;
         Gx_mode = "DLT";
         EndLevel044( ) ;
         Gx_mode = sMode4;
      }

      protected void OnDeleteControls044( )
      {
         standaloneModal( ) ;
         if ( AnyError == 0 )
         {
            /* Delete mode formulas */
            /* Using cursor BC000411 */
            pr_default.execute(9, new Object[] {A17CargosCodigo});
            A16CargosCargo = BC000411_A16CargosCargo[0];
            pr_default.close(9);
         }
         if ( AnyError == 0 )
         {
            /* Using cursor BC000412 */
            pr_default.execute(10, new Object[] {A12EmpleadosCodigo});
            if ( (pr_default.getStatus(10) != 101) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_del", new   object[]  {"Facturas"}), "CannotDeleteReferencedRecord", 1, "");
               AnyError = 1;
            }
            pr_default.close(10);
         }
      }

      protected void EndLevel044( )
      {
         if ( ! IsIns( ) )
         {
            pr_default.close(0);
         }
         if ( AnyError == 0 )
         {
            BeforeComplete044( ) ;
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

      public void ScanKeyStart044( )
      {
         /* Scan By routine */
         /* Using cursor BC000413 */
         pr_default.execute(11, new Object[] {A12EmpleadosCodigo});
         RcdFound4 = 0;
         if ( (pr_default.getStatus(11) != 101) )
         {
            RcdFound4 = 1;
            A12EmpleadosCodigo = BC000413_A12EmpleadosCodigo[0];
            A13EmpleadosNombres = BC000413_A13EmpleadosNombres[0];
            A14EmpleadosApellidos = BC000413_A14EmpleadosApellidos[0];
            A16CargosCargo = BC000413_A16CargosCargo[0];
            A17CargosCodigo = BC000413_A17CargosCodigo[0];
         }
         /* Load Subordinate Levels */
      }

      protected void ScanKeyNext044( )
      {
         /* Scan next routine */
         pr_default.readNext(11);
         RcdFound4 = 0;
         ScanKeyLoad044( ) ;
      }

      protected void ScanKeyLoad044( )
      {
         sMode4 = Gx_mode;
         Gx_mode = "DSP";
         if ( (pr_default.getStatus(11) != 101) )
         {
            RcdFound4 = 1;
            A12EmpleadosCodigo = BC000413_A12EmpleadosCodigo[0];
            A13EmpleadosNombres = BC000413_A13EmpleadosNombres[0];
            A14EmpleadosApellidos = BC000413_A14EmpleadosApellidos[0];
            A16CargosCargo = BC000413_A16CargosCargo[0];
            A17CargosCodigo = BC000413_A17CargosCodigo[0];
         }
         Gx_mode = sMode4;
      }

      protected void ScanKeyEnd044( )
      {
         pr_default.close(11);
      }

      protected void AfterConfirm044( )
      {
         /* After Confirm Rules */
      }

      protected void BeforeInsert044( )
      {
         /* Before Insert Rules */
      }

      protected void BeforeUpdate044( )
      {
         /* Before Update Rules */
      }

      protected void BeforeDelete044( )
      {
         /* Before Delete Rules */
      }

      protected void BeforeComplete044( )
      {
         /* Before Complete Rules */
      }

      protected void BeforeValidate044( )
      {
         /* Before Validate Rules */
      }

      protected void DisableAttributes044( )
      {
      }

      protected void send_integrity_lvl_hashes044( )
      {
      }

      protected void AddRow044( )
      {
         VarsToRow4( bcEmpleados) ;
      }

      protected void ReadRow044( )
      {
         RowToVars4( bcEmpleados, 1) ;
      }

      protected void InitializeNonKey044( )
      {
         A13EmpleadosNombres = "";
         A14EmpleadosApellidos = "";
         A17CargosCodigo = 0;
         A16CargosCargo = "";
         Z13EmpleadosNombres = "";
         Z14EmpleadosApellidos = "";
         Z17CargosCodigo = 0;
      }

      protected void InitAll044( )
      {
         A12EmpleadosCodigo = 0;
         InitializeNonKey044( ) ;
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

      public void VarsToRow4( SdtEmpleados obj4 )
      {
         obj4.gxTpr_Mode = Gx_mode;
         obj4.gxTpr_Empleadosnombres = A13EmpleadosNombres;
         obj4.gxTpr_Empleadosapellidos = A14EmpleadosApellidos;
         obj4.gxTpr_Cargoscodigo = A17CargosCodigo;
         obj4.gxTpr_Cargoscargo = A16CargosCargo;
         obj4.gxTpr_Empleadoscodigo = A12EmpleadosCodigo;
         obj4.gxTpr_Empleadoscodigo_Z = Z12EmpleadosCodigo;
         obj4.gxTpr_Empleadosnombres_Z = Z13EmpleadosNombres;
         obj4.gxTpr_Empleadosapellidos_Z = Z14EmpleadosApellidos;
         obj4.gxTpr_Cargoscodigo_Z = Z17CargosCodigo;
         obj4.gxTpr_Cargoscargo_Z = Z16CargosCargo;
         obj4.gxTpr_Mode = Gx_mode;
         return  ;
      }

      public void KeyVarsToRow4( SdtEmpleados obj4 )
      {
         obj4.gxTpr_Empleadoscodigo = A12EmpleadosCodigo;
         return  ;
      }

      public void RowToVars4( SdtEmpleados obj4 ,
                              int forceLoad )
      {
         Gx_mode = obj4.gxTpr_Mode;
         A13EmpleadosNombres = obj4.gxTpr_Empleadosnombres;
         A14EmpleadosApellidos = obj4.gxTpr_Empleadosapellidos;
         A17CargosCodigo = obj4.gxTpr_Cargoscodigo;
         A16CargosCargo = obj4.gxTpr_Cargoscargo;
         A12EmpleadosCodigo = obj4.gxTpr_Empleadoscodigo;
         Z12EmpleadosCodigo = obj4.gxTpr_Empleadoscodigo_Z;
         Z13EmpleadosNombres = obj4.gxTpr_Empleadosnombres_Z;
         Z14EmpleadosApellidos = obj4.gxTpr_Empleadosapellidos_Z;
         Z17CargosCodigo = obj4.gxTpr_Cargoscodigo_Z;
         Z16CargosCargo = obj4.gxTpr_Cargoscargo_Z;
         Gx_mode = obj4.gxTpr_Mode;
         return  ;
      }

      public void LoadKey( Object[] obj )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         A12EmpleadosCodigo = (int)getParm(obj,0);
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         InitializeNonKey044( ) ;
         ScanKeyStart044( ) ;
         if ( RcdFound4 == 0 )
         {
            Gx_mode = "INS";
         }
         else
         {
            Gx_mode = "UPD";
            Z12EmpleadosCodigo = A12EmpleadosCodigo;
         }
         ZM044( -1) ;
         OnLoadActions044( ) ;
         AddRow044( ) ;
         ScanKeyEnd044( ) ;
         if ( RcdFound4 == 0 )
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
         RowToVars4( bcEmpleados, 0) ;
         ScanKeyStart044( ) ;
         if ( RcdFound4 == 0 )
         {
            Gx_mode = "INS";
         }
         else
         {
            Gx_mode = "UPD";
            Z12EmpleadosCodigo = A12EmpleadosCodigo;
         }
         ZM044( -1) ;
         OnLoadActions044( ) ;
         AddRow044( ) ;
         ScanKeyEnd044( ) ;
         if ( RcdFound4 == 0 )
         {
            GX_msglist.addItem(context.GetMessage( "GXM_keynfound", ""), "PrimaryKeyNotFound", 1, "");
            AnyError = 1;
         }
         context.GX_msglist = BackMsgLst;
      }

      protected void SaveImpl( )
      {
         GetKey044( ) ;
         if ( IsIns( ) )
         {
            /* Insert record */
            Insert044( ) ;
         }
         else
         {
            if ( RcdFound4 == 1 )
            {
               if ( A12EmpleadosCodigo != Z12EmpleadosCodigo )
               {
                  A12EmpleadosCodigo = Z12EmpleadosCodigo;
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
                  Update044( ) ;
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
                  if ( A12EmpleadosCodigo != Z12EmpleadosCodigo )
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
                        Insert044( ) ;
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
                        Insert044( ) ;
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
         RowToVars4( bcEmpleados, 1) ;
         SaveImpl( ) ;
         VarsToRow4( bcEmpleados) ;
         context.GX_msglist = BackMsgLst;
         return  ;
      }

      public bool Insert( )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         RowToVars4( bcEmpleados, 1) ;
         Gx_mode = "INS";
         /* Insert record */
         Insert044( ) ;
         AfterTrn( ) ;
         VarsToRow4( bcEmpleados) ;
         context.GX_msglist = BackMsgLst;
         return (AnyError==0) ;
      }

      protected void UpdateImpl( )
      {
         if ( IsUpd( ) )
         {
            SaveImpl( ) ;
            VarsToRow4( bcEmpleados) ;
         }
         else
         {
            SdtEmpleados auxBC = new SdtEmpleados(context);
            IGxSilentTrn auxTrn = auxBC.getTransaction();
            auxBC.Load(A12EmpleadosCodigo);
            if ( auxTrn.Errors() == 0 )
            {
               auxBC.UpdateDirties(bcEmpleados);
               auxBC.Save();
               bcEmpleados.Copy((GxSilentTrnSdt)(auxBC));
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
         RowToVars4( bcEmpleados, 1) ;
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
         RowToVars4( bcEmpleados, 1) ;
         Gx_mode = "INS";
         /* Insert record */
         Insert044( ) ;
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
               VarsToRow4( bcEmpleados) ;
            }
         }
         else
         {
            AfterTrn( ) ;
            VarsToRow4( bcEmpleados) ;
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
         RowToVars4( bcEmpleados, 0) ;
         GetKey044( ) ;
         if ( RcdFound4 == 1 )
         {
            if ( IsIns( ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_noupdate", ""), "DuplicatePrimaryKey", 1, "");
               AnyError = 1;
            }
            else if ( A12EmpleadosCodigo != Z12EmpleadosCodigo )
            {
               A12EmpleadosCodigo = Z12EmpleadosCodigo;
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
            if ( A12EmpleadosCodigo != Z12EmpleadosCodigo )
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
         pr_default.close(9);
         context.RollbackDataStores("empleados_bc",pr_default);
         VarsToRow4( bcEmpleados) ;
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
         Gx_mode = bcEmpleados.gxTpr_Mode;
         return Gx_mode ;
      }

      public void SetMode( string lMode )
      {
         Gx_mode = lMode;
         bcEmpleados.gxTpr_Mode = Gx_mode;
         return  ;
      }

      public void SetSDT( GxSilentTrnSdt sdt ,
                          short sdtToBc )
      {
         if ( sdt != bcEmpleados )
         {
            bcEmpleados = (SdtEmpleados)(sdt);
            if ( StringUtil.StrCmp(bcEmpleados.gxTpr_Mode, "") == 0 )
            {
               bcEmpleados.gxTpr_Mode = "INS";
            }
            if ( sdtToBc == 1 )
            {
               VarsToRow4( bcEmpleados) ;
            }
            else
            {
               RowToVars4( bcEmpleados, 1) ;
            }
         }
         else
         {
            if ( StringUtil.StrCmp(bcEmpleados.gxTpr_Mode, "") == 0 )
            {
               bcEmpleados.gxTpr_Mode = "INS";
            }
         }
         return  ;
      }

      public void ReloadFromSDT( )
      {
         RowToVars4( bcEmpleados, 1) ;
         return  ;
      }

      public void ForceCommitOnExit( )
      {
         return  ;
      }

      public SdtEmpleados Empleados_BC
      {
         get {
            return bcEmpleados ;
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
         pr_default.close(9);
      }

      public override void initialize( )
      {
         BC00045_A12EmpleadosCodigo = new int[1] ;
         BC00045_A13EmpleadosNombres = new string[] {""} ;
         BC00045_A14EmpleadosApellidos = new string[] {""} ;
         BC00045_A16CargosCargo = new string[] {""} ;
         BC00045_A17CargosCodigo = new int[1] ;
         A13EmpleadosNombres = "";
         A14EmpleadosApellidos = "";
         A16CargosCargo = "";
         gx_restcollection = new GXBCCollection<SdtEmpleados>( context, "Empleados", "Farmacia");
         sMode4 = "";
         Gx_mode = "";
         endTrnMsgTxt = "";
         endTrnMsgCod = "";
         Z13EmpleadosNombres = "";
         Z14EmpleadosApellidos = "";
         Z16CargosCargo = "";
         BC00046_A12EmpleadosCodigo = new int[1] ;
         BC00046_A13EmpleadosNombres = new string[] {""} ;
         BC00046_A14EmpleadosApellidos = new string[] {""} ;
         BC00046_A16CargosCargo = new string[] {""} ;
         BC00046_A17CargosCodigo = new int[1] ;
         BC00044_A16CargosCargo = new string[] {""} ;
         BC00047_A12EmpleadosCodigo = new int[1] ;
         BC00043_A12EmpleadosCodigo = new int[1] ;
         BC00043_A13EmpleadosNombres = new string[] {""} ;
         BC00043_A14EmpleadosApellidos = new string[] {""} ;
         BC00043_A17CargosCodigo = new int[1] ;
         BC00042_A12EmpleadosCodigo = new int[1] ;
         BC00042_A13EmpleadosNombres = new string[] {""} ;
         BC00042_A14EmpleadosApellidos = new string[] {""} ;
         BC00042_A17CargosCodigo = new int[1] ;
         BC00048_A12EmpleadosCodigo = new int[1] ;
         BC000411_A16CargosCargo = new string[] {""} ;
         BC000412_A29FacturasCodigo = new int[1] ;
         BC000413_A12EmpleadosCodigo = new int[1] ;
         BC000413_A13EmpleadosNombres = new string[] {""} ;
         BC000413_A14EmpleadosApellidos = new string[] {""} ;
         BC000413_A16CargosCargo = new string[] {""} ;
         BC000413_A17CargosCodigo = new int[1] ;
         BackMsgLst = new msglist();
         LclMsgLst = new msglist();
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.empleados_bc__default(),
            new Object[][] {
                new Object[] {
               BC00042_A12EmpleadosCodigo, BC00042_A13EmpleadosNombres, BC00042_A14EmpleadosApellidos, BC00042_A17CargosCodigo
               }
               , new Object[] {
               BC00043_A12EmpleadosCodigo, BC00043_A13EmpleadosNombres, BC00043_A14EmpleadosApellidos, BC00043_A17CargosCodigo
               }
               , new Object[] {
               BC00044_A16CargosCargo
               }
               , new Object[] {
               BC00045_A12EmpleadosCodigo, BC00045_A13EmpleadosNombres, BC00045_A14EmpleadosApellidos, BC00045_A16CargosCargo, BC00045_A17CargosCodigo
               }
               , new Object[] {
               BC00046_A12EmpleadosCodigo, BC00046_A13EmpleadosNombres, BC00046_A14EmpleadosApellidos, BC00046_A16CargosCargo, BC00046_A17CargosCodigo
               }
               , new Object[] {
               BC00047_A12EmpleadosCodigo
               }
               , new Object[] {
               BC00048_A12EmpleadosCodigo
               }
               , new Object[] {
               }
               , new Object[] {
               }
               , new Object[] {
               BC000411_A16CargosCargo
               }
               , new Object[] {
               BC000412_A29FacturasCodigo
               }
               , new Object[] {
               BC000413_A12EmpleadosCodigo, BC000413_A13EmpleadosNombres, BC000413_A14EmpleadosApellidos, BC000413_A16CargosCargo, BC000413_A17CargosCodigo
               }
            }
         );
         INITTRN();
         /* Execute Start event if defined. */
         /* Execute user event: Start */
         E12042 ();
         standaloneNotModal( ) ;
      }

      private short AnyError ;
      private short RcdFound4 ;
      private int trnEnded ;
      private int Start ;
      private int Count ;
      private int GXPagingFrom4 ;
      private int GXPagingTo4 ;
      private int A12EmpleadosCodigo ;
      private int A17CargosCodigo ;
      private int Z12EmpleadosCodigo ;
      private int Z17CargosCodigo ;
      private string A13EmpleadosNombres ;
      private string A14EmpleadosApellidos ;
      private string A16CargosCargo ;
      private string sMode4 ;
      private string Gx_mode ;
      private string endTrnMsgTxt ;
      private string endTrnMsgCod ;
      private string Z13EmpleadosNombres ;
      private string Z14EmpleadosApellidos ;
      private string Z16CargosCargo ;
      private bool returnInSub ;
      private IGxDataStore dsDefault ;
      private SdtEmpleados bcEmpleados ;
      private IDataStoreProvider pr_default ;
      private int[] BC00045_A12EmpleadosCodigo ;
      private string[] BC00045_A13EmpleadosNombres ;
      private string[] BC00045_A14EmpleadosApellidos ;
      private string[] BC00045_A16CargosCargo ;
      private int[] BC00045_A17CargosCodigo ;
      private SdtEmpleados gx_sdt_item ;
      private GXBCCollection<SdtEmpleados> gx_restcollection ;
      private int[] BC00046_A12EmpleadosCodigo ;
      private string[] BC00046_A13EmpleadosNombres ;
      private string[] BC00046_A14EmpleadosApellidos ;
      private string[] BC00046_A16CargosCargo ;
      private int[] BC00046_A17CargosCodigo ;
      private string[] BC00044_A16CargosCargo ;
      private int[] BC00047_A12EmpleadosCodigo ;
      private int[] BC00043_A12EmpleadosCodigo ;
      private string[] BC00043_A13EmpleadosNombres ;
      private string[] BC00043_A14EmpleadosApellidos ;
      private int[] BC00043_A17CargosCodigo ;
      private int[] BC00042_A12EmpleadosCodigo ;
      private string[] BC00042_A13EmpleadosNombres ;
      private string[] BC00042_A14EmpleadosApellidos ;
      private int[] BC00042_A17CargosCodigo ;
      private int[] BC00048_A12EmpleadosCodigo ;
      private string[] BC000411_A16CargosCargo ;
      private int[] BC000412_A29FacturasCodigo ;
      private int[] BC000413_A12EmpleadosCodigo ;
      private string[] BC000413_A13EmpleadosNombres ;
      private string[] BC000413_A14EmpleadosApellidos ;
      private string[] BC000413_A16CargosCargo ;
      private int[] BC000413_A17CargosCodigo ;
      private msglist BackMsgLst ;
      private msglist LclMsgLst ;
   }

   public class empleados_bc__default : DataStoreHelperBase, IDataStoreHelper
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
         ,new UpdateCursor(def[7])
         ,new UpdateCursor(def[8])
         ,new ForEachCursor(def[9])
         ,new ForEachCursor(def[10])
         ,new ForEachCursor(def[11])
       };
    }

    private static CursorDef[] def;
    private void cursorDefinitions( )
    {
       if ( def == null )
       {
          Object[] prmBC00042;
          prmBC00042 = new Object[] {
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00043;
          prmBC00043 = new Object[] {
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00044;
          prmBC00044 = new Object[] {
          new ParDef("@CargosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00045;
          prmBC00045 = new Object[] {
          new ParDef("@GXPagingFrom4",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo4",GXType.Int32,9,0)
          };
          Object[] prmBC00046;
          prmBC00046 = new Object[] {
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00047;
          prmBC00047 = new Object[] {
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00048;
          prmBC00048 = new Object[] {
          new ParDef("@EmpleadosNombres",GXType.NChar,30,0) ,
          new ParDef("@EmpleadosApellidos",GXType.NChar,30,0) ,
          new ParDef("@CargosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00049;
          prmBC00049 = new Object[] {
          new ParDef("@EmpleadosNombres",GXType.NChar,30,0) ,
          new ParDef("@EmpleadosApellidos",GXType.NChar,30,0) ,
          new ParDef("@CargosCodigo",GXType.Int32,8,0) ,
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC000410;
          prmBC000410 = new Object[] {
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC000411;
          prmBC000411 = new Object[] {
          new ParDef("@CargosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC000412;
          prmBC000412 = new Object[] {
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC000413;
          prmBC000413 = new Object[] {
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          def= new CursorDef[] {
              new CursorDef("BC00042", "SELECT [EmpleadosCodigo], [EmpleadosNombres], [EmpleadosApellidos], [CargosCodigo] FROM [Empleados] WITH (UPDLOCK) WHERE [EmpleadosCodigo] = @EmpleadosCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00042,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00043", "SELECT [EmpleadosCodigo], [EmpleadosNombres], [EmpleadosApellidos], [CargosCodigo] FROM [Empleados] WHERE [EmpleadosCodigo] = @EmpleadosCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00043,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00044", "SELECT [CargosCargo] FROM [Cargos] WHERE [CargosCodigo] = @CargosCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00044,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00045", "SELECT TM1.[EmpleadosCodigo], TM1.[EmpleadosNombres], TM1.[EmpleadosApellidos], T2.[CargosCargo], TM1.[CargosCodigo] FROM ([Empleados] TM1 INNER JOIN [Cargos] T2 ON T2.[CargosCodigo] = TM1.[CargosCodigo]) ORDER BY TM1.[EmpleadosCodigo]  OFFSET @GXPagingFrom4 ROWS FETCH NEXT CAST((SELECT CASE WHEN @GXPagingTo4 > 0 THEN @GXPagingTo4 ELSE 1e9 END) AS INTEGER) ROWS ONLY",true, GxErrorMask.GX_NOMASK, false, this,prmBC00045,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00046", "SELECT TM1.[EmpleadosCodigo], TM1.[EmpleadosNombres], TM1.[EmpleadosApellidos], T2.[CargosCargo], TM1.[CargosCodigo] FROM ([Empleados] TM1 INNER JOIN [Cargos] T2 ON T2.[CargosCodigo] = TM1.[CargosCodigo]) WHERE TM1.[EmpleadosCodigo] = @EmpleadosCodigo ORDER BY TM1.[EmpleadosCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmBC00046,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00047", "SELECT [EmpleadosCodigo] FROM [Empleados] WHERE [EmpleadosCodigo] = @EmpleadosCodigo  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmBC00047,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00048", "INSERT INTO [Empleados]([EmpleadosNombres], [EmpleadosApellidos], [CargosCodigo]) VALUES(@EmpleadosNombres, @EmpleadosApellidos, @CargosCodigo); SELECT SCOPE_IDENTITY()",true, GxErrorMask.GX_NOMASK, false, this,prmBC00048,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("BC00049", "UPDATE [Empleados] SET [EmpleadosNombres]=@EmpleadosNombres, [EmpleadosApellidos]=@EmpleadosApellidos, [CargosCodigo]=@CargosCodigo  WHERE [EmpleadosCodigo] = @EmpleadosCodigo", GxErrorMask.GX_NOMASK,prmBC00049)
             ,new CursorDef("BC000410", "DELETE FROM [Empleados]  WHERE [EmpleadosCodigo] = @EmpleadosCodigo", GxErrorMask.GX_NOMASK,prmBC000410)
             ,new CursorDef("BC000411", "SELECT [CargosCargo] FROM [Cargos] WHERE [CargosCodigo] = @CargosCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC000411,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC000412", "SELECT TOP 1 [FacturasCodigo] FROM [Facturas] WHERE [EmpleadosCodigo] = @EmpleadosCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC000412,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("BC000413", "SELECT TM1.[EmpleadosCodigo], TM1.[EmpleadosNombres], TM1.[EmpleadosApellidos], T2.[CargosCargo], TM1.[CargosCodigo] FROM ([Empleados] TM1 INNER JOIN [Cargos] T2 ON T2.[CargosCodigo] = TM1.[CargosCodigo]) WHERE TM1.[EmpleadosCodigo] = @EmpleadosCodigo ORDER BY TM1.[EmpleadosCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmBC000413,100, GxCacheFrequency.OFF ,true,false )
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
                ((int[]) buf[3])[0] = rslt.getInt(4);
                return;
             case 1 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((int[]) buf[3])[0] = rslt.getInt(4);
                return;
             case 2 :
                ((string[]) buf[0])[0] = rslt.getString(1, 30);
                return;
             case 3 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((int[]) buf[4])[0] = rslt.getInt(5);
                return;
             case 4 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((int[]) buf[4])[0] = rslt.getInt(5);
                return;
             case 5 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 6 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 9 :
                ((string[]) buf[0])[0] = rslt.getString(1, 30);
                return;
             case 10 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 11 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((int[]) buf[4])[0] = rslt.getInt(5);
                return;
       }
    }

 }

}
