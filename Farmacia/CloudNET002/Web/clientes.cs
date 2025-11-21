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
   public class clientes : GXDataArea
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
               AV7ClientesDocumento = (int)(Math.Round(NumberUtil.Val( GetPar( "ClientesDocumento"), "."), 18, MidpointRounding.ToEven));
               AssignAttri("", false, "AV7ClientesDocumento", StringUtil.LTrimStr( (decimal)(AV7ClientesDocumento), 8, 0));
               GxWebStd.gx_hidden_field( context, "gxhash_vCLIENTESDOCUMENTO", GetSecureSignedToken( "", context.localUtil.Format( (decimal)(AV7ClientesDocumento), "ZZZZZZZ9"), context));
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
         Form.Meta.addItem("description", "Clientes", 0) ;
         context.wjLoc = "";
         context.nUserReturn = 0;
         context.wbHandled = 0;
         if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
         {
         }
         if ( ! context.isAjaxRequest( ) )
         {
            GX_FocusControl = edtClientesDocumento_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         wbErr = false;
         context.SetDefaultTheme("Farmacia", true);
         if ( ! context.IsLocalStorageSupported( ) )
         {
            context.PushCurrentUrl();
         }
      }

      public clientes( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("Farmacia", true);
      }

      public clientes( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( string aP0_Gx_mode ,
                           int aP1_ClientesDocumento )
      {
         this.Gx_mode = aP0_Gx_mode;
         this.AV7ClientesDocumento = aP1_ClientesDocumento;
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
         GxWebStd.gx_label_ctrl( context, lblTitle_Internalname, "Clientes", "", "", lblTitle_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "heading-01", 0, "", 1, 1, 0, 0, "HLP_Clientes.htm");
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
         GxWebStd.gx_button_ctrl( context, bttBtn_first_Internalname, "", "", bttBtn_first_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_first_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"EFIRST."+"'", TempTags, "", context.GetButtonType( ), "HLP_Clientes.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 23,'',false,'',0)\"";
         ClassString = "Button button-auxiliary ico__arrow-prev";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_previous_Internalname, "", "", bttBtn_previous_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_previous_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"EPREVIOUS."+"'", TempTags, "", context.GetButtonType( ), "HLP_Clientes.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 25,'',false,'',0)\"";
         ClassString = "Button button-auxiliary ico__arrow-next";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_next_Internalname, "", "", bttBtn_next_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_next_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"ENEXT."+"'", TempTags, "", context.GetButtonType( ), "HLP_Clientes.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 27,'',false,'',0)\"";
         ClassString = "Button button-auxiliary ico__arrow-last";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_last_Internalname, "", "", bttBtn_last_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_last_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"ELAST."+"'", TempTags, "", context.GetButtonType( ), "HLP_Clientes.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 29,'',false,'',0)\"";
         ClassString = "Button button-secondary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_select_Internalname, "", "Select", bttBtn_select_Jsonclick, 5, "Select", "", StyleString, ClassString, bttBtn_select_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"ESELECT."+"'", TempTags, "", 2, "HLP_Clientes.htm");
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
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtClientesDocumento_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtClientesDocumento_Internalname, "Documento", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 34,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtClientesDocumento_Internalname, StringUtil.LTrim( StringUtil.NToC( (decimal)(A18ClientesDocumento), 8, 0, ".", "")), StringUtil.LTrim( context.localUtil.Format( (decimal)(A18ClientesDocumento), "ZZZZZZZ9")), " dir=\"ltr\" inputmode=\"numeric\" pattern=\"[0-9]*\""+TempTags+" onchange=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onblur(this,34);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtClientesDocumento_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtClientesDocumento_Enabled, 1, "text", "1", 8, "chr", 1, "row", 8, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_Clientes.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtClientesNombres_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtClientesNombres_Internalname, "Nombres", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 39,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtClientesNombres_Internalname, StringUtil.RTrim( A19ClientesNombres), StringUtil.RTrim( context.localUtil.Format( A19ClientesNombres, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,39);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtClientesNombres_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtClientesNombres_Enabled, 0, "text", "", 30, "chr", 1, "row", 30, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Clientes.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtClientesApellidos_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtClientesApellidos_Internalname, "Apellidos", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 44,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtClientesApellidos_Internalname, StringUtil.RTrim( A20ClientesApellidos), StringUtil.RTrim( context.localUtil.Format( A20ClientesApellidos, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,44);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtClientesApellidos_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtClientesApellidos_Enabled, 0, "text", "", 30, "chr", 1, "row", 30, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Clientes.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtClientesCorreo_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtClientesCorreo_Internalname, "Correo", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 49,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtClientesCorreo_Internalname, StringUtil.RTrim( A21ClientesCorreo), StringUtil.RTrim( context.localUtil.Format( A21ClientesCorreo, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,49);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtClientesCorreo_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtClientesCorreo_Enabled, 0, "text", "", 30, "chr", 1, "row", 30, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Clientes.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtClientesTelefono_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtClientesTelefono_Internalname, "Telefono", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 54,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtClientesTelefono_Internalname, StringUtil.RTrim( A22ClientesTelefono), StringUtil.RTrim( context.localUtil.Format( A22ClientesTelefono, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,54);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtClientesTelefono_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtClientesTelefono_Enabled, 0, "text", "", 30, "chr", 1, "row", 30, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Clientes.htm");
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
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 59,'',false,'',0)\"";
         ClassString = "Button button-primary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_enter_Internalname, "", bttBtn_enter_Caption, bttBtn_enter_Jsonclick, 5, bttBtn_enter_Tooltiptext, "", StyleString, ClassString, bttBtn_enter_Visible, bttBtn_enter_Enabled, "standard", "'"+""+"'"+",false,"+"'"+"EENTER."+"'", TempTags, "", context.GetButtonType( ), "HLP_Clientes.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 61,'',false,'',0)\"";
         ClassString = "Button button-tertiary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_cancel_Internalname, "", "Cancel", bttBtn_cancel_Jsonclick, 1, "Cancel", "", StyleString, ClassString, bttBtn_cancel_Visible, 1, "standard", "'"+""+"'"+",false,"+"'"+"ECANCEL."+"'", TempTags, "", context.GetButtonType( ), "HLP_Clientes.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 63,'',false,'',0)\"";
         ClassString = "Button button-tertiary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_delete_Internalname, "", "Delete", bttBtn_delete_Jsonclick, 5, "Delete", "", StyleString, ClassString, bttBtn_delete_Visible, bttBtn_delete_Enabled, "standard", "'"+""+"'"+",false,"+"'"+"EDELETE."+"'", TempTags, "", context.GetButtonType( ), "HLP_Clientes.htm");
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
         E11032 ();
         context.wbGlbDoneStart = 1;
         assign_properties_default( ) ;
         if ( AnyError == 0 )
         {
            if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
            {
               /* Read saved SDTs. */
               /* Read saved values. */
               Z18ClientesDocumento = (int)(Math.Round(context.localUtil.CToN( cgiGet( "Z18ClientesDocumento"), ".", ","), 18, MidpointRounding.ToEven));
               Z19ClientesNombres = cgiGet( "Z19ClientesNombres");
               Z20ClientesApellidos = cgiGet( "Z20ClientesApellidos");
               Z21ClientesCorreo = cgiGet( "Z21ClientesCorreo");
               Z22ClientesTelefono = cgiGet( "Z22ClientesTelefono");
               IsConfirmed = (short)(Math.Round(context.localUtil.CToN( cgiGet( "IsConfirmed"), ".", ","), 18, MidpointRounding.ToEven));
               IsModified = (short)(Math.Round(context.localUtil.CToN( cgiGet( "IsModified"), ".", ","), 18, MidpointRounding.ToEven));
               Gx_mode = cgiGet( "Mode");
               AV7ClientesDocumento = (int)(Math.Round(context.localUtil.CToN( cgiGet( "vCLIENTESDOCUMENTO"), ".", ","), 18, MidpointRounding.ToEven));
               AV11Pgmname = cgiGet( "vPGMNAME");
               /* Read variables values. */
               if ( ( ( context.localUtil.CToN( cgiGet( edtClientesDocumento_Internalname), ".", ",") < Convert.ToDecimal( 0 )) ) || ( ( context.localUtil.CToN( cgiGet( edtClientesDocumento_Internalname), ".", ",") > Convert.ToDecimal( 99999999 )) ) )
               {
                  GX_msglist.addItem(context.GetMessage( "GXM_badnum", ""), 1, "CLIENTESDOCUMENTO");
                  AnyError = 1;
                  GX_FocusControl = edtClientesDocumento_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  wbErr = true;
                  A18ClientesDocumento = 0;
                  AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
               }
               else
               {
                  A18ClientesDocumento = (int)(Math.Round(context.localUtil.CToN( cgiGet( edtClientesDocumento_Internalname), ".", ","), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
               }
               A19ClientesNombres = cgiGet( edtClientesNombres_Internalname);
               AssignAttri("", false, "A19ClientesNombres", A19ClientesNombres);
               A20ClientesApellidos = cgiGet( edtClientesApellidos_Internalname);
               AssignAttri("", false, "A20ClientesApellidos", A20ClientesApellidos);
               A21ClientesCorreo = cgiGet( edtClientesCorreo_Internalname);
               AssignAttri("", false, "A21ClientesCorreo", A21ClientesCorreo);
               A22ClientesTelefono = cgiGet( edtClientesTelefono_Internalname);
               AssignAttri("", false, "A22ClientesTelefono", A22ClientesTelefono);
               /* Read subfile selected row values. */
               /* Read hidden variables. */
               GXKey = Decrypt64( context.GetCookie( "GX_SESSION_ID"), Crypto.GetServerKey( ));
               forbiddenHiddens = new GXProperties();
               forbiddenHiddens.Add("hshsalt", "hsh"+"Clientes");
               forbiddenHiddens.Add("Gx_mode", StringUtil.RTrim( context.localUtil.Format( Gx_mode, "@!")));
               hsh = cgiGet( "hsh");
               if ( ( ! ( ( A18ClientesDocumento != Z18ClientesDocumento ) ) || ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) ) && ! GXUtil.CheckEncryptedHash( forbiddenHiddens.ToString(), hsh, GXKey) )
               {
                  GXUtil.WriteLogError("clientes:[ SecurityCheckFailed (403 Forbidden) value for]"+forbiddenHiddens.ToJSonString());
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
                  A18ClientesDocumento = (int)(Math.Round(NumberUtil.Val( GetPar( "ClientesDocumento"), "."), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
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
                     sMode6 = Gx_mode;
                     Gx_mode = "UPD";
                     AssignAttri("", false, "Gx_mode", Gx_mode);
                     Gx_mode = sMode6;
                     AssignAttri("", false, "Gx_mode", Gx_mode);
                  }
                  standaloneModal( ) ;
                  if ( ! IsIns( ) )
                  {
                     getByPrimaryKey( ) ;
                     if ( RcdFound6 == 1 )
                     {
                        if ( IsDlt( ) )
                        {
                           /* Confirm record */
                           CONFIRM_030( ) ;
                           if ( AnyError == 0 )
                           {
                              GX_FocusControl = bttBtn_enter_Internalname;
                              AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                           }
                        }
                     }
                     else
                     {
                        GX_msglist.addItem(context.GetMessage( "GXM_noinsert", ""), 1, "CLIENTESDOCUMENTO");
                        AnyError = 1;
                        GX_FocusControl = edtClientesDocumento_Internalname;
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
                           E11032 ();
                        }
                        else if ( StringUtil.StrCmp(sEvt, "AFTER TRN") == 0 )
                        {
                           context.wbHandled = 1;
                           dynload_actions( ) ;
                           /* Execute user event: After Trn */
                           E12032 ();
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
            E12032 ();
            trnEnded = 0;
            standaloneNotModal( ) ;
            standaloneModal( ) ;
            if ( IsIns( )  )
            {
               /* Clear variables for new insertion. */
               InitAll036( ) ;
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
            DisableAttributes036( ) ;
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
               CloseExtendedTableCursors036( ) ;
            }
         }
         if ( AnyError == 0 )
         {
            IsConfirmed = 1;
            AssignAttri("", false, "IsConfirmed", StringUtil.LTrimStr( (decimal)(IsConfirmed), 4, 0));
         }
      }

      protected void ResetCaption030( )
      {
      }

      protected void E11032( )
      {
         /* Start Routine */
         returnInSub = false;
         if ( ! new GeneXus.Programs.general.security.isauthorized(context).executeUdp(  AV11Pgmname) )
         {
            CallWebObject(formatLink("general.security.notauthorized.aspx", new object[] {UrlEncode(StringUtil.RTrim(AV11Pgmname))}, new string[] {"GxObject"}) );
            context.wjLocDisableFrm = 1;
         }
         AV9TrnContext.FromXml(AV10WebSession.Get("TrnContext"), null, "", "");
         if ( StringUtil.StrCmp(Gx_mode, "DLT") == 0 )
         {
            bttBtn_enter_Caption = "Delete";
            AssignProp("", false, bttBtn_enter_Internalname, "Caption", bttBtn_enter_Caption, true);
            bttBtn_enter_Tooltiptext = "Delete";
            AssignProp("", false, bttBtn_enter_Internalname, "Tooltiptext", bttBtn_enter_Tooltiptext, true);
         }
      }

      protected void E12032( )
      {
         /* After Trn Routine */
         returnInSub = false;
         if ( ( StringUtil.StrCmp(Gx_mode, "DLT") == 0 ) && ! AV9TrnContext.gxTpr_Callerondelete )
         {
            CallWebObject(formatLink("wwclientes.aspx") );
            context.wjLocDisableFrm = 1;
         }
         context.setWebReturnParms(new Object[] {});
         context.setWebReturnParmsMetadata(new Object[] {});
         context.wjLocDisableFrm = 1;
         context.nUserReturn = 1;
         returnInSub = true;
         if (true) return;
      }

      protected void ZM036( short GX_JID )
      {
         if ( ( GX_JID == 6 ) || ( GX_JID == 0 ) )
         {
            if ( ! IsIns( ) )
            {
               Z19ClientesNombres = T00033_A19ClientesNombres[0];
               Z20ClientesApellidos = T00033_A20ClientesApellidos[0];
               Z21ClientesCorreo = T00033_A21ClientesCorreo[0];
               Z22ClientesTelefono = T00033_A22ClientesTelefono[0];
            }
            else
            {
               Z19ClientesNombres = A19ClientesNombres;
               Z20ClientesApellidos = A20ClientesApellidos;
               Z21ClientesCorreo = A21ClientesCorreo;
               Z22ClientesTelefono = A22ClientesTelefono;
            }
         }
         if ( GX_JID == -6 )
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
         bttBtn_delete_Enabled = 0;
         AssignProp("", false, bttBtn_delete_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(bttBtn_delete_Enabled), 5, 0), true);
         if ( ! (0==AV7ClientesDocumento) )
         {
            A18ClientesDocumento = AV7ClientesDocumento;
            AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
         }
         if ( ! (0==AV7ClientesDocumento) )
         {
            edtClientesDocumento_Enabled = 0;
            AssignProp("", false, edtClientesDocumento_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtClientesDocumento_Enabled), 5, 0), true);
         }
         else
         {
            edtClientesDocumento_Enabled = 1;
            AssignProp("", false, edtClientesDocumento_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtClientesDocumento_Enabled), 5, 0), true);
         }
         if ( ! (0==AV7ClientesDocumento) )
         {
            edtClientesDocumento_Enabled = 0;
            AssignProp("", false, edtClientesDocumento_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtClientesDocumento_Enabled), 5, 0), true);
         }
      }

      protected void standaloneModal( )
      {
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
            AV11Pgmname = "Clientes";
            AssignAttri("", false, "AV11Pgmname", AV11Pgmname);
         }
      }

      protected void Load036( )
      {
         /* Using cursor T00034 */
         pr_default.execute(2, new Object[] {A18ClientesDocumento});
         if ( (pr_default.getStatus(2) != 101) )
         {
            RcdFound6 = 1;
            A19ClientesNombres = T00034_A19ClientesNombres[0];
            AssignAttri("", false, "A19ClientesNombres", A19ClientesNombres);
            A20ClientesApellidos = T00034_A20ClientesApellidos[0];
            AssignAttri("", false, "A20ClientesApellidos", A20ClientesApellidos);
            A21ClientesCorreo = T00034_A21ClientesCorreo[0];
            AssignAttri("", false, "A21ClientesCorreo", A21ClientesCorreo);
            A22ClientesTelefono = T00034_A22ClientesTelefono[0];
            AssignAttri("", false, "A22ClientesTelefono", A22ClientesTelefono);
            ZM036( -6) ;
         }
         pr_default.close(2);
         OnLoadActions036( ) ;
      }

      protected void OnLoadActions036( )
      {
         AV11Pgmname = "Clientes";
         AssignAttri("", false, "AV11Pgmname", AV11Pgmname);
      }

      protected void CheckExtendedTable036( )
      {
         Gx_BScreen = 1;
         standaloneModal( ) ;
         AV11Pgmname = "Clientes";
         AssignAttri("", false, "AV11Pgmname", AV11Pgmname);
         if ( (0==A18ClientesDocumento) )
         {
            GX_msglist.addItem("El documento no puede estar vacio", 1, "CLIENTESDOCUMENTO");
            AnyError = 1;
            GX_FocusControl = edtClientesDocumento_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         if ( String.IsNullOrEmpty(StringUtil.RTrim( A19ClientesNombres)) )
         {
            GX_msglist.addItem("El nombre no puede estar vacio", 1, "CLIENTESNOMBRES");
            AnyError = 1;
            GX_FocusControl = edtClientesNombres_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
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
         /* Using cursor T00035 */
         pr_default.execute(3, new Object[] {A18ClientesDocumento});
         if ( (pr_default.getStatus(3) != 101) )
         {
            RcdFound6 = 1;
         }
         else
         {
            RcdFound6 = 0;
         }
         pr_default.close(3);
      }

      protected void getByPrimaryKey( )
      {
         /* Using cursor T00033 */
         pr_default.execute(1, new Object[] {A18ClientesDocumento});
         if ( (pr_default.getStatus(1) != 101) )
         {
            ZM036( 6) ;
            RcdFound6 = 1;
            A18ClientesDocumento = T00033_A18ClientesDocumento[0];
            AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
            A19ClientesNombres = T00033_A19ClientesNombres[0];
            AssignAttri("", false, "A19ClientesNombres", A19ClientesNombres);
            A20ClientesApellidos = T00033_A20ClientesApellidos[0];
            AssignAttri("", false, "A20ClientesApellidos", A20ClientesApellidos);
            A21ClientesCorreo = T00033_A21ClientesCorreo[0];
            AssignAttri("", false, "A21ClientesCorreo", A21ClientesCorreo);
            A22ClientesTelefono = T00033_A22ClientesTelefono[0];
            AssignAttri("", false, "A22ClientesTelefono", A22ClientesTelefono);
            Z18ClientesDocumento = A18ClientesDocumento;
            sMode6 = Gx_mode;
            Gx_mode = "DSP";
            AssignAttri("", false, "Gx_mode", Gx_mode);
            Load036( ) ;
            if ( AnyError == 1 )
            {
               RcdFound6 = 0;
               InitializeNonKey036( ) ;
            }
            Gx_mode = sMode6;
            AssignAttri("", false, "Gx_mode", Gx_mode);
         }
         else
         {
            RcdFound6 = 0;
            InitializeNonKey036( ) ;
            sMode6 = Gx_mode;
            Gx_mode = "DSP";
            AssignAttri("", false, "Gx_mode", Gx_mode);
            standaloneModal( ) ;
            Gx_mode = sMode6;
            AssignAttri("", false, "Gx_mode", Gx_mode);
         }
         pr_default.close(1);
      }

      protected void getEqualNoModal( )
      {
         GetKey036( ) ;
         if ( RcdFound6 == 0 )
         {
         }
         else
         {
         }
         getByPrimaryKey( ) ;
      }

      protected void move_next( )
      {
         RcdFound6 = 0;
         /* Using cursor T00036 */
         pr_default.execute(4, new Object[] {A18ClientesDocumento});
         if ( (pr_default.getStatus(4) != 101) )
         {
            while ( (pr_default.getStatus(4) != 101) && ( ( T00036_A18ClientesDocumento[0] < A18ClientesDocumento ) ) )
            {
               pr_default.readNext(4);
            }
            if ( (pr_default.getStatus(4) != 101) && ( ( T00036_A18ClientesDocumento[0] > A18ClientesDocumento ) ) )
            {
               A18ClientesDocumento = T00036_A18ClientesDocumento[0];
               AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
               RcdFound6 = 1;
            }
         }
         pr_default.close(4);
      }

      protected void move_previous( )
      {
         RcdFound6 = 0;
         /* Using cursor T00037 */
         pr_default.execute(5, new Object[] {A18ClientesDocumento});
         if ( (pr_default.getStatus(5) != 101) )
         {
            while ( (pr_default.getStatus(5) != 101) && ( ( T00037_A18ClientesDocumento[0] > A18ClientesDocumento ) ) )
            {
               pr_default.readNext(5);
            }
            if ( (pr_default.getStatus(5) != 101) && ( ( T00037_A18ClientesDocumento[0] < A18ClientesDocumento ) ) )
            {
               A18ClientesDocumento = T00037_A18ClientesDocumento[0];
               AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
               RcdFound6 = 1;
            }
         }
         pr_default.close(5);
      }

      protected void btn_enter( )
      {
         nKeyPressed = 1;
         GetKey036( ) ;
         if ( IsIns( ) )
         {
            /* Insert record */
            GX_FocusControl = edtClientesDocumento_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
            Insert036( ) ;
            if ( AnyError == 1 )
            {
               GX_FocusControl = "";
               AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
            }
         }
         else
         {
            if ( RcdFound6 == 1 )
            {
               if ( A18ClientesDocumento != Z18ClientesDocumento )
               {
                  A18ClientesDocumento = Z18ClientesDocumento;
                  AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
                  GX_msglist.addItem(context.GetMessage( "GXM_getbeforeupd", ""), "CandidateKeyNotFound", 1, "CLIENTESDOCUMENTO");
                  AnyError = 1;
                  GX_FocusControl = edtClientesDocumento_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
               }
               else if ( IsDlt( ) )
               {
                  delete( ) ;
                  AfterTrn( ) ;
                  GX_FocusControl = edtClientesDocumento_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
               }
               else
               {
                  /* Update record */
                  Update036( ) ;
                  GX_FocusControl = edtClientesDocumento_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
               }
            }
            else
            {
               if ( A18ClientesDocumento != Z18ClientesDocumento )
               {
                  /* Insert record */
                  GX_FocusControl = edtClientesDocumento_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  Insert036( ) ;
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
                     GX_msglist.addItem(context.GetMessage( "GXM_recdeleted", ""), 1, "CLIENTESDOCUMENTO");
                     AnyError = 1;
                     GX_FocusControl = edtClientesDocumento_Internalname;
                     AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  }
                  else
                  {
                     /* Insert record */
                     GX_FocusControl = edtClientesDocumento_Internalname;
                     AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                     Insert036( ) ;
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
         if ( A18ClientesDocumento != Z18ClientesDocumento )
         {
            A18ClientesDocumento = Z18ClientesDocumento;
            AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
            GX_msglist.addItem(context.GetMessage( "GXM_getbeforedlt", ""), 1, "CLIENTESDOCUMENTO");
            AnyError = 1;
            GX_FocusControl = edtClientesDocumento_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         else
         {
            delete( ) ;
            AfterTrn( ) ;
            GX_FocusControl = edtClientesDocumento_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         if ( AnyError != 0 )
         {
         }
      }

      protected void CheckOptimisticConcurrency036( )
      {
         if ( ! IsIns( ) )
         {
            /* Using cursor T00032 */
            pr_default.execute(0, new Object[] {A18ClientesDocumento});
            if ( (pr_default.getStatus(0) == 103) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"Clientes"}), "RecordIsLocked", 1, "");
               AnyError = 1;
               return  ;
            }
            if ( (pr_default.getStatus(0) == 101) || ( StringUtil.StrCmp(Z19ClientesNombres, T00032_A19ClientesNombres[0]) != 0 ) || ( StringUtil.StrCmp(Z20ClientesApellidos, T00032_A20ClientesApellidos[0]) != 0 ) || ( StringUtil.StrCmp(Z21ClientesCorreo, T00032_A21ClientesCorreo[0]) != 0 ) || ( StringUtil.StrCmp(Z22ClientesTelefono, T00032_A22ClientesTelefono[0]) != 0 ) )
            {
               if ( StringUtil.StrCmp(Z19ClientesNombres, T00032_A19ClientesNombres[0]) != 0 )
               {
                  GXUtil.WriteLog("clientes:[seudo value changed for attri]"+"ClientesNombres");
                  GXUtil.WriteLogRaw("Old: ",Z19ClientesNombres);
                  GXUtil.WriteLogRaw("Current: ",T00032_A19ClientesNombres[0]);
               }
               if ( StringUtil.StrCmp(Z20ClientesApellidos, T00032_A20ClientesApellidos[0]) != 0 )
               {
                  GXUtil.WriteLog("clientes:[seudo value changed for attri]"+"ClientesApellidos");
                  GXUtil.WriteLogRaw("Old: ",Z20ClientesApellidos);
                  GXUtil.WriteLogRaw("Current: ",T00032_A20ClientesApellidos[0]);
               }
               if ( StringUtil.StrCmp(Z21ClientesCorreo, T00032_A21ClientesCorreo[0]) != 0 )
               {
                  GXUtil.WriteLog("clientes:[seudo value changed for attri]"+"ClientesCorreo");
                  GXUtil.WriteLogRaw("Old: ",Z21ClientesCorreo);
                  GXUtil.WriteLogRaw("Current: ",T00032_A21ClientesCorreo[0]);
               }
               if ( StringUtil.StrCmp(Z22ClientesTelefono, T00032_A22ClientesTelefono[0]) != 0 )
               {
                  GXUtil.WriteLog("clientes:[seudo value changed for attri]"+"ClientesTelefono");
                  GXUtil.WriteLogRaw("Old: ",Z22ClientesTelefono);
                  GXUtil.WriteLogRaw("Current: ",T00032_A22ClientesTelefono[0]);
               }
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
                     /* Using cursor T00038 */
                     pr_default.execute(6, new Object[] {A18ClientesDocumento, A19ClientesNombres, A20ClientesApellidos, A21ClientesCorreo, A22ClientesTelefono});
                     pr_default.close(6);
                     pr_default.SmartCacheProvider.SetUpdated("Clientes");
                     if ( (pr_default.getStatus(6) == 1) )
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
                           ResetCaption030( ) ;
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
                     /* Using cursor T00039 */
                     pr_default.execute(7, new Object[] {A19ClientesNombres, A20ClientesApellidos, A21ClientesCorreo, A22ClientesTelefono, A18ClientesDocumento});
                     pr_default.close(7);
                     pr_default.SmartCacheProvider.SetUpdated("Clientes");
                     if ( (pr_default.getStatus(7) == 103) )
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
            EndLevel036( ) ;
         }
         CloseExtendedTableCursors036( ) ;
      }

      protected void DeferredUpdate036( )
      {
      }

      protected void delete( )
      {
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
                  /* Using cursor T000310 */
                  pr_default.execute(8, new Object[] {A18ClientesDocumento});
                  pr_default.close(8);
                  pr_default.SmartCacheProvider.SetUpdated("Clientes");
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
         sMode6 = Gx_mode;
         Gx_mode = "DLT";
         AssignAttri("", false, "Gx_mode", Gx_mode);
         EndLevel036( ) ;
         Gx_mode = sMode6;
         AssignAttri("", false, "Gx_mode", Gx_mode);
      }

      protected void OnDeleteControls036( )
      {
         standaloneModal( ) ;
         if ( AnyError == 0 )
         {
            /* Delete mode formulas */
            AV11Pgmname = "Clientes";
            AssignAttri("", false, "AV11Pgmname", AV11Pgmname);
         }
         if ( AnyError == 0 )
         {
            /* Using cursor T000311 */
            pr_default.execute(9, new Object[] {A18ClientesDocumento});
            if ( (pr_default.getStatus(9) != 101) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_del", new   object[]  {"Facturas"}), "CannotDeleteReferencedRecord", 1, "");
               AnyError = 1;
            }
            pr_default.close(9);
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
            pr_default.close(1);
            context.CommitDataStores("clientes",pr_default);
            if ( AnyError == 0 )
            {
               ConfirmValues030( ) ;
            }
            /* After transaction rules */
            /* Execute 'After Trn' event if defined. */
            trnEnded = 1;
         }
         else
         {
            pr_default.close(1);
            context.RollbackDataStores("clientes",pr_default);
         }
         IsModified = 0;
         if ( AnyError != 0 )
         {
            context.wjLoc = "";
            context.nUserReturn = 0;
         }
      }

      public void ScanStart036( )
      {
         /* Scan By routine */
         /* Using cursor T000312 */
         pr_default.execute(10);
         RcdFound6 = 0;
         if ( (pr_default.getStatus(10) != 101) )
         {
            RcdFound6 = 1;
            A18ClientesDocumento = T000312_A18ClientesDocumento[0];
            AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
         }
         /* Load Subordinate Levels */
      }

      protected void ScanNext036( )
      {
         /* Scan next routine */
         pr_default.readNext(10);
         RcdFound6 = 0;
         if ( (pr_default.getStatus(10) != 101) )
         {
            RcdFound6 = 1;
            A18ClientesDocumento = T000312_A18ClientesDocumento[0];
            AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
         }
      }

      protected void ScanEnd036( )
      {
         pr_default.close(10);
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
         edtClientesDocumento_Enabled = 0;
         AssignProp("", false, edtClientesDocumento_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtClientesDocumento_Enabled), 5, 0), true);
         edtClientesNombres_Enabled = 0;
         AssignProp("", false, edtClientesNombres_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtClientesNombres_Enabled), 5, 0), true);
         edtClientesApellidos_Enabled = 0;
         AssignProp("", false, edtClientesApellidos_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtClientesApellidos_Enabled), 5, 0), true);
         edtClientesCorreo_Enabled = 0;
         AssignProp("", false, edtClientesCorreo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtClientesCorreo_Enabled), 5, 0), true);
         edtClientesTelefono_Enabled = 0;
         AssignProp("", false, edtClientesTelefono_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtClientesTelefono_Enabled), 5, 0), true);
      }

      protected void send_integrity_lvl_hashes036( )
      {
      }

      protected void assign_properties_default( )
      {
      }

      protected void ConfirmValues030( )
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
         context.WriteHtmlTextNl( "<form id=\"MAINFORM\" autocomplete=\"off\" name=\"MAINFORM\" method=\"post\" tabindex=-1  class=\"form-horizontal Form\" data-gx-class=\"form-horizontal Form\" novalidate action=\""+formatLink("clientes.aspx", new object[] {UrlEncode(StringUtil.RTrim(Gx_mode)),UrlEncode(StringUtil.LTrimStr(AV7ClientesDocumento,8,0))}, new string[] {"Gx_mode","ClientesDocumento"}) +"\">") ;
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
         forbiddenHiddens.Add("hshsalt", "hsh"+"Clientes");
         forbiddenHiddens.Add("Gx_mode", StringUtil.RTrim( context.localUtil.Format( Gx_mode, "@!")));
         GxWebStd.gx_hidden_field( context, "hsh", GetEncryptedHash( forbiddenHiddens.ToString(), GXKey));
         GXUtil.WriteLogInfo("clientes:[ SendSecurityCheck value for]"+forbiddenHiddens.ToJSonString());
      }

      protected void SendCloseFormHiddens( )
      {
         /* Send hidden variables. */
         /* Send saved values. */
         send_integrity_footer_hashes( ) ;
         GxWebStd.gx_hidden_field( context, "Z18ClientesDocumento", StringUtil.LTrim( StringUtil.NToC( (decimal)(Z18ClientesDocumento), 8, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "Z19ClientesNombres", StringUtil.RTrim( Z19ClientesNombres));
         GxWebStd.gx_hidden_field( context, "Z20ClientesApellidos", StringUtil.RTrim( Z20ClientesApellidos));
         GxWebStd.gx_hidden_field( context, "Z21ClientesCorreo", StringUtil.RTrim( Z21ClientesCorreo));
         GxWebStd.gx_hidden_field( context, "Z22ClientesTelefono", StringUtil.RTrim( Z22ClientesTelefono));
         GxWebStd.gx_hidden_field( context, "IsConfirmed", StringUtil.LTrim( StringUtil.NToC( (decimal)(IsConfirmed), 4, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "IsModified", StringUtil.LTrim( StringUtil.NToC( (decimal)(IsModified), 4, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "Mode", StringUtil.RTrim( Gx_mode));
         GxWebStd.gx_hidden_field( context, "gxhash_Mode", GetSecureSignedToken( "", StringUtil.RTrim( context.localUtil.Format( Gx_mode, "@!")), context));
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
         GxWebStd.gx_hidden_field( context, "vCLIENTESDOCUMENTO", StringUtil.LTrim( StringUtil.NToC( (decimal)(AV7ClientesDocumento), 8, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "gxhash_vCLIENTESDOCUMENTO", GetSecureSignedToken( "", context.localUtil.Format( (decimal)(AV7ClientesDocumento), "ZZZZZZZ9"), context));
         GxWebStd.gx_hidden_field( context, "vPGMNAME", StringUtil.RTrim( AV11Pgmname));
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
         return formatLink("clientes.aspx", new object[] {UrlEncode(StringUtil.RTrim(Gx_mode)),UrlEncode(StringUtil.LTrimStr(AV7ClientesDocumento,8,0))}, new string[] {"Gx_mode","ClientesDocumento"})  ;
      }

      public override string GetPgmname( )
      {
         return "Clientes" ;
      }

      public override string GetPgmdesc( )
      {
         return "Clientes" ;
      }

      protected void InitializeNonKey036( )
      {
         A19ClientesNombres = "";
         AssignAttri("", false, "A19ClientesNombres", A19ClientesNombres);
         A20ClientesApellidos = "";
         AssignAttri("", false, "A20ClientesApellidos", A20ClientesApellidos);
         A21ClientesCorreo = "";
         AssignAttri("", false, "A21ClientesCorreo", A21ClientesCorreo);
         A22ClientesTelefono = "";
         AssignAttri("", false, "A22ClientesTelefono", A22ClientesTelefono);
         Z19ClientesNombres = "";
         Z20ClientesApellidos = "";
         Z21ClientesCorreo = "";
         Z22ClientesTelefono = "";
      }

      protected void InitAll036( )
      {
         A18ClientesDocumento = 0;
         AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
         InitializeNonKey036( ) ;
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
            context.AddJavascriptSource(StringUtil.RTrim( ((string)Form.Jscriptsrc.Item(idxLst))), "?2025111123264239", true, true);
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
         context.AddJavascriptSource("clientes.js", "?2025111123264239", false, true);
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
         edtClientesDocumento_Internalname = "CLIENTESDOCUMENTO";
         edtClientesNombres_Internalname = "CLIENTESNOMBRES";
         edtClientesApellidos_Internalname = "CLIENTESAPELLIDOS";
         edtClientesCorreo_Internalname = "CLIENTESCORREO";
         edtClientesTelefono_Internalname = "CLIENTESTELEFONO";
         divFormcontainer_Internalname = "FORMCONTAINER";
         bttBtn_enter_Internalname = "BTN_ENTER";
         bttBtn_cancel_Internalname = "BTN_CANCEL";
         bttBtn_delete_Internalname = "BTN_DELETE";
         divMaintable_Internalname = "MAINTABLE";
         Form.Internalname = "FORM";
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
         Form.Caption = "Clientes";
         bttBtn_delete_Enabled = 0;
         bttBtn_delete_Visible = 1;
         bttBtn_cancel_Visible = 1;
         bttBtn_enter_Tooltiptext = "Confirm";
         bttBtn_enter_Caption = "Confirm";
         bttBtn_enter_Enabled = 1;
         bttBtn_enter_Visible = 1;
         edtClientesTelefono_Jsonclick = "";
         edtClientesTelefono_Enabled = 1;
         edtClientesCorreo_Jsonclick = "";
         edtClientesCorreo_Enabled = 1;
         edtClientesApellidos_Jsonclick = "";
         edtClientesApellidos_Enabled = 1;
         edtClientesNombres_Jsonclick = "";
         edtClientesNombres_Enabled = 1;
         edtClientesDocumento_Jsonclick = "";
         edtClientesDocumento_Enabled = 1;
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

      public override bool SupportAjaxEvent( )
      {
         return true ;
      }

      public override void InitializeDynEvents( )
      {
         setEventMetadata("ENTER","""{"handler":"UserMainFullajax","iparms":[{"postForm":true},{"av":"Gx_mode","fld":"vMODE","pic":"@!","hsh":true},{"av":"AV7ClientesDocumento","fld":"vCLIENTESDOCUMENTO","pic":"ZZZZZZZ9","hsh":true}]}""");
         setEventMetadata("REFRESH","""{"handler":"Refresh","iparms":[{"av":"Gx_mode","fld":"vMODE","pic":"@!","hsh":true},{"av":"AV9TrnContext","fld":"vTRNCONTEXT","hsh":true},{"av":"AV7ClientesDocumento","fld":"vCLIENTESDOCUMENTO","pic":"ZZZZZZZ9","hsh":true}]}""");
         setEventMetadata("AFTER TRN","""{"handler":"E12032","iparms":[{"av":"Gx_mode","fld":"vMODE","pic":"@!","hsh":true},{"av":"AV9TrnContext","fld":"vTRNCONTEXT","hsh":true}]}""");
         setEventMetadata("VALID_CLIENTESDOCUMENTO","""{"handler":"Valid_Clientesdocumento","iparms":[]}""");
         setEventMetadata("VALID_CLIENTESNOMBRES","""{"handler":"Valid_Clientesnombres","iparms":[]}""");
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
      }

      public override void initialize( )
      {
         sPrefix = "";
         wcpOGx_mode = "";
         Z19ClientesNombres = "";
         Z20ClientesApellidos = "";
         Z21ClientesCorreo = "";
         Z22ClientesTelefono = "";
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
         A19ClientesNombres = "";
         A20ClientesApellidos = "";
         A21ClientesCorreo = "";
         A22ClientesTelefono = "";
         bttBtn_enter_Jsonclick = "";
         bttBtn_cancel_Jsonclick = "";
         bttBtn_delete_Jsonclick = "";
         AV11Pgmname = "";
         forbiddenHiddens = new GXProperties();
         hsh = "";
         sMode6 = "";
         sEvt = "";
         EvtGridId = "";
         EvtRowId = "";
         sEvtType = "";
         endTrnMsgTxt = "";
         endTrnMsgCod = "";
         AV9TrnContext = new GeneXus.Programs.general.ui.SdtTransactionContext(context);
         AV10WebSession = context.GetSession();
         T00034_A18ClientesDocumento = new int[1] ;
         T00034_A19ClientesNombres = new string[] {""} ;
         T00034_A20ClientesApellidos = new string[] {""} ;
         T00034_A21ClientesCorreo = new string[] {""} ;
         T00034_A22ClientesTelefono = new string[] {""} ;
         T00035_A18ClientesDocumento = new int[1] ;
         T00033_A18ClientesDocumento = new int[1] ;
         T00033_A19ClientesNombres = new string[] {""} ;
         T00033_A20ClientesApellidos = new string[] {""} ;
         T00033_A21ClientesCorreo = new string[] {""} ;
         T00033_A22ClientesTelefono = new string[] {""} ;
         T00036_A18ClientesDocumento = new int[1] ;
         T00037_A18ClientesDocumento = new int[1] ;
         T00032_A18ClientesDocumento = new int[1] ;
         T00032_A19ClientesNombres = new string[] {""} ;
         T00032_A20ClientesApellidos = new string[] {""} ;
         T00032_A21ClientesCorreo = new string[] {""} ;
         T00032_A22ClientesTelefono = new string[] {""} ;
         T000311_A29FacturasCodigo = new int[1] ;
         T000312_A18ClientesDocumento = new int[1] ;
         sDynURL = "";
         FormProcess = "";
         bodyStyle = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.clientes__default(),
            new Object[][] {
                new Object[] {
               T00032_A18ClientesDocumento, T00032_A19ClientesNombres, T00032_A20ClientesApellidos, T00032_A21ClientesCorreo, T00032_A22ClientesTelefono
               }
               , new Object[] {
               T00033_A18ClientesDocumento, T00033_A19ClientesNombres, T00033_A20ClientesApellidos, T00033_A21ClientesCorreo, T00033_A22ClientesTelefono
               }
               , new Object[] {
               T00034_A18ClientesDocumento, T00034_A19ClientesNombres, T00034_A20ClientesApellidos, T00034_A21ClientesCorreo, T00034_A22ClientesTelefono
               }
               , new Object[] {
               T00035_A18ClientesDocumento
               }
               , new Object[] {
               T00036_A18ClientesDocumento
               }
               , new Object[] {
               T00037_A18ClientesDocumento
               }
               , new Object[] {
               }
               , new Object[] {
               }
               , new Object[] {
               }
               , new Object[] {
               T000311_A29FacturasCodigo
               }
               , new Object[] {
               T000312_A18ClientesDocumento
               }
            }
         );
         AV11Pgmname = "Clientes";
      }

      private short GxWebError ;
      private short gxcookieaux ;
      private short AnyError ;
      private short IsModified ;
      private short IsConfirmed ;
      private short nKeyPressed ;
      private short RcdFound6 ;
      private short Gx_BScreen ;
      private short gxajaxcallmode ;
      private int wcpOAV7ClientesDocumento ;
      private int Z18ClientesDocumento ;
      private int AV7ClientesDocumento ;
      private int trnEnded ;
      private int bttBtn_first_Visible ;
      private int bttBtn_previous_Visible ;
      private int bttBtn_next_Visible ;
      private int bttBtn_last_Visible ;
      private int bttBtn_select_Visible ;
      private int A18ClientesDocumento ;
      private int edtClientesDocumento_Enabled ;
      private int edtClientesNombres_Enabled ;
      private int edtClientesApellidos_Enabled ;
      private int edtClientesCorreo_Enabled ;
      private int edtClientesTelefono_Enabled ;
      private int bttBtn_enter_Visible ;
      private int bttBtn_enter_Enabled ;
      private int bttBtn_cancel_Visible ;
      private int bttBtn_delete_Visible ;
      private int bttBtn_delete_Enabled ;
      private int idxLst ;
      private string sPrefix ;
      private string wcpOGx_mode ;
      private string Z19ClientesNombres ;
      private string Z20ClientesApellidos ;
      private string Z21ClientesCorreo ;
      private string Z22ClientesTelefono ;
      private string gxfirstwebparm ;
      private string gxfirstwebparm_bkp ;
      private string Gx_mode ;
      private string GXKey ;
      private string PreviousTooltip ;
      private string PreviousCaption ;
      private string GX_FocusControl ;
      private string edtClientesDocumento_Internalname ;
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
      private string edtClientesDocumento_Jsonclick ;
      private string edtClientesNombres_Internalname ;
      private string A19ClientesNombres ;
      private string edtClientesNombres_Jsonclick ;
      private string edtClientesApellidos_Internalname ;
      private string A20ClientesApellidos ;
      private string edtClientesApellidos_Jsonclick ;
      private string edtClientesCorreo_Internalname ;
      private string A21ClientesCorreo ;
      private string edtClientesCorreo_Jsonclick ;
      private string edtClientesTelefono_Internalname ;
      private string A22ClientesTelefono ;
      private string edtClientesTelefono_Jsonclick ;
      private string bttBtn_enter_Internalname ;
      private string bttBtn_enter_Caption ;
      private string bttBtn_enter_Jsonclick ;
      private string bttBtn_enter_Tooltiptext ;
      private string bttBtn_cancel_Internalname ;
      private string bttBtn_cancel_Jsonclick ;
      private string bttBtn_delete_Internalname ;
      private string bttBtn_delete_Jsonclick ;
      private string AV11Pgmname ;
      private string hsh ;
      private string sMode6 ;
      private string sEvt ;
      private string EvtGridId ;
      private string EvtRowId ;
      private string sEvtType ;
      private string endTrnMsgTxt ;
      private string endTrnMsgCod ;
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
      private IDataStoreProvider pr_default ;
      private int[] T00034_A18ClientesDocumento ;
      private string[] T00034_A19ClientesNombres ;
      private string[] T00034_A20ClientesApellidos ;
      private string[] T00034_A21ClientesCorreo ;
      private string[] T00034_A22ClientesTelefono ;
      private int[] T00035_A18ClientesDocumento ;
      private int[] T00033_A18ClientesDocumento ;
      private string[] T00033_A19ClientesNombres ;
      private string[] T00033_A20ClientesApellidos ;
      private string[] T00033_A21ClientesCorreo ;
      private string[] T00033_A22ClientesTelefono ;
      private int[] T00036_A18ClientesDocumento ;
      private int[] T00037_A18ClientesDocumento ;
      private int[] T00032_A18ClientesDocumento ;
      private string[] T00032_A19ClientesNombres ;
      private string[] T00032_A20ClientesApellidos ;
      private string[] T00032_A21ClientesCorreo ;
      private string[] T00032_A22ClientesTelefono ;
      private int[] T000311_A29FacturasCodigo ;
      private int[] T000312_A18ClientesDocumento ;
   }

   public class clientes__default : DataStoreHelperBase, IDataStoreHelper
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
         ,new UpdateCursor(def[8])
         ,new ForEachCursor(def[9])
         ,new ForEachCursor(def[10])
       };
    }

    private static CursorDef[] def;
    private void cursorDefinitions( )
    {
       if ( def == null )
       {
          Object[] prmT00032;
          prmT00032 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmT00033;
          prmT00033 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmT00034;
          prmT00034 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmT00035;
          prmT00035 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmT00036;
          prmT00036 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmT00037;
          prmT00037 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmT00038;
          prmT00038 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0) ,
          new ParDef("@ClientesNombres",GXType.NChar,30,0) ,
          new ParDef("@ClientesApellidos",GXType.NChar,30,0) ,
          new ParDef("@ClientesCorreo",GXType.NChar,30,0) ,
          new ParDef("@ClientesTelefono",GXType.NChar,30,0)
          };
          Object[] prmT00039;
          prmT00039 = new Object[] {
          new ParDef("@ClientesNombres",GXType.NChar,30,0) ,
          new ParDef("@ClientesApellidos",GXType.NChar,30,0) ,
          new ParDef("@ClientesCorreo",GXType.NChar,30,0) ,
          new ParDef("@ClientesTelefono",GXType.NChar,30,0) ,
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmT000310;
          prmT000310 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmT000311;
          prmT000311 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmT000312;
          prmT000312 = new Object[] {
          };
          def= new CursorDef[] {
              new CursorDef("T00032", "SELECT [ClientesDocumento], [ClientesNombres], [ClientesApellidos], [ClientesCorreo], [ClientesTelefono] FROM [Clientes] WITH (UPDLOCK) WHERE [ClientesDocumento] = @ClientesDocumento ",true, GxErrorMask.GX_NOMASK, false, this,prmT00032,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00033", "SELECT [ClientesDocumento], [ClientesNombres], [ClientesApellidos], [ClientesCorreo], [ClientesTelefono] FROM [Clientes] WHERE [ClientesDocumento] = @ClientesDocumento ",true, GxErrorMask.GX_NOMASK, false, this,prmT00033,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00034", "SELECT TM1.[ClientesDocumento], TM1.[ClientesNombres], TM1.[ClientesApellidos], TM1.[ClientesCorreo], TM1.[ClientesTelefono] FROM [Clientes] TM1 WHERE TM1.[ClientesDocumento] = @ClientesDocumento ORDER BY TM1.[ClientesDocumento]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmT00034,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00035", "SELECT [ClientesDocumento] FROM [Clientes] WHERE [ClientesDocumento] = @ClientesDocumento  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmT00035,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00036", "SELECT TOP 1 [ClientesDocumento] FROM [Clientes] WHERE ( [ClientesDocumento] > @ClientesDocumento) ORDER BY [ClientesDocumento]  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmT00036,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("T00037", "SELECT TOP 1 [ClientesDocumento] FROM [Clientes] WHERE ( [ClientesDocumento] < @ClientesDocumento) ORDER BY [ClientesDocumento] DESC  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmT00037,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("T00038", "INSERT INTO [Clientes]([ClientesDocumento], [ClientesNombres], [ClientesApellidos], [ClientesCorreo], [ClientesTelefono]) VALUES(@ClientesDocumento, @ClientesNombres, @ClientesApellidos, @ClientesCorreo, @ClientesTelefono)", GxErrorMask.GX_NOMASK,prmT00038)
             ,new CursorDef("T00039", "UPDATE [Clientes] SET [ClientesNombres]=@ClientesNombres, [ClientesApellidos]=@ClientesApellidos, [ClientesCorreo]=@ClientesCorreo, [ClientesTelefono]=@ClientesTelefono  WHERE [ClientesDocumento] = @ClientesDocumento", GxErrorMask.GX_NOMASK,prmT00039)
             ,new CursorDef("T000310", "DELETE FROM [Clientes]  WHERE [ClientesDocumento] = @ClientesDocumento", GxErrorMask.GX_NOMASK,prmT000310)
             ,new CursorDef("T000311", "SELECT TOP 1 [FacturasCodigo] FROM [Facturas] WHERE [ClientesDocumento] = @ClientesDocumento ",true, GxErrorMask.GX_NOMASK, false, this,prmT000311,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("T000312", "SELECT [ClientesDocumento] FROM [Clientes] ORDER BY [ClientesDocumento]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmT000312,100, GxCacheFrequency.OFF ,true,false )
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
                return;
             case 4 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 5 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 9 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 10 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
       }
    }

 }

}
