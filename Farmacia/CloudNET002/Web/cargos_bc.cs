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
   public class cargos_bc : GxSilentTrn, IGxSilentTrn
   {
      public cargos_bc( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("Farmacia", true);
      }

      public cargos_bc( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      protected void INITTRN( )
      {
      }

      public GXBCCollection<SdtCargos> GetAll( int Start ,
                                               int Count )
      {
         GXPagingFrom5 = Start;
         GXPagingTo5 = Count;
         /* Using cursor BC00054 */
         pr_default.execute(2, new Object[] {GXPagingFrom5, GXPagingTo5});
         RcdFound5 = 0;
         if ( (pr_default.getStatus(2) != 101) )
         {
            RcdFound5 = 1;
            A17CargosCodigo = BC00054_A17CargosCodigo[0];
            A16CargosCargo = BC00054_A16CargosCargo[0];
         }
         bcCargos = new SdtCargos(context);
         gx_restcollection.Clear();
         while ( RcdFound5 != 0 )
         {
            OnLoadActions055( ) ;
            AddRow055( ) ;
            gx_sdt_item = (SdtCargos)(bcCargos.Clone());
            gx_restcollection.Add(gx_sdt_item, 0);
            pr_default.readNext(2);
            RcdFound5 = 0;
            sMode5 = Gx_mode;
            Gx_mode = "DSP";
            if ( (pr_default.getStatus(2) != 101) )
            {
               RcdFound5 = 1;
               A17CargosCodigo = BC00054_A17CargosCodigo[0];
               A16CargosCargo = BC00054_A16CargosCargo[0];
            }
            Gx_mode = sMode5;
         }
         pr_default.close(2);
         /* Load Subordinate Levels */
         return gx_restcollection ;
      }

      protected void SETSEUDOVARS( )
      {
         ZM055( 0) ;
      }

      public void GetInsDefault( )
      {
         ReadRow055( ) ;
         standaloneNotModal( ) ;
         InitializeNonKey055( ) ;
         standaloneModal( ) ;
         AddRow055( ) ;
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
            E11052 ();
            trnEnded = 0;
            standaloneNotModal( ) ;
            standaloneModal( ) ;
            if ( IsIns( )  )
            {
               Z17CargosCodigo = A17CargosCodigo;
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

      protected void CONFIRM_050( )
      {
         BeforeValidate055( ) ;
         if ( AnyError == 0 )
         {
            if ( IsDlt( ) )
            {
               OnDeleteControls055( ) ;
            }
            else
            {
               CheckExtendedTable055( ) ;
               if ( AnyError == 0 )
               {
               }
               CloseExtendedTableCursors055( ) ;
            }
         }
         if ( AnyError == 0 )
         {
         }
      }

      protected void E12052( )
      {
         /* Start Routine */
         returnInSub = false;
      }

      protected void E11052( )
      {
         /* After Trn Routine */
         returnInSub = false;
      }

      protected void ZM055( short GX_JID )
      {
         if ( ( GX_JID == 2 ) || ( GX_JID == 0 ) )
         {
            Z16CargosCargo = A16CargosCargo;
         }
         if ( GX_JID == -2 )
         {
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

      protected void Load055( )
      {
         /* Using cursor BC00055 */
         pr_default.execute(3, new Object[] {A17CargosCodigo});
         if ( (pr_default.getStatus(3) != 101) )
         {
            RcdFound5 = 1;
            A16CargosCargo = BC00055_A16CargosCargo[0];
            ZM055( -2) ;
         }
         pr_default.close(3);
         OnLoadActions055( ) ;
      }

      protected void OnLoadActions055( )
      {
      }

      protected void CheckExtendedTable055( )
      {
         standaloneModal( ) ;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( A16CargosCargo)) )
         {
            GX_msglist.addItem("El nombre del cargo no puede estar vacio", 1, "");
            AnyError = 1;
         }
      }

      protected void CloseExtendedTableCursors055( )
      {
      }

      protected void enableDisable( )
      {
      }

      protected void GetKey055( )
      {
         /* Using cursor BC00056 */
         pr_default.execute(4, new Object[] {A17CargosCodigo});
         if ( (pr_default.getStatus(4) != 101) )
         {
            RcdFound5 = 1;
         }
         else
         {
            RcdFound5 = 0;
         }
         pr_default.close(4);
      }

      protected void getByPrimaryKey( )
      {
         /* Using cursor BC00053 */
         pr_default.execute(1, new Object[] {A17CargosCodigo});
         if ( (pr_default.getStatus(1) != 101) )
         {
            ZM055( 2) ;
            RcdFound5 = 1;
            A17CargosCodigo = BC00053_A17CargosCodigo[0];
            A16CargosCargo = BC00053_A16CargosCargo[0];
            Z17CargosCodigo = A17CargosCodigo;
            sMode5 = Gx_mode;
            Gx_mode = "DSP";
            standaloneModal( ) ;
            Load055( ) ;
            if ( AnyError == 1 )
            {
               RcdFound5 = 0;
               InitializeNonKey055( ) ;
            }
            Gx_mode = sMode5;
         }
         else
         {
            RcdFound5 = 0;
            InitializeNonKey055( ) ;
            sMode5 = Gx_mode;
            Gx_mode = "DSP";
            standaloneModal( ) ;
            Gx_mode = sMode5;
         }
         pr_default.close(1);
      }

      protected void getEqualNoModal( )
      {
         GetKey055( ) ;
         if ( RcdFound5 == 0 )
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
         CONFIRM_050( ) ;
      }

      protected void update_Check( )
      {
         insert_Check( ) ;
      }

      protected void delete_Check( )
      {
         insert_Check( ) ;
      }

      protected void CheckOptimisticConcurrency055( )
      {
         if ( ! IsIns( ) )
         {
            /* Using cursor BC00052 */
            pr_default.execute(0, new Object[] {A17CargosCodigo});
            if ( (pr_default.getStatus(0) == 103) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"Cargos"}), "RecordIsLocked", 1, "");
               AnyError = 1;
               return  ;
            }
            if ( (pr_default.getStatus(0) == 101) || ( StringUtil.StrCmp(Z16CargosCargo, BC00052_A16CargosCargo[0]) != 0 ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_waschg", new   object[]  {"Cargos"}), "RecordWasChanged", 1, "");
               AnyError = 1;
               return  ;
            }
         }
      }

      protected void Insert055( )
      {
         BeforeValidate055( ) ;
         if ( AnyError == 0 )
         {
            CheckExtendedTable055( ) ;
         }
         if ( AnyError == 0 )
         {
            ZM055( 0) ;
            CheckOptimisticConcurrency055( ) ;
            if ( AnyError == 0 )
            {
               AfterConfirm055( ) ;
               if ( AnyError == 0 )
               {
                  BeforeInsert055( ) ;
                  if ( AnyError == 0 )
                  {
                     /* Using cursor BC00057 */
                     pr_default.execute(5, new Object[] {A16CargosCargo});
                     A17CargosCodigo = BC00057_A17CargosCodigo[0];
                     pr_default.close(5);
                     pr_default.SmartCacheProvider.SetUpdated("Cargos");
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
               Load055( ) ;
            }
            EndLevel055( ) ;
         }
         CloseExtendedTableCursors055( ) ;
      }

      protected void Update055( )
      {
         BeforeValidate055( ) ;
         if ( AnyError == 0 )
         {
            CheckExtendedTable055( ) ;
         }
         if ( AnyError == 0 )
         {
            CheckOptimisticConcurrency055( ) ;
            if ( AnyError == 0 )
            {
               AfterConfirm055( ) ;
               if ( AnyError == 0 )
               {
                  BeforeUpdate055( ) ;
                  if ( AnyError == 0 )
                  {
                     /* Using cursor BC00058 */
                     pr_default.execute(6, new Object[] {A16CargosCargo, A17CargosCodigo});
                     pr_default.close(6);
                     pr_default.SmartCacheProvider.SetUpdated("Cargos");
                     if ( (pr_default.getStatus(6) == 103) )
                     {
                        GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"Cargos"}), "RecordIsLocked", 1, "");
                        AnyError = 1;
                     }
                     DeferredUpdate055( ) ;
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
            EndLevel055( ) ;
         }
         CloseExtendedTableCursors055( ) ;
      }

      protected void DeferredUpdate055( )
      {
      }

      protected void delete( )
      {
         Gx_mode = "DLT";
         BeforeValidate055( ) ;
         if ( AnyError == 0 )
         {
            CheckOptimisticConcurrency055( ) ;
         }
         if ( AnyError == 0 )
         {
            OnDeleteControls055( ) ;
            AfterConfirm055( ) ;
            if ( AnyError == 0 )
            {
               BeforeDelete055( ) ;
               if ( AnyError == 0 )
               {
                  /* No cascading delete specified. */
                  /* Using cursor BC00059 */
                  pr_default.execute(7, new Object[] {A17CargosCodigo});
                  pr_default.close(7);
                  pr_default.SmartCacheProvider.SetUpdated("Cargos");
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
         sMode5 = Gx_mode;
         Gx_mode = "DLT";
         EndLevel055( ) ;
         Gx_mode = sMode5;
      }

      protected void OnDeleteControls055( )
      {
         standaloneModal( ) ;
         /* No delete mode formulas found. */
         if ( AnyError == 0 )
         {
            /* Using cursor BC000510 */
            pr_default.execute(8, new Object[] {A17CargosCodigo});
            if ( (pr_default.getStatus(8) != 101) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_del", new   object[]  {"Empleados"}), "CannotDeleteReferencedRecord", 1, "");
               AnyError = 1;
            }
            pr_default.close(8);
         }
      }

      protected void EndLevel055( )
      {
         if ( ! IsIns( ) )
         {
            pr_default.close(0);
         }
         if ( AnyError == 0 )
         {
            BeforeComplete055( ) ;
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

      public void ScanKeyStart055( )
      {
         /* Scan By routine */
         /* Using cursor BC000511 */
         pr_default.execute(9, new Object[] {A17CargosCodigo});
         RcdFound5 = 0;
         if ( (pr_default.getStatus(9) != 101) )
         {
            RcdFound5 = 1;
            A17CargosCodigo = BC000511_A17CargosCodigo[0];
            A16CargosCargo = BC000511_A16CargosCargo[0];
         }
         /* Load Subordinate Levels */
      }

      protected void ScanKeyNext055( )
      {
         /* Scan next routine */
         pr_default.readNext(9);
         RcdFound5 = 0;
         ScanKeyLoad055( ) ;
      }

      protected void ScanKeyLoad055( )
      {
         sMode5 = Gx_mode;
         Gx_mode = "DSP";
         if ( (pr_default.getStatus(9) != 101) )
         {
            RcdFound5 = 1;
            A17CargosCodigo = BC000511_A17CargosCodigo[0];
            A16CargosCargo = BC000511_A16CargosCargo[0];
         }
         Gx_mode = sMode5;
      }

      protected void ScanKeyEnd055( )
      {
         pr_default.close(9);
      }

      protected void AfterConfirm055( )
      {
         /* After Confirm Rules */
      }

      protected void BeforeInsert055( )
      {
         /* Before Insert Rules */
      }

      protected void BeforeUpdate055( )
      {
         /* Before Update Rules */
      }

      protected void BeforeDelete055( )
      {
         /* Before Delete Rules */
      }

      protected void BeforeComplete055( )
      {
         /* Before Complete Rules */
      }

      protected void BeforeValidate055( )
      {
         /* Before Validate Rules */
      }

      protected void DisableAttributes055( )
      {
      }

      protected void send_integrity_lvl_hashes055( )
      {
      }

      protected void AddRow055( )
      {
         VarsToRow5( bcCargos) ;
      }

      protected void ReadRow055( )
      {
         RowToVars5( bcCargos, 1) ;
      }

      protected void InitializeNonKey055( )
      {
         A16CargosCargo = "";
         Z16CargosCargo = "";
      }

      protected void InitAll055( )
      {
         A17CargosCodigo = 0;
         InitializeNonKey055( ) ;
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

      public void VarsToRow5( SdtCargos obj5 )
      {
         obj5.gxTpr_Mode = Gx_mode;
         obj5.gxTpr_Cargoscargo = A16CargosCargo;
         obj5.gxTpr_Cargoscodigo = A17CargosCodigo;
         obj5.gxTpr_Cargoscodigo_Z = Z17CargosCodigo;
         obj5.gxTpr_Cargoscargo_Z = Z16CargosCargo;
         obj5.gxTpr_Mode = Gx_mode;
         return  ;
      }

      public void KeyVarsToRow5( SdtCargos obj5 )
      {
         obj5.gxTpr_Cargoscodigo = A17CargosCodigo;
         return  ;
      }

      public void RowToVars5( SdtCargos obj5 ,
                              int forceLoad )
      {
         Gx_mode = obj5.gxTpr_Mode;
         A16CargosCargo = obj5.gxTpr_Cargoscargo;
         A17CargosCodigo = obj5.gxTpr_Cargoscodigo;
         Z17CargosCodigo = obj5.gxTpr_Cargoscodigo_Z;
         Z16CargosCargo = obj5.gxTpr_Cargoscargo_Z;
         Gx_mode = obj5.gxTpr_Mode;
         return  ;
      }

      public void LoadKey( Object[] obj )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         A17CargosCodigo = (int)getParm(obj,0);
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         InitializeNonKey055( ) ;
         ScanKeyStart055( ) ;
         if ( RcdFound5 == 0 )
         {
            Gx_mode = "INS";
         }
         else
         {
            Gx_mode = "UPD";
            Z17CargosCodigo = A17CargosCodigo;
         }
         ZM055( -2) ;
         OnLoadActions055( ) ;
         AddRow055( ) ;
         ScanKeyEnd055( ) ;
         if ( RcdFound5 == 0 )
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
         RowToVars5( bcCargos, 0) ;
         ScanKeyStart055( ) ;
         if ( RcdFound5 == 0 )
         {
            Gx_mode = "INS";
         }
         else
         {
            Gx_mode = "UPD";
            Z17CargosCodigo = A17CargosCodigo;
         }
         ZM055( -2) ;
         OnLoadActions055( ) ;
         AddRow055( ) ;
         ScanKeyEnd055( ) ;
         if ( RcdFound5 == 0 )
         {
            GX_msglist.addItem(context.GetMessage( "GXM_keynfound", ""), "PrimaryKeyNotFound", 1, "");
            AnyError = 1;
         }
         context.GX_msglist = BackMsgLst;
      }

      protected void SaveImpl( )
      {
         GetKey055( ) ;
         if ( IsIns( ) )
         {
            /* Insert record */
            Insert055( ) ;
         }
         else
         {
            if ( RcdFound5 == 1 )
            {
               if ( A17CargosCodigo != Z17CargosCodigo )
               {
                  A17CargosCodigo = Z17CargosCodigo;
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
                  Update055( ) ;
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
                  if ( A17CargosCodigo != Z17CargosCodigo )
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
                        Insert055( ) ;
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
                        Insert055( ) ;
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
         RowToVars5( bcCargos, 1) ;
         SaveImpl( ) ;
         VarsToRow5( bcCargos) ;
         context.GX_msglist = BackMsgLst;
         return  ;
      }

      public bool Insert( )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         RowToVars5( bcCargos, 1) ;
         Gx_mode = "INS";
         /* Insert record */
         Insert055( ) ;
         AfterTrn( ) ;
         VarsToRow5( bcCargos) ;
         context.GX_msglist = BackMsgLst;
         return (AnyError==0) ;
      }

      protected void UpdateImpl( )
      {
         if ( IsUpd( ) )
         {
            SaveImpl( ) ;
            VarsToRow5( bcCargos) ;
         }
         else
         {
            SdtCargos auxBC = new SdtCargos(context);
            IGxSilentTrn auxTrn = auxBC.getTransaction();
            auxBC.Load(A17CargosCodigo);
            if ( auxTrn.Errors() == 0 )
            {
               auxBC.UpdateDirties(bcCargos);
               auxBC.Save();
               bcCargos.Copy((GxSilentTrnSdt)(auxBC));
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
         RowToVars5( bcCargos, 1) ;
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
         RowToVars5( bcCargos, 1) ;
         Gx_mode = "INS";
         /* Insert record */
         Insert055( ) ;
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
               VarsToRow5( bcCargos) ;
            }
         }
         else
         {
            AfterTrn( ) ;
            VarsToRow5( bcCargos) ;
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
         RowToVars5( bcCargos, 0) ;
         GetKey055( ) ;
         if ( RcdFound5 == 1 )
         {
            if ( IsIns( ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_noupdate", ""), "DuplicatePrimaryKey", 1, "");
               AnyError = 1;
            }
            else if ( A17CargosCodigo != Z17CargosCodigo )
            {
               A17CargosCodigo = Z17CargosCodigo;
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
            if ( A17CargosCodigo != Z17CargosCodigo )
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
         context.RollbackDataStores("cargos_bc",pr_default);
         VarsToRow5( bcCargos) ;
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
         Gx_mode = bcCargos.gxTpr_Mode;
         return Gx_mode ;
      }

      public void SetMode( string lMode )
      {
         Gx_mode = lMode;
         bcCargos.gxTpr_Mode = Gx_mode;
         return  ;
      }

      public void SetSDT( GxSilentTrnSdt sdt ,
                          short sdtToBc )
      {
         if ( sdt != bcCargos )
         {
            bcCargos = (SdtCargos)(sdt);
            if ( StringUtil.StrCmp(bcCargos.gxTpr_Mode, "") == 0 )
            {
               bcCargos.gxTpr_Mode = "INS";
            }
            if ( sdtToBc == 1 )
            {
               VarsToRow5( bcCargos) ;
            }
            else
            {
               RowToVars5( bcCargos, 1) ;
            }
         }
         else
         {
            if ( StringUtil.StrCmp(bcCargos.gxTpr_Mode, "") == 0 )
            {
               bcCargos.gxTpr_Mode = "INS";
            }
         }
         return  ;
      }

      public void ReloadFromSDT( )
      {
         RowToVars5( bcCargos, 1) ;
         return  ;
      }

      public void ForceCommitOnExit( )
      {
         return  ;
      }

      public SdtCargos Cargos_BC
      {
         get {
            return bcCargos ;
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
         BC00054_A17CargosCodigo = new int[1] ;
         BC00054_A16CargosCargo = new string[] {""} ;
         A16CargosCargo = "";
         gx_restcollection = new GXBCCollection<SdtCargos>( context, "Cargos", "Farmacia");
         sMode5 = "";
         Gx_mode = "";
         endTrnMsgTxt = "";
         endTrnMsgCod = "";
         Z16CargosCargo = "";
         BC00055_A17CargosCodigo = new int[1] ;
         BC00055_A16CargosCargo = new string[] {""} ;
         BC00056_A17CargosCodigo = new int[1] ;
         BC00053_A17CargosCodigo = new int[1] ;
         BC00053_A16CargosCargo = new string[] {""} ;
         BC00052_A17CargosCodigo = new int[1] ;
         BC00052_A16CargosCargo = new string[] {""} ;
         BC00057_A17CargosCodigo = new int[1] ;
         BC000510_A12EmpleadosCodigo = new int[1] ;
         BC000511_A17CargosCodigo = new int[1] ;
         BC000511_A16CargosCargo = new string[] {""} ;
         BackMsgLst = new msglist();
         LclMsgLst = new msglist();
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.cargos_bc__default(),
            new Object[][] {
                new Object[] {
               BC00052_A17CargosCodigo, BC00052_A16CargosCargo
               }
               , new Object[] {
               BC00053_A17CargosCodigo, BC00053_A16CargosCargo
               }
               , new Object[] {
               BC00054_A17CargosCodigo, BC00054_A16CargosCargo
               }
               , new Object[] {
               BC00055_A17CargosCodigo, BC00055_A16CargosCargo
               }
               , new Object[] {
               BC00056_A17CargosCodigo
               }
               , new Object[] {
               BC00057_A17CargosCodigo
               }
               , new Object[] {
               }
               , new Object[] {
               }
               , new Object[] {
               BC000510_A12EmpleadosCodigo
               }
               , new Object[] {
               BC000511_A17CargosCodigo, BC000511_A16CargosCargo
               }
            }
         );
         INITTRN();
         /* Execute Start event if defined. */
         /* Execute user event: Start */
         E12052 ();
         standaloneNotModal( ) ;
      }

      private short AnyError ;
      private short RcdFound5 ;
      private int trnEnded ;
      private int Start ;
      private int Count ;
      private int GXPagingFrom5 ;
      private int GXPagingTo5 ;
      private int A17CargosCodigo ;
      private int Z17CargosCodigo ;
      private string A16CargosCargo ;
      private string sMode5 ;
      private string Gx_mode ;
      private string endTrnMsgTxt ;
      private string endTrnMsgCod ;
      private string Z16CargosCargo ;
      private bool returnInSub ;
      private IGxDataStore dsDefault ;
      private SdtCargos bcCargos ;
      private IDataStoreProvider pr_default ;
      private int[] BC00054_A17CargosCodigo ;
      private string[] BC00054_A16CargosCargo ;
      private SdtCargos gx_sdt_item ;
      private GXBCCollection<SdtCargos> gx_restcollection ;
      private int[] BC00055_A17CargosCodigo ;
      private string[] BC00055_A16CargosCargo ;
      private int[] BC00056_A17CargosCodigo ;
      private int[] BC00053_A17CargosCodigo ;
      private string[] BC00053_A16CargosCargo ;
      private int[] BC00052_A17CargosCodigo ;
      private string[] BC00052_A16CargosCargo ;
      private int[] BC00057_A17CargosCodigo ;
      private int[] BC000510_A12EmpleadosCodigo ;
      private int[] BC000511_A17CargosCodigo ;
      private string[] BC000511_A16CargosCargo ;
      private msglist BackMsgLst ;
      private msglist LclMsgLst ;
   }

   public class cargos_bc__default : DataStoreHelperBase, IDataStoreHelper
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
          Object[] prmBC00052;
          prmBC00052 = new Object[] {
          new ParDef("@CargosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00053;
          prmBC00053 = new Object[] {
          new ParDef("@CargosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00054;
          prmBC00054 = new Object[] {
          new ParDef("@GXPagingFrom5",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo5",GXType.Int32,9,0)
          };
          Object[] prmBC00055;
          prmBC00055 = new Object[] {
          new ParDef("@CargosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00056;
          prmBC00056 = new Object[] {
          new ParDef("@CargosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00057;
          prmBC00057 = new Object[] {
          new ParDef("@CargosCargo",GXType.NChar,30,0)
          };
          Object[] prmBC00058;
          prmBC00058 = new Object[] {
          new ParDef("@CargosCargo",GXType.NChar,30,0) ,
          new ParDef("@CargosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00059;
          prmBC00059 = new Object[] {
          new ParDef("@CargosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC000510;
          prmBC000510 = new Object[] {
          new ParDef("@CargosCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC000511;
          prmBC000511 = new Object[] {
          new ParDef("@CargosCodigo",GXType.Int32,8,0)
          };
          def= new CursorDef[] {
              new CursorDef("BC00052", "SELECT [CargosCodigo], [CargosCargo] FROM [Cargos] WITH (UPDLOCK) WHERE [CargosCodigo] = @CargosCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00052,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00053", "SELECT [CargosCodigo], [CargosCargo] FROM [Cargos] WHERE [CargosCodigo] = @CargosCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00053,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00054", "SELECT TM1.[CargosCodigo], TM1.[CargosCargo] FROM [Cargos] TM1 ORDER BY TM1.[CargosCodigo]  OFFSET @GXPagingFrom5 ROWS FETCH NEXT CAST((SELECT CASE WHEN @GXPagingTo5 > 0 THEN @GXPagingTo5 ELSE 1e9 END) AS INTEGER) ROWS ONLY",true, GxErrorMask.GX_NOMASK, false, this,prmBC00054,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00055", "SELECT TM1.[CargosCodigo], TM1.[CargosCargo] FROM [Cargos] TM1 WHERE TM1.[CargosCodigo] = @CargosCodigo ORDER BY TM1.[CargosCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmBC00055,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00056", "SELECT [CargosCodigo] FROM [Cargos] WHERE [CargosCodigo] = @CargosCodigo  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmBC00056,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00057", "INSERT INTO [Cargos]([CargosCargo]) VALUES(@CargosCargo); SELECT SCOPE_IDENTITY()",true, GxErrorMask.GX_NOMASK, false, this,prmBC00057,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("BC00058", "UPDATE [Cargos] SET [CargosCargo]=@CargosCargo  WHERE [CargosCodigo] = @CargosCodigo", GxErrorMask.GX_NOMASK,prmBC00058)
             ,new CursorDef("BC00059", "DELETE FROM [Cargos]  WHERE [CargosCodigo] = @CargosCodigo", GxErrorMask.GX_NOMASK,prmBC00059)
             ,new CursorDef("BC000510", "SELECT TOP 1 [EmpleadosCodigo] FROM [Empleados] WHERE [CargosCodigo] = @CargosCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC000510,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("BC000511", "SELECT TM1.[CargosCodigo], TM1.[CargosCargo] FROM [Cargos] TM1 WHERE TM1.[CargosCodigo] = @CargosCodigo ORDER BY TM1.[CargosCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmBC000511,100, GxCacheFrequency.OFF ,true,false )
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
                return;
             case 1 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                return;
             case 2 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                return;
             case 3 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                return;
             case 4 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 5 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 8 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 9 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                return;
       }
    }

 }

}
