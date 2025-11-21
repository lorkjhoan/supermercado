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
   public class producto : GXDataArea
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
         else if ( StringUtil.StrCmp(gxfirstwebparm, "gxJX_Action14") == 0 )
         {
            A28ProductoCodigoBarras = GetPar( "ProductoCodigoBarras");
            AssignAttri("", false, "A28ProductoCodigoBarras", A28ProductoCodigoBarras);
            A1ProductoCodigo = (long)(Math.Round(NumberUtil.Val( GetPar( "ProductoCodigo"), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
            setAjaxCallMode();
            if ( ! IsValidAjaxCall( true) )
            {
               GxWebError = 1;
               return  ;
            }
            XC_14_011( A28ProductoCodigoBarras, A1ProductoCodigo) ;
            return  ;
         }
         else if ( StringUtil.StrCmp(gxfirstwebparm, "gxajaxExecAct_"+"gxLoad_17") == 0 )
         {
            A5CategoriaProductoCodigo = (short)(Math.Round(NumberUtil.Val( GetPar( "CategoriaProductoCodigo"), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "A5CategoriaProductoCodigo", StringUtil.LTrimStr( (decimal)(A5CategoriaProductoCodigo), 4, 0));
            setAjaxCallMode();
            if ( ! IsValidAjaxCall( true) )
            {
               GxWebError = 1;
               return  ;
            }
            gxLoad_17( A5CategoriaProductoCodigo) ;
            return  ;
         }
         else if ( StringUtil.StrCmp(gxfirstwebparm, "gxajaxExecAct_"+"gxLoad_18") == 0 )
         {
            A23ProveedoresCodigo = (int)(Math.Round(NumberUtil.Val( GetPar( "ProveedoresCodigo"), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "A23ProveedoresCodigo", StringUtil.LTrimStr( (decimal)(A23ProveedoresCodigo), 8, 0));
            setAjaxCallMode();
            if ( ! IsValidAjaxCall( true) )
            {
               GxWebError = 1;
               return  ;
            }
            gxLoad_18( A23ProveedoresCodigo) ;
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
               AV8ProductoCodigo = (long)(Math.Round(NumberUtil.Val( GetPar( "ProductoCodigo"), "."), 18, MidpointRounding.ToEven));
               AssignAttri("", false, "AV8ProductoCodigo", StringUtil.LTrimStr( (decimal)(AV8ProductoCodigo), 10, 0));
               GxWebStd.gx_hidden_field( context, "gxhash_vPRODUCTOCODIGO", GetSecureSignedToken( "", context.localUtil.Format( (decimal)(AV8ProductoCodigo), "ZZZZZZZZZ9"), context));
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
         Form.Meta.addItem("description", "Producto", 0) ;
         context.wjLoc = "";
         context.nUserReturn = 0;
         context.wbHandled = 0;
         if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
         {
         }
         if ( ! context.isAjaxRequest( ) )
         {
            GX_FocusControl = edtproductoNombre_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         wbErr = false;
         context.SetDefaultTheme("Farmacia", true);
         if ( ! context.IsLocalStorageSupported( ) )
         {
            context.PushCurrentUrl();
         }
      }

      public producto( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("Farmacia", true);
      }

      public producto( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( string aP0_Gx_mode ,
                           long aP1_ProductoCodigo )
      {
         this.Gx_mode = aP0_Gx_mode;
         this.AV8ProductoCodigo = aP1_ProductoCodigo;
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
         GxWebStd.gx_label_ctrl( context, lblTitle_Internalname, "Producto", "", "", lblTitle_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "heading-01", 0, "", 1, 1, 0, 0, "HLP_Producto.htm");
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
         GxWebStd.gx_button_ctrl( context, bttBtn_first_Internalname, "", "", bttBtn_first_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_first_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"EFIRST."+"'", TempTags, "", context.GetButtonType( ), "HLP_Producto.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 23,'',false,'',0)\"";
         ClassString = "Button button-auxiliary ico__arrow-prev";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_previous_Internalname, "", "", bttBtn_previous_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_previous_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"EPREVIOUS."+"'", TempTags, "", context.GetButtonType( ), "HLP_Producto.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 25,'',false,'',0)\"";
         ClassString = "Button button-auxiliary ico__arrow-next";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_next_Internalname, "", "", bttBtn_next_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_next_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"ENEXT."+"'", TempTags, "", context.GetButtonType( ), "HLP_Producto.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 27,'',false,'',0)\"";
         ClassString = "Button button-auxiliary ico__arrow-last";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_last_Internalname, "", "", bttBtn_last_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_last_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"ELAST."+"'", TempTags, "", context.GetButtonType( ), "HLP_Producto.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 29,'',false,'',0)\"";
         ClassString = "Button button-secondary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_select_Internalname, "", "Select", bttBtn_select_Jsonclick, 5, "Select", "", StyleString, ClassString, bttBtn_select_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"ESELECT."+"'", TempTags, "", 2, "HLP_Producto.htm");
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
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtProductoCodigo_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtProductoCodigo_Internalname, "Codigo", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 34,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtProductoCodigo_Internalname, StringUtil.LTrim( StringUtil.NToC( (decimal)(A1ProductoCodigo), 10, 0, ".", "")), StringUtil.LTrim( ((edtProductoCodigo_Enabled!=0) ? context.localUtil.Format( (decimal)(A1ProductoCodigo), "ZZZZZZZZZ9") : context.localUtil.Format( (decimal)(A1ProductoCodigo), "ZZZZZZZZZ9"))), " dir=\"ltr\" inputmode=\"numeric\" pattern=\"[0-9]*\""+TempTags+" onchange=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onblur(this,34);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtProductoCodigo_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtProductoCodigo_Enabled, 0, "text", "1", 10, "chr", 1, "row", 10, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_Producto.htm");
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
         GxWebStd.gx_label_element( context, edtproductoNombre_Internalname, "Nombre", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 39,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtproductoNombre_Internalname, StringUtil.RTrim( A2productoNombre), StringUtil.RTrim( context.localUtil.Format( A2productoNombre, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,39);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtproductoNombre_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtproductoNombre_Enabled, 0, "text", "", 50, "chr", 1, "row", 50, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Producto.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtProductoCodigoBarras_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtProductoCodigoBarras_Internalname, "Codigo Barras", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 44,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtProductoCodigoBarras_Internalname, StringUtil.RTrim( A28ProductoCodigoBarras), StringUtil.RTrim( context.localUtil.Format( A28ProductoCodigoBarras, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,44);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtProductoCodigoBarras_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtProductoCodigoBarras_Enabled, 0, "text", "", 30, "chr", 1, "row", 30, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Producto.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtProductoPrecio_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtProductoPrecio_Internalname, "Precio", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 49,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtProductoPrecio_Internalname, StringUtil.LTrim( StringUtil.NToC( A3ProductoPrecio, 9, 2, ".", "")), StringUtil.LTrim( ((edtProductoPrecio_Enabled!=0) ? context.localUtil.Format( A3ProductoPrecio, "ZZZZZ9.99") : context.localUtil.Format( A3ProductoPrecio, "ZZZZZ9.99"))), TempTags+" onchange=\""+"gx.num.valid_decimal( this, ',','.','2');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_decimal( this, ',','.','2');"+";gx.evt.onblur(this,49);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtProductoPrecio_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtProductoPrecio_Enabled, 0, "text", "", 9, "chr", 1, "row", 9, 0, 0, 0, 0, -1, 0, true, "precio", "end", false, "", "HLP_Producto.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtProductoCantidad_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtProductoCantidad_Internalname, "Cantidad", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 54,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtProductoCantidad_Internalname, StringUtil.LTrim( StringUtil.NToC( (decimal)(A4ProductoCantidad), 4, 0, ".", "")), StringUtil.LTrim( ((edtProductoCantidad_Enabled!=0) ? context.localUtil.Format( (decimal)(A4ProductoCantidad), "ZZZ9") : context.localUtil.Format( (decimal)(A4ProductoCantidad), "ZZZ9"))), " dir=\"ltr\" inputmode=\"numeric\" pattern=\"[0-9]*\""+TempTags+" onchange=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onblur(this,54);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtProductoCantidad_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtProductoCantidad_Enabled, 0, "text", "1", 4, "chr", 1, "row", 4, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_Producto.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtCategoriaProductoCodigo_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtCategoriaProductoCodigo_Internalname, "Categoria Producto Codigo", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 59,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtCategoriaProductoCodigo_Internalname, StringUtil.LTrim( StringUtil.NToC( (decimal)(A5CategoriaProductoCodigo), 4, 0, ".", "")), StringUtil.LTrim( context.localUtil.Format( (decimal)(A5CategoriaProductoCodigo), "ZZZ9")), " dir=\"ltr\" inputmode=\"numeric\" pattern=\"[0-9]*\""+TempTags+" onchange=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onblur(this,59);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtCategoriaProductoCodigo_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtCategoriaProductoCodigo_Enabled, 1, "text", "1", 4, "chr", 1, "row", 4, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_Producto.htm");
         /* Static images/pictures */
         ClassString = "gx-prompt Image" + " " + ((StringUtil.StrCmp(imgprompt_5_gximage, "")==0) ? "" : "GX_Image_"+imgprompt_5_gximage+"_Class");
         StyleString = "";
         sImgUrl = (string)(context.GetImagePath( "prompt.gif", "", context.GetTheme( )));
         GxWebStd.gx_bitmap( context, imgprompt_5_Internalname, sImgUrl, imgprompt_5_Link, "", "", context.GetTheme( ), imgprompt_5_Visible, 1, "", "", 0, 0, 0, "", 0, "", 0, 0, 0, "", "", StyleString, ClassString, "", "", "", "", "", "", "", 1, false, false, context.GetImageSrcSet( sImgUrl), "HLP_Producto.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtCategoriaProductoNombre_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtCategoriaProductoNombre_Internalname, "Categoria Producto Nombre", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 64,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtCategoriaProductoNombre_Internalname, StringUtil.RTrim( A6CategoriaProductoNombre), StringUtil.RTrim( context.localUtil.Format( A6CategoriaProductoNombre, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,64);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtCategoriaProductoNombre_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtCategoriaProductoNombre_Enabled, 0, "text", "", 50, "chr", 1, "row", 50, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Producto.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+imgProductoImagen_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, "", "Imagen", "col-sm-3 ImageAttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Static Bitmap Variable */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 69,'',false,'',0)\"";
         ClassString = "ImageAttribute";
         StyleString = "";
         A34ProductoImagen_IsBlob = (bool)((String.IsNullOrEmpty(StringUtil.RTrim( A34ProductoImagen))&&String.IsNullOrEmpty(StringUtil.RTrim( A40000ProductoImagen_GXI)))||!String.IsNullOrEmpty(StringUtil.RTrim( A34ProductoImagen)));
         sImgUrl = (String.IsNullOrEmpty(StringUtil.RTrim( A34ProductoImagen)) ? A40000ProductoImagen_GXI : context.PathToRelativeUrl( A34ProductoImagen));
         GxWebStd.gx_bitmap( context, imgProductoImagen_Internalname, sImgUrl, "", "", "", context.GetTheme( ), 1, imgProductoImagen_Enabled, "", "", 0, -1, 0, "", 0, "", 0, 0, 0, "", "", StyleString, ClassString, "", "", "", TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,69);\"", "", "", "", 0, A34ProductoImagen_IsBlob, true, context.GetImageSrcSet( sImgUrl), "HLP_Producto.htm");
         AssignProp("", false, imgProductoImagen_Internalname, "URL", (String.IsNullOrEmpty(StringUtil.RTrim( A34ProductoImagen)) ? A40000ProductoImagen_GXI : context.PathToRelativeUrl( A34ProductoImagen)), true);
         AssignProp("", false, imgProductoImagen_Internalname, "IsBlob", StringUtil.BoolToStr( A34ProductoImagen_IsBlob), true);
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtProveedoresCodigo_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtProveedoresCodigo_Internalname, "Proveedores Codigo", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 74,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtProveedoresCodigo_Internalname, StringUtil.LTrim( StringUtil.NToC( (decimal)(A23ProveedoresCodigo), 8, 0, ".", "")), StringUtil.LTrim( context.localUtil.Format( (decimal)(A23ProveedoresCodigo), "ZZZZZZZ9")), " dir=\"ltr\" inputmode=\"numeric\" pattern=\"[0-9]*\""+TempTags+" onchange=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onblur(this,74);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtProveedoresCodigo_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtProveedoresCodigo_Enabled, 1, "text", "1", 8, "chr", 1, "row", 8, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_Producto.htm");
         /* Static images/pictures */
         ClassString = "gx-prompt Image" + " " + ((StringUtil.StrCmp(imgprompt_23_gximage, "")==0) ? "" : "GX_Image_"+imgprompt_23_gximage+"_Class");
         StyleString = "";
         sImgUrl = (string)(context.GetImagePath( "prompt.gif", "", context.GetTheme( )));
         GxWebStd.gx_bitmap( context, imgprompt_23_Internalname, sImgUrl, imgprompt_23_Link, "", "", context.GetTheme( ), imgprompt_23_Visible, 1, "", "", 0, 0, 0, "", 0, "", 0, 0, 0, "", "", StyleString, ClassString, "", "", "", "", "", "", "", 1, false, false, context.GetImageSrcSet( sImgUrl), "HLP_Producto.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtProveedoresNombre_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtProveedoresNombre_Internalname, "Proveedores Nombre", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 79,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtProveedoresNombre_Internalname, StringUtil.RTrim( A24ProveedoresNombre), StringUtil.RTrim( context.localUtil.Format( A24ProveedoresNombre, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,79);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtProveedoresNombre_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtProveedoresNombre_Enabled, 0, "text", "", 30, "chr", 1, "row", 30, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Producto.htm");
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
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 84,'',false,'',0)\"";
         ClassString = "Button button-primary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_enter_Internalname, "", bttBtn_enter_Caption, bttBtn_enter_Jsonclick, 5, bttBtn_enter_Tooltiptext, "", StyleString, ClassString, bttBtn_enter_Visible, bttBtn_enter_Enabled, "standard", "'"+""+"'"+",false,"+"'"+"EENTER."+"'", TempTags, "", context.GetButtonType( ), "HLP_Producto.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 86,'',false,'',0)\"";
         ClassString = "Button button-tertiary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_cancel_Internalname, "", "Cancel", bttBtn_cancel_Jsonclick, 1, "Cancel", "", StyleString, ClassString, bttBtn_cancel_Visible, 1, "standard", "'"+""+"'"+",false,"+"'"+"ECANCEL."+"'", TempTags, "", context.GetButtonType( ), "HLP_Producto.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 88,'',false,'',0)\"";
         ClassString = "Button button-tertiary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_delete_Internalname, "", "Delete", bttBtn_delete_Jsonclick, 5, "Delete", "", StyleString, ClassString, bttBtn_delete_Visible, bttBtn_delete_Enabled, "standard", "'"+""+"'"+",false,"+"'"+"EDELETE."+"'", TempTags, "", context.GetButtonType( ), "HLP_Producto.htm");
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
         E11012 ();
         context.wbGlbDoneStart = 1;
         assign_properties_default( ) ;
         if ( AnyError == 0 )
         {
            if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
            {
               /* Read saved SDTs. */
               /* Read saved values. */
               Z1ProductoCodigo = (long)(Math.Round(context.localUtil.CToN( cgiGet( "Z1ProductoCodigo"), ".", ","), 18, MidpointRounding.ToEven));
               Z2productoNombre = cgiGet( "Z2productoNombre");
               Z28ProductoCodigoBarras = cgiGet( "Z28ProductoCodigoBarras");
               Z3ProductoPrecio = context.localUtil.CToN( cgiGet( "Z3ProductoPrecio"), ".", ",");
               Z4ProductoCantidad = (short)(Math.Round(context.localUtil.CToN( cgiGet( "Z4ProductoCantidad"), ".", ","), 18, MidpointRounding.ToEven));
               Z5CategoriaProductoCodigo = (short)(Math.Round(context.localUtil.CToN( cgiGet( "Z5CategoriaProductoCodigo"), ".", ","), 18, MidpointRounding.ToEven));
               Z23ProveedoresCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( "Z23ProveedoresCodigo"), ".", ","), 18, MidpointRounding.ToEven));
               IsConfirmed = (short)(Math.Round(context.localUtil.CToN( cgiGet( "IsConfirmed"), ".", ","), 18, MidpointRounding.ToEven));
               IsModified = (short)(Math.Round(context.localUtil.CToN( cgiGet( "IsModified"), ".", ","), 18, MidpointRounding.ToEven));
               Gx_mode = cgiGet( "Mode");
               N5CategoriaProductoCodigo = (short)(Math.Round(context.localUtil.CToN( cgiGet( "N5CategoriaProductoCodigo"), ".", ","), 18, MidpointRounding.ToEven));
               N23ProveedoresCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( "N23ProveedoresCodigo"), ".", ","), 18, MidpointRounding.ToEven));
               AV8ProductoCodigo = (long)(Math.Round(context.localUtil.CToN( cgiGet( "vPRODUCTOCODIGO"), ".", ","), 18, MidpointRounding.ToEven));
               AV12Insert_CategoriaProductoCodigo = (short)(Math.Round(context.localUtil.CToN( cgiGet( "vINSERT_CATEGORIAPRODUCTOCODIGO"), ".", ","), 18, MidpointRounding.ToEven));
               AV13Insert_ProveedoresCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( "vINSERT_PROVEEDORESCODIGO"), ".", ","), 18, MidpointRounding.ToEven));
               AV7ExisteProducto = (short)(Math.Round(context.localUtil.CToN( cgiGet( "vEXISTEPRODUCTO"), ".", ","), 18, MidpointRounding.ToEven));
               A40000ProductoImagen_GXI = cgiGet( "PRODUCTOIMAGEN_GXI");
               AV15Pgmname = cgiGet( "vPGMNAME");
               /* Read variables values. */
               A1ProductoCodigo = (long)(Math.Round(context.localUtil.CToN( cgiGet( edtProductoCodigo_Internalname), ".", ","), 18, MidpointRounding.ToEven));
               AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
               A2productoNombre = cgiGet( edtproductoNombre_Internalname);
               AssignAttri("", false, "A2productoNombre", A2productoNombre);
               A28ProductoCodigoBarras = cgiGet( edtProductoCodigoBarras_Internalname);
               AssignAttri("", false, "A28ProductoCodigoBarras", A28ProductoCodigoBarras);
               if ( ( ( context.localUtil.CToN( cgiGet( edtProductoPrecio_Internalname), ".", ",") < Convert.ToDecimal( 0 )) ) || ( ( context.localUtil.CToN( cgiGet( edtProductoPrecio_Internalname), ".", ",") > 999999.99m ) ) )
               {
                  GX_msglist.addItem(context.GetMessage( "GXM_badnum", ""), 1, "PRODUCTOPRECIO");
                  AnyError = 1;
                  GX_FocusControl = edtProductoPrecio_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  wbErr = true;
                  A3ProductoPrecio = 0;
                  AssignAttri("", false, "A3ProductoPrecio", StringUtil.LTrimStr( A3ProductoPrecio, 9, 2));
               }
               else
               {
                  A3ProductoPrecio = context.localUtil.CToN( cgiGet( edtProductoPrecio_Internalname), ".", ",");
                  AssignAttri("", false, "A3ProductoPrecio", StringUtil.LTrimStr( A3ProductoPrecio, 9, 2));
               }
               if ( ( ( context.localUtil.CToN( cgiGet( edtProductoCantidad_Internalname), ".", ",") < Convert.ToDecimal( 0 )) ) || ( ( context.localUtil.CToN( cgiGet( edtProductoCantidad_Internalname), ".", ",") > Convert.ToDecimal( 9999 )) ) )
               {
                  GX_msglist.addItem(context.GetMessage( "GXM_badnum", ""), 1, "PRODUCTOCANTIDAD");
                  AnyError = 1;
                  GX_FocusControl = edtProductoCantidad_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  wbErr = true;
                  A4ProductoCantidad = 0;
                  AssignAttri("", false, "A4ProductoCantidad", StringUtil.LTrimStr( (decimal)(A4ProductoCantidad), 4, 0));
               }
               else
               {
                  A4ProductoCantidad = (short)(Math.Round(context.localUtil.CToN( cgiGet( edtProductoCantidad_Internalname), ".", ","), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "A4ProductoCantidad", StringUtil.LTrimStr( (decimal)(A4ProductoCantidad), 4, 0));
               }
               if ( ( ( context.localUtil.CToN( cgiGet( edtCategoriaProductoCodigo_Internalname), ".", ",") < Convert.ToDecimal( 0 )) ) || ( ( context.localUtil.CToN( cgiGet( edtCategoriaProductoCodigo_Internalname), ".", ",") > Convert.ToDecimal( 9999 )) ) )
               {
                  GX_msglist.addItem(context.GetMessage( "GXM_badnum", ""), 1, "CATEGORIAPRODUCTOCODIGO");
                  AnyError = 1;
                  GX_FocusControl = edtCategoriaProductoCodigo_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  wbErr = true;
                  A5CategoriaProductoCodigo = 0;
                  AssignAttri("", false, "A5CategoriaProductoCodigo", StringUtil.LTrimStr( (decimal)(A5CategoriaProductoCodigo), 4, 0));
               }
               else
               {
                  A5CategoriaProductoCodigo = (short)(Math.Round(context.localUtil.CToN( cgiGet( edtCategoriaProductoCodigo_Internalname), ".", ","), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "A5CategoriaProductoCodigo", StringUtil.LTrimStr( (decimal)(A5CategoriaProductoCodigo), 4, 0));
               }
               A6CategoriaProductoNombre = cgiGet( edtCategoriaProductoNombre_Internalname);
               AssignAttri("", false, "A6CategoriaProductoNombre", A6CategoriaProductoNombre);
               A34ProductoImagen = cgiGet( imgProductoImagen_Internalname);
               AssignAttri("", false, "A34ProductoImagen", A34ProductoImagen);
               if ( ( ( context.localUtil.CToN( cgiGet( edtProveedoresCodigo_Internalname), ".", ",") < Convert.ToDecimal( 0 )) ) || ( ( context.localUtil.CToN( cgiGet( edtProveedoresCodigo_Internalname), ".", ",") > Convert.ToDecimal( 99999999 )) ) )
               {
                  GX_msglist.addItem(context.GetMessage( "GXM_badnum", ""), 1, "PROVEEDORESCODIGO");
                  AnyError = 1;
                  GX_FocusControl = edtProveedoresCodigo_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  wbErr = true;
                  A23ProveedoresCodigo = 0;
                  AssignAttri("", false, "A23ProveedoresCodigo", StringUtil.LTrimStr( (decimal)(A23ProveedoresCodigo), 8, 0));
               }
               else
               {
                  A23ProveedoresCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( edtProveedoresCodigo_Internalname), ".", ","), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "A23ProveedoresCodigo", StringUtil.LTrimStr( (decimal)(A23ProveedoresCodigo), 8, 0));
               }
               A24ProveedoresNombre = cgiGet( edtProveedoresNombre_Internalname);
               AssignAttri("", false, "A24ProveedoresNombre", A24ProveedoresNombre);
               /* Read subfile selected row values. */
               /* Read hidden variables. */
               getMultimediaValue(imgProductoImagen_Internalname, ref  A34ProductoImagen, ref  A40000ProductoImagen_GXI);
               GXKey = Decrypt64( context.GetCookie( "GX_SESSION_ID"), Crypto.GetServerKey( ));
               forbiddenHiddens = new GXProperties();
               forbiddenHiddens.Add("hshsalt", "hsh"+"Producto");
               A1ProductoCodigo = (long)(Math.Round(context.localUtil.CToN( cgiGet( edtProductoCodigo_Internalname), ".", ","), 18, MidpointRounding.ToEven));
               AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
               forbiddenHiddens.Add("ProductoCodigo", context.localUtil.Format( (decimal)(A1ProductoCodigo), "ZZZZZZZZZ9"));
               forbiddenHiddens.Add("Gx_mode", StringUtil.RTrim( context.localUtil.Format( Gx_mode, "@!")));
               hsh = cgiGet( "hsh");
               if ( ( ! ( ( A1ProductoCodigo != Z1ProductoCodigo ) ) || ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) ) && ! GXUtil.CheckEncryptedHash( forbiddenHiddens.ToString(), hsh, GXKey) )
               {
                  GXUtil.WriteLogError("producto:[ SecurityCheckFailed (403 Forbidden) value for]"+forbiddenHiddens.ToJSonString());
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
                  A1ProductoCodigo = (long)(Math.Round(NumberUtil.Val( GetPar( "ProductoCodigo"), "."), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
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
                     sMode1 = Gx_mode;
                     Gx_mode = "UPD";
                     AssignAttri("", false, "Gx_mode", Gx_mode);
                     Gx_mode = sMode1;
                     AssignAttri("", false, "Gx_mode", Gx_mode);
                  }
                  standaloneModal( ) ;
                  if ( ! IsIns( ) )
                  {
                     getByPrimaryKey( ) ;
                     if ( RcdFound1 == 1 )
                     {
                        if ( IsDlt( ) )
                        {
                           /* Confirm record */
                           CONFIRM_010( ) ;
                           if ( AnyError == 0 )
                           {
                              GX_FocusControl = bttBtn_enter_Internalname;
                              AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                           }
                        }
                     }
                     else
                     {
                        GX_msglist.addItem(context.GetMessage( "GXM_noinsert", ""), 1, "PRODUCTOCODIGO");
                        AnyError = 1;
                        GX_FocusControl = edtProductoCodigo_Internalname;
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
                           E11012 ();
                        }
                        else if ( StringUtil.StrCmp(sEvt, "AFTER TRN") == 0 )
                        {
                           context.wbHandled = 1;
                           dynload_actions( ) ;
                           /* Execute user event: After Trn */
                           E12012 ();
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
            E12012 ();
            trnEnded = 0;
            standaloneNotModal( ) ;
            standaloneModal( ) ;
            if ( IsIns( )  )
            {
               /* Clear variables for new insertion. */
               InitAll011( ) ;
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
            DisableAttributes011( ) ;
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
               CloseExtendedTableCursors011( ) ;
            }
         }
         if ( AnyError == 0 )
         {
            IsConfirmed = 1;
            AssignAttri("", false, "IsConfirmed", StringUtil.LTrimStr( (decimal)(IsConfirmed), 4, 0));
         }
      }

      protected void ResetCaption010( )
      {
      }

      protected void E11012( )
      {
         /* Start Routine */
         returnInSub = false;
         if ( ! new GeneXus.Programs.general.security.isauthorized(context).executeUdp(  AV15Pgmname) )
         {
            CallWebObject(formatLink("general.security.notauthorized.aspx", new object[] {UrlEncode(StringUtil.RTrim(AV15Pgmname))}, new string[] {"GxObject"}) );
            context.wjLocDisableFrm = 1;
         }
         AV10TrnContext.FromXml(AV11WebSession.Get("TrnContext"), null, "", "");
         AV12Insert_CategoriaProductoCodigo = 0;
         AssignAttri("", false, "AV12Insert_CategoriaProductoCodigo", StringUtil.LTrimStr( (decimal)(AV12Insert_CategoriaProductoCodigo), 4, 0));
         AV13Insert_ProveedoresCodigo = 0;
         AssignAttri("", false, "AV13Insert_ProveedoresCodigo", StringUtil.LTrimStr( (decimal)(AV13Insert_ProveedoresCodigo), 8, 0));
         if ( ( StringUtil.StrCmp(AV10TrnContext.gxTpr_Transactionname, AV15Pgmname) == 0 ) && ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) )
         {
            AV16GXV1 = 1;
            AssignAttri("", false, "AV16GXV1", StringUtil.LTrimStr( (decimal)(AV16GXV1), 8, 0));
            while ( AV16GXV1 <= AV10TrnContext.gxTpr_Attributes.Count )
            {
               AV14TrnContextAtt = ((GeneXus.Programs.general.ui.SdtTransactionContext_Attribute)AV10TrnContext.gxTpr_Attributes.Item(AV16GXV1));
               if ( StringUtil.StrCmp(AV14TrnContextAtt.gxTpr_Attributename, "CategoriaProductoCodigo") == 0 )
               {
                  AV12Insert_CategoriaProductoCodigo = (short)(Math.Round(NumberUtil.Val( AV14TrnContextAtt.gxTpr_Attributevalue, "."), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "AV12Insert_CategoriaProductoCodigo", StringUtil.LTrimStr( (decimal)(AV12Insert_CategoriaProductoCodigo), 4, 0));
               }
               else if ( StringUtil.StrCmp(AV14TrnContextAtt.gxTpr_Attributename, "ProveedoresCodigo") == 0 )
               {
                  AV13Insert_ProveedoresCodigo = (int)(Math.Round(NumberUtil.Val( AV14TrnContextAtt.gxTpr_Attributevalue, "."), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "AV13Insert_ProveedoresCodigo", StringUtil.LTrimStr( (decimal)(AV13Insert_ProveedoresCodigo), 8, 0));
               }
               AV16GXV1 = (int)(AV16GXV1+1);
               AssignAttri("", false, "AV16GXV1", StringUtil.LTrimStr( (decimal)(AV16GXV1), 8, 0));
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

      protected void E12012( )
      {
         /* After Trn Routine */
         returnInSub = false;
         if ( ( StringUtil.StrCmp(Gx_mode, "DLT") == 0 ) && ! AV10TrnContext.gxTpr_Callerondelete )
         {
            CallWebObject(formatLink("wwproducto.aspx") );
            context.wjLocDisableFrm = 1;
         }
         context.setWebReturnParms(new Object[] {});
         context.setWebReturnParmsMetadata(new Object[] {});
         context.wjLocDisableFrm = 1;
         context.nUserReturn = 1;
         returnInSub = true;
         if (true) return;
      }

      protected void ZM011( short GX_JID )
      {
         if ( ( GX_JID == 16 ) || ( GX_JID == 0 ) )
         {
            if ( ! IsIns( ) )
            {
               Z2productoNombre = T00013_A2productoNombre[0];
               Z28ProductoCodigoBarras = T00013_A28ProductoCodigoBarras[0];
               Z3ProductoPrecio = T00013_A3ProductoPrecio[0];
               Z4ProductoCantidad = T00013_A4ProductoCantidad[0];
               Z5CategoriaProductoCodigo = T00013_A5CategoriaProductoCodigo[0];
               Z23ProveedoresCodigo = T00013_A23ProveedoresCodigo[0];
            }
            else
            {
               Z2productoNombre = A2productoNombre;
               Z28ProductoCodigoBarras = A28ProductoCodigoBarras;
               Z3ProductoPrecio = A3ProductoPrecio;
               Z4ProductoCantidad = A4ProductoCantidad;
               Z5CategoriaProductoCodigo = A5CategoriaProductoCodigo;
               Z23ProveedoresCodigo = A23ProveedoresCodigo;
            }
         }
         if ( GX_JID == -16 )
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
         edtProductoCodigo_Enabled = 0;
         AssignProp("", false, edtProductoCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtProductoCodigo_Enabled), 5, 0), true);
         imgprompt_5_Link = ((StringUtil.StrCmp(Gx_mode, "DSP")==0) ? "" : "javascript:"+"gx.popup.openPrompt('"+"gx0020.aspx"+"',["+"{Ctrl:gx.dom.el('"+"CATEGORIAPRODUCTOCODIGO"+"'), id:'"+"CATEGORIAPRODUCTOCODIGO"+"'"+",IOType:'out'}"+"],"+"null"+","+"'', false"+","+"false"+");");
         imgprompt_23_Link = ((StringUtil.StrCmp(Gx_mode, "DSP")==0) ? "" : "javascript:"+"gx.popup.openPrompt('"+"gx0070.aspx"+"',["+"{Ctrl:gx.dom.el('"+"PROVEEDORESCODIGO"+"'), id:'"+"PROVEEDORESCODIGO"+"'"+",IOType:'out'}"+"],"+"null"+","+"'', false"+","+"false"+");");
         edtProductoCodigo_Enabled = 0;
         AssignProp("", false, edtProductoCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtProductoCodigo_Enabled), 5, 0), true);
         bttBtn_delete_Enabled = 0;
         AssignProp("", false, bttBtn_delete_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(bttBtn_delete_Enabled), 5, 0), true);
         if ( ! (0==AV8ProductoCodigo) )
         {
            A1ProductoCodigo = AV8ProductoCodigo;
            AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
         }
         if ( ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) && ! (0==AV12Insert_CategoriaProductoCodigo) )
         {
            edtCategoriaProductoCodigo_Enabled = 0;
            AssignProp("", false, edtCategoriaProductoCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtCategoriaProductoCodigo_Enabled), 5, 0), true);
         }
         else
         {
            edtCategoriaProductoCodigo_Enabled = 1;
            AssignProp("", false, edtCategoriaProductoCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtCategoriaProductoCodigo_Enabled), 5, 0), true);
         }
         if ( ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) && ! (0==AV13Insert_ProveedoresCodigo) )
         {
            edtProveedoresCodigo_Enabled = 0;
            AssignProp("", false, edtProveedoresCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtProveedoresCodigo_Enabled), 5, 0), true);
         }
         else
         {
            edtProveedoresCodigo_Enabled = 1;
            AssignProp("", false, edtProveedoresCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtProveedoresCodigo_Enabled), 5, 0), true);
         }
      }

      protected void standaloneModal( )
      {
         if ( ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) && ! (0==AV13Insert_ProveedoresCodigo) )
         {
            A23ProveedoresCodigo = AV13Insert_ProveedoresCodigo;
            AssignAttri("", false, "A23ProveedoresCodigo", StringUtil.LTrimStr( (decimal)(A23ProveedoresCodigo), 8, 0));
         }
         if ( ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) && ! (0==AV12Insert_CategoriaProductoCodigo) )
         {
            A5CategoriaProductoCodigo = AV12Insert_CategoriaProductoCodigo;
            AssignAttri("", false, "A5CategoriaProductoCodigo", StringUtil.LTrimStr( (decimal)(A5CategoriaProductoCodigo), 4, 0));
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
            AV15Pgmname = "Producto";
            AssignAttri("", false, "AV15Pgmname", AV15Pgmname);
            /* Using cursor T00015 */
            pr_default.execute(3, new Object[] {A23ProveedoresCodigo});
            A24ProveedoresNombre = T00015_A24ProveedoresNombre[0];
            AssignAttri("", false, "A24ProveedoresNombre", A24ProveedoresNombre);
            pr_default.close(3);
            /* Using cursor T00014 */
            pr_default.execute(2, new Object[] {A5CategoriaProductoCodigo});
            A6CategoriaProductoNombre = T00014_A6CategoriaProductoNombre[0];
            AssignAttri("", false, "A6CategoriaProductoNombre", A6CategoriaProductoNombre);
            pr_default.close(2);
         }
      }

      protected void Load011( )
      {
         /* Using cursor T00016 */
         pr_default.execute(4, new Object[] {A1ProductoCodigo});
         if ( (pr_default.getStatus(4) != 101) )
         {
            RcdFound1 = 1;
            A2productoNombre = T00016_A2productoNombre[0];
            AssignAttri("", false, "A2productoNombre", A2productoNombre);
            A28ProductoCodigoBarras = T00016_A28ProductoCodigoBarras[0];
            AssignAttri("", false, "A28ProductoCodigoBarras", A28ProductoCodigoBarras);
            A3ProductoPrecio = T00016_A3ProductoPrecio[0];
            AssignAttri("", false, "A3ProductoPrecio", StringUtil.LTrimStr( A3ProductoPrecio, 9, 2));
            A4ProductoCantidad = T00016_A4ProductoCantidad[0];
            AssignAttri("", false, "A4ProductoCantidad", StringUtil.LTrimStr( (decimal)(A4ProductoCantidad), 4, 0));
            A6CategoriaProductoNombre = T00016_A6CategoriaProductoNombre[0];
            AssignAttri("", false, "A6CategoriaProductoNombre", A6CategoriaProductoNombre);
            A40000ProductoImagen_GXI = T00016_A40000ProductoImagen_GXI[0];
            AssignProp("", false, imgProductoImagen_Internalname, "Bitmap", (String.IsNullOrEmpty(StringUtil.RTrim( A34ProductoImagen)) ? A40000ProductoImagen_GXI : context.convertURL( context.PathToRelativeUrl( A34ProductoImagen))), true);
            AssignProp("", false, imgProductoImagen_Internalname, "SrcSet", context.GetImageSrcSet( A34ProductoImagen), true);
            A24ProveedoresNombre = T00016_A24ProveedoresNombre[0];
            AssignAttri("", false, "A24ProveedoresNombre", A24ProveedoresNombre);
            A5CategoriaProductoCodigo = T00016_A5CategoriaProductoCodigo[0];
            AssignAttri("", false, "A5CategoriaProductoCodigo", StringUtil.LTrimStr( (decimal)(A5CategoriaProductoCodigo), 4, 0));
            A23ProveedoresCodigo = T00016_A23ProveedoresCodigo[0];
            AssignAttri("", false, "A23ProveedoresCodigo", StringUtil.LTrimStr( (decimal)(A23ProveedoresCodigo), 8, 0));
            A34ProductoImagen = T00016_A34ProductoImagen[0];
            AssignAttri("", false, "A34ProductoImagen", A34ProductoImagen);
            AssignProp("", false, imgProductoImagen_Internalname, "Bitmap", (String.IsNullOrEmpty(StringUtil.RTrim( A34ProductoImagen)) ? A40000ProductoImagen_GXI : context.convertURL( context.PathToRelativeUrl( A34ProductoImagen))), true);
            AssignProp("", false, imgProductoImagen_Internalname, "SrcSet", context.GetImageSrcSet( A34ProductoImagen), true);
            ZM011( -16) ;
         }
         pr_default.close(4);
         OnLoadActions011( ) ;
      }

      protected void OnLoadActions011( )
      {
         AV15Pgmname = "Producto";
         AssignAttri("", false, "AV15Pgmname", AV15Pgmname);
      }

      protected void CheckExtendedTable011( )
      {
         Gx_BScreen = 1;
         standaloneModal( ) ;
         AV15Pgmname = "Producto";
         AssignAttri("", false, "AV15Pgmname", AV15Pgmname);
         new existeproductocodigobarras(context ).execute(  A28ProductoCodigoBarras,  A1ProductoCodigo, out  AV7ExisteProducto) ;
         AssignAttri("", false, "AV7ExisteProducto", StringUtil.LTrimStr( (decimal)(AV7ExisteProducto), 4, 0));
         if ( AV7ExisteProducto > 0 )
         {
            GX_msglist.addItem("El código de barras ya existe", 1, "");
            AnyError = 1;
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( A2productoNombre)) )
         {
            GX_msglist.addItem("El nombre del producto no puede estar vacio", 1, "PRODUCTONOMBRE");
            AnyError = 1;
            GX_FocusControl = edtproductoNombre_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( A28ProductoCodigoBarras)) )
         {
            GX_msglist.addItem("El codigo de barras no puede estar vacio", 1, "PRODUCTOCODIGOBARRAS");
            AnyError = 1;
            GX_FocusControl = edtProductoCodigoBarras_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         if ( (Convert.ToDecimal(0)==A3ProductoPrecio) )
         {
            GX_msglist.addItem("El precio del producto no puede estar vacio", 1, "PRODUCTOPRECIO");
            AnyError = 1;
            GX_FocusControl = edtProductoPrecio_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         /* Using cursor T00014 */
         pr_default.execute(2, new Object[] {A5CategoriaProductoCodigo});
         if ( (pr_default.getStatus(2) == 101) )
         {
            GX_msglist.addItem("No matching 'Categoria Producto'.", "ForeignKeyNotFound", 1, "CATEGORIAPRODUCTOCODIGO");
            AnyError = 1;
            GX_FocusControl = edtCategoriaProductoCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         A6CategoriaProductoNombre = T00014_A6CategoriaProductoNombre[0];
         AssignAttri("", false, "A6CategoriaProductoNombre", A6CategoriaProductoNombre);
         pr_default.close(2);
         /* Using cursor T00015 */
         pr_default.execute(3, new Object[] {A23ProveedoresCodigo});
         if ( (pr_default.getStatus(3) == 101) )
         {
            GX_msglist.addItem("No matching 'Proveedores'.", "ForeignKeyNotFound", 1, "PROVEEDORESCODIGO");
            AnyError = 1;
            GX_FocusControl = edtProveedoresCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         A24ProveedoresNombre = T00015_A24ProveedoresNombre[0];
         AssignAttri("", false, "A24ProveedoresNombre", A24ProveedoresNombre);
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

      protected void gxLoad_17( short A5CategoriaProductoCodigo )
      {
         /* Using cursor T00017 */
         pr_default.execute(5, new Object[] {A5CategoriaProductoCodigo});
         if ( (pr_default.getStatus(5) == 101) )
         {
            GX_msglist.addItem("No matching 'Categoria Producto'.", "ForeignKeyNotFound", 1, "CATEGORIAPRODUCTOCODIGO");
            AnyError = 1;
            GX_FocusControl = edtCategoriaProductoCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         A6CategoriaProductoNombre = T00017_A6CategoriaProductoNombre[0];
         AssignAttri("", false, "A6CategoriaProductoNombre", A6CategoriaProductoNombre);
         GxWebStd.set_html_headers( context, 0, "", "");
         AddString( "[[") ;
         AddString( "\""+GXUtil.EncodeJSConstant( StringUtil.RTrim( A6CategoriaProductoNombre))+"\"") ;
         AddString( "]") ;
         if ( (pr_default.getStatus(5) == 101) )
         {
            AddString( ",") ;
            AddString( "101") ;
         }
         AddString( "]") ;
         pr_default.close(5);
      }

      protected void gxLoad_18( int A23ProveedoresCodigo )
      {
         /* Using cursor T00018 */
         pr_default.execute(6, new Object[] {A23ProveedoresCodigo});
         if ( (pr_default.getStatus(6) == 101) )
         {
            GX_msglist.addItem("No matching 'Proveedores'.", "ForeignKeyNotFound", 1, "PROVEEDORESCODIGO");
            AnyError = 1;
            GX_FocusControl = edtProveedoresCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         A24ProveedoresNombre = T00018_A24ProveedoresNombre[0];
         AssignAttri("", false, "A24ProveedoresNombre", A24ProveedoresNombre);
         GxWebStd.set_html_headers( context, 0, "", "");
         AddString( "[[") ;
         AddString( "\""+GXUtil.EncodeJSConstant( StringUtil.RTrim( A24ProveedoresNombre))+"\"") ;
         AddString( "]") ;
         if ( (pr_default.getStatus(6) == 101) )
         {
            AddString( ",") ;
            AddString( "101") ;
         }
         AddString( "]") ;
         pr_default.close(6);
      }

      protected void GetKey011( )
      {
         /* Using cursor T00019 */
         pr_default.execute(7, new Object[] {A1ProductoCodigo});
         if ( (pr_default.getStatus(7) != 101) )
         {
            RcdFound1 = 1;
         }
         else
         {
            RcdFound1 = 0;
         }
         pr_default.close(7);
      }

      protected void getByPrimaryKey( )
      {
         /* Using cursor T00013 */
         pr_default.execute(1, new Object[] {A1ProductoCodigo});
         if ( (pr_default.getStatus(1) != 101) )
         {
            ZM011( 16) ;
            RcdFound1 = 1;
            A1ProductoCodigo = T00013_A1ProductoCodigo[0];
            AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
            A2productoNombre = T00013_A2productoNombre[0];
            AssignAttri("", false, "A2productoNombre", A2productoNombre);
            A28ProductoCodigoBarras = T00013_A28ProductoCodigoBarras[0];
            AssignAttri("", false, "A28ProductoCodigoBarras", A28ProductoCodigoBarras);
            A3ProductoPrecio = T00013_A3ProductoPrecio[0];
            AssignAttri("", false, "A3ProductoPrecio", StringUtil.LTrimStr( A3ProductoPrecio, 9, 2));
            A4ProductoCantidad = T00013_A4ProductoCantidad[0];
            AssignAttri("", false, "A4ProductoCantidad", StringUtil.LTrimStr( (decimal)(A4ProductoCantidad), 4, 0));
            A40000ProductoImagen_GXI = T00013_A40000ProductoImagen_GXI[0];
            AssignProp("", false, imgProductoImagen_Internalname, "Bitmap", (String.IsNullOrEmpty(StringUtil.RTrim( A34ProductoImagen)) ? A40000ProductoImagen_GXI : context.convertURL( context.PathToRelativeUrl( A34ProductoImagen))), true);
            AssignProp("", false, imgProductoImagen_Internalname, "SrcSet", context.GetImageSrcSet( A34ProductoImagen), true);
            A5CategoriaProductoCodigo = T00013_A5CategoriaProductoCodigo[0];
            AssignAttri("", false, "A5CategoriaProductoCodigo", StringUtil.LTrimStr( (decimal)(A5CategoriaProductoCodigo), 4, 0));
            A23ProveedoresCodigo = T00013_A23ProveedoresCodigo[0];
            AssignAttri("", false, "A23ProveedoresCodigo", StringUtil.LTrimStr( (decimal)(A23ProveedoresCodigo), 8, 0));
            A34ProductoImagen = T00013_A34ProductoImagen[0];
            AssignAttri("", false, "A34ProductoImagen", A34ProductoImagen);
            AssignProp("", false, imgProductoImagen_Internalname, "Bitmap", (String.IsNullOrEmpty(StringUtil.RTrim( A34ProductoImagen)) ? A40000ProductoImagen_GXI : context.convertURL( context.PathToRelativeUrl( A34ProductoImagen))), true);
            AssignProp("", false, imgProductoImagen_Internalname, "SrcSet", context.GetImageSrcSet( A34ProductoImagen), true);
            Z1ProductoCodigo = A1ProductoCodigo;
            sMode1 = Gx_mode;
            Gx_mode = "DSP";
            AssignAttri("", false, "Gx_mode", Gx_mode);
            Load011( ) ;
            if ( AnyError == 1 )
            {
               RcdFound1 = 0;
               InitializeNonKey011( ) ;
            }
            Gx_mode = sMode1;
            AssignAttri("", false, "Gx_mode", Gx_mode);
         }
         else
         {
            RcdFound1 = 0;
            InitializeNonKey011( ) ;
            sMode1 = Gx_mode;
            Gx_mode = "DSP";
            AssignAttri("", false, "Gx_mode", Gx_mode);
            standaloneModal( ) ;
            Gx_mode = sMode1;
            AssignAttri("", false, "Gx_mode", Gx_mode);
         }
         pr_default.close(1);
      }

      protected void getEqualNoModal( )
      {
         GetKey011( ) ;
         if ( RcdFound1 == 0 )
         {
         }
         else
         {
         }
         getByPrimaryKey( ) ;
      }

      protected void move_next( )
      {
         RcdFound1 = 0;
         /* Using cursor T000110 */
         pr_default.execute(8, new Object[] {A1ProductoCodigo});
         if ( (pr_default.getStatus(8) != 101) )
         {
            while ( (pr_default.getStatus(8) != 101) && ( ( T000110_A1ProductoCodigo[0] < A1ProductoCodigo ) ) )
            {
               pr_default.readNext(8);
            }
            if ( (pr_default.getStatus(8) != 101) && ( ( T000110_A1ProductoCodigo[0] > A1ProductoCodigo ) ) )
            {
               A1ProductoCodigo = T000110_A1ProductoCodigo[0];
               AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
               RcdFound1 = 1;
            }
         }
         pr_default.close(8);
      }

      protected void move_previous( )
      {
         RcdFound1 = 0;
         /* Using cursor T000111 */
         pr_default.execute(9, new Object[] {A1ProductoCodigo});
         if ( (pr_default.getStatus(9) != 101) )
         {
            while ( (pr_default.getStatus(9) != 101) && ( ( T000111_A1ProductoCodigo[0] > A1ProductoCodigo ) ) )
            {
               pr_default.readNext(9);
            }
            if ( (pr_default.getStatus(9) != 101) && ( ( T000111_A1ProductoCodigo[0] < A1ProductoCodigo ) ) )
            {
               A1ProductoCodigo = T000111_A1ProductoCodigo[0];
               AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
               RcdFound1 = 1;
            }
         }
         pr_default.close(9);
      }

      protected void btn_enter( )
      {
         nKeyPressed = 1;
         GetKey011( ) ;
         if ( IsIns( ) )
         {
            /* Insert record */
            GX_FocusControl = edtproductoNombre_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
            Insert011( ) ;
            if ( AnyError == 1 )
            {
               GX_FocusControl = "";
               AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
            }
         }
         else
         {
            if ( RcdFound1 == 1 )
            {
               if ( A1ProductoCodigo != Z1ProductoCodigo )
               {
                  A1ProductoCodigo = Z1ProductoCodigo;
                  AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
                  GX_msglist.addItem(context.GetMessage( "GXM_getbeforeupd", ""), "CandidateKeyNotFound", 1, "PRODUCTOCODIGO");
                  AnyError = 1;
                  GX_FocusControl = edtProductoCodigo_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
               }
               else if ( IsDlt( ) )
               {
                  delete( ) ;
                  AfterTrn( ) ;
                  GX_FocusControl = edtproductoNombre_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
               }
               else
               {
                  /* Update record */
                  Update011( ) ;
                  GX_FocusControl = edtproductoNombre_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
               }
            }
            else
            {
               if ( A1ProductoCodigo != Z1ProductoCodigo )
               {
                  /* Insert record */
                  GX_FocusControl = edtproductoNombre_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  Insert011( ) ;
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
                     GX_msglist.addItem(context.GetMessage( "GXM_recdeleted", ""), 1, "PRODUCTOCODIGO");
                     AnyError = 1;
                     GX_FocusControl = edtProductoCodigo_Internalname;
                     AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  }
                  else
                  {
                     /* Insert record */
                     GX_FocusControl = edtproductoNombre_Internalname;
                     AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                     Insert011( ) ;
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
         if ( A1ProductoCodigo != Z1ProductoCodigo )
         {
            A1ProductoCodigo = Z1ProductoCodigo;
            AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
            GX_msglist.addItem(context.GetMessage( "GXM_getbeforedlt", ""), 1, "PRODUCTOCODIGO");
            AnyError = 1;
            GX_FocusControl = edtProductoCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         else
         {
            delete( ) ;
            AfterTrn( ) ;
            GX_FocusControl = edtproductoNombre_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         if ( AnyError != 0 )
         {
         }
      }

      protected void CheckOptimisticConcurrency011( )
      {
         if ( ! IsIns( ) )
         {
            /* Using cursor T00012 */
            pr_default.execute(0, new Object[] {A1ProductoCodigo});
            if ( (pr_default.getStatus(0) == 103) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"Producto"}), "RecordIsLocked", 1, "");
               AnyError = 1;
               return  ;
            }
            Gx_longc = false;
            if ( (pr_default.getStatus(0) == 101) || ( StringUtil.StrCmp(Z2productoNombre, T00012_A2productoNombre[0]) != 0 ) || ( StringUtil.StrCmp(Z28ProductoCodigoBarras, T00012_A28ProductoCodigoBarras[0]) != 0 ) || ( Z3ProductoPrecio != T00012_A3ProductoPrecio[0] ) || ( Z4ProductoCantidad != T00012_A4ProductoCantidad[0] ) || ( Z5CategoriaProductoCodigo != T00012_A5CategoriaProductoCodigo[0] ) )
            {
               Gx_longc = true;
            }
            if ( Gx_longc || ( Z23ProveedoresCodigo != T00012_A23ProveedoresCodigo[0] ) )
            {
               if ( StringUtil.StrCmp(Z2productoNombre, T00012_A2productoNombre[0]) != 0 )
               {
                  GXUtil.WriteLog("producto:[seudo value changed for attri]"+"productoNombre");
                  GXUtil.WriteLogRaw("Old: ",Z2productoNombre);
                  GXUtil.WriteLogRaw("Current: ",T00012_A2productoNombre[0]);
               }
               if ( StringUtil.StrCmp(Z28ProductoCodigoBarras, T00012_A28ProductoCodigoBarras[0]) != 0 )
               {
                  GXUtil.WriteLog("producto:[seudo value changed for attri]"+"ProductoCodigoBarras");
                  GXUtil.WriteLogRaw("Old: ",Z28ProductoCodigoBarras);
                  GXUtil.WriteLogRaw("Current: ",T00012_A28ProductoCodigoBarras[0]);
               }
               if ( Z3ProductoPrecio != T00012_A3ProductoPrecio[0] )
               {
                  GXUtil.WriteLog("producto:[seudo value changed for attri]"+"ProductoPrecio");
                  GXUtil.WriteLogRaw("Old: ",Z3ProductoPrecio);
                  GXUtil.WriteLogRaw("Current: ",T00012_A3ProductoPrecio[0]);
               }
               if ( Z4ProductoCantidad != T00012_A4ProductoCantidad[0] )
               {
                  GXUtil.WriteLog("producto:[seudo value changed for attri]"+"ProductoCantidad");
                  GXUtil.WriteLogRaw("Old: ",Z4ProductoCantidad);
                  GXUtil.WriteLogRaw("Current: ",T00012_A4ProductoCantidad[0]);
               }
               if ( Z5CategoriaProductoCodigo != T00012_A5CategoriaProductoCodigo[0] )
               {
                  GXUtil.WriteLog("producto:[seudo value changed for attri]"+"CategoriaProductoCodigo");
                  GXUtil.WriteLogRaw("Old: ",Z5CategoriaProductoCodigo);
                  GXUtil.WriteLogRaw("Current: ",T00012_A5CategoriaProductoCodigo[0]);
               }
               if ( Z23ProveedoresCodigo != T00012_A23ProveedoresCodigo[0] )
               {
                  GXUtil.WriteLog("producto:[seudo value changed for attri]"+"ProveedoresCodigo");
                  GXUtil.WriteLogRaw("Old: ",Z23ProveedoresCodigo);
                  GXUtil.WriteLogRaw("Current: ",T00012_A23ProveedoresCodigo[0]);
               }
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
                     /* Using cursor T000112 */
                     pr_default.execute(10, new Object[] {A2productoNombre, A28ProductoCodigoBarras, A3ProductoPrecio, A4ProductoCantidad, A34ProductoImagen, A40000ProductoImagen_GXI, A5CategoriaProductoCodigo, A23ProveedoresCodigo});
                     A1ProductoCodigo = T000112_A1ProductoCodigo[0];
                     AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
                     pr_default.close(10);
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
                           ResetCaption010( ) ;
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
                     /* Using cursor T000113 */
                     pr_default.execute(11, new Object[] {A2productoNombre, A28ProductoCodigoBarras, A3ProductoPrecio, A4ProductoCantidad, A5CategoriaProductoCodigo, A23ProveedoresCodigo, A1ProductoCodigo});
                     pr_default.close(11);
                     pr_default.SmartCacheProvider.SetUpdated("Producto");
                     if ( (pr_default.getStatus(11) == 103) )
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
            EndLevel011( ) ;
         }
         CloseExtendedTableCursors011( ) ;
      }

      protected void DeferredUpdate011( )
      {
         if ( AnyError == 0 )
         {
            /* Using cursor T000114 */
            pr_default.execute(12, new Object[] {A34ProductoImagen, A40000ProductoImagen_GXI, A1ProductoCodigo});
            pr_default.close(12);
            pr_default.SmartCacheProvider.SetUpdated("Producto");
         }
      }

      protected void delete( )
      {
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
                  /* Using cursor T000115 */
                  pr_default.execute(13, new Object[] {A1ProductoCodigo});
                  pr_default.close(13);
                  pr_default.SmartCacheProvider.SetUpdated("Producto");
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
         sMode1 = Gx_mode;
         Gx_mode = "DLT";
         AssignAttri("", false, "Gx_mode", Gx_mode);
         EndLevel011( ) ;
         Gx_mode = sMode1;
         AssignAttri("", false, "Gx_mode", Gx_mode);
      }

      protected void OnDeleteControls011( )
      {
         standaloneModal( ) ;
         if ( AnyError == 0 )
         {
            /* Delete mode formulas */
            AV15Pgmname = "Producto";
            AssignAttri("", false, "AV15Pgmname", AV15Pgmname);
            /* Using cursor T000116 */
            pr_default.execute(14, new Object[] {A5CategoriaProductoCodigo});
            A6CategoriaProductoNombre = T000116_A6CategoriaProductoNombre[0];
            AssignAttri("", false, "A6CategoriaProductoNombre", A6CategoriaProductoNombre);
            pr_default.close(14);
            /* Using cursor T000117 */
            pr_default.execute(15, new Object[] {A23ProveedoresCodigo});
            A24ProveedoresNombre = T000117_A24ProveedoresNombre[0];
            AssignAttri("", false, "A24ProveedoresNombre", A24ProveedoresNombre);
            pr_default.close(15);
         }
         if ( AnyError == 0 )
         {
            /* Using cursor T000118 */
            pr_default.execute(16, new Object[] {A1ProductoCodigo});
            if ( (pr_default.getStatus(16) != 101) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_del", new   object[]  {"Detalle Factura"}), "CannotDeleteReferencedRecord", 1, "");
               AnyError = 1;
            }
            pr_default.close(16);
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
            pr_default.close(1);
            pr_default.close(14);
            pr_default.close(15);
            context.CommitDataStores("producto",pr_default);
            if ( AnyError == 0 )
            {
               ConfirmValues010( ) ;
            }
            /* After transaction rules */
            /* Execute 'After Trn' event if defined. */
            trnEnded = 1;
         }
         else
         {
            pr_default.close(1);
            pr_default.close(14);
            pr_default.close(15);
            context.RollbackDataStores("producto",pr_default);
         }
         IsModified = 0;
         if ( AnyError != 0 )
         {
            context.wjLoc = "";
            context.nUserReturn = 0;
         }
      }

      public void ScanStart011( )
      {
         /* Scan By routine */
         /* Using cursor T000119 */
         pr_default.execute(17);
         RcdFound1 = 0;
         if ( (pr_default.getStatus(17) != 101) )
         {
            RcdFound1 = 1;
            A1ProductoCodigo = T000119_A1ProductoCodigo[0];
            AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
         }
         /* Load Subordinate Levels */
      }

      protected void ScanNext011( )
      {
         /* Scan next routine */
         pr_default.readNext(17);
         RcdFound1 = 0;
         if ( (pr_default.getStatus(17) != 101) )
         {
            RcdFound1 = 1;
            A1ProductoCodigo = T000119_A1ProductoCodigo[0];
            AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
         }
      }

      protected void ScanEnd011( )
      {
         pr_default.close(17);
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
         edtProductoCodigo_Enabled = 0;
         AssignProp("", false, edtProductoCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtProductoCodigo_Enabled), 5, 0), true);
         edtproductoNombre_Enabled = 0;
         AssignProp("", false, edtproductoNombre_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtproductoNombre_Enabled), 5, 0), true);
         edtProductoCodigoBarras_Enabled = 0;
         AssignProp("", false, edtProductoCodigoBarras_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtProductoCodigoBarras_Enabled), 5, 0), true);
         edtProductoPrecio_Enabled = 0;
         AssignProp("", false, edtProductoPrecio_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtProductoPrecio_Enabled), 5, 0), true);
         edtProductoCantidad_Enabled = 0;
         AssignProp("", false, edtProductoCantidad_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtProductoCantidad_Enabled), 5, 0), true);
         edtCategoriaProductoCodigo_Enabled = 0;
         AssignProp("", false, edtCategoriaProductoCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtCategoriaProductoCodigo_Enabled), 5, 0), true);
         edtCategoriaProductoNombre_Enabled = 0;
         AssignProp("", false, edtCategoriaProductoNombre_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtCategoriaProductoNombre_Enabled), 5, 0), true);
         imgProductoImagen_Enabled = 0;
         AssignProp("", false, imgProductoImagen_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(imgProductoImagen_Enabled), 5, 0), true);
         edtProveedoresCodigo_Enabled = 0;
         AssignProp("", false, edtProveedoresCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtProveedoresCodigo_Enabled), 5, 0), true);
         edtProveedoresNombre_Enabled = 0;
         AssignProp("", false, edtProveedoresNombre_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtProveedoresNombre_Enabled), 5, 0), true);
      }

      protected void send_integrity_lvl_hashes011( )
      {
      }

      protected void assign_properties_default( )
      {
      }

      protected void ConfirmValues010( )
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
         context.WriteHtmlTextNl( "<form id=\"MAINFORM\" autocomplete=\"off\" name=\"MAINFORM\" method=\"post\" tabindex=-1  class=\"form-horizontal Form\" data-gx-class=\"form-horizontal Form\" novalidate action=\""+formatLink("producto.aspx", new object[] {UrlEncode(StringUtil.RTrim(Gx_mode)),UrlEncode(StringUtil.LTrimStr(AV8ProductoCodigo,10,0))}, new string[] {"Gx_mode","ProductoCodigo"}) +"\">") ;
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
         forbiddenHiddens.Add("hshsalt", "hsh"+"Producto");
         forbiddenHiddens.Add("ProductoCodigo", context.localUtil.Format( (decimal)(A1ProductoCodigo), "ZZZZZZZZZ9"));
         forbiddenHiddens.Add("Gx_mode", StringUtil.RTrim( context.localUtil.Format( Gx_mode, "@!")));
         GxWebStd.gx_hidden_field( context, "hsh", GetEncryptedHash( forbiddenHiddens.ToString(), GXKey));
         GXUtil.WriteLogInfo("producto:[ SendSecurityCheck value for]"+forbiddenHiddens.ToJSonString());
      }

      protected void SendCloseFormHiddens( )
      {
         /* Send hidden variables. */
         /* Send saved values. */
         send_integrity_footer_hashes( ) ;
         GxWebStd.gx_hidden_field( context, "Z1ProductoCodigo", StringUtil.LTrim( StringUtil.NToC( (decimal)(Z1ProductoCodigo), 10, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "Z2productoNombre", StringUtil.RTrim( Z2productoNombre));
         GxWebStd.gx_hidden_field( context, "Z28ProductoCodigoBarras", StringUtil.RTrim( Z28ProductoCodigoBarras));
         GxWebStd.gx_hidden_field( context, "Z3ProductoPrecio", StringUtil.LTrim( StringUtil.NToC( Z3ProductoPrecio, 9, 2, ".", "")));
         GxWebStd.gx_hidden_field( context, "Z4ProductoCantidad", StringUtil.LTrim( StringUtil.NToC( (decimal)(Z4ProductoCantidad), 4, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "Z5CategoriaProductoCodigo", StringUtil.LTrim( StringUtil.NToC( (decimal)(Z5CategoriaProductoCodigo), 4, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "Z23ProveedoresCodigo", StringUtil.LTrim( StringUtil.NToC( (decimal)(Z23ProveedoresCodigo), 8, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "IsConfirmed", StringUtil.LTrim( StringUtil.NToC( (decimal)(IsConfirmed), 4, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "IsModified", StringUtil.LTrim( StringUtil.NToC( (decimal)(IsModified), 4, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "Mode", StringUtil.RTrim( Gx_mode));
         GxWebStd.gx_hidden_field( context, "gxhash_Mode", GetSecureSignedToken( "", StringUtil.RTrim( context.localUtil.Format( Gx_mode, "@!")), context));
         GxWebStd.gx_hidden_field( context, "N5CategoriaProductoCodigo", StringUtil.LTrim( StringUtil.NToC( (decimal)(A5CategoriaProductoCodigo), 4, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "N23ProveedoresCodigo", StringUtil.LTrim( StringUtil.NToC( (decimal)(A23ProveedoresCodigo), 8, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "vMODE", StringUtil.RTrim( Gx_mode));
         GxWebStd.gx_hidden_field( context, "gxhash_vMODE", GetSecureSignedToken( "", StringUtil.RTrim( context.localUtil.Format( Gx_mode, "@!")), context));
         if ( context.isAjaxRequest( ) )
         {
            context.httpAjaxContext.ajax_rsp_assign_sdt_attri("", false, "vTRNCONTEXT", AV10TrnContext);
         }
         else
         {
            context.httpAjaxContext.ajax_rsp_assign_hidden_sdt("vTRNCONTEXT", AV10TrnContext);
         }
         GxWebStd.gx_hidden_field( context, "gxhash_vTRNCONTEXT", GetSecureSignedToken( "", AV10TrnContext, context));
         GxWebStd.gx_hidden_field( context, "vPRODUCTOCODIGO", StringUtil.LTrim( StringUtil.NToC( (decimal)(AV8ProductoCodigo), 10, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "gxhash_vPRODUCTOCODIGO", GetSecureSignedToken( "", context.localUtil.Format( (decimal)(AV8ProductoCodigo), "ZZZZZZZZZ9"), context));
         GxWebStd.gx_hidden_field( context, "vINSERT_CATEGORIAPRODUCTOCODIGO", StringUtil.LTrim( StringUtil.NToC( (decimal)(AV12Insert_CategoriaProductoCodigo), 4, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "vINSERT_PROVEEDORESCODIGO", StringUtil.LTrim( StringUtil.NToC( (decimal)(AV13Insert_ProveedoresCodigo), 8, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "vEXISTEPRODUCTO", StringUtil.LTrim( StringUtil.NToC( (decimal)(AV7ExisteProducto), 4, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "PRODUCTOIMAGEN_GXI", A40000ProductoImagen_GXI);
         GxWebStd.gx_hidden_field( context, "vPGMNAME", StringUtil.RTrim( AV15Pgmname));
         GXCCtlgxBlob = "PRODUCTOIMAGEN" + "_gxBlob";
         GxWebStd.gx_hidden_field( context, GXCCtlgxBlob, A34ProductoImagen);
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
         return formatLink("producto.aspx", new object[] {UrlEncode(StringUtil.RTrim(Gx_mode)),UrlEncode(StringUtil.LTrimStr(AV8ProductoCodigo,10,0))}, new string[] {"Gx_mode","ProductoCodigo"})  ;
      }

      public override string GetPgmname( )
      {
         return "Producto" ;
      }

      public override string GetPgmdesc( )
      {
         return "Producto" ;
      }

      protected void InitializeNonKey011( )
      {
         A5CategoriaProductoCodigo = 0;
         AssignAttri("", false, "A5CategoriaProductoCodigo", StringUtil.LTrimStr( (decimal)(A5CategoriaProductoCodigo), 4, 0));
         A23ProveedoresCodigo = 0;
         AssignAttri("", false, "A23ProveedoresCodigo", StringUtil.LTrimStr( (decimal)(A23ProveedoresCodigo), 8, 0));
         AV7ExisteProducto = 0;
         AssignAttri("", false, "AV7ExisteProducto", StringUtil.LTrimStr( (decimal)(AV7ExisteProducto), 4, 0));
         A2productoNombre = "";
         AssignAttri("", false, "A2productoNombre", A2productoNombre);
         A28ProductoCodigoBarras = "";
         AssignAttri("", false, "A28ProductoCodigoBarras", A28ProductoCodigoBarras);
         A3ProductoPrecio = 0;
         AssignAttri("", false, "A3ProductoPrecio", StringUtil.LTrimStr( A3ProductoPrecio, 9, 2));
         A4ProductoCantidad = 0;
         AssignAttri("", false, "A4ProductoCantidad", StringUtil.LTrimStr( (decimal)(A4ProductoCantidad), 4, 0));
         A6CategoriaProductoNombre = "";
         AssignAttri("", false, "A6CategoriaProductoNombre", A6CategoriaProductoNombre);
         A34ProductoImagen = "";
         AssignAttri("", false, "A34ProductoImagen", A34ProductoImagen);
         AssignProp("", false, imgProductoImagen_Internalname, "Bitmap", (String.IsNullOrEmpty(StringUtil.RTrim( A34ProductoImagen)) ? A40000ProductoImagen_GXI : context.convertURL( context.PathToRelativeUrl( A34ProductoImagen))), true);
         AssignProp("", false, imgProductoImagen_Internalname, "SrcSet", context.GetImageSrcSet( A34ProductoImagen), true);
         A40000ProductoImagen_GXI = "";
         AssignProp("", false, imgProductoImagen_Internalname, "Bitmap", (String.IsNullOrEmpty(StringUtil.RTrim( A34ProductoImagen)) ? A40000ProductoImagen_GXI : context.convertURL( context.PathToRelativeUrl( A34ProductoImagen))), true);
         AssignProp("", false, imgProductoImagen_Internalname, "SrcSet", context.GetImageSrcSet( A34ProductoImagen), true);
         A24ProveedoresNombre = "";
         AssignAttri("", false, "A24ProveedoresNombre", A24ProveedoresNombre);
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
         AssignAttri("", false, "A1ProductoCodigo", StringUtil.LTrimStr( (decimal)(A1ProductoCodigo), 10, 0));
         InitializeNonKey011( ) ;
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
            context.AddJavascriptSource(StringUtil.RTrim( ((string)Form.Jscriptsrc.Item(idxLst))), "?2025111123264351", true, true);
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
         context.AddJavascriptSource("producto.js", "?2025111123264351", false, true);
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
         edtProductoCodigo_Internalname = "PRODUCTOCODIGO";
         edtproductoNombre_Internalname = "PRODUCTONOMBRE";
         edtProductoCodigoBarras_Internalname = "PRODUCTOCODIGOBARRAS";
         edtProductoPrecio_Internalname = "PRODUCTOPRECIO";
         edtProductoCantidad_Internalname = "PRODUCTOCANTIDAD";
         edtCategoriaProductoCodigo_Internalname = "CATEGORIAPRODUCTOCODIGO";
         edtCategoriaProductoNombre_Internalname = "CATEGORIAPRODUCTONOMBRE";
         imgProductoImagen_Internalname = "PRODUCTOIMAGEN";
         edtProveedoresCodigo_Internalname = "PROVEEDORESCODIGO";
         edtProveedoresNombre_Internalname = "PROVEEDORESNOMBRE";
         divFormcontainer_Internalname = "FORMCONTAINER";
         bttBtn_enter_Internalname = "BTN_ENTER";
         bttBtn_cancel_Internalname = "BTN_CANCEL";
         bttBtn_delete_Internalname = "BTN_DELETE";
         divMaintable_Internalname = "MAINTABLE";
         Form.Internalname = "FORM";
         imgprompt_5_Internalname = "PROMPT_5";
         imgprompt_23_Internalname = "PROMPT_23";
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
         Form.Caption = "Producto";
         bttBtn_delete_Enabled = 0;
         bttBtn_delete_Visible = 1;
         bttBtn_cancel_Visible = 1;
         bttBtn_enter_Tooltiptext = "Confirm";
         bttBtn_enter_Caption = "Confirm";
         bttBtn_enter_Enabled = 1;
         bttBtn_enter_Visible = 1;
         edtProveedoresNombre_Jsonclick = "";
         edtProveedoresNombre_Enabled = 0;
         imgprompt_23_Visible = 1;
         imgprompt_23_Link = "";
         edtProveedoresCodigo_Jsonclick = "";
         edtProveedoresCodigo_Enabled = 1;
         imgProductoImagen_Enabled = 1;
         edtCategoriaProductoNombre_Jsonclick = "";
         edtCategoriaProductoNombre_Enabled = 0;
         imgprompt_5_Visible = 1;
         imgprompt_5_Link = "";
         edtCategoriaProductoCodigo_Jsonclick = "";
         edtCategoriaProductoCodigo_Enabled = 1;
         edtProductoCantidad_Jsonclick = "";
         edtProductoCantidad_Enabled = 1;
         edtProductoPrecio_Jsonclick = "";
         edtProductoPrecio_Enabled = 1;
         edtProductoCodigoBarras_Jsonclick = "";
         edtProductoCodigoBarras_Enabled = 1;
         edtproductoNombre_Jsonclick = "";
         edtproductoNombre_Enabled = 1;
         edtProductoCodigo_Jsonclick = "";
         edtProductoCodigo_Enabled = 0;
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

      protected void XC_14_011( string A28ProductoCodigoBarras ,
                                long A1ProductoCodigo )
      {
         new existeproductocodigobarras(context ).execute(  A28ProductoCodigoBarras,  A1ProductoCodigo, out  AV7ExisteProducto) ;
         AssignAttri("", false, "AV7ExisteProducto", StringUtil.LTrimStr( (decimal)(AV7ExisteProducto), 4, 0));
         GxWebStd.set_html_headers( context, 0, "", "");
         AddString( "[[") ;
         AddString( "\""+GXUtil.EncodeJSConstant( StringUtil.LTrim( StringUtil.NToC( (decimal)(AV7ExisteProducto), 4, 0, ".", "")))+"\"") ;
         AddString( "]") ;
         if ( true )
         {
            AddString( ",") ;
            AddString( "101") ;
         }
         AddString( "]") ;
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

      public void Valid_Productocodigobarras( )
      {
         if ( String.IsNullOrEmpty(StringUtil.RTrim( A28ProductoCodigoBarras)) )
         {
            GX_msglist.addItem("El codigo de barras no puede estar vacio", 1, "PRODUCTOCODIGOBARRAS");
            AnyError = 1;
            GX_FocusControl = edtProductoCodigoBarras_Internalname;
         }
         new existeproductocodigobarras(context ).execute(  A28ProductoCodigoBarras,  A1ProductoCodigo, out  AV7ExisteProducto) ;
         if ( AV7ExisteProducto > 0 )
         {
            GX_msglist.addItem("El código de barras ya existe", 1, "PRODUCTOCODIGOBARRAS");
            AnyError = 1;
            GX_FocusControl = edtProductoCodigoBarras_Internalname;
         }
         dynload_actions( ) ;
         /*  Sending validation outputs */
         AssignAttri("", false, "AV7ExisteProducto", StringUtil.LTrim( StringUtil.NToC( (decimal)(AV7ExisteProducto), 4, 0, ".", "")));
      }

      public void Valid_Categoriaproductocodigo( )
      {
         /* Using cursor T000116 */
         pr_default.execute(14, new Object[] {A5CategoriaProductoCodigo});
         if ( (pr_default.getStatus(14) == 101) )
         {
            GX_msglist.addItem("No matching 'Categoria Producto'.", "ForeignKeyNotFound", 1, "CATEGORIAPRODUCTOCODIGO");
            AnyError = 1;
            GX_FocusControl = edtCategoriaProductoCodigo_Internalname;
         }
         A6CategoriaProductoNombre = T000116_A6CategoriaProductoNombre[0];
         pr_default.close(14);
         dynload_actions( ) ;
         /*  Sending validation outputs */
         AssignAttri("", false, "A6CategoriaProductoNombre", StringUtil.RTrim( A6CategoriaProductoNombre));
      }

      public void Valid_Proveedorescodigo( )
      {
         /* Using cursor T000117 */
         pr_default.execute(15, new Object[] {A23ProveedoresCodigo});
         if ( (pr_default.getStatus(15) == 101) )
         {
            GX_msglist.addItem("No matching 'Proveedores'.", "ForeignKeyNotFound", 1, "PROVEEDORESCODIGO");
            AnyError = 1;
            GX_FocusControl = edtProveedoresCodigo_Internalname;
         }
         A24ProveedoresNombre = T000117_A24ProveedoresNombre[0];
         pr_default.close(15);
         dynload_actions( ) ;
         /*  Sending validation outputs */
         AssignAttri("", false, "A24ProveedoresNombre", StringUtil.RTrim( A24ProveedoresNombre));
      }

      public override bool SupportAjaxEvent( )
      {
         return true ;
      }

      public override void InitializeDynEvents( )
      {
         setEventMetadata("ENTER","""{"handler":"UserMainFullajax","iparms":[{"postForm":true},{"av":"Gx_mode","fld":"vMODE","pic":"@!","hsh":true},{"av":"AV8ProductoCodigo","fld":"vPRODUCTOCODIGO","pic":"ZZZZZZZZZ9","hsh":true}]}""");
         setEventMetadata("REFRESH","""{"handler":"Refresh","iparms":[{"av":"Gx_mode","fld":"vMODE","pic":"@!","hsh":true},{"av":"AV10TrnContext","fld":"vTRNCONTEXT","hsh":true},{"av":"AV8ProductoCodigo","fld":"vPRODUCTOCODIGO","pic":"ZZZZZZZZZ9","hsh":true},{"av":"A1ProductoCodigo","fld":"PRODUCTOCODIGO","pic":"ZZZZZZZZZ9"}]}""");
         setEventMetadata("AFTER TRN","""{"handler":"E12012","iparms":[{"av":"Gx_mode","fld":"vMODE","pic":"@!","hsh":true},{"av":"AV10TrnContext","fld":"vTRNCONTEXT","hsh":true}]}""");
         setEventMetadata("VALID_PRODUCTOCODIGO","""{"handler":"Valid_Productocodigo","iparms":[]}""");
         setEventMetadata("VALID_PRODUCTONOMBRE","""{"handler":"Valid_Productonombre","iparms":[]}""");
         setEventMetadata("VALID_PRODUCTOCODIGOBARRAS","""{"handler":"Valid_Productocodigobarras","iparms":[{"av":"A28ProductoCodigoBarras","fld":"PRODUCTOCODIGOBARRAS"},{"av":"A1ProductoCodigo","fld":"PRODUCTOCODIGO","pic":"ZZZZZZZZZ9"},{"av":"AV7ExisteProducto","fld":"vEXISTEPRODUCTO","pic":"ZZZ9"}]""");
         setEventMetadata("VALID_PRODUCTOCODIGOBARRAS",""","oparms":[{"av":"AV7ExisteProducto","fld":"vEXISTEPRODUCTO","pic":"ZZZ9"}]}""");
         setEventMetadata("VALID_PRODUCTOPRECIO","""{"handler":"Valid_Productoprecio","iparms":[]}""");
         setEventMetadata("VALID_CATEGORIAPRODUCTOCODIGO","""{"handler":"Valid_Categoriaproductocodigo","iparms":[{"av":"A5CategoriaProductoCodigo","fld":"CATEGORIAPRODUCTOCODIGO","pic":"ZZZ9"},{"av":"A6CategoriaProductoNombre","fld":"CATEGORIAPRODUCTONOMBRE"}]""");
         setEventMetadata("VALID_CATEGORIAPRODUCTOCODIGO",""","oparms":[{"av":"A6CategoriaProductoNombre","fld":"CATEGORIAPRODUCTONOMBRE"}]}""");
         setEventMetadata("VALID_PROVEEDORESCODIGO","""{"handler":"Valid_Proveedorescodigo","iparms":[{"av":"A23ProveedoresCodigo","fld":"PROVEEDORESCODIGO","pic":"ZZZZZZZ9"},{"av":"A24ProveedoresNombre","fld":"PROVEEDORESNOMBRE"}]""");
         setEventMetadata("VALID_PROVEEDORESCODIGO",""","oparms":[{"av":"A24ProveedoresNombre","fld":"PROVEEDORESNOMBRE"}]}""");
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
         pr_default.close(14);
         pr_default.close(15);
      }

      public override void initialize( )
      {
         sPrefix = "";
         wcpOGx_mode = "";
         Z2productoNombre = "";
         Z28ProductoCodigoBarras = "";
         gxfirstwebparm = "";
         gxfirstwebparm_bkp = "";
         A28ProductoCodigoBarras = "";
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
         A2productoNombre = "";
         imgprompt_5_gximage = "";
         sImgUrl = "";
         A6CategoriaProductoNombre = "";
         A34ProductoImagen = "";
         A40000ProductoImagen_GXI = "";
         imgprompt_23_gximage = "";
         A24ProveedoresNombre = "";
         bttBtn_enter_Jsonclick = "";
         bttBtn_cancel_Jsonclick = "";
         bttBtn_delete_Jsonclick = "";
         AV15Pgmname = "";
         forbiddenHiddens = new GXProperties();
         hsh = "";
         sMode1 = "";
         sEvt = "";
         EvtGridId = "";
         EvtRowId = "";
         sEvtType = "";
         endTrnMsgTxt = "";
         endTrnMsgCod = "";
         AV10TrnContext = new GeneXus.Programs.general.ui.SdtTransactionContext(context);
         AV11WebSession = context.GetSession();
         AV14TrnContextAtt = new GeneXus.Programs.general.ui.SdtTransactionContext_Attribute(context);
         Z34ProductoImagen = "";
         Z40000ProductoImagen_GXI = "";
         Z6CategoriaProductoNombre = "";
         Z24ProveedoresNombre = "";
         T00015_A24ProveedoresNombre = new string[] {""} ;
         T00014_A6CategoriaProductoNombre = new string[] {""} ;
         T00016_A1ProductoCodigo = new long[1] ;
         T00016_A2productoNombre = new string[] {""} ;
         T00016_A28ProductoCodigoBarras = new string[] {""} ;
         T00016_A3ProductoPrecio = new decimal[1] ;
         T00016_A4ProductoCantidad = new short[1] ;
         T00016_A6CategoriaProductoNombre = new string[] {""} ;
         T00016_A40000ProductoImagen_GXI = new string[] {""} ;
         T00016_A24ProveedoresNombre = new string[] {""} ;
         T00016_A5CategoriaProductoCodigo = new short[1] ;
         T00016_A23ProveedoresCodigo = new int[1] ;
         T00016_A34ProductoImagen = new string[] {""} ;
         T00017_A6CategoriaProductoNombre = new string[] {""} ;
         T00018_A24ProveedoresNombre = new string[] {""} ;
         T00019_A1ProductoCodigo = new long[1] ;
         T00013_A1ProductoCodigo = new long[1] ;
         T00013_A2productoNombre = new string[] {""} ;
         T00013_A28ProductoCodigoBarras = new string[] {""} ;
         T00013_A3ProductoPrecio = new decimal[1] ;
         T00013_A4ProductoCantidad = new short[1] ;
         T00013_A40000ProductoImagen_GXI = new string[] {""} ;
         T00013_A5CategoriaProductoCodigo = new short[1] ;
         T00013_A23ProveedoresCodigo = new int[1] ;
         T00013_A34ProductoImagen = new string[] {""} ;
         T000110_A1ProductoCodigo = new long[1] ;
         T000111_A1ProductoCodigo = new long[1] ;
         T00012_A1ProductoCodigo = new long[1] ;
         T00012_A2productoNombre = new string[] {""} ;
         T00012_A28ProductoCodigoBarras = new string[] {""} ;
         T00012_A3ProductoPrecio = new decimal[1] ;
         T00012_A4ProductoCantidad = new short[1] ;
         T00012_A40000ProductoImagen_GXI = new string[] {""} ;
         T00012_A5CategoriaProductoCodigo = new short[1] ;
         T00012_A23ProveedoresCodigo = new int[1] ;
         T00012_A34ProductoImagen = new string[] {""} ;
         T000112_A1ProductoCodigo = new long[1] ;
         T000116_A6CategoriaProductoNombre = new string[] {""} ;
         T000117_A24ProveedoresNombre = new string[] {""} ;
         T000118_A32DetalleFacturaCodigo = new int[1] ;
         T000119_A1ProductoCodigo = new long[1] ;
         sDynURL = "";
         FormProcess = "";
         bodyStyle = "";
         GXCCtlgxBlob = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.producto__default(),
            new Object[][] {
                new Object[] {
               T00012_A1ProductoCodigo, T00012_A2productoNombre, T00012_A28ProductoCodigoBarras, T00012_A3ProductoPrecio, T00012_A4ProductoCantidad, T00012_A40000ProductoImagen_GXI, T00012_A5CategoriaProductoCodigo, T00012_A23ProveedoresCodigo, T00012_A34ProductoImagen
               }
               , new Object[] {
               T00013_A1ProductoCodigo, T00013_A2productoNombre, T00013_A28ProductoCodigoBarras, T00013_A3ProductoPrecio, T00013_A4ProductoCantidad, T00013_A40000ProductoImagen_GXI, T00013_A5CategoriaProductoCodigo, T00013_A23ProveedoresCodigo, T00013_A34ProductoImagen
               }
               , new Object[] {
               T00014_A6CategoriaProductoNombre
               }
               , new Object[] {
               T00015_A24ProveedoresNombre
               }
               , new Object[] {
               T00016_A1ProductoCodigo, T00016_A2productoNombre, T00016_A28ProductoCodigoBarras, T00016_A3ProductoPrecio, T00016_A4ProductoCantidad, T00016_A6CategoriaProductoNombre, T00016_A40000ProductoImagen_GXI, T00016_A24ProveedoresNombre, T00016_A5CategoriaProductoCodigo, T00016_A23ProveedoresCodigo,
               T00016_A34ProductoImagen
               }
               , new Object[] {
               T00017_A6CategoriaProductoNombre
               }
               , new Object[] {
               T00018_A24ProveedoresNombre
               }
               , new Object[] {
               T00019_A1ProductoCodigo
               }
               , new Object[] {
               T000110_A1ProductoCodigo
               }
               , new Object[] {
               T000111_A1ProductoCodigo
               }
               , new Object[] {
               T000112_A1ProductoCodigo
               }
               , new Object[] {
               }
               , new Object[] {
               }
               , new Object[] {
               }
               , new Object[] {
               T000116_A6CategoriaProductoNombre
               }
               , new Object[] {
               T000117_A24ProveedoresNombre
               }
               , new Object[] {
               T000118_A32DetalleFacturaCodigo
               }
               , new Object[] {
               T000119_A1ProductoCodigo
               }
            }
         );
         AV15Pgmname = "Producto";
      }

      private short Z4ProductoCantidad ;
      private short Z5CategoriaProductoCodigo ;
      private short N5CategoriaProductoCodigo ;
      private short GxWebError ;
      private short A5CategoriaProductoCodigo ;
      private short gxcookieaux ;
      private short AnyError ;
      private short IsModified ;
      private short IsConfirmed ;
      private short nKeyPressed ;
      private short A4ProductoCantidad ;
      private short AV12Insert_CategoriaProductoCodigo ;
      private short AV7ExisteProducto ;
      private short RcdFound1 ;
      private short Gx_BScreen ;
      private short gxajaxcallmode ;
      private short ZV7ExisteProducto ;
      private int Z23ProveedoresCodigo ;
      private int N23ProveedoresCodigo ;
      private int A23ProveedoresCodigo ;
      private int trnEnded ;
      private int bttBtn_first_Visible ;
      private int bttBtn_previous_Visible ;
      private int bttBtn_next_Visible ;
      private int bttBtn_last_Visible ;
      private int bttBtn_select_Visible ;
      private int edtProductoCodigo_Enabled ;
      private int edtproductoNombre_Enabled ;
      private int edtProductoCodigoBarras_Enabled ;
      private int edtProductoPrecio_Enabled ;
      private int edtProductoCantidad_Enabled ;
      private int edtCategoriaProductoCodigo_Enabled ;
      private int imgprompt_5_Visible ;
      private int edtCategoriaProductoNombre_Enabled ;
      private int imgProductoImagen_Enabled ;
      private int edtProveedoresCodigo_Enabled ;
      private int imgprompt_23_Visible ;
      private int edtProveedoresNombre_Enabled ;
      private int bttBtn_enter_Visible ;
      private int bttBtn_enter_Enabled ;
      private int bttBtn_cancel_Visible ;
      private int bttBtn_delete_Visible ;
      private int bttBtn_delete_Enabled ;
      private int AV13Insert_ProveedoresCodigo ;
      private int AV16GXV1 ;
      private int idxLst ;
      private long wcpOAV8ProductoCodigo ;
      private long Z1ProductoCodigo ;
      private long A1ProductoCodigo ;
      private long AV8ProductoCodigo ;
      private decimal Z3ProductoPrecio ;
      private decimal A3ProductoPrecio ;
      private string sPrefix ;
      private string wcpOGx_mode ;
      private string Z2productoNombre ;
      private string Z28ProductoCodigoBarras ;
      private string gxfirstwebparm ;
      private string gxfirstwebparm_bkp ;
      private string A28ProductoCodigoBarras ;
      private string Gx_mode ;
      private string GXKey ;
      private string PreviousTooltip ;
      private string PreviousCaption ;
      private string GX_FocusControl ;
      private string edtproductoNombre_Internalname ;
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
      private string edtProductoCodigo_Internalname ;
      private string edtProductoCodigo_Jsonclick ;
      private string A2productoNombre ;
      private string edtproductoNombre_Jsonclick ;
      private string edtProductoCodigoBarras_Internalname ;
      private string edtProductoCodigoBarras_Jsonclick ;
      private string edtProductoPrecio_Internalname ;
      private string edtProductoPrecio_Jsonclick ;
      private string edtProductoCantidad_Internalname ;
      private string edtProductoCantidad_Jsonclick ;
      private string edtCategoriaProductoCodigo_Internalname ;
      private string edtCategoriaProductoCodigo_Jsonclick ;
      private string imgprompt_5_gximage ;
      private string sImgUrl ;
      private string imgprompt_5_Internalname ;
      private string imgprompt_5_Link ;
      private string edtCategoriaProductoNombre_Internalname ;
      private string A6CategoriaProductoNombre ;
      private string edtCategoriaProductoNombre_Jsonclick ;
      private string imgProductoImagen_Internalname ;
      private string edtProveedoresCodigo_Internalname ;
      private string edtProveedoresCodigo_Jsonclick ;
      private string imgprompt_23_gximage ;
      private string imgprompt_23_Internalname ;
      private string imgprompt_23_Link ;
      private string edtProveedoresNombre_Internalname ;
      private string A24ProveedoresNombre ;
      private string edtProveedoresNombre_Jsonclick ;
      private string bttBtn_enter_Internalname ;
      private string bttBtn_enter_Caption ;
      private string bttBtn_enter_Jsonclick ;
      private string bttBtn_enter_Tooltiptext ;
      private string bttBtn_cancel_Internalname ;
      private string bttBtn_cancel_Jsonclick ;
      private string bttBtn_delete_Internalname ;
      private string bttBtn_delete_Jsonclick ;
      private string AV15Pgmname ;
      private string hsh ;
      private string sMode1 ;
      private string sEvt ;
      private string EvtGridId ;
      private string EvtRowId ;
      private string sEvtType ;
      private string endTrnMsgTxt ;
      private string endTrnMsgCod ;
      private string Z6CategoriaProductoNombre ;
      private string Z24ProveedoresNombre ;
      private string sDynURL ;
      private string FormProcess ;
      private string bodyStyle ;
      private string GXCCtlgxBlob ;
      private bool entryPointCalled ;
      private bool toggleJsOutput ;
      private bool wbErr ;
      private bool A34ProductoImagen_IsBlob ;
      private bool returnInSub ;
      private bool Gx_longc ;
      private string A40000ProductoImagen_GXI ;
      private string Z40000ProductoImagen_GXI ;
      private string A34ProductoImagen ;
      private string Z34ProductoImagen ;
      private IGxSession AV11WebSession ;
      private GXProperties forbiddenHiddens ;
      private GXWebForm Form ;
      private IGxDataStore dsDefault ;
      private GeneXus.Programs.general.ui.SdtTransactionContext AV10TrnContext ;
      private GeneXus.Programs.general.ui.SdtTransactionContext_Attribute AV14TrnContextAtt ;
      private IDataStoreProvider pr_default ;
      private string[] T00015_A24ProveedoresNombre ;
      private string[] T00014_A6CategoriaProductoNombre ;
      private long[] T00016_A1ProductoCodigo ;
      private string[] T00016_A2productoNombre ;
      private string[] T00016_A28ProductoCodigoBarras ;
      private decimal[] T00016_A3ProductoPrecio ;
      private short[] T00016_A4ProductoCantidad ;
      private string[] T00016_A6CategoriaProductoNombre ;
      private string[] T00016_A40000ProductoImagen_GXI ;
      private string[] T00016_A24ProveedoresNombre ;
      private short[] T00016_A5CategoriaProductoCodigo ;
      private int[] T00016_A23ProveedoresCodigo ;
      private string[] T00016_A34ProductoImagen ;
      private string[] T00017_A6CategoriaProductoNombre ;
      private string[] T00018_A24ProveedoresNombre ;
      private long[] T00019_A1ProductoCodigo ;
      private long[] T00013_A1ProductoCodigo ;
      private string[] T00013_A2productoNombre ;
      private string[] T00013_A28ProductoCodigoBarras ;
      private decimal[] T00013_A3ProductoPrecio ;
      private short[] T00013_A4ProductoCantidad ;
      private string[] T00013_A40000ProductoImagen_GXI ;
      private short[] T00013_A5CategoriaProductoCodigo ;
      private int[] T00013_A23ProveedoresCodigo ;
      private string[] T00013_A34ProductoImagen ;
      private long[] T000110_A1ProductoCodigo ;
      private long[] T000111_A1ProductoCodigo ;
      private long[] T00012_A1ProductoCodigo ;
      private string[] T00012_A2productoNombre ;
      private string[] T00012_A28ProductoCodigoBarras ;
      private decimal[] T00012_A3ProductoPrecio ;
      private short[] T00012_A4ProductoCantidad ;
      private string[] T00012_A40000ProductoImagen_GXI ;
      private short[] T00012_A5CategoriaProductoCodigo ;
      private int[] T00012_A23ProveedoresCodigo ;
      private string[] T00012_A34ProductoImagen ;
      private long[] T000112_A1ProductoCodigo ;
      private string[] T000116_A6CategoriaProductoNombre ;
      private string[] T000117_A24ProveedoresNombre ;
      private int[] T000118_A32DetalleFacturaCodigo ;
      private long[] T000119_A1ProductoCodigo ;
   }

   public class producto__default : DataStoreHelperBase, IDataStoreHelper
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
         ,new UpdateCursor(def[13])
         ,new ForEachCursor(def[14])
         ,new ForEachCursor(def[15])
         ,new ForEachCursor(def[16])
         ,new ForEachCursor(def[17])
       };
    }

    private static CursorDef[] def;
    private void cursorDefinitions( )
    {
       if ( def == null )
       {
          Object[] prmT00012;
          prmT00012 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmT00013;
          prmT00013 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmT00014;
          prmT00014 = new Object[] {
          new ParDef("@CategoriaProductoCodigo",GXType.Int16,4,0)
          };
          Object[] prmT00015;
          prmT00015 = new Object[] {
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          Object[] prmT00016;
          prmT00016 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmT00017;
          prmT00017 = new Object[] {
          new ParDef("@CategoriaProductoCodigo",GXType.Int16,4,0)
          };
          Object[] prmT00018;
          prmT00018 = new Object[] {
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          Object[] prmT00019;
          prmT00019 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmT000110;
          prmT000110 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmT000111;
          prmT000111 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmT000112;
          prmT000112 = new Object[] {
          new ParDef("@productoNombre",GXType.NChar,50,0) ,
          new ParDef("@ProductoCodigoBarras",GXType.NChar,30,0) ,
          new ParDef("@ProductoPrecio",GXType.Decimal,9,2) ,
          new ParDef("@ProductoCantidad",GXType.Int16,4,0) ,
          new ParDef("@ProductoImagen",GXType.Blob,1024,0){InDB=false} ,
          new ParDef("@ProductoImagen_GXI",GXType.VarChar,2048,0){AddAtt=true, ImgIdx=4, Tbl="Producto", Fld="ProductoImagen"} ,
          new ParDef("@CategoriaProductoCodigo",GXType.Int16,4,0) ,
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          Object[] prmT000113;
          prmT000113 = new Object[] {
          new ParDef("@productoNombre",GXType.NChar,50,0) ,
          new ParDef("@ProductoCodigoBarras",GXType.NChar,30,0) ,
          new ParDef("@ProductoPrecio",GXType.Decimal,9,2) ,
          new ParDef("@ProductoCantidad",GXType.Int16,4,0) ,
          new ParDef("@CategoriaProductoCodigo",GXType.Int16,4,0) ,
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0) ,
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmT000114;
          prmT000114 = new Object[] {
          new ParDef("@ProductoImagen",GXType.Blob,1024,0){InDB=false} ,
          new ParDef("@ProductoImagen_GXI",GXType.VarChar,2048,0){AddAtt=true, ImgIdx=0, Tbl="Producto", Fld="ProductoImagen"} ,
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmT000115;
          prmT000115 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmT000116;
          prmT000116 = new Object[] {
          new ParDef("@CategoriaProductoCodigo",GXType.Int16,4,0)
          };
          Object[] prmT000117;
          prmT000117 = new Object[] {
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          Object[] prmT000118;
          prmT000118 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          Object[] prmT000119;
          prmT000119 = new Object[] {
          };
          def= new CursorDef[] {
              new CursorDef("T00012", "SELECT [ProductoCodigo], [productoNombre], [ProductoCodigoBarras], [ProductoPrecio], [ProductoCantidad], [ProductoImagen_GXI], [CategoriaProductoCodigo], [ProveedoresCodigo], [ProductoImagen] FROM [Producto] WITH (UPDLOCK) WHERE [ProductoCodigo] = @ProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00012,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00013", "SELECT [ProductoCodigo], [productoNombre], [ProductoCodigoBarras], [ProductoPrecio], [ProductoCantidad], [ProductoImagen_GXI], [CategoriaProductoCodigo], [ProveedoresCodigo], [ProductoImagen] FROM [Producto] WHERE [ProductoCodigo] = @ProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00013,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00014", "SELECT [CategoriaProductoNombre] FROM [CategoriaProducto] WHERE [CategoriaProductoCodigo] = @CategoriaProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00014,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00015", "SELECT [ProveedoresNombre] FROM [Proveedores] WHERE [ProveedoresCodigo] = @ProveedoresCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00015,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00016", "SELECT TM1.[ProductoCodigo], TM1.[productoNombre], TM1.[ProductoCodigoBarras], TM1.[ProductoPrecio], TM1.[ProductoCantidad], T2.[CategoriaProductoNombre], TM1.[ProductoImagen_GXI], T3.[ProveedoresNombre], TM1.[CategoriaProductoCodigo], TM1.[ProveedoresCodigo], TM1.[ProductoImagen] FROM (([Producto] TM1 INNER JOIN [CategoriaProducto] T2 ON T2.[CategoriaProductoCodigo] = TM1.[CategoriaProductoCodigo]) INNER JOIN [Proveedores] T3 ON T3.[ProveedoresCodigo] = TM1.[ProveedoresCodigo]) WHERE TM1.[ProductoCodigo] = @ProductoCodigo ORDER BY TM1.[ProductoCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmT00016,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00017", "SELECT [CategoriaProductoNombre] FROM [CategoriaProducto] WHERE [CategoriaProductoCodigo] = @CategoriaProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00017,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00018", "SELECT [ProveedoresNombre] FROM [Proveedores] WHERE [ProveedoresCodigo] = @ProveedoresCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00018,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00019", "SELECT [ProductoCodigo] FROM [Producto] WHERE [ProductoCodigo] = @ProductoCodigo  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmT00019,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T000110", "SELECT TOP 1 [ProductoCodigo] FROM [Producto] WHERE ( [ProductoCodigo] > @ProductoCodigo) ORDER BY [ProductoCodigo]  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmT000110,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("T000111", "SELECT TOP 1 [ProductoCodigo] FROM [Producto] WHERE ( [ProductoCodigo] < @ProductoCodigo) ORDER BY [ProductoCodigo] DESC  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmT000111,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("T000112", "INSERT INTO [Producto]([productoNombre], [ProductoCodigoBarras], [ProductoPrecio], [ProductoCantidad], [ProductoImagen], [ProductoImagen_GXI], [CategoriaProductoCodigo], [ProveedoresCodigo]) VALUES(@productoNombre, @ProductoCodigoBarras, @ProductoPrecio, @ProductoCantidad, @ProductoImagen, @ProductoImagen_GXI, @CategoriaProductoCodigo, @ProveedoresCodigo); SELECT SCOPE_IDENTITY()",true, GxErrorMask.GX_NOMASK, false, this,prmT000112,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("T000113", "UPDATE [Producto] SET [productoNombre]=@productoNombre, [ProductoCodigoBarras]=@ProductoCodigoBarras, [ProductoPrecio]=@ProductoPrecio, [ProductoCantidad]=@ProductoCantidad, [CategoriaProductoCodigo]=@CategoriaProductoCodigo, [ProveedoresCodigo]=@ProveedoresCodigo  WHERE [ProductoCodigo] = @ProductoCodigo", GxErrorMask.GX_NOMASK,prmT000113)
             ,new CursorDef("T000114", "UPDATE [Producto] SET [ProductoImagen]=@ProductoImagen, [ProductoImagen_GXI]=@ProductoImagen_GXI  WHERE [ProductoCodigo] = @ProductoCodigo", GxErrorMask.GX_NOMASK,prmT000114)
             ,new CursorDef("T000115", "DELETE FROM [Producto]  WHERE [ProductoCodigo] = @ProductoCodigo", GxErrorMask.GX_NOMASK,prmT000115)
             ,new CursorDef("T000116", "SELECT [CategoriaProductoNombre] FROM [CategoriaProducto] WHERE [CategoriaProductoCodigo] = @CategoriaProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT000116,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T000117", "SELECT [ProveedoresNombre] FROM [Proveedores] WHERE [ProveedoresCodigo] = @ProveedoresCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT000117,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T000118", "SELECT TOP 1 [DetalleFacturaCodigo] FROM [DetalleFactura] WHERE [ProductoCodigo] = @ProductoCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT000118,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("T000119", "SELECT [ProductoCodigo] FROM [Producto] ORDER BY [ProductoCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmT000119,100, GxCacheFrequency.OFF ,true,false )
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
                ((string[]) buf[0])[0] = rslt.getString(1, 50);
                return;
             case 6 :
                ((string[]) buf[0])[0] = rslt.getString(1, 30);
                return;
             case 7 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
             case 8 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
             case 9 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
             case 10 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
             case 14 :
                ((string[]) buf[0])[0] = rslt.getString(1, 50);
                return;
             case 15 :
                ((string[]) buf[0])[0] = rslt.getString(1, 30);
                return;
             case 16 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 17 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
       }
    }

 }

}
