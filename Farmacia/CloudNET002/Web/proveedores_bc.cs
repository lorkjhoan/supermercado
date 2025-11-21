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
   public class proveedores_bc : GxSilentTrn, IGxSilentTrn
   {
      public proveedores_bc( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("Farmacia", true);
      }

      public proveedores_bc( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      protected void INITTRN( )
      {
      }

      public GXBCCollection<SdtProveedores> GetAll( int Start ,
                                                    int Count )
      {
         GXPagingFrom7 = Start;
         GXPagingTo7 = Count;
         /* Using cursor BC00064 */
         pr_default.execute(2, new Object[] {GXPagingFrom7, GXPagingTo7});
         RcdFound7 = 0;
         if ( (pr_default.getStatus(2) != 101) )
         {
            RcdFound7 = 1;
            A23ProveedoresCodigo = BC00064_A23ProveedoresCodigo[0];
            A24ProveedoresNombre = BC00064_A24ProveedoresNombre[0];
            A25ProveedoresTelefono = BC00064_A25ProveedoresTelefono[0];
            A26ProveedoresCorreo = BC00064_A26ProveedoresCorreo[0];
            A27ProveedoresDireccion = BC00064_A27ProveedoresDireccion[0];
         }
         bcProveedores = new SdtProveedores(context);
         gx_restcollection.Clear();
         while ( RcdFound7 != 0 )
         {
            OnLoadActions067( ) ;
            AddRow067( ) ;
            gx_sdt_item = (SdtProveedores)(bcProveedores.Clone());
            gx_restcollection.Add(gx_sdt_item, 0);
            pr_default.readNext(2);
            RcdFound7 = 0;
            sMode7 = Gx_mode;
            Gx_mode = "DSP";
            if ( (pr_default.getStatus(2) != 101) )
            {
               RcdFound7 = 1;
               A23ProveedoresCodigo = BC00064_A23ProveedoresCodigo[0];
               A24ProveedoresNombre = BC00064_A24ProveedoresNombre[0];
               A25ProveedoresTelefono = BC00064_A25ProveedoresTelefono[0];
               A26ProveedoresCorreo = BC00064_A26ProveedoresCorreo[0];
               A27ProveedoresDireccion = BC00064_A27ProveedoresDireccion[0];
            }
            Gx_mode = sMode7;
         }
         pr_default.close(2);
         /* Load Subordinate Levels */
         return gx_restcollection ;
      }

      protected void SETSEUDOVARS( )
      {
         ZM067( 0) ;
      }

      public void GetInsDefault( )
      {
         ReadRow067( ) ;
         standaloneNotModal( ) ;
         InitializeNonKey067( ) ;
         standaloneModal( ) ;
         AddRow067( ) ;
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
            E11062 ();
            trnEnded = 0;
            standaloneNotModal( ) ;
            standaloneModal( ) ;
            if ( IsIns( )  )
            {
               Z23ProveedoresCodigo = A23ProveedoresCodigo;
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

      protected void CONFIRM_060( )
      {
         BeforeValidate067( ) ;
         if ( AnyError == 0 )
         {
            if ( IsDlt( ) )
            {
               OnDeleteControls067( ) ;
            }
            else
            {
               CheckExtendedTable067( ) ;
               if ( AnyError == 0 )
               {
               }
               CloseExtendedTableCursors067( ) ;
            }
         }
         if ( AnyError == 0 )
         {
         }
      }

      protected void E12062( )
      {
         /* Start Routine */
         returnInSub = false;
      }

      protected void E11062( )
      {
         /* After Trn Routine */
         returnInSub = false;
      }

      protected void ZM067( short GX_JID )
      {
         if ( ( GX_JID == 2 ) || ( GX_JID == 0 ) )
         {
            Z24ProveedoresNombre = A24ProveedoresNombre;
            Z25ProveedoresTelefono = A25ProveedoresTelefono;
            Z26ProveedoresCorreo = A26ProveedoresCorreo;
            Z27ProveedoresDireccion = A27ProveedoresDireccion;
         }
         if ( GX_JID == -2 )
         {
            Z23ProveedoresCodigo = A23ProveedoresCodigo;
            Z24ProveedoresNombre = A24ProveedoresNombre;
            Z25ProveedoresTelefono = A25ProveedoresTelefono;
            Z26ProveedoresCorreo = A26ProveedoresCorreo;
            Z27ProveedoresDireccion = A27ProveedoresDireccion;
         }
      }

      protected void standaloneNotModal( )
      {
      }

      protected void standaloneModal( )
      {
      }

      protected void Load067( )
      {
         /* Using cursor BC00065 */
         pr_default.execute(3, new Object[] {A23ProveedoresCodigo});
         if ( (pr_default.getStatus(3) != 101) )
         {
            RcdFound7 = 1;
            A24ProveedoresNombre = BC00065_A24ProveedoresNombre[0];
            A25ProveedoresTelefono = BC00065_A25ProveedoresTelefono[0];
            A26ProveedoresCorreo = BC00065_A26ProveedoresCorreo[0];
            A27ProveedoresDireccion = BC00065_A27ProveedoresDireccion[0];
            ZM067( -2) ;
         }
         pr_default.close(3);
         OnLoadActions067( ) ;
      }

      protected void OnLoadActions067( )
      {
      }

      protected void CheckExtendedTable067( )
      {
         standaloneModal( ) ;
         if ( String.IsNullOrEmpty(StringUtil.RTrim( A24ProveedoresNombre)) )
         {
            GX_msglist.addItem("El nombre del proveedor no puede estar vacio", 1, "");
            AnyError = 1;
         }
      }

      protected void CloseExtendedTableCursors067( )
      {
      }

      protected void enableDisable( )
      {
      }

      protected void GetKey067( )
      {
         /* Using cursor BC00066 */
         pr_default.execute(4, new Object[] {A23ProveedoresCodigo});
         if ( (pr_default.getStatus(4) != 101) )
         {
            RcdFound7 = 1;
         }
         else
         {
            RcdFound7 = 0;
         }
         pr_default.close(4);
      }

      protected void getByPrimaryKey( )
      {
         /* Using cursor BC00063 */
         pr_default.execute(1, new Object[] {A23ProveedoresCodigo});
         if ( (pr_default.getStatus(1) != 101) )
         {
            ZM067( 2) ;
            RcdFound7 = 1;
            A23ProveedoresCodigo = BC00063_A23ProveedoresCodigo[0];
            A24ProveedoresNombre = BC00063_A24ProveedoresNombre[0];
            A25ProveedoresTelefono = BC00063_A25ProveedoresTelefono[0];
            A26ProveedoresCorreo = BC00063_A26ProveedoresCorreo[0];
            A27ProveedoresDireccion = BC00063_A27ProveedoresDireccion[0];
            Z23ProveedoresCodigo = A23ProveedoresCodigo;
            sMode7 = Gx_mode;
            Gx_mode = "DSP";
            standaloneModal( ) ;
            Load067( ) ;
            if ( AnyError == 1 )
            {
               RcdFound7 = 0;
               InitializeNonKey067( ) ;
            }
            Gx_mode = sMode7;
         }
         else
         {
            RcdFound7 = 0;
            InitializeNonKey067( ) ;
            sMode7 = Gx_mode;
            Gx_mode = "DSP";
            standaloneModal( ) ;
            Gx_mode = sMode7;
         }
         pr_default.close(1);
      }

      protected void getEqualNoModal( )
      {
         GetKey067( ) ;
         if ( RcdFound7 == 0 )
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
         CONFIRM_060( ) ;
      }

      protected void update_Check( )
      {
         insert_Check( ) ;
      }

      protected void delete_Check( )
      {
         insert_Check( ) ;
      }

      protected void CheckOptimisticConcurrency067( )
      {
         if ( ! IsIns( ) )
         {
            /* Using cursor BC00062 */
            pr_default.execute(0, new Object[] {A23ProveedoresCodigo});
            if ( (pr_default.getStatus(0) == 103) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"Proveedores"}), "RecordIsLocked", 1, "");
               AnyError = 1;
               return  ;
            }
            if ( (pr_default.getStatus(0) == 101) || ( StringUtil.StrCmp(Z24ProveedoresNombre, BC00062_A24ProveedoresNombre[0]) != 0 ) || ( StringUtil.StrCmp(Z25ProveedoresTelefono, BC00062_A25ProveedoresTelefono[0]) != 0 ) || ( StringUtil.StrCmp(Z26ProveedoresCorreo, BC00062_A26ProveedoresCorreo[0]) != 0 ) || ( StringUtil.StrCmp(Z27ProveedoresDireccion, BC00062_A27ProveedoresDireccion[0]) != 0 ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_waschg", new   object[]  {"Proveedores"}), "RecordWasChanged", 1, "");
               AnyError = 1;
               return  ;
            }
         }
      }

      protected void Insert067( )
      {
         BeforeValidate067( ) ;
         if ( AnyError == 0 )
         {
            CheckExtendedTable067( ) ;
         }
         if ( AnyError == 0 )
         {
            ZM067( 0) ;
            CheckOptimisticConcurrency067( ) ;
            if ( AnyError == 0 )
            {
               AfterConfirm067( ) ;
               if ( AnyError == 0 )
               {
                  BeforeInsert067( ) ;
                  if ( AnyError == 0 )
                  {
                     /* Using cursor BC00067 */
                     pr_default.execute(5, new Object[] {A24ProveedoresNombre, A25ProveedoresTelefono, A26ProveedoresCorreo, A27ProveedoresDireccion});
                     A23ProveedoresCodigo = BC00067_A23ProveedoresCodigo[0];
                     pr_default.close(5);
                     pr_default.SmartCacheProvider.SetUpdated("Proveedores");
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
               Load067( ) ;
            }
            EndLevel067( ) ;
         }
         CloseExtendedTableCursors067( ) ;
      }

      protected void Update067( )
      {
         BeforeValidate067( ) ;
         if ( AnyError == 0 )
         {
            CheckExtendedTable067( ) ;
         }
         if ( AnyError == 0 )
         {
            CheckOptimisticConcurrency067( ) ;
            if ( AnyError == 0 )
            {
               AfterConfirm067( ) ;
               if ( AnyError == 0 )
               {
                  BeforeUpdate067( ) ;
                  if ( AnyError == 0 )
                  {
                     /* Using cursor BC00068 */
                     pr_default.execute(6, new Object[] {A24ProveedoresNombre, A25ProveedoresTelefono, A26ProveedoresCorreo, A27ProveedoresDireccion, A23ProveedoresCodigo});
                     pr_default.close(6);
                     pr_default.SmartCacheProvider.SetUpdated("Proveedores");
                     if ( (pr_default.getStatus(6) == 103) )
                     {
                        GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"Proveedores"}), "RecordIsLocked", 1, "");
                        AnyError = 1;
                     }
                     DeferredUpdate067( ) ;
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
            EndLevel067( ) ;
         }
         CloseExtendedTableCursors067( ) ;
      }

      protected void DeferredUpdate067( )
      {
      }

      protected void delete( )
      {
         Gx_mode = "DLT";
         BeforeValidate067( ) ;
         if ( AnyError == 0 )
         {
            CheckOptimisticConcurrency067( ) ;
         }
         if ( AnyError == 0 )
         {
            OnDeleteControls067( ) ;
            AfterConfirm067( ) ;
            if ( AnyError == 0 )
            {
               BeforeDelete067( ) ;
               if ( AnyError == 0 )
               {
                  /* No cascading delete specified. */
                  /* Using cursor BC00069 */
                  pr_default.execute(7, new Object[] {A23ProveedoresCodigo});
                  pr_default.close(7);
                  pr_default.SmartCacheProvider.SetUpdated("Proveedores");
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
         sMode7 = Gx_mode;
         Gx_mode = "DLT";
         EndLevel067( ) ;
         Gx_mode = sMode7;
      }

      protected void OnDeleteControls067( )
      {
         standaloneModal( ) ;
         /* No delete mode formulas found. */
         if ( AnyError == 0 )
         {
            /* Using cursor BC000610 */
            pr_default.execute(8, new Object[] {A23ProveedoresCodigo});
            if ( (pr_default.getStatus(8) != 101) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_del", new   object[]  {"Producto"}), "CannotDeleteReferencedRecord", 1, "");
               AnyError = 1;
            }
            pr_default.close(8);
         }
      }

      protected void EndLevel067( )
      {
         if ( ! IsIns( ) )
         {
            pr_default.close(0);
         }
         if ( AnyError == 0 )
         {
            BeforeComplete067( ) ;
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

      public void ScanKeyStart067( )
      {
         /* Scan By routine */
         /* Using cursor BC000611 */
         pr_default.execute(9, new Object[] {A23ProveedoresCodigo});
         RcdFound7 = 0;
         if ( (pr_default.getStatus(9) != 101) )
         {
            RcdFound7 = 1;
            A23ProveedoresCodigo = BC000611_A23ProveedoresCodigo[0];
            A24ProveedoresNombre = BC000611_A24ProveedoresNombre[0];
            A25ProveedoresTelefono = BC000611_A25ProveedoresTelefono[0];
            A26ProveedoresCorreo = BC000611_A26ProveedoresCorreo[0];
            A27ProveedoresDireccion = BC000611_A27ProveedoresDireccion[0];
         }
         /* Load Subordinate Levels */
      }

      protected void ScanKeyNext067( )
      {
         /* Scan next routine */
         pr_default.readNext(9);
         RcdFound7 = 0;
         ScanKeyLoad067( ) ;
      }

      protected void ScanKeyLoad067( )
      {
         sMode7 = Gx_mode;
         Gx_mode = "DSP";
         if ( (pr_default.getStatus(9) != 101) )
         {
            RcdFound7 = 1;
            A23ProveedoresCodigo = BC000611_A23ProveedoresCodigo[0];
            A24ProveedoresNombre = BC000611_A24ProveedoresNombre[0];
            A25ProveedoresTelefono = BC000611_A25ProveedoresTelefono[0];
            A26ProveedoresCorreo = BC000611_A26ProveedoresCorreo[0];
            A27ProveedoresDireccion = BC000611_A27ProveedoresDireccion[0];
         }
         Gx_mode = sMode7;
      }

      protected void ScanKeyEnd067( )
      {
         pr_default.close(9);
      }

      protected void AfterConfirm067( )
      {
         /* After Confirm Rules */
      }

      protected void BeforeInsert067( )
      {
         /* Before Insert Rules */
      }

      protected void BeforeUpdate067( )
      {
         /* Before Update Rules */
      }

      protected void BeforeDelete067( )
      {
         /* Before Delete Rules */
      }

      protected void BeforeComplete067( )
      {
         /* Before Complete Rules */
      }

      protected void BeforeValidate067( )
      {
         /* Before Validate Rules */
      }

      protected void DisableAttributes067( )
      {
      }

      protected void send_integrity_lvl_hashes067( )
      {
      }

      protected void AddRow067( )
      {
         VarsToRow7( bcProveedores) ;
      }

      protected void ReadRow067( )
      {
         RowToVars7( bcProveedores, 1) ;
      }

      protected void InitializeNonKey067( )
      {
         A24ProveedoresNombre = "";
         A25ProveedoresTelefono = "";
         A26ProveedoresCorreo = "";
         A27ProveedoresDireccion = "";
         Z24ProveedoresNombre = "";
         Z25ProveedoresTelefono = "";
         Z26ProveedoresCorreo = "";
         Z27ProveedoresDireccion = "";
      }

      protected void InitAll067( )
      {
         A23ProveedoresCodigo = 0;
         InitializeNonKey067( ) ;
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

      public void VarsToRow7( SdtProveedores obj7 )
      {
         obj7.gxTpr_Mode = Gx_mode;
         obj7.gxTpr_Proveedoresnombre = A24ProveedoresNombre;
         obj7.gxTpr_Proveedorestelefono = A25ProveedoresTelefono;
         obj7.gxTpr_Proveedorescorreo = A26ProveedoresCorreo;
         obj7.gxTpr_Proveedoresdireccion = A27ProveedoresDireccion;
         obj7.gxTpr_Proveedorescodigo = A23ProveedoresCodigo;
         obj7.gxTpr_Proveedorescodigo_Z = Z23ProveedoresCodigo;
         obj7.gxTpr_Proveedoresnombre_Z = Z24ProveedoresNombre;
         obj7.gxTpr_Proveedorestelefono_Z = Z25ProveedoresTelefono;
         obj7.gxTpr_Proveedorescorreo_Z = Z26ProveedoresCorreo;
         obj7.gxTpr_Proveedoresdireccion_Z = Z27ProveedoresDireccion;
         obj7.gxTpr_Mode = Gx_mode;
         return  ;
      }

      public void KeyVarsToRow7( SdtProveedores obj7 )
      {
         obj7.gxTpr_Proveedorescodigo = A23ProveedoresCodigo;
         return  ;
      }

      public void RowToVars7( SdtProveedores obj7 ,
                              int forceLoad )
      {
         Gx_mode = obj7.gxTpr_Mode;
         A24ProveedoresNombre = obj7.gxTpr_Proveedoresnombre;
         A25ProveedoresTelefono = obj7.gxTpr_Proveedorestelefono;
         A26ProveedoresCorreo = obj7.gxTpr_Proveedorescorreo;
         A27ProveedoresDireccion = obj7.gxTpr_Proveedoresdireccion;
         A23ProveedoresCodigo = obj7.gxTpr_Proveedorescodigo;
         Z23ProveedoresCodigo = obj7.gxTpr_Proveedorescodigo_Z;
         Z24ProveedoresNombre = obj7.gxTpr_Proveedoresnombre_Z;
         Z25ProveedoresTelefono = obj7.gxTpr_Proveedorestelefono_Z;
         Z26ProveedoresCorreo = obj7.gxTpr_Proveedorescorreo_Z;
         Z27ProveedoresDireccion = obj7.gxTpr_Proveedoresdireccion_Z;
         Gx_mode = obj7.gxTpr_Mode;
         return  ;
      }

      public void LoadKey( Object[] obj )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         A23ProveedoresCodigo = (int)getParm(obj,0);
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         InitializeNonKey067( ) ;
         ScanKeyStart067( ) ;
         if ( RcdFound7 == 0 )
         {
            Gx_mode = "INS";
         }
         else
         {
            Gx_mode = "UPD";
            Z23ProveedoresCodigo = A23ProveedoresCodigo;
         }
         ZM067( -2) ;
         OnLoadActions067( ) ;
         AddRow067( ) ;
         ScanKeyEnd067( ) ;
         if ( RcdFound7 == 0 )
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
         RowToVars7( bcProveedores, 0) ;
         ScanKeyStart067( ) ;
         if ( RcdFound7 == 0 )
         {
            Gx_mode = "INS";
         }
         else
         {
            Gx_mode = "UPD";
            Z23ProveedoresCodigo = A23ProveedoresCodigo;
         }
         ZM067( -2) ;
         OnLoadActions067( ) ;
         AddRow067( ) ;
         ScanKeyEnd067( ) ;
         if ( RcdFound7 == 0 )
         {
            GX_msglist.addItem(context.GetMessage( "GXM_keynfound", ""), "PrimaryKeyNotFound", 1, "");
            AnyError = 1;
         }
         context.GX_msglist = BackMsgLst;
      }

      protected void SaveImpl( )
      {
         GetKey067( ) ;
         if ( IsIns( ) )
         {
            /* Insert record */
            Insert067( ) ;
         }
         else
         {
            if ( RcdFound7 == 1 )
            {
               if ( A23ProveedoresCodigo != Z23ProveedoresCodigo )
               {
                  A23ProveedoresCodigo = Z23ProveedoresCodigo;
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
                  Update067( ) ;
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
                  if ( A23ProveedoresCodigo != Z23ProveedoresCodigo )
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
                        Insert067( ) ;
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
                        Insert067( ) ;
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
         RowToVars7( bcProveedores, 1) ;
         SaveImpl( ) ;
         VarsToRow7( bcProveedores) ;
         context.GX_msglist = BackMsgLst;
         return  ;
      }

      public bool Insert( )
      {
         BackMsgLst = context.GX_msglist;
         context.GX_msglist = LclMsgLst;
         AnyError = 0;
         context.GX_msglist.removeAllItems();
         RowToVars7( bcProveedores, 1) ;
         Gx_mode = "INS";
         /* Insert record */
         Insert067( ) ;
         AfterTrn( ) ;
         VarsToRow7( bcProveedores) ;
         context.GX_msglist = BackMsgLst;
         return (AnyError==0) ;
      }

      protected void UpdateImpl( )
      {
         if ( IsUpd( ) )
         {
            SaveImpl( ) ;
            VarsToRow7( bcProveedores) ;
         }
         else
         {
            SdtProveedores auxBC = new SdtProveedores(context);
            IGxSilentTrn auxTrn = auxBC.getTransaction();
            auxBC.Load(A23ProveedoresCodigo);
            if ( auxTrn.Errors() == 0 )
            {
               auxBC.UpdateDirties(bcProveedores);
               auxBC.Save();
               bcProveedores.Copy((GxSilentTrnSdt)(auxBC));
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
         RowToVars7( bcProveedores, 1) ;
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
         RowToVars7( bcProveedores, 1) ;
         Gx_mode = "INS";
         /* Insert record */
         Insert067( ) ;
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
               VarsToRow7( bcProveedores) ;
            }
         }
         else
         {
            AfterTrn( ) ;
            VarsToRow7( bcProveedores) ;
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
         RowToVars7( bcProveedores, 0) ;
         GetKey067( ) ;
         if ( RcdFound7 == 1 )
         {
            if ( IsIns( ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_noupdate", ""), "DuplicatePrimaryKey", 1, "");
               AnyError = 1;
            }
            else if ( A23ProveedoresCodigo != Z23ProveedoresCodigo )
            {
               A23ProveedoresCodigo = Z23ProveedoresCodigo;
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
            if ( A23ProveedoresCodigo != Z23ProveedoresCodigo )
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
         context.RollbackDataStores("proveedores_bc",pr_default);
         VarsToRow7( bcProveedores) ;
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
         Gx_mode = bcProveedores.gxTpr_Mode;
         return Gx_mode ;
      }

      public void SetMode( string lMode )
      {
         Gx_mode = lMode;
         bcProveedores.gxTpr_Mode = Gx_mode;
         return  ;
      }

      public void SetSDT( GxSilentTrnSdt sdt ,
                          short sdtToBc )
      {
         if ( sdt != bcProveedores )
         {
            bcProveedores = (SdtProveedores)(sdt);
            if ( StringUtil.StrCmp(bcProveedores.gxTpr_Mode, "") == 0 )
            {
               bcProveedores.gxTpr_Mode = "INS";
            }
            if ( sdtToBc == 1 )
            {
               VarsToRow7( bcProveedores) ;
            }
            else
            {
               RowToVars7( bcProveedores, 1) ;
            }
         }
         else
         {
            if ( StringUtil.StrCmp(bcProveedores.gxTpr_Mode, "") == 0 )
            {
               bcProveedores.gxTpr_Mode = "INS";
            }
         }
         return  ;
      }

      public void ReloadFromSDT( )
      {
         RowToVars7( bcProveedores, 1) ;
         return  ;
      }

      public void ForceCommitOnExit( )
      {
         return  ;
      }

      public SdtProveedores Proveedores_BC
      {
         get {
            return bcProveedores ;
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
         BC00064_A23ProveedoresCodigo = new int[1] ;
         BC00064_A24ProveedoresNombre = new string[] {""} ;
         BC00064_A25ProveedoresTelefono = new string[] {""} ;
         BC00064_A26ProveedoresCorreo = new string[] {""} ;
         BC00064_A27ProveedoresDireccion = new string[] {""} ;
         A24ProveedoresNombre = "";
         A25ProveedoresTelefono = "";
         A26ProveedoresCorreo = "";
         A27ProveedoresDireccion = "";
         gx_restcollection = new GXBCCollection<SdtProveedores>( context, "Proveedores", "Farmacia");
         sMode7 = "";
         Gx_mode = "";
         endTrnMsgTxt = "";
         endTrnMsgCod = "";
         Z24ProveedoresNombre = "";
         Z25ProveedoresTelefono = "";
         Z26ProveedoresCorreo = "";
         Z27ProveedoresDireccion = "";
         BC00065_A23ProveedoresCodigo = new int[1] ;
         BC00065_A24ProveedoresNombre = new string[] {""} ;
         BC00065_A25ProveedoresTelefono = new string[] {""} ;
         BC00065_A26ProveedoresCorreo = new string[] {""} ;
         BC00065_A27ProveedoresDireccion = new string[] {""} ;
         BC00066_A23ProveedoresCodigo = new int[1] ;
         BC00063_A23ProveedoresCodigo = new int[1] ;
         BC00063_A24ProveedoresNombre = new string[] {""} ;
         BC00063_A25ProveedoresTelefono = new string[] {""} ;
         BC00063_A26ProveedoresCorreo = new string[] {""} ;
         BC00063_A27ProveedoresDireccion = new string[] {""} ;
         BC00062_A23ProveedoresCodigo = new int[1] ;
         BC00062_A24ProveedoresNombre = new string[] {""} ;
         BC00062_A25ProveedoresTelefono = new string[] {""} ;
         BC00062_A26ProveedoresCorreo = new string[] {""} ;
         BC00062_A27ProveedoresDireccion = new string[] {""} ;
         BC00067_A23ProveedoresCodigo = new int[1] ;
         BC000610_A1ProductoCodigo = new long[1] ;
         BC000611_A23ProveedoresCodigo = new int[1] ;
         BC000611_A24ProveedoresNombre = new string[] {""} ;
         BC000611_A25ProveedoresTelefono = new string[] {""} ;
         BC000611_A26ProveedoresCorreo = new string[] {""} ;
         BC000611_A27ProveedoresDireccion = new string[] {""} ;
         BackMsgLst = new msglist();
         LclMsgLst = new msglist();
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.proveedores_bc__default(),
            new Object[][] {
                new Object[] {
               BC00062_A23ProveedoresCodigo, BC00062_A24ProveedoresNombre, BC00062_A25ProveedoresTelefono, BC00062_A26ProveedoresCorreo, BC00062_A27ProveedoresDireccion
               }
               , new Object[] {
               BC00063_A23ProveedoresCodigo, BC00063_A24ProveedoresNombre, BC00063_A25ProveedoresTelefono, BC00063_A26ProveedoresCorreo, BC00063_A27ProveedoresDireccion
               }
               , new Object[] {
               BC00064_A23ProveedoresCodigo, BC00064_A24ProveedoresNombre, BC00064_A25ProveedoresTelefono, BC00064_A26ProveedoresCorreo, BC00064_A27ProveedoresDireccion
               }
               , new Object[] {
               BC00065_A23ProveedoresCodigo, BC00065_A24ProveedoresNombre, BC00065_A25ProveedoresTelefono, BC00065_A26ProveedoresCorreo, BC00065_A27ProveedoresDireccion
               }
               , new Object[] {
               BC00066_A23ProveedoresCodigo
               }
               , new Object[] {
               BC00067_A23ProveedoresCodigo
               }
               , new Object[] {
               }
               , new Object[] {
               }
               , new Object[] {
               BC000610_A1ProductoCodigo
               }
               , new Object[] {
               BC000611_A23ProveedoresCodigo, BC000611_A24ProveedoresNombre, BC000611_A25ProveedoresTelefono, BC000611_A26ProveedoresCorreo, BC000611_A27ProveedoresDireccion
               }
            }
         );
         INITTRN();
         /* Execute Start event if defined. */
         /* Execute user event: Start */
         E12062 ();
         standaloneNotModal( ) ;
      }

      private short AnyError ;
      private short RcdFound7 ;
      private int trnEnded ;
      private int Start ;
      private int Count ;
      private int GXPagingFrom7 ;
      private int GXPagingTo7 ;
      private int A23ProveedoresCodigo ;
      private int Z23ProveedoresCodigo ;
      private string A24ProveedoresNombre ;
      private string A25ProveedoresTelefono ;
      private string A26ProveedoresCorreo ;
      private string A27ProveedoresDireccion ;
      private string sMode7 ;
      private string Gx_mode ;
      private string endTrnMsgTxt ;
      private string endTrnMsgCod ;
      private string Z24ProveedoresNombre ;
      private string Z25ProveedoresTelefono ;
      private string Z26ProveedoresCorreo ;
      private string Z27ProveedoresDireccion ;
      private bool returnInSub ;
      private IGxDataStore dsDefault ;
      private SdtProveedores bcProveedores ;
      private IDataStoreProvider pr_default ;
      private int[] BC00064_A23ProveedoresCodigo ;
      private string[] BC00064_A24ProveedoresNombre ;
      private string[] BC00064_A25ProveedoresTelefono ;
      private string[] BC00064_A26ProveedoresCorreo ;
      private string[] BC00064_A27ProveedoresDireccion ;
      private SdtProveedores gx_sdt_item ;
      private GXBCCollection<SdtProveedores> gx_restcollection ;
      private int[] BC00065_A23ProveedoresCodigo ;
      private string[] BC00065_A24ProveedoresNombre ;
      private string[] BC00065_A25ProveedoresTelefono ;
      private string[] BC00065_A26ProveedoresCorreo ;
      private string[] BC00065_A27ProveedoresDireccion ;
      private int[] BC00066_A23ProveedoresCodigo ;
      private int[] BC00063_A23ProveedoresCodigo ;
      private string[] BC00063_A24ProveedoresNombre ;
      private string[] BC00063_A25ProveedoresTelefono ;
      private string[] BC00063_A26ProveedoresCorreo ;
      private string[] BC00063_A27ProveedoresDireccion ;
      private int[] BC00062_A23ProveedoresCodigo ;
      private string[] BC00062_A24ProveedoresNombre ;
      private string[] BC00062_A25ProveedoresTelefono ;
      private string[] BC00062_A26ProveedoresCorreo ;
      private string[] BC00062_A27ProveedoresDireccion ;
      private int[] BC00067_A23ProveedoresCodigo ;
      private long[] BC000610_A1ProductoCodigo ;
      private int[] BC000611_A23ProveedoresCodigo ;
      private string[] BC000611_A24ProveedoresNombre ;
      private string[] BC000611_A25ProveedoresTelefono ;
      private string[] BC000611_A26ProveedoresCorreo ;
      private string[] BC000611_A27ProveedoresDireccion ;
      private msglist BackMsgLst ;
      private msglist LclMsgLst ;
   }

   public class proveedores_bc__default : DataStoreHelperBase, IDataStoreHelper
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
          Object[] prmBC00062;
          prmBC00062 = new Object[] {
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00063;
          prmBC00063 = new Object[] {
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00064;
          prmBC00064 = new Object[] {
          new ParDef("@GXPagingFrom7",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo7",GXType.Int32,9,0)
          };
          Object[] prmBC00065;
          prmBC00065 = new Object[] {
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00066;
          prmBC00066 = new Object[] {
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00067;
          prmBC00067 = new Object[] {
          new ParDef("@ProveedoresNombre",GXType.NChar,30,0) ,
          new ParDef("@ProveedoresTelefono",GXType.NChar,30,0) ,
          new ParDef("@ProveedoresCorreo",GXType.NChar,30,0) ,
          new ParDef("@ProveedoresDireccion",GXType.NChar,30,0)
          };
          Object[] prmBC00068;
          prmBC00068 = new Object[] {
          new ParDef("@ProveedoresNombre",GXType.NChar,30,0) ,
          new ParDef("@ProveedoresTelefono",GXType.NChar,30,0) ,
          new ParDef("@ProveedoresCorreo",GXType.NChar,30,0) ,
          new ParDef("@ProveedoresDireccion",GXType.NChar,30,0) ,
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC00069;
          prmBC00069 = new Object[] {
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC000610;
          prmBC000610 = new Object[] {
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          Object[] prmBC000611;
          prmBC000611 = new Object[] {
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          def= new CursorDef[] {
              new CursorDef("BC00062", "SELECT [ProveedoresCodigo], [ProveedoresNombre], [ProveedoresTelefono], [ProveedoresCorreo], [ProveedoresDireccion] FROM [Proveedores] WITH (UPDLOCK) WHERE [ProveedoresCodigo] = @ProveedoresCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00062,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00063", "SELECT [ProveedoresCodigo], [ProveedoresNombre], [ProveedoresTelefono], [ProveedoresCorreo], [ProveedoresDireccion] FROM [Proveedores] WHERE [ProveedoresCodigo] = @ProveedoresCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC00063,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00064", "SELECT TM1.[ProveedoresCodigo], TM1.[ProveedoresNombre], TM1.[ProveedoresTelefono], TM1.[ProveedoresCorreo], TM1.[ProveedoresDireccion] FROM [Proveedores] TM1 ORDER BY TM1.[ProveedoresCodigo]  OFFSET @GXPagingFrom7 ROWS FETCH NEXT CAST((SELECT CASE WHEN @GXPagingTo7 > 0 THEN @GXPagingTo7 ELSE 1e9 END) AS INTEGER) ROWS ONLY",true, GxErrorMask.GX_NOMASK, false, this,prmBC00064,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00065", "SELECT TM1.[ProveedoresCodigo], TM1.[ProveedoresNombre], TM1.[ProveedoresTelefono], TM1.[ProveedoresCorreo], TM1.[ProveedoresDireccion] FROM [Proveedores] TM1 WHERE TM1.[ProveedoresCodigo] = @ProveedoresCodigo ORDER BY TM1.[ProveedoresCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmBC00065,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00066", "SELECT [ProveedoresCodigo] FROM [Proveedores] WHERE [ProveedoresCodigo] = @ProveedoresCodigo  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmBC00066,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("BC00067", "INSERT INTO [Proveedores]([ProveedoresNombre], [ProveedoresTelefono], [ProveedoresCorreo], [ProveedoresDireccion]) VALUES(@ProveedoresNombre, @ProveedoresTelefono, @ProveedoresCorreo, @ProveedoresDireccion); SELECT SCOPE_IDENTITY()",true, GxErrorMask.GX_NOMASK, false, this,prmBC00067,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("BC00068", "UPDATE [Proveedores] SET [ProveedoresNombre]=@ProveedoresNombre, [ProveedoresTelefono]=@ProveedoresTelefono, [ProveedoresCorreo]=@ProveedoresCorreo, [ProveedoresDireccion]=@ProveedoresDireccion  WHERE [ProveedoresCodigo] = @ProveedoresCodigo", GxErrorMask.GX_NOMASK,prmBC00068)
             ,new CursorDef("BC00069", "DELETE FROM [Proveedores]  WHERE [ProveedoresCodigo] = @ProveedoresCodigo", GxErrorMask.GX_NOMASK,prmBC00069)
             ,new CursorDef("BC000610", "SELECT TOP 1 [ProductoCodigo] FROM [Producto] WHERE [ProveedoresCodigo] = @ProveedoresCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmBC000610,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("BC000611", "SELECT TM1.[ProveedoresCodigo], TM1.[ProveedoresNombre], TM1.[ProveedoresTelefono], TM1.[ProveedoresCorreo], TM1.[ProveedoresDireccion] FROM [Proveedores] TM1 WHERE TM1.[ProveedoresCodigo] = @ProveedoresCodigo ORDER BY TM1.[ProveedoresCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmBC000611,100, GxCacheFrequency.OFF ,true,false )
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
             case 5 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 8 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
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
