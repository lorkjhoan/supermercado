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
   public class detallefactura : GXDataArea
   {
      protected void INITENV( )
      {
         if ( GxWebError != 0 )
         {
            return  ;
         }
      }

      protected void INITTRN( )
      {
         initialize_properties( ) ;
         entryPointCalled = false;
         gxfirstwebparm = GetFirstPar( "Mode");
         gxfirstwebparm_bkp = gxfirstwebparm;
         gxfirstwebparm = DecryptAjaxCall( gxfirstwebparm);
         toggleJsOutput = isJsOutputEnabled( );
         if ( context.isSpaRequest( ) )
         {
            disableJsOutput();
         }
         if ( StringUtil.StrCmp(gxfirstwebparm, "dyncall") == 0 )
         {
            setAjaxCallMode();
            if ( ! IsValidAjaxCall( true) )
            {
               GxWebError = 1;
               return  ;
            }
            dyncall( GetNextPar( )) ;
            return  ;
         }
         else if ( StringUtil.StrCmp(gxfirstwebparm, "gxajaxExecAct_"+"gxLoad_16") == 0 )
         {
            A29FacturasCodigo = (int)(Math.Round(NumberUtil.Val( GetPar( "FacturasCodigo"), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
            setAjaxCallMode();
            if ( ! IsValidAjaxCall( true) )
            {
               GxWebError = 1;
               return  ;
            }
            gxLoad_16( A29FacturasCodigo) ;
            return  ;
         }
         else if ( StringUtil.StrCmp(gxfirstwebparm, "gxajaxExecAct_"+"gxLoad_17") == 0 )
         {
            A1ProductoCodigo = (long)(Math.Round(NumberUtil.Val( GetPar( "ProductoCodigo"), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
            setAjaxCallMode();
            if ( ! IsValidAjaxCall( true) )
            {
               GxWebError = 1;
               return  ;
            }
            gxLoad_17( A1ProductoCodigo) ;
            return  ;
         }
         else if ( StringUtil.StrCmp(gxfirstwebparm, "gxajaxEvt") == 0 )
         {
            setAjaxEventMode();
            if ( ! IsValidAjaxCall( true) )
            {
               GxWebError = 1;
               return  ;
            }
            gxfirstwebparm = GetFirstPar( "Mode");
         }
         else if ( StringUtil.StrCmp(gxfirstwebparm, "gxfullajaxEvt") == 0 )
         {
            if ( ! IsValidAjaxCall( true) )
            {
               GxWebError = 1;
               return  ;
            }
            gxfirstwebparm = GetFirstPar( "Mode");
         }
         else
         {
            if ( ! IsValidAjaxCall( false) )
            {
               GxWebError = 1;
               return  ;
            }
            gxfirstwebparm = gxfirstwebparm_bkp;
         }
         if ( ! entryPointCalled && ! ( isAjaxCallMode( ) || isFullAjaxMode( ) ) )
         {
            Gx_mode = gxfirstwebparm;
            AssignAttri("", false, "Gx_mode", Gx_mode);
            if ( StringUtil.StrCmp(gxfirstwebparm, "viewer") != 0 )
            {
               AV7DetalleFacturaCodigo = (int)(Math.Round(NumberUtil.Val( GetPar( "DetalleFacturaCodigo"), "."), 18, MidpointRounding.ToEven));
               AssignAttri("", false, "AV7DetalleFacturaCodigo", StringUtil.LTrimStr( (decimal)(AV7DetalleFacturaCodigo), 9, 0));
               GxWebStd.gx_hidden_field( context, "gxhash_vDETALLEFACTURACODIGO", GetSecureSignedToken( "", context.localUtil.Format( (decimal)(AV7DetalleFacturaCodigo), "ZZZZZZZZ9"), context));
            }
         }
         if ( toggleJsOutput )
         {
            if ( context.isSpaRequest( ) )
            {
               enableJsOutput();
            }
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( context.GetCookie( "GX_SESSION_ID"))) )
         {
            gxcookieaux = context.SetCookie( "GX_SESSION_ID", Encrypt64( Crypto.GetEncryptionKey( ), Crypto.GetServerKey( )), "", (DateTime)(DateTime.MinValue), "", (short)(context.GetHttpSecure( )));
         }
         GXKey = Decrypt64( context.GetCookie( "GX_SESSION_ID"), Crypto.GetServerKey( ));
         toggleJsOutput = isJsOutputEnabled( );
         if ( context.isSpaRequest( ) )
         {
            disableJsOutput();
         }
         init_web_controls( ) ;
         if ( toggleJsOutput )
         {
            if ( context.isSpaRequest( ) )
            {
               enableJsOutput();
            }
         }
         if ( ! context.isSpaRequest( ) )
         {
            if ( context.ExposeMetadata( ) )
            {
               Form.Meta.addItem("generator", "GeneXus .NET 18_0_10-184260", 0) ;
            }
         }
         Form.Meta.addItem("description", "Detalle Factura", 0) ;
         context.wjLoc = "";
         context.nUserReturn = 0;
         context.wbHandled = 0;
         if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
         {
         }
         if ( ! context.isAjaxRequest( ) )
         {
            GX_FocusControl = edtFacturasCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         wbErr = false;
         context.SetDefaultTheme("Farmacia", true);
         if ( ! context.IsLocalStorageSupported( ) )
         {
            context.PushCurrentUrl();
         }
      }

      public detallefactura( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("Farmacia", true);
      }

      public detallefactura( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( string aP0_Gx_mode ,
                           int aP1_DetalleFacturaCodigo )
      {
         this.Gx_mode = aP0_Gx_mode;
         this.AV7DetalleFacturaCodigo = aP1_DetalleFacturaCodigo;
         ExecuteImpl();
      }

      protected override void ExecutePrivate( )
      {
         isStatic = false;
         webExecute();
      }

      protected override void createObjects( )
      {
      }

      public override void webExecute( )
      {
         createObjects();
         initialize();
         INITENV( ) ;
         INITTRN( ) ;
         if ( ( GxWebError == 0 ) && ! isAjaxCallMode( ) )
         {
            MasterPageObj = (GXMasterPage) ClassLoader.GetInstance("general.ui.masterunanimosidebar", "GeneXus.Programs.general.ui.masterunanimosidebar", new Object[] {context});
            MasterPageObj.setDataArea(this,false);
            ValidateSpaRequest();
            MasterPageObj.webExecute();
            if ( ( GxWebError == 0 ) && context.isAjaxRequest( ) )
            {
               enableOutput();
               if ( ! context.isAjaxRequest( ) )
               {
                  context.GX_webresponse.AppendHeader("Cache-Control", "no-store");
               }
               if ( ! context.WillRedirect( ) )
               {
                  AddString( context.getJSONResponse( )) ;
               }
               else
               {
                  if ( context.isAjaxRequest( ) )
                  {
                     disableOutput();
                  }
                  RenderHtmlHeaders( ) ;
                  context.Redirect( context.wjLoc );
                  context.DispatchAjaxCommands();
               }
            }
         }
         cleanup();
      }

      protected void fix_multi_value_controls( )
      {
      }

      protected void Draw( )
      {
         if ( context.isAjaxRequest( ) )
         {
            disableOutput();
         }
         if ( ! GxWebStd.gx_redirect( context) )
         {
            disable_std_buttons( ) ;
            enableDisable( ) ;
            set_caption( ) ;
            /* Form start */
            DrawControls( ) ;
            fix_multi_value_controls( ) ;
         }
         /* Execute Exit event if defined. */
      }

      protected void DrawControls( )
      {
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "Section", "start", "top", " "+"data-gx-base-lib=\"none\""+" "+"data-abstract-form"+" ", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, divMaintable_Internalname, 1, 0, "px", 0, "px", "Table", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, divTitlecontainer_Internalname, 1, 0, "px", 0, "px", "title-container", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
         /* Text block */
         GxWebStd.gx_label_ctrl( context, lblTitle_Internalname, "Detalle Factura", "", "", lblTitle_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "heading-01", 0, "", 1, 1, 0, 0, "HLP_DetalleFactura.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
         ClassString = "ErrorViewer";
         StyleString = "";
         GxWebStd.gx_msg_list( context, "", context.GX_msglist.DisplayMode, StyleString, ClassString, "", "false");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, divFormcontainer_Internalname, 1, 0, "px", 0, "px", "form-container", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, divToolbarcell_Internalname, 1, 0, "px", 0, "px", "col-xs-12 col-sm-9 col-sm-offset-3 form__toolbar-cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-action-group ActionGroup", "start", "top", " "+"data-gx-actiongroup-type=\"toolbar\""+" ", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "btn-group", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 21,'',false,'',0)\"";
         ClassString = "Button button-auxiliary ico__arrow-first";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_first_Internalname, "", "", bttBtn_first_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_first_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"EFIRST."+"'", TempTags, "", context.GetButtonType( ), "HLP_DetalleFactura.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 23,'',false,'',0)\"";
         ClassString = "Button button-auxiliary ico__arrow-prev";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_previous_Internalname, "", "", bttBtn_previous_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_previous_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"EPREVIOUS."+"'", TempTags, "", context.GetButtonType( ), "HLP_DetalleFactura.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 25,'',false,'',0)\"";
         ClassString = "Button button-auxiliary ico__arrow-next";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_next_Internalname, "", "", bttBtn_next_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_next_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"ENEXT."+"'", TempTags, "", context.GetButtonType( ), "HLP_DetalleFactura.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 27,'',false,'',0)\"";
         ClassString = "Button button-auxiliary ico__arrow-last";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_last_Internalname, "", "", bttBtn_last_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_last_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"ELAST."+"'", TempTags, "", context.GetButtonType( ), "HLP_DetalleFactura.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 29,'',false,'',0)\"";
         ClassString = "Button button-secondary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_select_Internalname, "", "Select", bttBtn_select_Jsonclick, 5, "Select", "", StyleString, ClassString, bttBtn_select_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"ESELECT."+"'", TempTags, "", 2, "HLP_DetalleFactura.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell-advanced", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtDetalleFacturaCodigo_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtDetalleFacturaCodigo_Internalname, "Factura Codigo", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 34,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtDetalleFacturaCodigo_Internalname, StringUtil.LTrim( StringUtil.NToC( (decimal)(A32DetalleFacturaCodigo), 9, 0, ".", "")), StringUtil.LTrim( ((edtDetalleFacturaCodigo_Enabled!=0) ? context.localUtil.Format( (decimal)(A32DetalleFacturaCodigo), "ZZZZZZZZ9") : context.localUtil.Format( (decimal)(A32DetalleFacturaCodigo), "ZZZZZZZZ9"))), " dir=\"ltr\" inputmode=\"numeric\" pattern=\"[0-9]*\""+TempTags+" onchange=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onblur(this,34);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtDetalleFacturaCodigo_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtDetalleFacturaCodigo_Enabled, 0, "text", "1", 9, "chr", 1, "row", 9, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_DetalleFactura.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtFacturasCodigo_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtFacturasCodigo_Internalname, "Facturas Codigo", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 39,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtFacturasCodigo_Internalname, StringUtil.LTrim( StringUtil.NToC( (decimal)(A29FacturasCodigo), 8, 0, ".", "")), StringUtil.LTrim( context.localUtil.Format( (decimal)(A29FacturasCodigo), "ZZZZZZZ9")), " dir=\"ltr\" inputmode=\"numeric\" pattern=\"[0-9]*\""+TempTags+" onchange=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onblur(this,39);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtFacturasCodigo_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtFacturasCodigo_Enabled, 1, "text", "1", 8, "chr", 1, "row", 8, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_DetalleFactura.htm");
         /* Static images/pictures */
         ClassString = "gx-prompt Image" + " " + ((StringUtil.StrCmp(imgprompt_29_gximage, "")==0) ? "" : "GX_Image_"+imgprompt_29_gximage+"_Class");
         StyleString = "";
         sImgUrl = (string)(context.GetImagePath( "prompt.gif", "", context.GetTheme( )));
         GxWebStd.gx_bitmap( context, imgprompt_29_Internalname, sImgUrl, imgprompt_29_Link, "", "", context.GetTheme( ), imgprompt_29_Visible, 1, "", "", 0, 0, 0, "", 0, "", 0, 0, 0, "", "", StyleString, ClassString, "", "", "", "", "", "", "", 1, false, false, context.GetImageSrcSet( sImgUrl), "HLP_DetalleFactura.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtProductoCodigo_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtProductoCodigo_Internalname, "Producto Codigo", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 44,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtProductoCodigo_Internalname, StringUtil.LTrim( StringUtil.NToC( (decimal)(A1ProductoCodigo), 10, 0, ".", "")), StringUtil.LTrim( context.localUtil.Format( (decimal)(A1ProductoCodigo), "ZZZZZZZZZ9")), " dir=\"ltr\" inputmode=\"numeric\" pattern=\"[0-9]*\""+TempTags+" onchange=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onblur(this,44);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtProductoCodigo_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtProductoCodigo_Enabled, 1, "text", "1", 10, "chr", 1, "row", 10, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_DetalleFactura.htm");
         /* Static images/pictures */
         ClassString = "gx-prompt Image" + " " + ((StringUtil.StrCmp(imgprompt_1_gximage, "")==0) ? "" : "GX_Image_"+imgprompt_1_gximage+"_Class");
         StyleString = "";
         sImgUrl = (string)(context.GetImagePath( "prompt.gif", "", context.GetTheme( )));
         GxWebStd.gx_bitmap( context, imgprompt_1_Internalname, sImgUrl, imgprompt_1_Link, "", "", context.GetTheme( ), imgprompt_1_Visible, 1, "", "", 0, 0, 0, "", 0, "", 0, 0, 0, "", "", StyleString, ClassString, "", "", "", "", "", "", "", 1, false, false, context.GetImageSrcSet( sImgUrl), "HLP_DetalleFactura.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtproductoNombre_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtproductoNombre_Internalname, "producto Nombre", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 49,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtproductoNombre_Internalname, StringUtil.RTrim( A2productoNombre), StringUtil.RTrim( context.localUtil.Format( A2productoNombre, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,49);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtproductoNombre_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtproductoNombre_Enabled, 0, "text", "", 50, "chr", 1, "row", 50, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_DetalleFactura.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtDetalleFacturaCantidad_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtDetalleFacturaCantidad_Internalname, "de producto", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 54,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtDetalleFacturaCantidad_Internalname, StringUtil.LTrim( StringUtil.NToC( (decimal)(A35DetalleFacturaCantidad), 4, 0, ".", "")), StringUtil.LTrim( ((edtDetalleFacturaCantidad_Enabled!=0) ? context.localUtil.Format( (decimal)(A35DetalleFacturaCantidad), "ZZZ9") : context.localUtil.Format( (decimal)(A35DetalleFacturaCantidad), "ZZZ9"))), " dir=\"ltr\" inputmode=\"numeric\" pattern=\"[0-9]*\""+TempTags+" onchange=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onblur(this,54);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtDetalleFacturaCantidad_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtDetalleFacturaCantidad_Enabled, 0, "text", "1", 4, "chr", 1, "row", 4, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_DetalleFactura.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtProductoCantidadDisponible_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtProductoCantidadDisponible_Internalname, "Cantidad Disponible", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 59,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtProductoCantidadDisponible_Internalname, StringUtil.LTrim( StringUtil.NToC( (decimal)(A37ProductoCantidadDisponible), 4, 0, ".", "")), StringUtil.LTrim( ((edtProductoCantidadDisponible_Enabled!=0) ? context.localUtil.Format( (decimal)(A37ProductoCantidadDisponible), "ZZZ9") : context.localUtil.Format( (decimal)(A37ProductoCantidadDisponible), "ZZZ9"))), " dir=\"ltr\" inputmode=\"numeric\" pattern=\"[0-9]*\""+TempTags+" onchange=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onblur(this,59);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtProductoCantidadDisponible_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtProductoCantidadDisponible_Enabled, 0, "text", "1", 4, "chr", 1, "row", 4, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_DetalleFactura.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__actions--fixed", "end", "Middle", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-action-group", "start", "top", " "+"data-gx-actiongroup-type=\"toolbar\""+" ", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 64,'',false,'',0)\"";
         ClassString = "Button button-primary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_enter_Internalname, "", bttBtn_enter_Caption, bttBtn_enter_Jsonclick, 5, bttBtn_enter_Tooltiptext, "", StyleString, ClassString, bttBtn_enter_Visible, bttBtn_enter_Enabled, "standard", "'"+""+"'"+",false,"+"'"+"EENTER."+"'", TempTags, "", context.GetButtonType( ), "HLP_DetalleFactura.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 66,'',false,'',0)\"";
         ClassString = "Button button-tertiary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_cancel_Internalname, "", "Cancel", bttBtn_cancel_Jsonclick, 1, "Cancel", "", StyleString, ClassString, bttBtn_cancel_Visible, 1, "standard", "'"+""+"'"+",false,"+"'"+"ECANCEL."+"'", TempTags, "", context.GetButtonType( ), "HLP_DetalleFactura.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 68,'',false,'',0)\"";
         ClassString = "Button button-tertiary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_delete_Internalname, "", "Delete", bttBtn_delete_Jsonclick, 5, "Delete", "", StyleString, ClassString, bttBtn_delete_Visible, bttBtn_delete_Enabled, "standard", "'"+""+"'"+",false,"+"'"+"EDELETE."+"'", TempTags, "", context.GetButtonType( ), "HLP_DetalleFactura.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "end", "Middle", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
      }

      protected void UserMain( )
      {
         standaloneStartup( ) ;
      }

      protected void UserMainFullajax( )
      {
         INITENV( ) ;
         INITTRN( ) ;
         UserMain( ) ;
         Draw( ) ;
         SendCloseFormHiddens( ) ;
      }

      protected void standaloneStartup( )
      {
         standaloneStartupServer( ) ;
         disable_std_buttons( ) ;
         enableDisable( ) ;
         Process( ) ;
      }

      protected void standaloneStartupServer( )
      {
         /* Execute Start event if defined. */
         context.wbGlbDoneStart = 0;
         /* Execute user event: Start */
         E11082 ();
         context.wbGlbDoneStart = 1;
         assign_properties_default( ) ;
         if ( AnyError == 0 )
         {
            if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
            {
               /* Read saved SDTs. */
               /* Read saved values. */
               Z32DetalleFacturaCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( "Z32DetalleFacturaCodigo"), ".", ","), 18, MidpointRounding.ToEven));
               Z35DetalleFacturaCantidad = (short)(Math.Round(context.localUtil.CToN( cgiGet( "Z35DetalleFacturaCantidad"), ".", ","), 18, MidpointRounding.ToEven));
               Z29FacturasCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( "Z29FacturasCodigo"), ".", ","), 18, MidpointRounding.ToEven));
               Z1ProductoCodigo = (long)(Math.Round(context.localUtil.CToN( cgiGet( "Z1ProductoCodigo"), ".", ","), 18, MidpointRounding.ToEven));
               IsConfirmed = (short)(Math.Round(context.localUtil.CToN( cgiGet( "IsConfirmed"), ".", ","), 18, MidpointRounding.ToEven));
               IsModified = (short)(Math.Round(context.localUtil.CToN( cgiGet( "IsModified"), ".", ","), 18, MidpointRounding.ToEven));
               Gx_mode = cgiGet( "Mode");
               N29FacturasCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( "N29FacturasCodigo"), ".", ","), 18, MidpointRounding.ToEven));
               N1ProductoCodigo = (long)(Math.Round(context.localUtil.CToN( cgiGet( "N1ProductoCodigo"), ".", ","), 18, MidpointRounding.ToEven));
               A4ProductoCantidad = (short)(Math.Round(context.localUtil.CToN( cgiGet( "PRODUCTOCANTIDAD"), ".", ","), 18, MidpointRounding.ToEven));
               AV7DetalleFacturaCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( "vDETALLEFACTURACODIGO"), ".", ","), 18, MidpointRounding.ToEven));
               AV11Insert_FacturasCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( "vINSERT_FACTURASCODIGO"), ".", ","), 18, MidpointRounding.ToEven));
               AV12Insert_ProductoCodigo = (long)(Math.Round(context.localUtil.CToN( cgiGet( "vINSERT_PRODUCTOCODIGO"), ".", ","), 18, MidpointRounding.ToEven));
               AV14Pgmname = cgiGet( "vPGMNAME");
               /* Read variables values. */
               A32DetalleFacturaCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( edtDetalleFacturaCodigo_Internalname), ".", ","), 18, MidpointRounding.ToEven));
               AssignAttri("", false, "A32DetalleFacturaCodigo", StringUtil.LTrimStr( (decimal)(A32DetalleFacturaCodigo), 9, 0));
               if ( ( ( context.localUtil.CToN( cgiGet( edtFacturasCodigo_Internalname), ".", ",") < Convert.ToDecimal( 0 )) ) || ( ( context.localUtil.CToN( cgiGet( edtFacturasCodigo_Internalname), ".", ",") > Convert.ToDecimal( 99999999 )) ) )
               {
                  GX_msglist.addItem(context.GetMessage( "GXM_badnum", ""), 1, "FACTURASCODIGO");
                  AnyError = 1;
                  GX_FocusControl = edtFacturasCodigo_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  wbErr = true;
                  A29FacturasCodigo = 0;
                  AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
               }
               else
               {
                  A29FacturasCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( edtFacturasCodigo_Internalname), ".", ","), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
               }
               if ( ( ( context.localUtil.CToN( cgiGet( edtProductoCodigo_Internalname), ".", ",") < Convert.ToDecimal( 0 )) ) || ( ( context.localUtil.CToN( cgiGet( edtProductoCodigo_Internalname), ".", ",") > Convert.ToDecimal( 9999999999L )) ) )
               {
                  GX_msglist.addItem(context.GetMessage( "GXM_badnum", ""), 1, "PRODUCTOCODIGO");
                  AnyError = 1;
                  GX_FocusControl = edtProductoCodigo_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  wbErr = true;
                  A1ProductoCodigo = 0;
                  AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
               }
               else
               {
                  A1ProductoCodigo = (long)(Math.Round(context.localUtil.CToN( cgiGet( edtProductoCodigo_Internalname), ".", ","), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
               }
               A2productoNombre = cgiGet( edtproductoNombre_Internalname);
               AssignAttri("", false, "A2productoNombre", A2productoNombre);
               if ( ( ( context.localUtil.CToN( cgiGet( edtDetalleFacturaCantidad_Internalname), ".", ",") < Convert.ToDecimal( 0 )) ) || ( ( context.localUtil.CToN( cgiGet( edtDetalleFacturaCantidad_Internalname), ".", ",") > Convert.ToDecimal( 9999 )) ) )
               {
                  GX_msglist.addItem(context.GetMessage( "GXM_badnum", ""), 1, "DETALLEFACTURACANTIDAD");
                  AnyError = 1;
                  GX_FocusControl = edtDetalleFacturaCantidad_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  wbErr = true;
                  A35DetalleFacturaCantidad = 0;
                  AssignAttri("", false, "A35DetalleFacturaCantidad", StringUtil.LTrimStr( (decimal)(A35DetalleFacturaCantidad), 4, 0));
               }
               else
               {
                  A35DetalleFacturaCantidad = (short)(Math.Round(context.localUtil.CToN( cgiGet( edtDetalleFacturaCantidad_Internalname), ".", ","), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "A35DetalleFacturaCantidad", StringUtil.LTrimStr( (decimal)(A35DetalleFacturaCantidad), 4, 0));
               }
               A37ProductoCantidadDisponible = (short)(Math.Round(context.localUtil.CToN( cgiGet( edtProductoCantidadDisponible_Internalname), ".", ","), 18, MidpointRounding.ToEven));
               AssignAttri("", false, "A37ProductoCantidadDisponible", StringUtil.LTrimStr( (decimal)(A37ProductoCantidadDisponible), 4, 0));
               /* Read subfile selected row values. */
               /* Read hidden variables. */
               GXKey = Decrypt64( context.GetCookie( "GX_SESSION_ID"), Crypto.GetServerKey( ));
               forbiddenHiddens = new GXProperties();
               forbiddenHiddens.Add("hshsalt", "hsh"+"DetalleFactura");
               A32DetalleFacturaCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( edtDetalleFacturaCodigo_Internalname), ".", ","), 18, MidpointRounding.ToEven));
               AssignAttri("", false, "A32DetalleFacturaCodigo", StringUtil.LTrimStr( (decimal)(A32DetalleFacturaCodigo), 9, 0));
               forbiddenHiddens.Add("DetalleFacturaCodigo", context.localUtil.Format( (decimal)(A32DetalleFacturaCodigo), "ZZZZZZZZ9"));
               forbiddenHiddens.Add("Gx_mode", StringUtil.RTrim( context.localUtil.Format( Gx_mode, "@!")));
               hsh = cgiGet( "hsh");
               if ( ( ! ( ( A32DetalleFacturaCodigo != Z32DetalleFacturaCodigo ) ) || ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) ) && ! GXUtil.CheckEncryptedHash( forbiddenHiddens.ToString(), hsh, GXKey) )
               {
                  GXUtil.WriteLogError("detallefactura:[ SecurityCheckFailed (403 Forbidden) value for]"+forbiddenHiddens.ToJSonString());
                  GxWebError = 1;
                  context.HttpContext.Response.StatusCode = 403;
                  context.WriteHtmlText( "<title>403 Forbidden</title>") ;
                  context.WriteHtmlText( "<h1>403 Forbidden</h1>") ;
                  context.WriteHtmlText( "<p /><hr />") ;
                  GXUtil.WriteLog("send_http_error_code " + 403.ToString());
                  AnyError = 1;
                  return  ;
               }
               standaloneNotModal( ) ;
            }
            else
            {
               standaloneNotModal( ) ;
               if ( StringUtil.StrCmp(gxfirstwebparm, "viewer") == 0 )
               {
                  Gx_mode = "DSP";
                  AssignAttri("", false, "Gx_mode", Gx_mode);
                  A32DetalleFacturaCodigo = (int)(Math.Round(NumberUtil.Val( GetPar( "DetalleFacturaCodigo"), "."), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "A32DetalleFacturaCodigo", StringUtil.LTrimStr( (decimal)(A32DetalleFacturaCodigo), 9, 0));
                  getEqualNoModal( ) ;
                  Gx_mode = "DSP";
                  AssignAttri("", false, "Gx_mode", Gx_mode);
                  disable_std_buttons( ) ;
                  standaloneModal( ) ;
               }
               else
               {
                  if ( IsDsp( ) )
                  {
                     sMode9 = Gx_mode;
                     Gx_mode = "UPD";
                     AssignAttri("", false, "Gx_mode", Gx_mode);
                     Gx_mode = sMode9;
                     AssignAttri("", false, "Gx_mode", Gx_mode);
                  }
                  standaloneModal( ) ;
                  if ( ! IsIns( ) )
                  {
                     getByPrimaryKey( ) ;
                     if ( RcdFound9 == 1 )
                     {
                        if ( IsDlt( ) )
                        {
                           /* Confirm record */
                           CONFIRM_080( ) ;
                           if ( AnyError == 0 )
                           {
                              GX_FocusControl = bttBtn_enter_Internalname;
                              AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                           }
                        }
                     }
                     else
                     {
                        GX_msglist.addItem(context.GetMessage( "GXM_noinsert", ""), 1, "DETALLEFACTURACODIGO");
                        AnyError = 1;
                        GX_FocusControl = edtDetalleFacturaCodigo_Internalname;
                        AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                     }
                  }
               }
            }
         }
      }

      protected void Process( )
      {
         if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
         {
            /* Read Transaction buttons. */
            sEvt = cgiGet( "_EventName");
            EvtGridId = cgiGet( "_EventGridId");
            EvtRowId = cgiGet( "_EventRowId");
            if ( StringUtil.Len( sEvt) > 0 )
            {
               sEvtType = StringUtil.Left( sEvt, 1);
               sEvt = StringUtil.Right( sEvt, (short)(StringUtil.Len( sEvt)-1));
               if ( StringUtil.StrCmp(sEvtType, "M") != 0 )
               {
                  if ( StringUtil.StrCmp(sEvtType, "E") == 0 )
                  {
                     sEvtType = StringUtil.Right( sEvt, 1);
                     if ( StringUtil.StrCmp(sEvtType, ".") == 0 )
                     {
                        sEvt = StringUtil.Left( sEvt, (short)(StringUtil.Len( sEvt)-1));
                        if ( StringUtil.StrCmp(sEvt, "START") == 0 )
                        {
                           context.wbHandled = 1;
                           dynload_actions( ) ;
                           /* Execute user event: Start */
                           E11082 ();
                        }
                        else if ( StringUtil.StrCmp(sEvt, "AFTER TRN") == 0 )
                        {
                           context.wbHandled = 1;
                           dynload_actions( ) ;
                           /* Execute user event: After Trn */
                           E12082 ();
                        }
                        else if ( StringUtil.StrCmp(sEvt, "ENTER") == 0 )
                        {
                           context.wbHandled = 1;
                           if ( ! IsDsp( ) )
                           {
                              btn_enter( ) ;
                           }
                           /* No code required for Cancel button. It is implemented as the Reset button. */
                        }
                     }
                     else
                     {
                     }
                  }
                  context.wbHandled = 1;
               }
            }
         }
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
            E12082 ();
            trnEnded = 0;
            standaloneNotModal( ) ;
            standaloneModal( ) ;
            if ( IsIns( )  )
            {
               /* Clear variables for new insertion. */
               InitAll089( ) ;
               standaloneNotModal( ) ;
               standaloneModal( ) ;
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

      protected void disable_std_buttons( )
      {
         bttBtn_delete_Visible = 0;
         AssignProp("", false, bttBtn_delete_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttBtn_delete_Visible), 5, 0), true);
         bttBtn_first_Visible = 0;
         AssignProp("", false, bttBtn_first_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttBtn_first_Visible), 5, 0), true);
         bttBtn_previous_Visible = 0;
         AssignProp("", false, bttBtn_previous_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttBtn_previous_Visible), 5, 0), true);
         bttBtn_next_Visible = 0;
         AssignProp("", false, bttBtn_next_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttBtn_next_Visible), 5, 0), true);
         bttBtn_last_Visible = 0;
         AssignProp("", false, bttBtn_last_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttBtn_last_Visible), 5, 0), true);
         bttBtn_select_Visible = 0;
         AssignProp("", false, bttBtn_select_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttBtn_select_Visible), 5, 0), true);
         if ( IsDsp( ) || IsDlt( ) )
         {
            bttBtn_delete_Visible = 0;
            AssignProp("", false, bttBtn_delete_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttBtn_delete_Visible), 5, 0), true);
            if ( IsDsp( ) )
            {
               bttBtn_enter_Visible = 0;
               AssignProp("", false, bttBtn_enter_Internalname, "Visible", StringUtil.LTrimStr( (decimal)(bttBtn_enter_Visible), 5, 0), true);
            }
            DisableAttributes089( ) ;
         }
      }

      protected void set_caption( )
      {
         if ( ( IsConfirmed == 1 ) && ( AnyError == 0 ) )
         {
            if ( IsDlt( ) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_confdelete", ""), 0, "", true);
            }
            else
            {
               GX_msglist.addItem(context.GetMessage( "GXM_mustconfirm", ""), 0, "", true);
            }
         }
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
               CloseExtendedTableCursors089( ) ;
            }
         }
         if ( AnyError == 0 )
         {
            IsConfirmed = 1;
            AssignAttri("", false, "IsConfirmed", StringUtil.LTrimStr( (decimal)(IsConfirmed), 4, 0));
         }
      }

      protected void ResetCaption080( )
      {
      }

      protected void E11082( )
      {
         /* Start Routine */
         returnInSub = false;
         if ( ! new GeneXus.Programs.general.security.isauthorized(context).executeUdp(  AV14Pgmname) )
         {
            CallWebObject(formatLink("general.security.notauthorized.aspx", new object[] {UrlEncode(StringUtil.RTrim(AV14Pgmname))}, new string[] {"GxObject"}) );
            context.wjLocDisableFrm = 1;
         }
         AV9TrnContext.FromXml(AV10WebSession.Get("TrnContext"), null, "", "");
         AV11Insert_FacturasCodigo = 0;
         AssignAttri("", false, "AV11Insert_FacturasCodigo", StringUtil.LTrimStr( (decimal)(AV11Insert_FacturasCodigo), 8, 0));
         AV12Insert_ProductoCodigo = 0;
         AssignAttri("", false, "AV12Insert_ProductoCodigo", StringUtil.LTrimStr( (decimal)(AV12Insert_ProductoCodigo), 10, 0));
         if ( ( StringUtil.StrCmp(AV9TrnContext.gxTpr_Transactionname, AV14Pgmname) == 0 ) && ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) )
         {
            AV15GXV1 = 1;
            AssignAttri("", false, "AV15GXV1", StringUtil.LTrimStr( (decimal)(AV15GXV1), 8, 0));
            while ( AV15GXV1 <= AV9TrnContext.gxTpr_Attributes.Count )
            {
               AV13TrnContextAtt = ((GeneXus.Programs.general.ui.SdtTransactionContext_Attribute)AV9TrnContext.gxTpr_Attributes.Item(AV15GXV1));
               if ( StringUtil.StrCmp(AV13TrnContextAtt.gxTpr_Attributename, "FacturasCodigo") == 0 )
               {
                  AV11Insert_FacturasCodigo = (int)(Math.Round(NumberUtil.Val( AV13TrnContextAtt.gxTpr_Attributevalue, "."), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "AV11Insert_FacturasCodigo", StringUtil.LTrimStr( (decimal)(AV11Insert_FacturasCodigo), 8, 0));
               }
               else if ( StringUtil.StrCmp(AV13TrnContextAtt.gxTpr_Attributename, "ProductoCodigo") == 0 )
               {
                  AV12Insert_ProductoCodigo = (long)(Math.Round(NumberUtil.Val( AV13TrnContextAtt.gxTpr_Attributevalue, "."), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "AV12Insert_ProductoCodigo", StringUtil.LTrimStr( (decimal)(AV12Insert_ProductoCodigo), 10, 0));
               }
               AV15GXV1 = (int)(AV15GXV1+1);
               AssignAttri("", false, "AV15GXV1", StringUtil.LTrimStr( (decimal)(AV15GXV1), 8, 0));
            }
         }
         if ( StringUtil.StrCmp(Gx_mode, "DLT") == 0 )
         {
            bttBtn_enter_Caption = "Delete";
            AssignProp("", false, bttBtn_enter_Internalname, "Caption", bttBtn_enter_Caption, true);
            bttBtn_enter_Tooltiptext = "Delete";
            AssignProp("", false, bttBtn_enter_Internalname, "Tooltiptext", bttBtn_enter_Tooltiptext, true);
         }
      }

      protected void E12082( )
      {
         /* After Trn Routine */
         returnInSub = false;
         if ( ( StringUtil.StrCmp(Gx_mode, "DLT") == 0 ) && ! AV9TrnContext.gxTpr_Callerondelete )
         {
            CallWebObject(formatLink("wwdetallefactura.aspx") );
            context.wjLocDisableFrm = 1;
         }
         context.setWebReturnParms(new Object[] {});
         context.setWebReturnParmsMetadata(new Object[] {});
         context.wjLocDisableFrm = 1;
         context.nUserReturn = 1;
         returnInSub = true;
         if (true) return;
      }

      protected void ZM089( short GX_JID )
      {
         if ( ( GX_JID == 15 ) || ( GX_JID == 0 ) )
         {
            if ( ! IsIns( ) )
            {
               Z35DetalleFacturaCantidad = T00083_A35DetalleFacturaCantidad[0];
               Z29FacturasCodigo = T00083_A29FacturasCodigo[0];
               Z1ProductoCodigo = T00083_A1ProductoCodigo[0];
            }
            else
            {
               Z35DetalleFacturaCantidad = A35DetalleFacturaCantidad;
               Z29FacturasCodigo = A29FacturasCodigo;
               Z1ProductoCodigo = A1ProductoCodigo;
            }
         }
         if ( GX_JID == -15 )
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
         edtDetalleFacturaCodigo_Enabled = 0;
         AssignProp("", false, edtDetalleFacturaCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtDetalleFacturaCodigo_Enabled), 5, 0), true);
         imgprompt_29_Link = ((StringUtil.StrCmp(Gx_mode, "DSP")==0) ? "" : "javascript:"+"gx.popup.openPrompt('"+"gx0080.aspx"+"',["+"{Ctrl:gx.dom.el('"+"FACTURASCODIGO"+"'), id:'"+"FACTURASCODIGO"+"'"+",IOType:'out'}"+"],"+"null"+","+"'', false"+","+"false"+");");
         imgprompt_1_Link = ((StringUtil.StrCmp(Gx_mode, "DSP")==0) ? "" : "javascript:"+"gx.popup.openPrompt('"+"gx0010.aspx"+"',["+"{Ctrl:gx.dom.el('"+"PRODUCTOCODIGO"+"'), id:'"+"PRODUCTOCODIGO"+"'"+",IOType:'out'}"+"],"+"null"+","+"'', false"+","+"false"+");");
         edtDetalleFacturaCodigo_Enabled = 0;
         AssignProp("", false, edtDetalleFacturaCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtDetalleFacturaCodigo_Enabled), 5, 0), true);
         bttBtn_delete_Enabled = 0;
         AssignProp("", false, bttBtn_delete_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(bttBtn_delete_Enabled), 5, 0), true);
         if ( ! (0==AV7DetalleFacturaCodigo) )
         {
            A32DetalleFacturaCodigo = AV7DetalleFacturaCodigo;
            AssignAttri("", false, "A32DetalleFacturaCodigo", StringUtil.LTrimStr( (decimal)(A32DetalleFacturaCodigo), 9, 0));
         }
         if ( ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) && ! (0==AV11Insert_FacturasCodigo) )
         {
            edtFacturasCodigo_Enabled = 0;
            AssignProp("", false, edtFacturasCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtFacturasCodigo_Enabled), 5, 0), true);
         }
         else
         {
            edtFacturasCodigo_Enabled = 1;
            AssignProp("", false, edtFacturasCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtFacturasCodigo_Enabled), 5, 0), true);
         }
         if ( ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) && ! (0==AV12Insert_ProductoCodigo) )
         {
            edtProductoCodigo_Enabled = 0;
            AssignProp("", false, edtProductoCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtProductoCodigo_Enabled), 5, 0), true);
         }
         else
         {
            edtProductoCodigo_Enabled = 1;
            AssignProp("", false, edtProductoCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtProductoCodigo_Enabled), 5, 0), true);
         }
      }

      protected void standaloneModal( )
      {
         if ( ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) && ! (0==AV12Insert_ProductoCodigo) )
         {
            A1ProductoCodigo = AV12Insert_ProductoCodigo;
            AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
         }
         if ( ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) && ! (0==AV11Insert_FacturasCodigo) )
         {
            A29FacturasCodigo = AV11Insert_FacturasCodigo;
            AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
         }
         if ( StringUtil.StrCmp(Gx_mode, "DSP") == 0 )
         {
            bttBtn_enter_Enabled = 0;
            AssignProp("", false, bttBtn_enter_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(bttBtn_enter_Enabled), 5, 0), true);
         }
         else
         {
            bttBtn_enter_Enabled = 1;
            AssignProp("", false, bttBtn_enter_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(bttBtn_enter_Enabled), 5, 0), true);
         }
         if ( ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) && ( Gx_BScreen == 0 ) )
         {
            AV14Pgmname = "DetalleFactura";
            AssignAttri("", false, "AV14Pgmname", AV14Pgmname);
            /* Using cursor T00085 */
            pr_default.execute(3, new Object[] {A1ProductoCodigo});
            A2productoNombre = T00085_A2productoNombre[0];
            AssignAttri("", false, "A2productoNombre", A2productoNombre);
            A4ProductoCantidad = T00085_A4ProductoCantidad[0];
            pr_default.close(3);
            A37ProductoCantidadDisponible = A4ProductoCantidad;
            AssignAttri("", false, "A37ProductoCantidadDisponible", StringUtil.LTrimStr( (decimal)(A37ProductoCantidadDisponible), 4, 0));
         }
      }

      protected void Load089( )
      {
         /* Using cursor T00086 */
         pr_default.execute(4, new Object[] {A32DetalleFacturaCodigo});
         if ( (pr_default.getStatus(4) != 101) )
         {
            RcdFound9 = 1;
            A2productoNombre = T00086_A2productoNombre[0];
            AssignAttri("", false, "A2productoNombre", A2productoNombre);
            A35DetalleFacturaCantidad = T00086_A35DetalleFacturaCantidad[0];
            AssignAttri("", false, "A35DetalleFacturaCantidad", StringUtil.LTrimStr( (decimal)(A35DetalleFacturaCantidad), 4, 0));
            A4ProductoCantidad = T00086_A4ProductoCantidad[0];
            A29FacturasCodigo = T00086_A29FacturasCodigo[0];
            AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
            A1ProductoCodigo = T00086_A1ProductoCodigo[0];
            AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
            ZM089( -15) ;
         }
         pr_default.close(4);
         OnLoadActions089( ) ;
      }

      protected void OnLoadActions089( )
      {
         AV14Pgmname = "DetalleFactura";
         AssignAttri("", false, "AV14Pgmname", AV14Pgmname);
         A37ProductoCantidadDisponible = A4ProductoCantidad;
         AssignAttri("", false, "A37ProductoCantidadDisponible", StringUtil.LTrimStr( (decimal)(A37ProductoCantidadDisponible), 4, 0));
      }

      protected void CheckExtendedTable089( )
      {
         Gx_BScreen = 1;
         standaloneModal( ) ;
         AV14Pgmname = "DetalleFactura";
         AssignAttri("", false, "AV14Pgmname", AV14Pgmname);
         /* Using cursor T00084 */
         pr_default.execute(2, new Object[] {A29FacturasCodigo});
         if ( (pr_default.getStatus(2) == 101) )
         {
            GX_msglist.addItem("No matching 'Facturas'.", "ForeignKeyNotFound", 1, "FACTURASCODIGO");
            AnyError = 1;
            GX_FocusControl = edtFacturasCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         pr_default.close(2);
         /* Using cursor T00085 */
         pr_default.execute(3, new Object[] {A1ProductoCodigo});
         if ( (pr_default.getStatus(3) == 101) )
         {
            GX_msglist.addItem("No matching 'Producto'.", "ForeignKeyNotFound", 1, "PRODUCTOCODIGO");
            AnyError = 1;
            GX_FocusControl = edtProductoCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         A2productoNombre = T00085_A2productoNombre[0];
         AssignAttri("", false, "A2productoNombre", A2productoNombre);
         A4ProductoCantidad = T00085_A4ProductoCantidad[0];
         pr_default.close(3);
         A37ProductoCantidadDisponible = A4ProductoCantidad;
         AssignAttri("", false, "A37ProductoCantidadDisponible", StringUtil.LTrimStr( (decimal)(A37ProductoCantidadDisponible), 4, 0));
         if ( A35DetalleFacturaCantidad > A37ProductoCantidadDisponible )
         {
            GX_msglist.addItem("No hay suficiente cantidad en inventario para este producto", 1, "DETALLEFACTURACANTIDAD");
            AnyError = 1;
            GX_FocusControl = edtDetalleFacturaCantidad_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         if ( (0==A35DetalleFacturaCantidad) )
         {
            GX_msglist.addItem("La cantidad no puede estar vacia", 1, "DETALLEFACTURACANTIDAD");
            AnyError = 1;
            GX_FocusControl = edtDetalleFacturaCantidad_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         if ( A35DetalleFacturaCantidad <= 0 )
         {
            GX_msglist.addItem("La cantidad debe ser mayot a 0", 1, "DETALLEFACTURACANTIDAD");
            AnyError = 1;
            GX_FocusControl = edtDetalleFacturaCantidad_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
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

      protected void gxLoad_16( int A29FacturasCodigo )
      {
         /* Using cursor T00087 */
         pr_default.execute(5, new Object[] {A29FacturasCodigo});
         if ( (pr_default.getStatus(5) == 101) )
         {
            GX_msglist.addItem("No matching 'Facturas'.", "ForeignKeyNotFound", 1, "FACTURASCODIGO");
            AnyError = 1;
            GX_FocusControl = edtFacturasCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         GxWebStd.set_html_headers( context, 0, "", "");
         AddString( "[[") ;
         AddString( "]") ;
         if ( (pr_default.getStatus(5) == 101) )
         {
            AddString( ",") ;
            AddString( "101") ;
         }
         AddString( "]") ;
         pr_default.close(5);
      }

      protected void gxLoad_17( long A1ProductoCodigo )
      {
         /* Using cursor T00088 */
         pr_default.execute(6, new Object[] {A1ProductoCodigo});
         if ( (pr_default.getStatus(6) == 101) )
         {
            GX_msglist.addItem("No matching 'Producto'.", "ForeignKeyNotFound", 1, "PRODUCTOCODIGO");
            AnyError = 1;
            GX_FocusControl = edtProductoCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         A2productoNombre = T00088_A2productoNombre[0];
         AssignAttri("", false, "A2productoNombre", A2productoNombre);
         A4ProductoCantidad = T00088_A4ProductoCantidad[0];
         GxWebStd.set_html_headers( context, 0, "", "");
         AddString( "[[") ;
         AddString( "\""+GXUtil.EncodeJSConstant( StringUtil.RTrim( A2productoNombre))+"\""+","+"\""+GXUtil.EncodeJSConstant( StringUtil.LTrim( StringUtil.NToC( (decimal)(A4ProductoCantidad), 4, 0, ".", "")))+"\"") ;
         AddString( "]") ;
         if ( (pr_default.getStatus(6) == 101) )
         {
            AddString( ",") ;
            AddString( "101") ;
         }
         AddString( "]") ;
         pr_default.close(6);
      }

      protected void GetKey089( )
      {
         /* Using cursor T00089 */
         pr_default.execute(7, new Object[] {A32DetalleFacturaCodigo});
         if ( (pr_default.getStatus(7) != 101) )
         {
            RcdFound9 = 1;
         }
         else
         {
            RcdFound9 = 0;
         }
         pr_default.close(7);
      }

      protected void getByPrimaryKey( )
      {
         /* Using cursor T00083 */
         pr_default.execute(1, new Object[] {A32DetalleFacturaCodigo});
         if ( (pr_default.getStatus(1) != 101) )
         {
            ZM089( 15) ;
            RcdFound9 = 1;
            A32DetalleFacturaCodigo = T00083_A32DetalleFacturaCodigo[0];
            AssignAttri("", false, "A32DetalleFacturaCodigo", StringUtil.LTrimStr( (decimal)(A32DetalleFacturaCodigo), 9, 0));
            A35DetalleFacturaCantidad = T00083_A35DetalleFacturaCantidad[0];
            AssignAttri("", false, "A35DetalleFacturaCantidad", StringUtil.LTrimStr( (decimal)(A35DetalleFacturaCantidad), 4, 0));
            A29FacturasCodigo = T00083_A29FacturasCodigo[0];
            AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
            A1ProductoCodigo = T00083_A1ProductoCodigo[0];
            AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
            Z32DetalleFacturaCodigo = A32DetalleFacturaCodigo;
            sMode9 = Gx_mode;
            Gx_mode = "DSP";
            AssignAttri("", false, "Gx_mode", Gx_mode);
            Load089( ) ;
            if ( AnyError == 1 )
            {
               RcdFound9 = 0;
               InitializeNonKey089( ) ;
            }
            Gx_mode = sMode9;
            AssignAttri("", false, "Gx_mode", Gx_mode);
         }
         else
         {
            RcdFound9 = 0;
            InitializeNonKey089( ) ;
            sMode9 = Gx_mode;
            Gx_mode = "DSP";
            AssignAttri("", false, "Gx_mode", Gx_mode);
            standaloneModal( ) ;
            Gx_mode = sMode9;
            AssignAttri("", false, "Gx_mode", Gx_mode);
         }
         pr_default.close(1);
      }

      protected void getEqualNoModal( )
      {
         GetKey089( ) ;
         if ( RcdFound9 == 0 )
         {
         }
         else
         {
         }
         getByPrimaryKey( ) ;
      }

      protected void move_next( )
      {
         RcdFound9 = 0;
         /* Using cursor T000810 */
         pr_default.execute(8, new Object[] {A32DetalleFacturaCodigo});
         if ( (pr_default.getStatus(8) != 101) )
         {
            while ( (pr_default.getStatus(8) != 101) && ( ( T000810_A32DetalleFacturaCodigo[0] < A32DetalleFacturaCodigo ) ) )
            {
               pr_default.readNext(8);
            }
            if ( (pr_default.getStatus(8) != 101) && ( ( T000810_A32DetalleFacturaCodigo[0] > A32DetalleFacturaCodigo ) ) )
            {
               A32DetalleFacturaCodigo = T000810_A32DetalleFacturaCodigo[0];
               AssignAttri("", false, "A32DetalleFacturaCodigo", StringUtil.LTrimStr( (decimal)(A32DetalleFacturaCodigo), 9, 0));
               RcdFound9 = 1;
            }
         }
         pr_default.close(8);
      }

      protected void move_previous( )
      {
         RcdFound9 = 0;
         /* Using cursor T000811 */
         pr_default.execute(9, new Object[] {A32DetalleFacturaCodigo});
         if ( (pr_default.getStatus(9) != 101) )
         {
            while ( (pr_default.getStatus(9) != 101) && ( ( T000811_A32DetalleFacturaCodigo[0] > A32DetalleFacturaCodigo ) ) )
            {
               pr_default.readNext(9);
            }
            if ( (pr_default.getStatus(9) != 101) && ( ( T000811_A32DetalleFacturaCodigo[0] < A32DetalleFacturaCodigo ) ) )
            {
               A32DetalleFacturaCodigo = T000811_A32DetalleFacturaCodigo[0];
               AssignAttri("", false, "A32DetalleFacturaCodigo", StringUtil.LTrimStr( (decimal)(A32DetalleFacturaCodigo), 9, 0));
               RcdFound9 = 1;
            }
         }
         pr_default.close(9);
      }

      protected void btn_enter( )
      {
         nKeyPressed = 1;
         GetKey089( ) ;
         if ( IsIns( ) )
         {
            /* Insert record */
            GX_FocusControl = edtFacturasCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
            Insert089( ) ;
            if ( AnyError == 1 )
            {
               GX_FocusControl = "";
               AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
            }
         }
         else
         {
            if ( RcdFound9 == 1 )
            {
               if ( A32DetalleFacturaCodigo != Z32DetalleFacturaCodigo )
               {
                  A32DetalleFacturaCodigo = Z32DetalleFacturaCodigo;
                  AssignAttri("", false, "A32DetalleFacturaCodigo", StringUtil.LTrimStr( (decimal)(A32DetalleFacturaCodigo), 9, 0));
                  GX_msglist.addItem(context.GetMessage( "GXM_getbeforeupd", ""), "CandidateKeyNotFound", 1, "DETALLEFACTURACODIGO");
                  AnyError = 1;
                  GX_FocusControl = edtDetalleFacturaCodigo_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
               }
               else if ( IsDlt( ) )
               {
                  delete( ) ;
                  AfterTrn( ) ;
                  GX_FocusControl = edtFacturasCodigo_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
               }
               else
               {
                  /* Update record */
                  Update089( ) ;
                  GX_FocusControl = edtFacturasCodigo_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
               }
            }
            else
            {
               if ( A32DetalleFacturaCodigo != Z32DetalleFacturaCodigo )
               {
                  /* Insert record */
                  GX_FocusControl = edtFacturasCodigo_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  Insert089( ) ;
                  if ( AnyError == 1 )
                  {
                     GX_FocusControl = "";
                     AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  }
               }
               else
               {
                  if ( StringUtil.StrCmp(Gx_mode, "UPD") == 0 )
                  {
                     GX_msglist.addItem(context.GetMessage( "GXM_recdeleted", ""), 1, "DETALLEFACTURACODIGO");
                     AnyError = 1;
                     GX_FocusControl = edtDetalleFacturaCodigo_Internalname;
                     AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  }
                  else
                  {
                     /* Insert record */
                     GX_FocusControl = edtFacturasCodigo_Internalname;
                     AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                     Insert089( ) ;
                     if ( AnyError == 1 )
                     {
                        GX_FocusControl = "";
                        AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                     }
                  }
               }
            }
         }
         AfterTrn( ) ;
         if ( IsUpd( ) || IsDlt( ) )
         {
            if ( AnyError == 0 )
            {
               context.nUserReturn = 1;
            }
         }
      }

      protected void btn_delete( )
      {
         if ( A32DetalleFacturaCodigo != Z32DetalleFacturaCodigo )
         {
            A32DetalleFacturaCodigo = Z32DetalleFacturaCodigo;
            AssignAttri("", false, "A32DetalleFacturaCodigo", StringUtil.LTrimStr( (decimal)(A32DetalleFacturaCodigo), 9, 0));
            GX_msglist.addItem(context.GetMessage( "GXM_getbeforedlt", ""), 1, "DETALLEFACTURACODIGO");
            AnyError = 1;
            GX_FocusControl = edtDetalleFacturaCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         else
         {
            delete( ) ;
            AfterTrn( ) ;
            GX_FocusControl = edtFacturasCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         if ( AnyError != 0 )
         {
         }
      }

      protected void CheckOptimisticConcurrency089( )
      {
         if ( ! IsIns( ) )
         {
            /* Using cursor T00082 */
            pr_default.execute(0, new Object[] {A32DetalleFacturaCodigo});
            if ( (pr_default.getStatus(0) == 103) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"DetalleFactura"}), "RecordIsLocked", 1, "");
               AnyError = 1;
               return  ;
            }
            if ( (pr_default.getStatus(0) == 101) || ( Z35DetalleFacturaCantidad != T00082_A35DetalleFacturaCantidad[0] ) || ( Z29FacturasCodigo != T00082_A29FacturasCodigo[0] ) || ( Z1ProductoCodigo != T00082_A1ProductoCodigo[0] ) )
            {
               if ( Z35DetalleFacturaCantidad != T00082_A35DetalleFacturaCantidad[0] )
               {
                  GXUtil.WriteLog("detallefactura:[seudo value changed for attri]"+"DetalleFacturaCantidad");
                  GXUtil.WriteLogRaw("Old: ",Z35DetalleFacturaCantidad);
                  GXUtil.WriteLogRaw("Current: ",T00082_A35DetalleFacturaCantidad[0]);
               }
               if ( Z29FacturasCodigo != T00082_A29FacturasCodigo[0] )
               {
                  GXUtil.WriteLog("detallefactura:[seudo value changed for attri]"+"FacturasCodigo");
                  GXUtil.WriteLogRaw("Old: ",Z29FacturasCodigo);
                  GXUtil.WriteLogRaw("Current: ",T00082_A29FacturasCodigo[0]);
               }
               if ( Z1ProductoCodigo != T00082_A1ProductoCodigo[0] )
               {
                  GXUtil.WriteLog("detallefactura:[seudo value changed for attri]"+"ProductoCodigo");
                  GXUtil.WriteLogRaw("Old: ",Z1ProductoCodigo);
                  GXUtil.WriteLogRaw("Current: ",T00082_A1ProductoCodigo[0]);
               }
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
                     /* Using cursor T000812 */
                     pr_default.execute(10, new Object[] {A35DetalleFacturaCantidad, A29FacturasCodigo, A1ProductoCodigo});
                     A32DetalleFacturaCodigo = T000812_A32DetalleFacturaCodigo[0];
                     AssignAttri("", false, "A32DetalleFacturaCodigo", StringUtil.LTrimStr( (decimal)(A32DetalleFacturaCodigo), 9, 0));
                     pr_default.close(10);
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
                           ResetCaption080( ) ;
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
                     /* Using cursor T000813 */
                     pr_default.execute(11, new Object[] {A35DetalleFacturaCantidad, A29FacturasCodigo, A1ProductoCodigo, A32DetalleFacturaCodigo});
                     pr_default.close(11);
                     pr_default.SmartCacheProvider.SetUpdated("DetalleFactura");
                     if ( (pr_default.getStatus(11) == 103) )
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
                           if ( IsUpd( ) || IsDlt( ) )
                           {
                              if ( AnyError == 0 )
                              {
                                 context.nUserReturn = 1;
                              }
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
                  /* Using cursor T000814 */
                  pr_default.execute(12, new Object[] {A32DetalleFacturaCodigo});
                  pr_default.close(12);
                  pr_default.SmartCacheProvider.SetUpdated("DetalleFactura");
                  if ( AnyError == 0 )
                  {
                     /* Start of After( delete) rules */
                     /* End of After( delete) rules */
                     if ( AnyError == 0 )
                     {
                        if ( IsUpd( ) || IsDlt( ) )
                        {
                           if ( AnyError == 0 )
                           {
                              context.nUserReturn = 1;
                           }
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
         }
         sMode9 = Gx_mode;
         Gx_mode = "DLT";
         AssignAttri("", false, "Gx_mode", Gx_mode);
         EndLevel089( ) ;
         Gx_mode = sMode9;
         AssignAttri("", false, "Gx_mode", Gx_mode);
      }

      protected void OnDeleteControls089( )
      {
         standaloneModal( ) ;
         if ( AnyError == 0 )
         {
            /* Delete mode formulas */
            AV14Pgmname = "DetalleFactura";
            AssignAttri("", false, "AV14Pgmname", AV14Pgmname);
            /* Using cursor T000815 */
            pr_default.execute(13, new Object[] {A1ProductoCodigo});
            A2productoNombre = T000815_A2productoNombre[0];
            AssignAttri("", false, "A2productoNombre", A2productoNombre);
            A4ProductoCantidad = T000815_A4ProductoCantidad[0];
            pr_default.close(13);
            A37ProductoCantidadDisponible = A4ProductoCantidad;
            AssignAttri("", false, "A37ProductoCantidadDisponible", StringUtil.LTrimStr( (decimal)(A37ProductoCantidadDisponible), 4, 0));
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
            pr_default.close(1);
            pr_default.close(13);
            context.CommitDataStores("detallefactura",pr_default);
            if ( AnyError == 0 )
            {
               ConfirmValues080( ) ;
            }
            /* After transaction rules */
            /* Execute 'After Trn' event if defined. */
            trnEnded = 1;
         }
         else
         {
            pr_default.close(1);
            pr_default.close(13);
            context.RollbackDataStores("detallefactura",pr_default);
         }
         IsModified = 0;
         if ( AnyError != 0 )
         {
            context.wjLoc = "";
            context.nUserReturn = 0;
         }
      }

      public void ScanStart089( )
      {
         /* Scan By routine */
         /* Using cursor T000816 */
         pr_default.execute(14);
         RcdFound9 = 0;
         if ( (pr_default.getStatus(14) != 101) )
         {
            RcdFound9 = 1;
            A32DetalleFacturaCodigo = T000816_A32DetalleFacturaCodigo[0];
            AssignAttri("", false, "A32DetalleFacturaCodigo", StringUtil.LTrimStr( (decimal)(A32DetalleFacturaCodigo), 9, 0));
         }
         /* Load Subordinate Levels */
      }

      protected void ScanNext089( )
      {
         /* Scan next routine */
         pr_default.readNext(14);
         RcdFound9 = 0;
         if ( (pr_default.getStatus(14) != 101) )
         {
            RcdFound9 = 1;
            A32DetalleFacturaCodigo = T000816_A32DetalleFacturaCodigo[0];
            AssignAttri("", false, "A32DetalleFacturaCodigo", StringUtil.LTrimStr( (decimal)(A32DetalleFacturaCodigo), 9, 0));
         }
      }

      protected void ScanEnd089( )
      {
         pr_default.close(14);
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
         edtDetalleFacturaCodigo_Enabled = 0;
         AssignProp("", false, edtDetalleFacturaCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtDetalleFacturaCodigo_Enabled), 5, 0), true);
         edtFacturasCodigo_Enabled = 0;
         AssignProp("", false, edtFacturasCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtFacturasCodigo_Enabled), 5, 0), true);
         edtProductoCodigo_Enabled = 0;
         AssignProp("", false, edtProductoCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtProductoCodigo_Enabled), 5, 0), true);
         edtproductoNombre_Enabled = 0;
         AssignProp("", false, edtproductoNombre_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtproductoNombre_Enabled), 5, 0), true);
         edtDetalleFacturaCantidad_Enabled = 0;
         AssignProp("", false, edtDetalleFacturaCantidad_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtDetalleFacturaCantidad_Enabled), 5, 0), true);
         edtProductoCantidadDisponible_Enabled = 0;
         AssignProp("", false, edtProductoCantidadDisponible_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtProductoCantidadDisponible_Enabled), 5, 0), true);
      }

      protected void send_integrity_lvl_hashes089( )
      {
      }

      protected void assign_properties_default( )
      {
      }

      protected void ConfirmValues080( )
      {
      }

      public override void RenderHtmlHeaders( )
      {
         GxWebStd.gx_html_headers( context, 0, "", "", Form.Meta, Form.Metaequiv, true);
      }

      public override void RenderHtmlOpenForm( )
      {
         if ( context.isSpaRequest( ) )
         {
            enableOutput();
         }
         context.WriteHtmlText( "<title>") ;
         context.SendWebValue( Form.Caption) ;
         context.WriteHtmlTextNl( "</title>") ;
         if ( context.isSpaRequest( ) )
         {
            disableOutput();
         }
         if ( StringUtil.Len( sDynURL) > 0 )
         {
            context.WriteHtmlText( "<BASE href=\""+sDynURL+"\" />") ;
         }
         define_styles( ) ;
         MasterPageObj.master_styles();
         CloseStyles();
         if ( ( ( context.GetBrowserType( ) == 1 ) || ( context.GetBrowserType( ) == 5 ) ) && ( StringUtil.StrCmp(context.GetBrowserVersion( ), "7.0") == 0 ) )
         {
            context.AddJavascriptSource("json2.js", "?"+context.GetBuildNumber( 219440), false, true);
         }
         context.AddJavascriptSource("jquery.js", "?"+context.GetBuildNumber( 219440), false, true);
         context.AddJavascriptSource("gxgral.js", "?"+context.GetBuildNumber( 219440), false, true);
         context.AddJavascriptSource("gxcfg.js", "?"+GetCacheInvalidationToken( ), false, true);
         if ( context.isSpaRequest( ) )
         {
            enableOutput();
         }
         context.WriteHtmlText( Form.Headerrawhtml) ;
         context.CloseHtmlHeader();
         if ( context.isSpaRequest( ) )
         {
            disableOutput();
         }
         FormProcess = " data-HasEnter=\"true\" data-Skiponenter=\"false\"";
         context.WriteHtmlText( "<body ") ;
         if ( StringUtil.StrCmp(context.GetLanguageProperty( "rtl"), "true") == 0 )
         {
            context.WriteHtmlText( " dir=\"rtl\" ") ;
         }
         bodyStyle = "" + "background-color:" + context.BuildHTMLColor( Form.Backcolor) + ";color:" + context.BuildHTMLColor( Form.Textcolor) + ";";
         bodyStyle += "-moz-opacity:0;opacity:0;";
         if ( ! ( String.IsNullOrEmpty(StringUtil.RTrim( Form.Background)) ) )
         {
            bodyStyle += " background-image:url(" + context.convertURL( Form.Background) + ")";
         }
         context.WriteHtmlText( " "+"class=\"form-horizontal Form\""+" "+ "style='"+bodyStyle+"'") ;
         context.WriteHtmlText( FormProcess+">") ;
         context.skipLines(1);
         context.WriteHtmlTextNl( "<form id=\"MAINFORM\" autocomplete=\"off\" name=\"MAINFORM\" method=\"post\" tabindex=-1  class=\"form-horizontal Form\" data-gx-class=\"form-horizontal Form\" novalidate action=\""+formatLink("detallefactura.aspx", new object[] {UrlEncode(StringUtil.RTrim(Gx_mode)),UrlEncode(StringUtil.LTrimStr(AV7DetalleFacturaCodigo,9,0))}, new string[] {"Gx_mode","DetalleFacturaCodigo"}) +"\">") ;
         GxWebStd.gx_hidden_field( context, "_EventName", "");
         GxWebStd.gx_hidden_field( context, "_EventGridId", "");
         GxWebStd.gx_hidden_field( context, "_EventRowId", "");
         context.WriteHtmlText( "<div style=\"height:0;overflow:hidden\"><input type=\"submit\" title=\"submit\"  disabled></div>") ;
         AssignProp("", false, "FORM", "Class", "form-horizontal Form", true);
         toggleJsOutput = isJsOutputEnabled( );
         if ( context.isSpaRequest( ) )
         {
            disableJsOutput();
         }
      }

      protected void send_integrity_footer_hashes( )
      {
         GXKey = Decrypt64( context.GetCookie( "GX_SESSION_ID"), Crypto.GetServerKey( ));
         forbiddenHiddens = new GXProperties();
         forbiddenHiddens.Add("hshsalt", "hsh"+"DetalleFactura");
         forbiddenHiddens.Add("DetalleFacturaCodigo", context.localUtil.Format( (decimal)(A32DetalleFacturaCodigo), "ZZZZZZZZ9"));
         forbiddenHiddens.Add("Gx_mode", StringUtil.RTrim( context.localUtil.Format( Gx_mode, "@!")));
         GxWebStd.gx_hidden_field( context, "hsh", GetEncryptedHash( forbiddenHiddens.ToString(), GXKey));
         GXUtil.WriteLogInfo("detallefactura:[ SendSecurityCheck value for]"+forbiddenHiddens.ToJSonString());
      }

      protected void SendCloseFormHiddens( )
      {
         /* Send hidden variables. */
         /* Send saved values. */
         send_integrity_footer_hashes( ) ;
         GxWebStd.gx_hidden_field( context, "Z32DetalleFacturaCodigo", StringUtil.LTrim( StringUtil.NToC( (decimal)(Z32DetalleFacturaCodigo), 9, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "Z35DetalleFacturaCantidad", StringUtil.LTrim( StringUtil.NToC( (decimal)(Z35DetalleFacturaCantidad), 4, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "Z29FacturasCodigo", StringUtil.LTrim( StringUtil.NToC( (decimal)(Z29FacturasCodigo), 8, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "Z1ProductoCodigo", StringUtil.LTrim( StringUtil.NToC( (decimal)(Z1ProductoCodigo), 10, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "IsConfirmed", StringUtil.LTrim( StringUtil.NToC( (decimal)(IsConfirmed), 4, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "IsModified", StringUtil.LTrim( StringUtil.NToC( (decimal)(IsModified), 4, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "Mode", StringUtil.RTrim( Gx_mode));
         GxWebStd.gx_hidden_field( context, "gxhash_Mode", GetSecureSignedToken( "", StringUtil.RTrim( context.localUtil.Format( Gx_mode, "@!")), context));
         GxWebStd.gx_hidden_field( context, "N29FacturasCodigo", StringUtil.LTrim( StringUtil.NToC( (decimal)(A29FacturasCodigo), 8, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "N1ProductoCodigo", StringUtil.LTrim( StringUtil.NToC( (decimal)(A1ProductoCodigo), 10, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "vMODE", StringUtil.RTrim( Gx_mode));
         GxWebStd.gx_hidden_field( context, "gxhash_vMODE", GetSecureSignedToken( "", StringUtil.RTrim( context.localUtil.Format( Gx_mode, "@!")), context));
         if ( context.isAjaxRequest( ) )
         {
            context.httpAjaxContext.ajax_rsp_assign_sdt_attri("", false, "vTRNCONTEXT", AV9TrnContext);
         }
         else
         {
            context.httpAjaxContext.ajax_rsp_assign_hidden_sdt("vTRNCONTEXT", AV9TrnContext);
         }
         GxWebStd.gx_hidden_field( context, "gxhash_vTRNCONTEXT", GetSecureSignedToken( "", AV9TrnContext, context));
         GxWebStd.gx_hidden_field( context, "PRODUCTOCANTIDAD", StringUtil.LTrim( StringUtil.NToC( (decimal)(A4ProductoCantidad), 4, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "vDETALLEFACTURACODIGO", StringUtil.LTrim( StringUtil.NToC( (decimal)(AV7DetalleFacturaCodigo), 9, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "gxhash_vDETALLEFACTURACODIGO", GetSecureSignedToken( "", context.localUtil.Format( (decimal)(AV7DetalleFacturaCodigo), "ZZZZZZZZ9"), context));
         GxWebStd.gx_hidden_field( context, "vINSERT_FACTURASCODIGO", StringUtil.LTrim( StringUtil.NToC( (decimal)(AV11Insert_FacturasCodigo), 8, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "vINSERT_PRODUCTOCODIGO", StringUtil.LTrim( StringUtil.NToC( (decimal)(AV12Insert_ProductoCodigo), 10, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "vPGMNAME", StringUtil.RTrim( AV14Pgmname));
      }

      public override void RenderHtmlCloseForm( )
      {
         SendCloseFormHiddens( ) ;
         GxWebStd.gx_hidden_field( context, "GX_FocusControl", GX_FocusControl);
         SendAjaxEncryptionKey();
         SendSecurityToken(sPrefix);
         SendComponentObjects();
         SendServerCommands();
         SendState();
         if ( context.isSpaRequest( ) )
         {
            disableOutput();
         }
         context.WriteHtmlTextNl( "</form>") ;
         if ( context.isSpaRequest( ) )
         {
            enableOutput();
         }
         include_jscripts( ) ;
      }

      public override short ExecuteStartEvent( )
      {
         standaloneStartup( ) ;
         gxajaxcallmode = (short)((isAjaxCallMode( ) ? 1 : 0));
         return gxajaxcallmode ;
      }

      public override void RenderHtmlContent( )
      {
         context.WriteHtmlText( "<div") ;
         GxWebStd.ClassAttribute( context, "gx-ct-body"+" "+(String.IsNullOrEmpty(StringUtil.RTrim( Form.Class)) ? "form-horizontal Form" : Form.Class)+"-fx");
         context.WriteHtmlText( ">") ;
         Draw( ) ;
         context.WriteHtmlText( "</div>") ;
      }

      public override void DispatchEvents( )
      {
         Process( ) ;
      }

      public override bool HasEnterEvent( )
      {
         return true ;
      }

      public override GXWebForm GetForm( )
      {
         return Form ;
      }

      public override string GetSelfLink( )
      {
         return formatLink("detallefactura.aspx", new object[] {UrlEncode(StringUtil.RTrim(Gx_mode)),UrlEncode(StringUtil.LTrimStr(AV7DetalleFacturaCodigo,9,0))}, new string[] {"Gx_mode","DetalleFacturaCodigo"})  ;
      }

      public override string GetPgmname( )
      {
         return "DetalleFactura" ;
      }

      public override string GetPgmdesc( )
      {
         return "Detalle Factura" ;
      }

      protected void InitializeNonKey089( )
      {
         A29FacturasCodigo = 0;
         AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
         A1ProductoCodigo = 0;
         AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
         A2productoNombre = "";
         AssignAttri("", false, "A2productoNombre", A2productoNombre);
         A35DetalleFacturaCantidad = 0;
         AssignAttri("", false, "A35DetalleFacturaCantidad", StringUtil.LTrimStr( (decimal)(A35DetalleFacturaCantidad), 4, 0));
         A37ProductoCantidadDisponible = 0;
         AssignAttri("", false, "A37ProductoCantidadDisponible", StringUtil.LTrimStr( (decimal)(A37ProductoCantidadDisponible), 4, 0));
         A4ProductoCantidad = 0;
         AssignAttri("", false, "A4ProductoCantidad", StringUtil.LTrimStr( (decimal)(A4ProductoCantidad), 4, 0));
         Z35DetalleFacturaCantidad = 0;
         Z29FacturasCodigo = 0;
         Z1ProductoCodigo = 0;
      }

      protected void InitAll089( )
      {
         A32DetalleFacturaCodigo = 0;
         AssignAttri("", false, "A32DetalleFacturaCodigo", StringUtil.LTrimStr( (decimal)(A32DetalleFacturaCodigo), 9, 0));
         InitializeNonKey089( ) ;
      }

      protected void StandaloneModalInsert( )
      {
      }

      protected void define_styles( )
      {
         AddThemeStyleSheetFile("", context.GetTheme( )+".css", "?"+GetCacheInvalidationToken( ));
         bool outputEnabled = isOutputEnabled( );
         if ( context.isSpaRequest( ) )
         {
            enableOutput();
         }
         idxLst = 1;
         while ( idxLst <= Form.Jscriptsrc.Count )
         {
            context.AddJavascriptSource(StringUtil.RTrim( ((string)Form.Jscriptsrc.Item(idxLst))), "?2025111123264560", true, true);
            idxLst = (int)(idxLst+1);
         }
         if ( ! outputEnabled )
         {
            if ( context.isSpaRequest( ) )
            {
               disableOutput();
            }
         }
         /* End function define_styles */
      }

      protected void include_jscripts( )
      {
         context.AddJavascriptSource("messages.eng.js", "?"+GetCacheInvalidationToken( ), false, true);
         context.AddJavascriptSource("detallefactura.js", "?2025111123264560", false, true);
         /* End function include_jscripts */
      }

      protected void init_default_properties( )
      {
         lblTitle_Internalname = "TITLE";
         divTitlecontainer_Internalname = "TITLECONTAINER";
         bttBtn_first_Internalname = "BTN_FIRST";
         bttBtn_previous_Internalname = "BTN_PREVIOUS";
         bttBtn_next_Internalname = "BTN_NEXT";
         bttBtn_last_Internalname = "BTN_LAST";
         bttBtn_select_Internalname = "BTN_SELECT";
         divToolbarcell_Internalname = "TOOLBARCELL";
         edtDetalleFacturaCodigo_Internalname = "DETALLEFACTURACODIGO";
         edtFacturasCodigo_Internalname = "FACTURASCODIGO";
         edtProductoCodigo_Internalname = "PRODUCTOCODIGO";
         edtproductoNombre_Internalname = "PRODUCTONOMBRE";
         edtDetalleFacturaCantidad_Internalname = "DETALLEFACTURACANTIDAD";
         edtProductoCantidadDisponible_Internalname = "PRODUCTOCANTIDADDISPONIBLE";
         divFormcontainer_Internalname = "FORMCONTAINER";
         bttBtn_enter_Internalname = "BTN_ENTER";
         bttBtn_cancel_Internalname = "BTN_CANCEL";
         bttBtn_delete_Internalname = "BTN_DELETE";
         divMaintable_Internalname = "MAINTABLE";
         Form.Internalname = "FORM";
         imgprompt_29_Internalname = "PROMPT_29";
         imgprompt_1_Internalname = "PROMPT_1";
      }

      public override void initialize_properties( )
      {
         context.SetDefaultTheme("Farmacia", true);
         if ( context.isSpaRequest( ) )
         {
            disableJsOutput();
         }
         init_default_properties( ) ;
         Form.Headerrawhtml = "";
         Form.Background = "";
         Form.Textcolor = 0;
         Form.Backcolor = (int)(0xFFFFFF);
         Form.Caption = "Detalle Factura";
         bttBtn_delete_Enabled = 0;
         bttBtn_delete_Visible = 1;
         bttBtn_cancel_Visible = 1;
         bttBtn_enter_Tooltiptext = "Confirm";
         bttBtn_enter_Caption = "Confirm";
         bttBtn_enter_Enabled = 1;
         bttBtn_enter_Visible = 1;
         edtProductoCantidadDisponible_Jsonclick = "";
         edtProductoCantidadDisponible_Enabled = 0;
         edtDetalleFacturaCantidad_Jsonclick = "";
         edtDetalleFacturaCantidad_Enabled = 1;
         edtproductoNombre_Jsonclick = "";
         edtproductoNombre_Enabled = 0;
         imgprompt_1_Visible = 1;
         imgprompt_1_Link = "";
         edtProductoCodigo_Jsonclick = "";
         edtProductoCodigo_Enabled = 1;
         imgprompt_29_Visible = 1;
         imgprompt_29_Link = "";
         edtFacturasCodigo_Jsonclick = "";
         edtFacturasCodigo_Enabled = 1;
         edtDetalleFacturaCodigo_Jsonclick = "";
         edtDetalleFacturaCodigo_Enabled = 0;
         bttBtn_select_Visible = 1;
         bttBtn_last_Visible = 1;
         bttBtn_next_Visible = 1;
         bttBtn_previous_Visible = 1;
         bttBtn_first_Visible = 1;
         context.GX_msglist.DisplayMode = 1;
         if ( context.isSpaRequest( ) )
         {
            enableJsOutput();
         }
      }

      protected void dynload_actions( )
      {
         /* End function dynload_actions */
      }

      protected void init_web_controls( )
      {
         /* End function init_web_controls */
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

      public void Valid_Facturascodigo( )
      {
         /* Using cursor T000817 */
         pr_default.execute(15, new Object[] {A29FacturasCodigo});
         if ( (pr_default.getStatus(15) == 101) )
         {
            GX_msglist.addItem("No matching 'Facturas'.", "ForeignKeyNotFound", 1, "FACTURASCODIGO");
            AnyError = 1;
            GX_FocusControl = edtFacturasCodigo_Internalname;
         }
         pr_default.close(15);
         dynload_actions( ) ;
         /*  Sending validation outputs */
      }

      public void Valid_Productocodigo( )
      {
         /* Using cursor T000815 */
         pr_default.execute(13, new Object[] {A1ProductoCodigo});
         if ( (pr_default.getStatus(13) == 101) )
         {
            GX_msglist.addItem("No matching 'Producto'.", "ForeignKeyNotFound", 1, "PRODUCTOCODIGO");
            AnyError = 1;
            GX_FocusControl = edtProductoCodigo_Internalname;
         }
         A2productoNombre = T000815_A2productoNombre[0];
         A4ProductoCantidad = T000815_A4ProductoCantidad[0];
         pr_default.close(13);
         A37ProductoCantidadDisponible = A4ProductoCantidad;
         dynload_actions( ) ;
         /*  Sending validation outputs */
         AssignAttri("", false, "A2productoNombre", StringUtil.RTrim( A2productoNombre));
         AssignAttri("", false, "A4ProductoCantidad", StringUtil.LTrim( StringUtil.NToC( (decimal)(A4ProductoCantidad), 4, 0, ".", "")));
         AssignAttri("", false, "A37ProductoCantidadDisponible", StringUtil.LTrim( StringUtil.NToC( (decimal)(A37ProductoCantidadDisponible), 4, 0, ".", "")));
      }

      public override bool SupportAjaxEvent( )
      {
         return true ;
      }

      public override void InitializeDynEvents( )
      {
         setEventMetadata("ENTER","""{"handler":"UserMainFullajax","iparms":[{"postForm":true},{"av":"Gx_mode","fld":"vMODE","pic":"@!","hsh":true},{"av":"AV7DetalleFacturaCodigo","fld":"vDETALLEFACTURACODIGO","pic":"ZZZZZZZZ9","hsh":true}]}""");
         setEventMetadata("REFRESH","""{"handler":"Refresh","iparms":[{"av":"Gx_mode","fld":"vMODE","pic":"@!","hsh":true},{"av":"AV9TrnContext","fld":"vTRNCONTEXT","hsh":true},{"av":"AV7DetalleFacturaCodigo","fld":"vDETALLEFACTURACODIGO","pic":"ZZZZZZZZ9","hsh":true},{"av":"A32DetalleFacturaCodigo","fld":"DETALLEFACTURACODIGO","pic":"ZZZZZZZZ9"}]}""");
         setEventMetadata("AFTER TRN","""{"handler":"E12082","iparms":[{"av":"Gx_mode","fld":"vMODE","pic":"@!","hsh":true},{"av":"AV9TrnContext","fld":"vTRNCONTEXT","hsh":true}]}""");
         setEventMetadata("VALID_DETALLEFACTURACODIGO","""{"handler":"Valid_Detallefacturacodigo","iparms":[]}""");
         setEventMetadata("VALID_FACTURASCODIGO","""{"handler":"Valid_Facturascodigo","iparms":[{"av":"A29FacturasCodigo","fld":"FACTURASCODIGO","pic":"ZZZZZZZ9"}]}""");
         setEventMetadata("VALID_PRODUCTOCODIGO","""{"handler":"Valid_Productocodigo","iparms":[{"av":"A1ProductoCodigo","fld":"PRODUCTOCODIGO","pic":"ZZZZZZZZZ9"},{"av":"A4ProductoCantidad","fld":"PRODUCTOCANTIDAD","pic":"ZZZ9"},{"av":"A2productoNombre","fld":"PRODUCTONOMBRE"},{"av":"A37ProductoCantidadDisponible","fld":"PRODUCTOCANTIDADDISPONIBLE","pic":"ZZZ9"}]""");
         setEventMetadata("VALID_PRODUCTOCODIGO",""","oparms":[{"av":"A2productoNombre","fld":"PRODUCTONOMBRE"},{"av":"A4ProductoCantidad","fld":"PRODUCTOCANTIDAD","pic":"ZZZ9"},{"av":"A37ProductoCantidadDisponible","fld":"PRODUCTOCANTIDADDISPONIBLE","pic":"ZZZ9"}]}""");
         setEventMetadata("VALID_DETALLEFACTURACANTIDAD","""{"handler":"Valid_Detallefacturacantidad","iparms":[]}""");
         setEventMetadata("VALID_PRODUCTOCANTIDADDISPONIBLE","""{"handler":"Valid_Productocantidaddisponible","iparms":[]}""");
         return  ;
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
         pr_default.close(15);
         pr_default.close(13);
      }

      public override void initialize( )
      {
         sPrefix = "";
         wcpOGx_mode = "";
         gxfirstwebparm = "";
         gxfirstwebparm_bkp = "";
         GXKey = "";
         PreviousTooltip = "";
         PreviousCaption = "";
         Form = new GXWebForm();
         GX_FocusControl = "";
         lblTitle_Jsonclick = "";
         ClassString = "";
         StyleString = "";
         TempTags = "";
         bttBtn_first_Jsonclick = "";
         bttBtn_previous_Jsonclick = "";
         bttBtn_next_Jsonclick = "";
         bttBtn_last_Jsonclick = "";
         bttBtn_select_Jsonclick = "";
         imgprompt_29_gximage = "";
         sImgUrl = "";
         imgprompt_1_gximage = "";
         A2productoNombre = "";
         bttBtn_enter_Jsonclick = "";
         bttBtn_cancel_Jsonclick = "";
         bttBtn_delete_Jsonclick = "";
         AV14Pgmname = "";
         forbiddenHiddens = new GXProperties();
         hsh = "";
         sMode9 = "";
         sEvt = "";
         EvtGridId = "";
         EvtRowId = "";
         sEvtType = "";
         endTrnMsgTxt = "";
         endTrnMsgCod = "";
         AV9TrnContext = new GeneXus.Programs.general.ui.SdtTransactionContext(context);
         AV10WebSession = context.GetSession();
         AV13TrnContextAtt = new GeneXus.Programs.general.ui.SdtTransactionContext_Attribute(context);
         Z2productoNombre = "";
         T00085_A2productoNombre = new string[] {""} ;
         T00085_A4ProductoCantidad = new short[1] ;
         T00086_A32DetalleFacturaCodigo = new int[1] ;
         T00086_A2productoNombre = new string[] {""} ;
         T00086_A35DetalleFacturaCantidad = new short[1] ;
         T00086_A4ProductoCantidad = new short[1] ;
         T00086_A29FacturasCodigo = new int[1] ;
         T00086_A1ProductoCodigo = new long[1] ;
         T00084_A29FacturasCodigo = new int[1] ;
         T00087_A29FacturasCodigo = new int[1] ;
         T00088_A2productoNombre = new string[] {""} ;
         T00088_A4ProductoCantidad = new short[1] ;
         T00089_A32DetalleFacturaCodigo = new int[1] ;
         T00083_A32DetalleFacturaCodigo = new int[1] ;
         T00083_A35DetalleFacturaCantidad = new short[1] ;
         T00083_A29FacturasCodigo = new int[1] ;
         T00083_A1ProductoCodigo = new long[1] ;
         T000810_A32DetalleFacturaCodigo = new int[1] ;
         T000811_A32DetalleFacturaCodigo = new int[1] ;
         T00082_A32DetalleFacturaCodigo = new int[1] ;
         T00082_A35DetalleFacturaCantidad = new short[1] ;
         T00082_A29FacturasCodigo = new int[1] ;
         T00082_A1ProductoCodigo = new long[1] ;
         T000812_A32DetalleFacturaCodigo = new int[1] ;
         T000815_A2productoNombre = new string[] {""} ;
         T000815_A4ProductoCantidad = new short[1] ;
         T000816_A32DetalleFacturaCodigo = new int[1] ;
         sDynURL = "";
         FormProcess = "";
         bodyStyle = "";
         T000817_A29FacturasCodigo = new int[1] ;
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.detallefactura__default(),
            new Object[][] {
                new Object[] {
               T00082_A32DetalleFacturaCodigo, T00082_A35DetalleFacturaCantidad, T00082_A29FacturasCodigo, T00082_A1ProductoCodigo
               }
               , new Object[] {
               T00083_A32DetalleFacturaCodigo, T00083_A35DetalleFacturaCantidad, T00083_A29FacturasCodigo, T00083_A1ProductoCodigo
               }
               , new Object[] {
               T00084_A29FacturasCodigo
               }
               , new Object[] {
               T00085_A2productoNombre, T00085_A4ProductoCantidad
               }
               , new Object[] {
               T00086_A32DetalleFacturaCodigo, T00086_A2productoNombre, T00086_A35DetalleFacturaCantidad, T00086_A4ProductoCantidad, T00086_A29FacturasCodigo, T00086_A1ProductoCodigo
               }
               , new Object[] {
               T00087_A29FacturasCodigo
               }
               , new Object[] {
               T00088_A2productoNombre, T00088_A4ProductoCantidad
               }
               , new Object[] {
               T00089_A32DetalleFacturaCodigo
               }
               , new Object[] {
               T000810_A32DetalleFacturaCodigo
               }
               , new Object[] {
               T000811_A32DetalleFacturaCodigo
               }
               , new Object[] {
               T000812_A32DetalleFacturaCodigo
               }
               , new Object[] {
               }
               , new Object[] {
               }
               , new Object[] {
               T000815_A2productoNombre, T000815_A4ProductoCantidad
               }
               , new Object[] {
               T000816_A32DetalleFacturaCodigo
               }
               , new Object[] {
               T000817_A29FacturasCodigo
               }
            }
         );
         AV14Pgmname = "DetalleFactura";
      }

      private short Z35DetalleFacturaCantidad ;
      private short GxWebError ;
      private short gxcookieaux ;
      private short AnyError ;
      private short IsModified ;
      private short IsConfirmed ;
      private short nKeyPressed ;
      private short A35DetalleFacturaCantidad ;
      private short A37ProductoCantidadDisponible ;
      private short A4ProductoCantidad ;
      private short RcdFound9 ;
      private short Z4ProductoCantidad ;
      private short Gx_BScreen ;
      private short gxajaxcallmode ;
      private short Z37ProductoCantidadDisponible ;
      private int wcpOAV7DetalleFacturaCodigo ;
      private int Z32DetalleFacturaCodigo ;
      private int Z29FacturasCodigo ;
      private int N29FacturasCodigo ;
      private int A29FacturasCodigo ;
      private int AV7DetalleFacturaCodigo ;
      private int trnEnded ;
      private int bttBtn_first_Visible ;
      private int bttBtn_previous_Visible ;
      private int bttBtn_next_Visible ;
      private int bttBtn_last_Visible ;
      private int bttBtn_select_Visible ;
      private int A32DetalleFacturaCodigo ;
      private int edtDetalleFacturaCodigo_Enabled ;
      private int edtFacturasCodigo_Enabled ;
      private int imgprompt_29_Visible ;
      private int edtProductoCodigo_Enabled ;
      private int imgprompt_1_Visible ;
      private int edtproductoNombre_Enabled ;
      private int edtDetalleFacturaCantidad_Enabled ;
      private int edtProductoCantidadDisponible_Enabled ;
      private int bttBtn_enter_Visible ;
      private int bttBtn_enter_Enabled ;
      private int bttBtn_cancel_Visible ;
      private int bttBtn_delete_Visible ;
      private int bttBtn_delete_Enabled ;
      private int AV11Insert_FacturasCodigo ;
      private int AV15GXV1 ;
      private int idxLst ;
      private long Z1ProductoCodigo ;
      private long N1ProductoCodigo ;
      private long A1ProductoCodigo ;
      private long AV12Insert_ProductoCodigo ;
      private string sPrefix ;
      private string wcpOGx_mode ;
      private string gxfirstwebparm ;
      private string gxfirstwebparm_bkp ;
      private string Gx_mode ;
      private string GXKey ;
      private string PreviousTooltip ;
      private string PreviousCaption ;
      private string GX_FocusControl ;
      private string edtFacturasCodigo_Internalname ;
      private string divMaintable_Internalname ;
      private string divTitlecontainer_Internalname ;
      private string lblTitle_Internalname ;
      private string lblTitle_Jsonclick ;
      private string ClassString ;
      private string StyleString ;
      private string divFormcontainer_Internalname ;
      private string divToolbarcell_Internalname ;
      private string TempTags ;
      private string bttBtn_first_Internalname ;
      private string bttBtn_first_Jsonclick ;
      private string bttBtn_previous_Internalname ;
      private string bttBtn_previous_Jsonclick ;
      private string bttBtn_next_Internalname ;
      private string bttBtn_next_Jsonclick ;
      private string bttBtn_last_Internalname ;
      private string bttBtn_last_Jsonclick ;
      private string bttBtn_select_Internalname ;
      private string bttBtn_select_Jsonclick ;
      private string edtDetalleFacturaCodigo_Internalname ;
      private string edtDetalleFacturaCodigo_Jsonclick ;
      private string edtFacturasCodigo_Jsonclick ;
      private string imgprompt_29_gximage ;
      private string sImgUrl ;
      private string imgprompt_29_Internalname ;
      private string imgprompt_29_Link ;
      private string edtProductoCodigo_Internalname ;
      private string edtProductoCodigo_Jsonclick ;
      private string imgprompt_1_gximage ;
      private string imgprompt_1_Internalname ;
      private string imgprompt_1_Link ;
      private string edtproductoNombre_Internalname ;
      private string A2productoNombre ;
      private string edtproductoNombre_Jsonclick ;
      private string edtDetalleFacturaCantidad_Internalname ;
      private string edtDetalleFacturaCantidad_Jsonclick ;
      private string edtProductoCantidadDisponible_Internalname ;
      private string edtProductoCantidadDisponible_Jsonclick ;
      private string bttBtn_enter_Internalname ;
      private string bttBtn_enter_Caption ;
      private string bttBtn_enter_Jsonclick ;
      private string bttBtn_enter_Tooltiptext ;
      private string bttBtn_cancel_Internalname ;
      private string bttBtn_cancel_Jsonclick ;
      private string bttBtn_delete_Internalname ;
      private string bttBtn_delete_Jsonclick ;
      private string AV14Pgmname ;
      private string hsh ;
      private string sMode9 ;
      private string sEvt ;
      private string EvtGridId ;
      private string EvtRowId ;
      private string sEvtType ;
      private string endTrnMsgTxt ;
      private string endTrnMsgCod ;
      private string Z2productoNombre ;
      private string sDynURL ;
      private string FormProcess ;
      private string bodyStyle ;
      private bool entryPointCalled ;
      private bool toggleJsOutput ;
      private bool wbErr ;
      private bool returnInSub ;
      private IGxSession AV10WebSession ;
      private GXProperties forbiddenHiddens ;
      private GXWebForm Form ;
      private IGxDataStore dsDefault ;
      private GeneXus.Programs.general.ui.SdtTransactionContext AV9TrnContext ;
      private GeneXus.Programs.general.ui.SdtTransactionContext_Attribute AV13TrnContextAtt ;
      private IDataStoreProvider pr_default ;
      private string[] T00085_A2productoNombre ;
      private short[] T00085_A4ProductoCantidad ;
      private int[] T00086_A32DetalleFacturaCodigo ;
      private string[] T00086_A2productoNombre ;
      private short[] T00086_A35DetalleFacturaCantidad ;
      private short[] T00086_A4ProductoCantidad ;
      private int[] T00086_A29FacturasCodigo ;
      private long[] T00086_A1ProductoCodigo ;
      private int[] T00084_A29FacturasCodigo ;
      private int[] T00087_A29FacturasCodigo ;
      private string[] T00088_A2productoNombre ;
      private short[] T00088_A4ProductoCantidad ;
      private int[] T00089_A32DetalleFacturaCodigo ;
      private int[] T00083_A32DetalleFacturaCodigo ;
      private short[] T00083_A35DetalleFacturaCantidad ;
      private int[] T00083_A29FacturasCodigo ;
      private long[] T00083_A1ProductoCodigo ;
      private int[] T000810_A32DetalleFacturaCodigo ;
      private int[] T000811_A32DetalleFacturaCodigo ;
      private int[] T00082_A32DetalleFacturaCodigo ;
      private short[] T00082_A35DetalleFacturaCantidad ;
      private int[] T00082_A29FacturasCodigo ;
      private long[] T00082_A1ProductoCodigo ;
      private int[] T000812_A32DetalleFacturaCodigo ;
      private string[] T000815_A2productoNombre ;
      private short[] T000815_A4ProductoCantidad ;
      private int[] T000816_A32DetalleFacturaCodigo ;
      private int[] T000817_A29FacturasCodigo ;
   }

   public class detallefactura__default : DataStoreHelperBase, IDataStoreHelper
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
         ,new UpdateCursor(def[11])
         ,new UpdateCursor(def[12])
         ,new ForEachCursor(def[13])
         ,new ForEachCursor(def[14])
         ,new ForEachCursor(def[15])
       };
    }

    private static CursorDef[] def;
    private void cursorDefinitions( )
    {
       if ( def == null )
       {
          Object[] prmT00082;
          prmT00082 = new Object[] {
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          Object[] prmT00083;
          prmT00083 = new Object[] {
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          Object[] prmT00084;
          prmT00084 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmT00085;
          prmT00085 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmT00086;
          prmT00086 = new Object[] {
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          Object[] prmT00087;
          prmT00087 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmT00088;
          prmT00088 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmT00089;
          prmT00089 = new Object[] {
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          Object[] prmT000810;
          prmT000810 = new Object[] {
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          Object[] prmT000811;
          prmT000811 = new Object[] {
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          Object[] prmT000812;
          prmT000812 = new Object[] {
          new ParDef("@DetalleFacturaCantidad",GXType.Int16,4,0) ,
          new ParDef("@FacturasCodigo",GXType.Int32,8,0) ,
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmT000813;
          prmT000813 = new Object[] {
          new ParDef("@DetalleFacturaCantidad",GXType.Int16,4,0) ,
          new ParDef("@FacturasCodigo",GXType.Int32,8,0) ,
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0) ,
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          Object[] prmT000814;
          prmT000814 = new Object[] {
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          Object[] prmT000815;
          prmT000815 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmT000816;
          prmT000816 = new Object[] {
          };
          Object[] prmT000817;
          prmT000817 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          def= new CursorDef[] {
              new CursorDef("T00082", "SELECT [DetalleFacturaCodigo], [DetalleFacturaCantidad], [FacturasCodigo], [ProductoCodigo] FROM [DetalleFactura] WITH (UPDLOCK) WHERE [DetalleFacturaCodigo] = @DetalleFacturaCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00082,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00083", "SELECT [DetalleFacturaCodigo], [DetalleFacturaCantidad], [FacturasCodigo], [ProductoCodigo] FROM [DetalleFactura] WHERE [DetalleFacturaCodigo] = @DetalleFacturaCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00083,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00084", "SELECT [FacturasCodigo] FROM [Facturas] WHERE [FacturasCodigo] = @FacturasCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00084,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00085", "SELECT [productoNombre], [ProductoCantidad] FROM [Producto] WHERE [ProductoCodigo] = @ProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00085,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00086", "SELECT TM1.[DetalleFacturaCodigo], T2.[productoNombre], TM1.[DetalleFacturaCantidad], T2.[ProductoCantidad], TM1.[FacturasCodigo], TM1.[ProductoCodigo] FROM ([DetalleFactura] TM1 INNER JOIN [Producto] T2 ON T2.[ProductoCodigo] = TM1.[ProductoCodigo]) WHERE TM1.[DetalleFacturaCodigo] = @DetalleFacturaCodigo ORDER BY TM1.[DetalleFacturaCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmT00086,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00087", "SELECT [FacturasCodigo] FROM [Facturas] WHERE [FacturasCodigo] = @FacturasCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00087,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00088", "SELECT [productoNombre], [ProductoCantidad] FROM [Producto] WHERE [ProductoCodigo] = @ProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00088,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00089", "SELECT [DetalleFacturaCodigo] FROM [DetalleFactura] WHERE [DetalleFacturaCodigo] = @DetalleFacturaCodigo  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmT00089,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T000810", "SELECT TOP 1 [DetalleFacturaCodigo] FROM [DetalleFactura] WHERE ( [DetalleFacturaCodigo] > @DetalleFacturaCodigo) ORDER BY [DetalleFacturaCodigo]  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmT000810,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("T000811", "SELECT TOP 1 [DetalleFacturaCodigo] FROM [DetalleFactura] WHERE ( [DetalleFacturaCodigo] < @DetalleFacturaCodigo) ORDER BY [DetalleFacturaCodigo] DESC  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmT000811,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("T000812", "INSERT INTO [DetalleFactura]([DetalleFacturaCantidad], [FacturasCodigo], [ProductoCodigo]) VALUES(@DetalleFacturaCantidad, @FacturasCodigo, @ProductoCodigo); SELECT SCOPE_IDENTITY()",true, GxErrorMask.GX_NOMASK, false, this,prmT000812,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("T000813", "UPDATE [DetalleFactura] SET [DetalleFacturaCantidad]=@DetalleFacturaCantidad, [FacturasCodigo]=@FacturasCodigo, [ProductoCodigo]=@ProductoCodigo  WHERE [DetalleFacturaCodigo] = @DetalleFacturaCodigo", GxErrorMask.GX_NOMASK,prmT000813)
             ,new CursorDef("T000814", "DELETE FROM [DetalleFactura]  WHERE [DetalleFacturaCodigo] = @DetalleFacturaCodigo", GxErrorMask.GX_NOMASK,prmT000814)
             ,new CursorDef("T000815", "SELECT [productoNombre], [ProductoCantidad] FROM [Producto] WHERE [ProductoCodigo] = @ProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT000815,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T000816", "SELECT [DetalleFacturaCodigo] FROM [DetalleFactura] ORDER BY [DetalleFacturaCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmT000816,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T000817", "SELECT [FacturasCodigo] FROM [Facturas] WHERE [FacturasCodigo] = @FacturasCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT000817,1, GxCacheFrequency.OFF ,true,false )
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
                return;
             case 6 :
                ((string[]) buf[0])[0] = rslt.getString(1, 50);
                ((short[]) buf[1])[0] = rslt.getShort(2);
                return;
             case 7 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 8 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 9 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 10 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 13 :
                ((string[]) buf[0])[0] = rslt.getString(1, 50);
                ((short[]) buf[1])[0] = rslt.getShort(2);
                return;
             case 14 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 15 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
       }
    }

 }

}
