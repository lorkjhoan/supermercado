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
   public class facturas : GXDataArea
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
         else if ( StringUtil.StrCmp(gxfirstwebparm, "gxajaxExecAct_"+"gxLoad_14") == 0 )
         {
            A18ClientesDocumento = (int)(Math.Round(NumberUtil.Val( GetPar( "ClientesDocumento"), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
            setAjaxCallMode();
            if ( ! IsValidAjaxCall( true) )
            {
               GxWebError = 1;
               return  ;
            }
            gxLoad_14( A18ClientesDocumento) ;
            return  ;
         }
         else if ( StringUtil.StrCmp(gxfirstwebparm, "gxajaxExecAct_"+"gxLoad_15") == 0 )
         {
            A12EmpleadosCodigo = (int)(Math.Round(NumberUtil.Val( GetPar( "EmpleadosCodigo"), "."), 18, MidpointRounding.ToEven));
            AssignAttri("", false, "A12EmpleadosCodigo", StringUtil.LTrimStr( (decimal)(A12EmpleadosCodigo), 8, 0));
            setAjaxCallMode();
            if ( ! IsValidAjaxCall( true) )
            {
               GxWebError = 1;
               return  ;
            }
            gxLoad_15( A12EmpleadosCodigo) ;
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
               AV7FacturasCodigo = (int)(Math.Round(NumberUtil.Val( GetPar( "FacturasCodigo"), "."), 18, MidpointRounding.ToEven));
               AssignAttri("", false, "AV7FacturasCodigo", StringUtil.LTrimStr( (decimal)(AV7FacturasCodigo), 8, 0));
               GxWebStd.gx_hidden_field( context, "gxhash_vFACTURASCODIGO", GetSecureSignedToken( "", context.localUtil.Format( (decimal)(AV7FacturasCodigo), "ZZZZZZZ9"), context));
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
         Form.Meta.addItem("description", "Facturas", 0) ;
         context.wjLoc = "";
         context.nUserReturn = 0;
         context.wbHandled = 0;
         if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
         {
         }
         if ( ! context.isAjaxRequest( ) )
         {
            GX_FocusControl = edtFacturasFecha_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         wbErr = false;
         context.SetDefaultTheme("Farmacia", true);
         if ( ! context.IsLocalStorageSupported( ) )
         {
            context.PushCurrentUrl();
         }
      }

      public facturas( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("Farmacia", true);
      }

      public facturas( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( string aP0_Gx_mode ,
                           int aP1_FacturasCodigo )
      {
         this.Gx_mode = aP0_Gx_mode;
         this.AV7FacturasCodigo = aP1_FacturasCodigo;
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
         GxWebStd.gx_label_ctrl( context, lblTitle_Internalname, "Facturas", "", "", lblTitle_Jsonclick, "'"+""+"'"+",false,"+"'"+""+"'", "", "heading-01", 0, "", 1, 1, 0, 0, "HLP_Facturas.htm");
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
         GxWebStd.gx_button_ctrl( context, bttBtn_first_Internalname, "", "", bttBtn_first_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_first_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"EFIRST."+"'", TempTags, "", context.GetButtonType( ), "HLP_Facturas.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 23,'',false,'',0)\"";
         ClassString = "Button button-auxiliary ico__arrow-prev";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_previous_Internalname, "", "", bttBtn_previous_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_previous_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"EPREVIOUS."+"'", TempTags, "", context.GetButtonType( ), "HLP_Facturas.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 25,'',false,'',0)\"";
         ClassString = "Button button-auxiliary ico__arrow-next";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_next_Internalname, "", "", bttBtn_next_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_next_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"ENEXT."+"'", TempTags, "", context.GetButtonType( ), "HLP_Facturas.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 27,'',false,'',0)\"";
         ClassString = "Button button-auxiliary ico__arrow-last";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_last_Internalname, "", "", bttBtn_last_Jsonclick, 5, "", "", StyleString, ClassString, bttBtn_last_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"ELAST."+"'", TempTags, "", context.GetButtonType( ), "HLP_Facturas.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 29,'',false,'',0)\"";
         ClassString = "Button button-secondary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_select_Internalname, "", "Select", bttBtn_select_Jsonclick, 5, "Select", "", StyleString, ClassString, bttBtn_select_Visible, 0, "standard", "'"+""+"'"+",false,"+"'"+"ESELECT."+"'", TempTags, "", 2, "HLP_Facturas.htm");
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
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtFacturasCodigo_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtFacturasCodigo_Internalname, "Codigo", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 34,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtFacturasCodigo_Internalname, StringUtil.LTrim( StringUtil.NToC( (decimal)(A29FacturasCodigo), 8, 0, ".", "")), StringUtil.LTrim( ((edtFacturasCodigo_Enabled!=0) ? context.localUtil.Format( (decimal)(A29FacturasCodigo), "ZZZZZZZ9") : context.localUtil.Format( (decimal)(A29FacturasCodigo), "ZZZZZZZ9"))), " dir=\"ltr\" inputmode=\"numeric\" pattern=\"[0-9]*\""+TempTags+" onchange=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onblur(this,34);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtFacturasCodigo_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtFacturasCodigo_Enabled, 0, "text", "1", 8, "chr", 1, "row", 8, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_Facturas.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtFacturasFecha_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtFacturasFecha_Internalname, "Fecha", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 39,'',false,'',0)\"";
         context.WriteHtmlText( "<div id=\""+edtFacturasFecha_Internalname+"_dp_container\" class=\"dp_container\" style=\"white-space:nowrap;display:inline;\">") ;
         GxWebStd.gx_single_line_edit( context, edtFacturasFecha_Internalname, context.localUtil.Format(A30FacturasFecha, "99/99/99"), context.localUtil.Format( A30FacturasFecha, "99/99/99"), TempTags+" onchange=\""+"gx.date.valid_date(this, 8,'MDY',0,12,'eng',false,0);"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.date.valid_date(this, 8,'MDY',0,12,'eng',false,0);"+";gx.evt.onblur(this,39);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtFacturasFecha_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtFacturasFecha_Enabled, 0, "text", "", 8, "chr", 1, "row", 8, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_Facturas.htm");
         GxWebStd.gx_bitmap( context, edtFacturasFecha_Internalname+"_dp_trigger", context.GetImagePath( "", "", context.GetTheme( )), "", "", "", "", ((1==0)||(edtFacturasFecha_Enabled==0) ? 0 : 1), 0, "Date selector", "Date selector", 0, 1, 0, "", 0, "", 0, 0, 0, "", "", "cursor: pointer;", "", "", "", "", "", "", "", "", 1, false, false, "", "HLP_Facturas.htm");
         context.WriteHtmlTextNl( "</div>") ;
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtFacturasTotal_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtFacturasTotal_Internalname, "Total", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 44,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtFacturasTotal_Internalname, StringUtil.LTrim( StringUtil.NToC( A31FacturasTotal, 9, 2, ".", "")), StringUtil.LTrim( ((edtFacturasTotal_Enabled!=0) ? context.localUtil.Format( A31FacturasTotal, "ZZZZZ9.99") : context.localUtil.Format( A31FacturasTotal, "ZZZZZ9.99"))), TempTags+" onchange=\""+"gx.num.valid_decimal( this, ',','.','2');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_decimal( this, ',','.','2');"+";gx.evt.onblur(this,44);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtFacturasTotal_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtFacturasTotal_Enabled, 0, "text", "", 9, "chr", 1, "row", 9, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_Facturas.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtClientesDocumento_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtClientesDocumento_Internalname, "Clientes Documento", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 49,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtClientesDocumento_Internalname, StringUtil.LTrim( StringUtil.NToC( (decimal)(A18ClientesDocumento), 8, 0, ".", "")), StringUtil.LTrim( context.localUtil.Format( (decimal)(A18ClientesDocumento), "ZZZZZZZ9")), " dir=\"ltr\" inputmode=\"numeric\" pattern=\"[0-9]*\""+TempTags+" onchange=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onblur(this,49);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtClientesDocumento_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtClientesDocumento_Enabled, 1, "text", "1", 8, "chr", 1, "row", 8, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_Facturas.htm");
         /* Static images/pictures */
         ClassString = "gx-prompt Image" + " " + ((StringUtil.StrCmp(imgprompt_18_gximage, "")==0) ? "" : "GX_Image_"+imgprompt_18_gximage+"_Class");
         StyleString = "";
         sImgUrl = (string)(context.GetImagePath( "prompt.gif", "", context.GetTheme( )));
         GxWebStd.gx_bitmap( context, imgprompt_18_Internalname, sImgUrl, imgprompt_18_Link, "", "", context.GetTheme( ), imgprompt_18_Visible, 1, "", "", 0, 0, 0, "", 0, "", 0, 0, 0, "", "", StyleString, ClassString, "", "", "", "", "", "", "", 1, false, false, context.GetImageSrcSet( sImgUrl), "HLP_Facturas.htm");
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
         GxWebStd.gx_label_element( context, edtClientesNombres_Internalname, "Clientes Nombres", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 54,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtClientesNombres_Internalname, StringUtil.RTrim( A19ClientesNombres), StringUtil.RTrim( context.localUtil.Format( A19ClientesNombres, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,54);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtClientesNombres_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtClientesNombres_Enabled, 0, "text", "", 30, "chr", 1, "row", 30, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Facturas.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtEmpleadosCodigo_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtEmpleadosCodigo_Internalname, "Empleados Codigo", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 59,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtEmpleadosCodigo_Internalname, StringUtil.LTrim( StringUtil.NToC( (decimal)(A12EmpleadosCodigo), 8, 0, ".", "")), StringUtil.LTrim( context.localUtil.Format( (decimal)(A12EmpleadosCodigo), "ZZZZZZZ9")), " dir=\"ltr\" inputmode=\"numeric\" pattern=\"[0-9]*\""+TempTags+" onchange=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onchange(this, event)\" "+" onblur=\""+"gx.num.valid_integer( this,',');"+";gx.evt.onblur(this,59);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtEmpleadosCodigo_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtEmpleadosCodigo_Enabled, 1, "text", "1", 8, "chr", 1, "row", 8, 0, 0, 0, 0, -1, 0, true, "", "end", false, "", "HLP_Facturas.htm");
         /* Static images/pictures */
         ClassString = "gx-prompt Image" + " " + ((StringUtil.StrCmp(imgprompt_12_gximage, "")==0) ? "" : "GX_Image_"+imgprompt_12_gximage+"_Class");
         StyleString = "";
         sImgUrl = (string)(context.GetImagePath( "prompt.gif", "", context.GetTheme( )));
         GxWebStd.gx_bitmap( context, imgprompt_12_Internalname, sImgUrl, imgprompt_12_Link, "", "", context.GetTheme( ), imgprompt_12_Visible, 1, "", "", 0, 0, 0, "", 0, "", 0, 0, 0, "", "", StyleString, ClassString, "", "", "", "", "", "", "", 1, false, false, context.GetImageSrcSet( sImgUrl), "HLP_Facturas.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "row", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-xs-12 form__cell", "start", "top", "", "", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "form-group gx-form-group", "start", "top", ""+" data-gx-for=\""+edtEmpleadosNombres_Internalname+"\"", "", "div");
         /* Attribute/Variable Label */
         GxWebStd.gx_label_element( context, edtEmpleadosNombres_Internalname, "Empleados Nombres", "col-sm-3 AttributeLabel", 1, true, "");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "col-sm-9 gx-attribute", "start", "top", "", "", "div");
         /* Single line edit */
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 64,'',false,'',0)\"";
         GxWebStd.gx_single_line_edit( context, edtEmpleadosNombres_Internalname, StringUtil.RTrim( A13EmpleadosNombres), StringUtil.RTrim( context.localUtil.Format( A13EmpleadosNombres, "")), TempTags+" onchange=\""+""+";gx.evt.onchange(this, event)\" "+" onblur=\""+""+";gx.evt.onblur(this,64);\"", "'"+""+"'"+",false,"+"'"+""+"'", "", "", "", "", edtEmpleadosNombres_Jsonclick, 0, "Attribute", "", "", "", "", 1, edtEmpleadosNombres_Enabled, 0, "text", "", 30, "chr", 1, "row", 30, 0, 0, 0, 0, -1, -1, true, "", "start", true, "", "HLP_Facturas.htm");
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
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 69,'',false,'',0)\"";
         ClassString = "Button button-primary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_enter_Internalname, "", bttBtn_enter_Caption, bttBtn_enter_Jsonclick, 5, bttBtn_enter_Tooltiptext, "", StyleString, ClassString, bttBtn_enter_Visible, bttBtn_enter_Enabled, "standard", "'"+""+"'"+",false,"+"'"+"EENTER."+"'", TempTags, "", context.GetButtonType( ), "HLP_Facturas.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 71,'',false,'',0)\"";
         ClassString = "Button button-tertiary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_cancel_Internalname, "", "Cancel", bttBtn_cancel_Jsonclick, 1, "Cancel", "", StyleString, ClassString, bttBtn_cancel_Visible, 1, "standard", "'"+""+"'"+",false,"+"'"+"ECANCEL."+"'", TempTags, "", context.GetButtonType( ), "HLP_Facturas.htm");
         GxWebStd.gx_div_end( context, "start", "top", "div");
         /* Div Control */
         GxWebStd.gx_div_start( context, "", 1, 0, "px", 0, "px", "gx-button", "start", "top", "", "", "div");
         TempTags = "  onfocus=\"gx.evt.onfocus(this, 73,'',false,'',0)\"";
         ClassString = "Button button-tertiary";
         StyleString = "";
         GxWebStd.gx_button_ctrl( context, bttBtn_delete_Internalname, "", "Delete", bttBtn_delete_Jsonclick, 5, "Delete", "", StyleString, ClassString, bttBtn_delete_Visible, bttBtn_delete_Enabled, "standard", "'"+""+"'"+",false,"+"'"+"EDELETE."+"'", TempTags, "", context.GetButtonType( ), "HLP_Facturas.htm");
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
         E11072 ();
         context.wbGlbDoneStart = 1;
         assign_properties_default( ) ;
         if ( AnyError == 0 )
         {
            if ( StringUtil.StrCmp(context.GetRequestMethod( ), "POST") == 0 )
            {
               /* Read saved SDTs. */
               /* Read saved values. */
               Z29FacturasCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( "Z29FacturasCodigo"), ".", ","), 18, MidpointRounding.ToEven));
               Z30FacturasFecha = context.localUtil.CToD( cgiGet( "Z30FacturasFecha"), 0);
               Z31FacturasTotal = context.localUtil.CToN( cgiGet( "Z31FacturasTotal"), ".", ",");
               Z18ClientesDocumento = (int)(Math.Round(context.localUtil.CToN( cgiGet( "Z18ClientesDocumento"), ".", ","), 18, MidpointRounding.ToEven));
               Z12EmpleadosCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( "Z12EmpleadosCodigo"), ".", ","), 18, MidpointRounding.ToEven));
               IsConfirmed = (short)(Math.Round(context.localUtil.CToN( cgiGet( "IsConfirmed"), ".", ","), 18, MidpointRounding.ToEven));
               IsModified = (short)(Math.Round(context.localUtil.CToN( cgiGet( "IsModified"), ".", ","), 18, MidpointRounding.ToEven));
               Gx_mode = cgiGet( "Mode");
               N18ClientesDocumento = (int)(Math.Round(context.localUtil.CToN( cgiGet( "N18ClientesDocumento"), ".", ","), 18, MidpointRounding.ToEven));
               N12EmpleadosCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( "N12EmpleadosCodigo"), ".", ","), 18, MidpointRounding.ToEven));
               AV7FacturasCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( "vFACTURASCODIGO"), ".", ","), 18, MidpointRounding.ToEven));
               AV11Insert_ClientesDocumento = (int)(Math.Round(context.localUtil.CToN( cgiGet( "vINSERT_CLIENTESDOCUMENTO"), ".", ","), 18, MidpointRounding.ToEven));
               AV12Insert_EmpleadosCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( "vINSERT_EMPLEADOSCODIGO"), ".", ","), 18, MidpointRounding.ToEven));
               AV14Pgmname = cgiGet( "vPGMNAME");
               /* Read variables values. */
               A29FacturasCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( edtFacturasCodigo_Internalname), ".", ","), 18, MidpointRounding.ToEven));
               AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
               if ( context.localUtil.VCDate( cgiGet( edtFacturasFecha_Internalname), 1) == 0 )
               {
                  GX_msglist.addItem(context.GetMessage( "GXM_faildate", new   object[]  {"Facturas Fecha"}), 1, "FACTURASFECHA");
                  AnyError = 1;
                  GX_FocusControl = edtFacturasFecha_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  wbErr = true;
                  A30FacturasFecha = DateTime.MinValue;
                  AssignAttri("", false, "A30FacturasFecha", context.localUtil.Format(A30FacturasFecha, "99/99/99"));
               }
               else
               {
                  A30FacturasFecha = context.localUtil.CToD( cgiGet( edtFacturasFecha_Internalname), 1);
                  AssignAttri("", false, "A30FacturasFecha", context.localUtil.Format(A30FacturasFecha, "99/99/99"));
               }
               if ( ( ( context.localUtil.CToN( cgiGet( edtFacturasTotal_Internalname), ".", ",") < Convert.ToDecimal( 0 )) ) || ( ( context.localUtil.CToN( cgiGet( edtFacturasTotal_Internalname), ".", ",") > 999999.99m ) ) )
               {
                  GX_msglist.addItem(context.GetMessage( "GXM_badnum", ""), 1, "FACTURASTOTAL");
                  AnyError = 1;
                  GX_FocusControl = edtFacturasTotal_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  wbErr = true;
                  A31FacturasTotal = 0;
                  AssignAttri("", false, "A31FacturasTotal", StringUtil.LTrimStr( A31FacturasTotal, 9, 2));
               }
               else
               {
                  A31FacturasTotal = context.localUtil.CToN( cgiGet( edtFacturasTotal_Internalname), ".", ",");
                  AssignAttri("", false, "A31FacturasTotal", StringUtil.LTrimStr( A31FacturasTotal, 9, 2));
               }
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
               if ( ( ( context.localUtil.CToN( cgiGet( edtEmpleadosCodigo_Internalname), ".", ",") < Convert.ToDecimal( 0 )) ) || ( ( context.localUtil.CToN( cgiGet( edtEmpleadosCodigo_Internalname), ".", ",") > Convert.ToDecimal( 99999999 )) ) )
               {
                  GX_msglist.addItem(context.GetMessage( "GXM_badnum", ""), 1, "EMPLEADOSCODIGO");
                  AnyError = 1;
                  GX_FocusControl = edtEmpleadosCodigo_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  wbErr = true;
                  A12EmpleadosCodigo = 0;
                  AssignAttri("", false, "A12EmpleadosCodigo", StringUtil.LTrimStr( (decimal)(A12EmpleadosCodigo), 8, 0));
               }
               else
               {
                  A12EmpleadosCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( edtEmpleadosCodigo_Internalname), ".", ","), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "A12EmpleadosCodigo", StringUtil.LTrimStr( (decimal)(A12EmpleadosCodigo), 8, 0));
               }
               A13EmpleadosNombres = cgiGet( edtEmpleadosNombres_Internalname);
               AssignAttri("", false, "A13EmpleadosNombres", A13EmpleadosNombres);
               /* Read subfile selected row values. */
               /* Read hidden variables. */
               GXKey = Decrypt64( context.GetCookie( "GX_SESSION_ID"), Crypto.GetServerKey( ));
               forbiddenHiddens = new GXProperties();
               forbiddenHiddens.Add("hshsalt", "hsh"+"Facturas");
               A29FacturasCodigo = (int)(Math.Round(context.localUtil.CToN( cgiGet( edtFacturasCodigo_Internalname), ".", ","), 18, MidpointRounding.ToEven));
               AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
               forbiddenHiddens.Add("FacturasCodigo", context.localUtil.Format( (decimal)(A29FacturasCodigo), "ZZZZZZZ9"));
               forbiddenHiddens.Add("Gx_mode", StringUtil.RTrim( context.localUtil.Format( Gx_mode, "@!")));
               hsh = cgiGet( "hsh");
               if ( ( ! ( ( A29FacturasCodigo != Z29FacturasCodigo ) ) || ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) ) && ! GXUtil.CheckEncryptedHash( forbiddenHiddens.ToString(), hsh, GXKey) )
               {
                  GXUtil.WriteLogError("facturas:[ SecurityCheckFailed (403 Forbidden) value for]"+forbiddenHiddens.ToJSonString());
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
                  A29FacturasCodigo = (int)(Math.Round(NumberUtil.Val( GetPar( "FacturasCodigo"), "."), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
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
                     sMode8 = Gx_mode;
                     Gx_mode = "UPD";
                     AssignAttri("", false, "Gx_mode", Gx_mode);
                     Gx_mode = sMode8;
                     AssignAttri("", false, "Gx_mode", Gx_mode);
                  }
                  standaloneModal( ) ;
                  if ( ! IsIns( ) )
                  {
                     getByPrimaryKey( ) ;
                     if ( RcdFound8 == 1 )
                     {
                        if ( IsDlt( ) )
                        {
                           /* Confirm record */
                           CONFIRM_070( ) ;
                           if ( AnyError == 0 )
                           {
                              GX_FocusControl = bttBtn_enter_Internalname;
                              AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                           }
                        }
                     }
                     else
                     {
                        GX_msglist.addItem(context.GetMessage( "GXM_noinsert", ""), 1, "FACTURASCODIGO");
                        AnyError = 1;
                        GX_FocusControl = edtFacturasCodigo_Internalname;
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
                           E11072 ();
                        }
                        else if ( StringUtil.StrCmp(sEvt, "AFTER TRN") == 0 )
                        {
                           context.wbHandled = 1;
                           dynload_actions( ) ;
                           /* Execute user event: After Trn */
                           E12072 ();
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
            E12072 ();
            trnEnded = 0;
            standaloneNotModal( ) ;
            standaloneModal( ) ;
            if ( IsIns( )  )
            {
               /* Clear variables for new insertion. */
               InitAll078( ) ;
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
            DisableAttributes078( ) ;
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
               CloseExtendedTableCursors078( ) ;
            }
         }
         if ( AnyError == 0 )
         {
            IsConfirmed = 1;
            AssignAttri("", false, "IsConfirmed", StringUtil.LTrimStr( (decimal)(IsConfirmed), 4, 0));
         }
      }

      protected void ResetCaption070( )
      {
      }

      protected void E11072( )
      {
         /* Start Routine */
         returnInSub = false;
         if ( ! new GeneXus.Programs.general.security.isauthorized(context).executeUdp(  AV14Pgmname) )
         {
            CallWebObject(formatLink("general.security.notauthorized.aspx", new object[] {UrlEncode(StringUtil.RTrim(AV14Pgmname))}, new string[] {"GxObject"}) );
            context.wjLocDisableFrm = 1;
         }
         AV9TrnContext.FromXml(AV10WebSession.Get("TrnContext"), null, "", "");
         AV11Insert_ClientesDocumento = 0;
         AssignAttri("", false, "AV11Insert_ClientesDocumento", StringUtil.LTrimStr( (decimal)(AV11Insert_ClientesDocumento), 8, 0));
         AV12Insert_EmpleadosCodigo = 0;
         AssignAttri("", false, "AV12Insert_EmpleadosCodigo", StringUtil.LTrimStr( (decimal)(AV12Insert_EmpleadosCodigo), 8, 0));
         if ( ( StringUtil.StrCmp(AV9TrnContext.gxTpr_Transactionname, AV14Pgmname) == 0 ) && ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) )
         {
            AV15GXV1 = 1;
            AssignAttri("", false, "AV15GXV1", StringUtil.LTrimStr( (decimal)(AV15GXV1), 8, 0));
            while ( AV15GXV1 <= AV9TrnContext.gxTpr_Attributes.Count )
            {
               AV13TrnContextAtt = ((GeneXus.Programs.general.ui.SdtTransactionContext_Attribute)AV9TrnContext.gxTpr_Attributes.Item(AV15GXV1));
               if ( StringUtil.StrCmp(AV13TrnContextAtt.gxTpr_Attributename, "ClientesDocumento") == 0 )
               {
                  AV11Insert_ClientesDocumento = (int)(Math.Round(NumberUtil.Val( AV13TrnContextAtt.gxTpr_Attributevalue, "."), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "AV11Insert_ClientesDocumento", StringUtil.LTrimStr( (decimal)(AV11Insert_ClientesDocumento), 8, 0));
               }
               else if ( StringUtil.StrCmp(AV13TrnContextAtt.gxTpr_Attributename, "EmpleadosCodigo") == 0 )
               {
                  AV12Insert_EmpleadosCodigo = (int)(Math.Round(NumberUtil.Val( AV13TrnContextAtt.gxTpr_Attributevalue, "."), 18, MidpointRounding.ToEven));
                  AssignAttri("", false, "AV12Insert_EmpleadosCodigo", StringUtil.LTrimStr( (decimal)(AV12Insert_EmpleadosCodigo), 8, 0));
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

      protected void E12072( )
      {
         /* After Trn Routine */
         returnInSub = false;
         if ( ( StringUtil.StrCmp(Gx_mode, "DLT") == 0 ) && ! AV9TrnContext.gxTpr_Callerondelete )
         {
            CallWebObject(formatLink("wwfacturas.aspx") );
            context.wjLocDisableFrm = 1;
         }
         context.setWebReturnParms(new Object[] {});
         context.setWebReturnParmsMetadata(new Object[] {});
         context.wjLocDisableFrm = 1;
         context.nUserReturn = 1;
         returnInSub = true;
         if (true) return;
      }

      protected void ZM078( short GX_JID )
      {
         if ( ( GX_JID == 13 ) || ( GX_JID == 0 ) )
         {
            if ( ! IsIns( ) )
            {
               Z30FacturasFecha = T00073_A30FacturasFecha[0];
               Z31FacturasTotal = T00073_A31FacturasTotal[0];
               Z18ClientesDocumento = T00073_A18ClientesDocumento[0];
               Z12EmpleadosCodigo = T00073_A12EmpleadosCodigo[0];
            }
            else
            {
               Z30FacturasFecha = A30FacturasFecha;
               Z31FacturasTotal = A31FacturasTotal;
               Z18ClientesDocumento = A18ClientesDocumento;
               Z12EmpleadosCodigo = A12EmpleadosCodigo;
            }
         }
         if ( GX_JID == -13 )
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
         edtFacturasCodigo_Enabled = 0;
         AssignProp("", false, edtFacturasCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtFacturasCodigo_Enabled), 5, 0), true);
         imgprompt_18_Link = ((StringUtil.StrCmp(Gx_mode, "DSP")==0) ? "" : "javascript:"+"gx.popup.openPrompt('"+"gx0060.aspx"+"',["+"{Ctrl:gx.dom.el('"+"CLIENTESDOCUMENTO"+"'), id:'"+"CLIENTESDOCUMENTO"+"'"+",IOType:'out'}"+"],"+"null"+","+"'', false"+","+"false"+");");
         imgprompt_12_Link = ((StringUtil.StrCmp(Gx_mode, "DSP")==0) ? "" : "javascript:"+"gx.popup.openPrompt('"+"gx0040.aspx"+"',["+"{Ctrl:gx.dom.el('"+"EMPLEADOSCODIGO"+"'), id:'"+"EMPLEADOSCODIGO"+"'"+",IOType:'out'}"+"],"+"null"+","+"'', false"+","+"false"+");");
         edtFacturasCodigo_Enabled = 0;
         AssignProp("", false, edtFacturasCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtFacturasCodigo_Enabled), 5, 0), true);
         bttBtn_delete_Enabled = 0;
         AssignProp("", false, bttBtn_delete_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(bttBtn_delete_Enabled), 5, 0), true);
         if ( ! (0==AV7FacturasCodigo) )
         {
            A29FacturasCodigo = AV7FacturasCodigo;
            AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
         }
         if ( ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) && ! (0==AV11Insert_ClientesDocumento) )
         {
            edtClientesDocumento_Enabled = 0;
            AssignProp("", false, edtClientesDocumento_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtClientesDocumento_Enabled), 5, 0), true);
         }
         else
         {
            edtClientesDocumento_Enabled = 1;
            AssignProp("", false, edtClientesDocumento_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtClientesDocumento_Enabled), 5, 0), true);
         }
         if ( ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) && ! (0==AV12Insert_EmpleadosCodigo) )
         {
            edtEmpleadosCodigo_Enabled = 0;
            AssignProp("", false, edtEmpleadosCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtEmpleadosCodigo_Enabled), 5, 0), true);
         }
         else
         {
            edtEmpleadosCodigo_Enabled = 1;
            AssignProp("", false, edtEmpleadosCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtEmpleadosCodigo_Enabled), 5, 0), true);
         }
      }

      protected void standaloneModal( )
      {
         if ( ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) && ! (0==AV12Insert_EmpleadosCodigo) )
         {
            A12EmpleadosCodigo = AV12Insert_EmpleadosCodigo;
            AssignAttri("", false, "A12EmpleadosCodigo", StringUtil.LTrimStr( (decimal)(A12EmpleadosCodigo), 8, 0));
         }
         if ( ( StringUtil.StrCmp(Gx_mode, "INS") == 0 ) && ! (0==AV11Insert_ClientesDocumento) )
         {
            A18ClientesDocumento = AV11Insert_ClientesDocumento;
            AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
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
            AV14Pgmname = "Facturas";
            AssignAttri("", false, "AV14Pgmname", AV14Pgmname);
            /* Using cursor T00075 */
            pr_default.execute(3, new Object[] {A12EmpleadosCodigo});
            A13EmpleadosNombres = T00075_A13EmpleadosNombres[0];
            AssignAttri("", false, "A13EmpleadosNombres", A13EmpleadosNombres);
            pr_default.close(3);
            /* Using cursor T00074 */
            pr_default.execute(2, new Object[] {A18ClientesDocumento});
            A19ClientesNombres = T00074_A19ClientesNombres[0];
            AssignAttri("", false, "A19ClientesNombres", A19ClientesNombres);
            pr_default.close(2);
         }
      }

      protected void Load078( )
      {
         /* Using cursor T00076 */
         pr_default.execute(4, new Object[] {A29FacturasCodigo});
         if ( (pr_default.getStatus(4) != 101) )
         {
            RcdFound8 = 1;
            A30FacturasFecha = T00076_A30FacturasFecha[0];
            AssignAttri("", false, "A30FacturasFecha", context.localUtil.Format(A30FacturasFecha, "99/99/99"));
            A31FacturasTotal = T00076_A31FacturasTotal[0];
            AssignAttri("", false, "A31FacturasTotal", StringUtil.LTrimStr( A31FacturasTotal, 9, 2));
            A19ClientesNombres = T00076_A19ClientesNombres[0];
            AssignAttri("", false, "A19ClientesNombres", A19ClientesNombres);
            A13EmpleadosNombres = T00076_A13EmpleadosNombres[0];
            AssignAttri("", false, "A13EmpleadosNombres", A13EmpleadosNombres);
            A18ClientesDocumento = T00076_A18ClientesDocumento[0];
            AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
            A12EmpleadosCodigo = T00076_A12EmpleadosCodigo[0];
            AssignAttri("", false, "A12EmpleadosCodigo", StringUtil.LTrimStr( (decimal)(A12EmpleadosCodigo), 8, 0));
            ZM078( -13) ;
         }
         pr_default.close(4);
         OnLoadActions078( ) ;
      }

      protected void OnLoadActions078( )
      {
         AV14Pgmname = "Facturas";
         AssignAttri("", false, "AV14Pgmname", AV14Pgmname);
      }

      protected void CheckExtendedTable078( )
      {
         Gx_BScreen = 1;
         standaloneModal( ) ;
         AV14Pgmname = "Facturas";
         AssignAttri("", false, "AV14Pgmname", AV14Pgmname);
         if ( ! ( (DateTime.MinValue==A30FacturasFecha) || ( DateTimeUtil.ResetTime ( A30FacturasFecha ) >= DateTimeUtil.ResetTime ( context.localUtil.YMDToD( 1753, 1, 1) ) ) ) )
         {
            GX_msglist.addItem("Field Facturas Fecha is out of range", "OutOfRange", 1, "FACTURASFECHA");
            AnyError = 1;
            GX_FocusControl = edtFacturasFecha_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         if ( DateTimeUtil.ResetTime ( A30FacturasFecha ) < DateTimeUtil.ResetTime ( DateTimeUtil.Today( context) ) )
         {
            GX_msglist.addItem("La fecha no puede ser anterior a hoy", 1, "FACTURASFECHA");
            AnyError = 1;
            GX_FocusControl = edtFacturasFecha_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         /* Using cursor T00074 */
         pr_default.execute(2, new Object[] {A18ClientesDocumento});
         if ( (pr_default.getStatus(2) == 101) )
         {
            GX_msglist.addItem("No matching 'Clientes'.", "ForeignKeyNotFound", 1, "CLIENTESDOCUMENTO");
            AnyError = 1;
            GX_FocusControl = edtClientesDocumento_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         A19ClientesNombres = T00074_A19ClientesNombres[0];
         AssignAttri("", false, "A19ClientesNombres", A19ClientesNombres);
         pr_default.close(2);
         /* Using cursor T00075 */
         pr_default.execute(3, new Object[] {A12EmpleadosCodigo});
         if ( (pr_default.getStatus(3) == 101) )
         {
            GX_msglist.addItem("No matching 'Empleados'.", "ForeignKeyNotFound", 1, "EMPLEADOSCODIGO");
            AnyError = 1;
            GX_FocusControl = edtEmpleadosCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         A13EmpleadosNombres = T00075_A13EmpleadosNombres[0];
         AssignAttri("", false, "A13EmpleadosNombres", A13EmpleadosNombres);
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

      protected void gxLoad_14( int A18ClientesDocumento )
      {
         /* Using cursor T00077 */
         pr_default.execute(5, new Object[] {A18ClientesDocumento});
         if ( (pr_default.getStatus(5) == 101) )
         {
            GX_msglist.addItem("No matching 'Clientes'.", "ForeignKeyNotFound", 1, "CLIENTESDOCUMENTO");
            AnyError = 1;
            GX_FocusControl = edtClientesDocumento_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         A19ClientesNombres = T00077_A19ClientesNombres[0];
         AssignAttri("", false, "A19ClientesNombres", A19ClientesNombres);
         GxWebStd.set_html_headers( context, 0, "", "");
         AddString( "[[") ;
         AddString( "\""+GXUtil.EncodeJSConstant( StringUtil.RTrim( A19ClientesNombres))+"\"") ;
         AddString( "]") ;
         if ( (pr_default.getStatus(5) == 101) )
         {
            AddString( ",") ;
            AddString( "101") ;
         }
         AddString( "]") ;
         pr_default.close(5);
      }

      protected void gxLoad_15( int A12EmpleadosCodigo )
      {
         /* Using cursor T00078 */
         pr_default.execute(6, new Object[] {A12EmpleadosCodigo});
         if ( (pr_default.getStatus(6) == 101) )
         {
            GX_msglist.addItem("No matching 'Empleados'.", "ForeignKeyNotFound", 1, "EMPLEADOSCODIGO");
            AnyError = 1;
            GX_FocusControl = edtEmpleadosCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         A13EmpleadosNombres = T00078_A13EmpleadosNombres[0];
         AssignAttri("", false, "A13EmpleadosNombres", A13EmpleadosNombres);
         GxWebStd.set_html_headers( context, 0, "", "");
         AddString( "[[") ;
         AddString( "\""+GXUtil.EncodeJSConstant( StringUtil.RTrim( A13EmpleadosNombres))+"\"") ;
         AddString( "]") ;
         if ( (pr_default.getStatus(6) == 101) )
         {
            AddString( ",") ;
            AddString( "101") ;
         }
         AddString( "]") ;
         pr_default.close(6);
      }

      protected void GetKey078( )
      {
         /* Using cursor T00079 */
         pr_default.execute(7, new Object[] {A29FacturasCodigo});
         if ( (pr_default.getStatus(7) != 101) )
         {
            RcdFound8 = 1;
         }
         else
         {
            RcdFound8 = 0;
         }
         pr_default.close(7);
      }

      protected void getByPrimaryKey( )
      {
         /* Using cursor T00073 */
         pr_default.execute(1, new Object[] {A29FacturasCodigo});
         if ( (pr_default.getStatus(1) != 101) )
         {
            ZM078( 13) ;
            RcdFound8 = 1;
            A29FacturasCodigo = T00073_A29FacturasCodigo[0];
            AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
            A30FacturasFecha = T00073_A30FacturasFecha[0];
            AssignAttri("", false, "A30FacturasFecha", context.localUtil.Format(A30FacturasFecha, "99/99/99"));
            A31FacturasTotal = T00073_A31FacturasTotal[0];
            AssignAttri("", false, "A31FacturasTotal", StringUtil.LTrimStr( A31FacturasTotal, 9, 2));
            A18ClientesDocumento = T00073_A18ClientesDocumento[0];
            AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
            A12EmpleadosCodigo = T00073_A12EmpleadosCodigo[0];
            AssignAttri("", false, "A12EmpleadosCodigo", StringUtil.LTrimStr( (decimal)(A12EmpleadosCodigo), 8, 0));
            Z29FacturasCodigo = A29FacturasCodigo;
            sMode8 = Gx_mode;
            Gx_mode = "DSP";
            AssignAttri("", false, "Gx_mode", Gx_mode);
            Load078( ) ;
            if ( AnyError == 1 )
            {
               RcdFound8 = 0;
               InitializeNonKey078( ) ;
            }
            Gx_mode = sMode8;
            AssignAttri("", false, "Gx_mode", Gx_mode);
         }
         else
         {
            RcdFound8 = 0;
            InitializeNonKey078( ) ;
            sMode8 = Gx_mode;
            Gx_mode = "DSP";
            AssignAttri("", false, "Gx_mode", Gx_mode);
            standaloneModal( ) ;
            Gx_mode = sMode8;
            AssignAttri("", false, "Gx_mode", Gx_mode);
         }
         pr_default.close(1);
      }

      protected void getEqualNoModal( )
      {
         GetKey078( ) ;
         if ( RcdFound8 == 0 )
         {
         }
         else
         {
         }
         getByPrimaryKey( ) ;
      }

      protected void move_next( )
      {
         RcdFound8 = 0;
         /* Using cursor T000710 */
         pr_default.execute(8, new Object[] {A29FacturasCodigo});
         if ( (pr_default.getStatus(8) != 101) )
         {
            while ( (pr_default.getStatus(8) != 101) && ( ( T000710_A29FacturasCodigo[0] < A29FacturasCodigo ) ) )
            {
               pr_default.readNext(8);
            }
            if ( (pr_default.getStatus(8) != 101) && ( ( T000710_A29FacturasCodigo[0] > A29FacturasCodigo ) ) )
            {
               A29FacturasCodigo = T000710_A29FacturasCodigo[0];
               AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
               RcdFound8 = 1;
            }
         }
         pr_default.close(8);
      }

      protected void move_previous( )
      {
         RcdFound8 = 0;
         /* Using cursor T000711 */
         pr_default.execute(9, new Object[] {A29FacturasCodigo});
         if ( (pr_default.getStatus(9) != 101) )
         {
            while ( (pr_default.getStatus(9) != 101) && ( ( T000711_A29FacturasCodigo[0] > A29FacturasCodigo ) ) )
            {
               pr_default.readNext(9);
            }
            if ( (pr_default.getStatus(9) != 101) && ( ( T000711_A29FacturasCodigo[0] < A29FacturasCodigo ) ) )
            {
               A29FacturasCodigo = T000711_A29FacturasCodigo[0];
               AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
               RcdFound8 = 1;
            }
         }
         pr_default.close(9);
      }

      protected void btn_enter( )
      {
         nKeyPressed = 1;
         GetKey078( ) ;
         if ( IsIns( ) )
         {
            /* Insert record */
            GX_FocusControl = edtFacturasFecha_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
            Insert078( ) ;
            if ( AnyError == 1 )
            {
               GX_FocusControl = "";
               AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
            }
         }
         else
         {
            if ( RcdFound8 == 1 )
            {
               if ( A29FacturasCodigo != Z29FacturasCodigo )
               {
                  A29FacturasCodigo = Z29FacturasCodigo;
                  AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
                  GX_msglist.addItem(context.GetMessage( "GXM_getbeforeupd", ""), "CandidateKeyNotFound", 1, "FACTURASCODIGO");
                  AnyError = 1;
                  GX_FocusControl = edtFacturasCodigo_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
               }
               else if ( IsDlt( ) )
               {
                  delete( ) ;
                  AfterTrn( ) ;
                  GX_FocusControl = edtFacturasFecha_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
               }
               else
               {
                  /* Update record */
                  Update078( ) ;
                  GX_FocusControl = edtFacturasFecha_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
               }
            }
            else
            {
               if ( A29FacturasCodigo != Z29FacturasCodigo )
               {
                  /* Insert record */
                  GX_FocusControl = edtFacturasFecha_Internalname;
                  AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  Insert078( ) ;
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
                     GX_msglist.addItem(context.GetMessage( "GXM_recdeleted", ""), 1, "FACTURASCODIGO");
                     AnyError = 1;
                     GX_FocusControl = edtFacturasCodigo_Internalname;
                     AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                  }
                  else
                  {
                     /* Insert record */
                     GX_FocusControl = edtFacturasFecha_Internalname;
                     AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
                     Insert078( ) ;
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
         if ( A29FacturasCodigo != Z29FacturasCodigo )
         {
            A29FacturasCodigo = Z29FacturasCodigo;
            AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
            GX_msglist.addItem(context.GetMessage( "GXM_getbeforedlt", ""), 1, "FACTURASCODIGO");
            AnyError = 1;
            GX_FocusControl = edtFacturasCodigo_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         else
         {
            delete( ) ;
            AfterTrn( ) ;
            GX_FocusControl = edtFacturasFecha_Internalname;
            AssignAttri("", false, "GX_FocusControl", GX_FocusControl);
         }
         if ( AnyError != 0 )
         {
         }
      }

      protected void CheckOptimisticConcurrency078( )
      {
         if ( ! IsIns( ) )
         {
            /* Using cursor T00072 */
            pr_default.execute(0, new Object[] {A29FacturasCodigo});
            if ( (pr_default.getStatus(0) == 103) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_lock", new   object[]  {"Facturas"}), "RecordIsLocked", 1, "");
               AnyError = 1;
               return  ;
            }
            if ( (pr_default.getStatus(0) == 101) || ( DateTimeUtil.ResetTime ( Z30FacturasFecha ) != DateTimeUtil.ResetTime ( T00072_A30FacturasFecha[0] ) ) || ( Z31FacturasTotal != T00072_A31FacturasTotal[0] ) || ( Z18ClientesDocumento != T00072_A18ClientesDocumento[0] ) || ( Z12EmpleadosCodigo != T00072_A12EmpleadosCodigo[0] ) )
            {
               if ( DateTimeUtil.ResetTime ( Z30FacturasFecha ) != DateTimeUtil.ResetTime ( T00072_A30FacturasFecha[0] ) )
               {
                  GXUtil.WriteLog("facturas:[seudo value changed for attri]"+"FacturasFecha");
                  GXUtil.WriteLogRaw("Old: ",Z30FacturasFecha);
                  GXUtil.WriteLogRaw("Current: ",T00072_A30FacturasFecha[0]);
               }
               if ( Z31FacturasTotal != T00072_A31FacturasTotal[0] )
               {
                  GXUtil.WriteLog("facturas:[seudo value changed for attri]"+"FacturasTotal");
                  GXUtil.WriteLogRaw("Old: ",Z31FacturasTotal);
                  GXUtil.WriteLogRaw("Current: ",T00072_A31FacturasTotal[0]);
               }
               if ( Z18ClientesDocumento != T00072_A18ClientesDocumento[0] )
               {
                  GXUtil.WriteLog("facturas:[seudo value changed for attri]"+"ClientesDocumento");
                  GXUtil.WriteLogRaw("Old: ",Z18ClientesDocumento);
                  GXUtil.WriteLogRaw("Current: ",T00072_A18ClientesDocumento[0]);
               }
               if ( Z12EmpleadosCodigo != T00072_A12EmpleadosCodigo[0] )
               {
                  GXUtil.WriteLog("facturas:[seudo value changed for attri]"+"EmpleadosCodigo");
                  GXUtil.WriteLogRaw("Old: ",Z12EmpleadosCodigo);
                  GXUtil.WriteLogRaw("Current: ",T00072_A12EmpleadosCodigo[0]);
               }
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
                     /* Using cursor T000712 */
                     pr_default.execute(10, new Object[] {A30FacturasFecha, A31FacturasTotal, A18ClientesDocumento, A12EmpleadosCodigo});
                     A29FacturasCodigo = T000712_A29FacturasCodigo[0];
                     AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
                     pr_default.close(10);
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
                           ResetCaption070( ) ;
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
                     /* Using cursor T000713 */
                     pr_default.execute(11, new Object[] {A30FacturasFecha, A31FacturasTotal, A18ClientesDocumento, A12EmpleadosCodigo, A29FacturasCodigo});
                     pr_default.close(11);
                     pr_default.SmartCacheProvider.SetUpdated("Facturas");
                     if ( (pr_default.getStatus(11) == 103) )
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
            EndLevel078( ) ;
         }
         CloseExtendedTableCursors078( ) ;
      }

      protected void DeferredUpdate078( )
      {
      }

      protected void delete( )
      {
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
                  /* Using cursor T000714 */
                  pr_default.execute(12, new Object[] {A29FacturasCodigo});
                  pr_default.close(12);
                  pr_default.SmartCacheProvider.SetUpdated("Facturas");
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
         sMode8 = Gx_mode;
         Gx_mode = "DLT";
         AssignAttri("", false, "Gx_mode", Gx_mode);
         EndLevel078( ) ;
         Gx_mode = sMode8;
         AssignAttri("", false, "Gx_mode", Gx_mode);
      }

      protected void OnDeleteControls078( )
      {
         standaloneModal( ) ;
         if ( AnyError == 0 )
         {
            /* Delete mode formulas */
            AV14Pgmname = "Facturas";
            AssignAttri("", false, "AV14Pgmname", AV14Pgmname);
            /* Using cursor T000715 */
            pr_default.execute(13, new Object[] {A18ClientesDocumento});
            A19ClientesNombres = T000715_A19ClientesNombres[0];
            AssignAttri("", false, "A19ClientesNombres", A19ClientesNombres);
            pr_default.close(13);
            /* Using cursor T000716 */
            pr_default.execute(14, new Object[] {A12EmpleadosCodigo});
            A13EmpleadosNombres = T000716_A13EmpleadosNombres[0];
            AssignAttri("", false, "A13EmpleadosNombres", A13EmpleadosNombres);
            pr_default.close(14);
         }
         if ( AnyError == 0 )
         {
            /* Using cursor T000717 */
            pr_default.execute(15, new Object[] {A29FacturasCodigo});
            if ( (pr_default.getStatus(15) != 101) )
            {
               GX_msglist.addItem(context.GetMessage( "GXM_del", new   object[]  {"Detalle Factura"}), "CannotDeleteReferencedRecord", 1, "");
               AnyError = 1;
            }
            pr_default.close(15);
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
            pr_default.close(1);
            pr_default.close(13);
            pr_default.close(14);
            context.CommitDataStores("facturas",pr_default);
            if ( AnyError == 0 )
            {
               ConfirmValues070( ) ;
            }
            /* After transaction rules */
            /* Execute 'After Trn' event if defined. */
            trnEnded = 1;
         }
         else
         {
            pr_default.close(1);
            pr_default.close(13);
            pr_default.close(14);
            context.RollbackDataStores("facturas",pr_default);
         }
         IsModified = 0;
         if ( AnyError != 0 )
         {
            context.wjLoc = "";
            context.nUserReturn = 0;
         }
      }

      public void ScanStart078( )
      {
         /* Scan By routine */
         /* Using cursor T000718 */
         pr_default.execute(16);
         RcdFound8 = 0;
         if ( (pr_default.getStatus(16) != 101) )
         {
            RcdFound8 = 1;
            A29FacturasCodigo = T000718_A29FacturasCodigo[0];
            AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
         }
         /* Load Subordinate Levels */
      }

      protected void ScanNext078( )
      {
         /* Scan next routine */
         pr_default.readNext(16);
         RcdFound8 = 0;
         if ( (pr_default.getStatus(16) != 101) )
         {
            RcdFound8 = 1;
            A29FacturasCodigo = T000718_A29FacturasCodigo[0];
            AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
         }
      }

      protected void ScanEnd078( )
      {
         pr_default.close(16);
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
         edtFacturasCodigo_Enabled = 0;
         AssignProp("", false, edtFacturasCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtFacturasCodigo_Enabled), 5, 0), true);
         edtFacturasFecha_Enabled = 0;
         AssignProp("", false, edtFacturasFecha_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtFacturasFecha_Enabled), 5, 0), true);
         edtFacturasTotal_Enabled = 0;
         AssignProp("", false, edtFacturasTotal_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtFacturasTotal_Enabled), 5, 0), true);
         edtClientesDocumento_Enabled = 0;
         AssignProp("", false, edtClientesDocumento_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtClientesDocumento_Enabled), 5, 0), true);
         edtClientesNombres_Enabled = 0;
         AssignProp("", false, edtClientesNombres_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtClientesNombres_Enabled), 5, 0), true);
         edtEmpleadosCodigo_Enabled = 0;
         AssignProp("", false, edtEmpleadosCodigo_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtEmpleadosCodigo_Enabled), 5, 0), true);
         edtEmpleadosNombres_Enabled = 0;
         AssignProp("", false, edtEmpleadosNombres_Internalname, "Enabled", StringUtil.LTrimStr( (decimal)(edtEmpleadosNombres_Enabled), 5, 0), true);
      }

      protected void send_integrity_lvl_hashes078( )
      {
      }

      protected void assign_properties_default( )
      {
      }

      protected void ConfirmValues070( )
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
         context.AddJavascriptSource("calendar.js", "?"+context.GetBuildNumber( 219440), false, true);
         context.AddJavascriptSource("calendar-setup.js", "?"+context.GetBuildNumber( 219440), false, true);
         context.AddJavascriptSource("calendar-en.js", "?"+context.GetBuildNumber( 219440), false, true);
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
         context.WriteHtmlTextNl( "<form id=\"MAINFORM\" autocomplete=\"off\" name=\"MAINFORM\" method=\"post\" tabindex=-1  class=\"form-horizontal Form\" data-gx-class=\"form-horizontal Form\" novalidate action=\""+formatLink("facturas.aspx", new object[] {UrlEncode(StringUtil.RTrim(Gx_mode)),UrlEncode(StringUtil.LTrimStr(AV7FacturasCodigo,8,0))}, new string[] {"Gx_mode","FacturasCodigo"}) +"\">") ;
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
         forbiddenHiddens.Add("hshsalt", "hsh"+"Facturas");
         forbiddenHiddens.Add("FacturasCodigo", context.localUtil.Format( (decimal)(A29FacturasCodigo), "ZZZZZZZ9"));
         forbiddenHiddens.Add("Gx_mode", StringUtil.RTrim( context.localUtil.Format( Gx_mode, "@!")));
         GxWebStd.gx_hidden_field( context, "hsh", GetEncryptedHash( forbiddenHiddens.ToString(), GXKey));
         GXUtil.WriteLogInfo("facturas:[ SendSecurityCheck value for]"+forbiddenHiddens.ToJSonString());
      }

      protected void SendCloseFormHiddens( )
      {
         /* Send hidden variables. */
         /* Send saved values. */
         send_integrity_footer_hashes( ) ;
         GxWebStd.gx_hidden_field( context, "Z29FacturasCodigo", StringUtil.LTrim( StringUtil.NToC( (decimal)(Z29FacturasCodigo), 8, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "Z30FacturasFecha", context.localUtil.DToC( Z30FacturasFecha, 0, "/"));
         GxWebStd.gx_hidden_field( context, "Z31FacturasTotal", StringUtil.LTrim( StringUtil.NToC( Z31FacturasTotal, 9, 2, ".", "")));
         GxWebStd.gx_hidden_field( context, "Z18ClientesDocumento", StringUtil.LTrim( StringUtil.NToC( (decimal)(Z18ClientesDocumento), 8, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "Z12EmpleadosCodigo", StringUtil.LTrim( StringUtil.NToC( (decimal)(Z12EmpleadosCodigo), 8, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "IsConfirmed", StringUtil.LTrim( StringUtil.NToC( (decimal)(IsConfirmed), 4, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "IsModified", StringUtil.LTrim( StringUtil.NToC( (decimal)(IsModified), 4, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "Mode", StringUtil.RTrim( Gx_mode));
         GxWebStd.gx_hidden_field( context, "gxhash_Mode", GetSecureSignedToken( "", StringUtil.RTrim( context.localUtil.Format( Gx_mode, "@!")), context));
         GxWebStd.gx_hidden_field( context, "N18ClientesDocumento", StringUtil.LTrim( StringUtil.NToC( (decimal)(A18ClientesDocumento), 8, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "N12EmpleadosCodigo", StringUtil.LTrim( StringUtil.NToC( (decimal)(A12EmpleadosCodigo), 8, 0, ".", "")));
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
         GxWebStd.gx_hidden_field( context, "vFACTURASCODIGO", StringUtil.LTrim( StringUtil.NToC( (decimal)(AV7FacturasCodigo), 8, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "gxhash_vFACTURASCODIGO", GetSecureSignedToken( "", context.localUtil.Format( (decimal)(AV7FacturasCodigo), "ZZZZZZZ9"), context));
         GxWebStd.gx_hidden_field( context, "vINSERT_CLIENTESDOCUMENTO", StringUtil.LTrim( StringUtil.NToC( (decimal)(AV11Insert_ClientesDocumento), 8, 0, ".", "")));
         GxWebStd.gx_hidden_field( context, "vINSERT_EMPLEADOSCODIGO", StringUtil.LTrim( StringUtil.NToC( (decimal)(AV12Insert_EmpleadosCodigo), 8, 0, ".", "")));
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
         return formatLink("facturas.aspx", new object[] {UrlEncode(StringUtil.RTrim(Gx_mode)),UrlEncode(StringUtil.LTrimStr(AV7FacturasCodigo,8,0))}, new string[] {"Gx_mode","FacturasCodigo"})  ;
      }

      public override string GetPgmname( )
      {
         return "Facturas" ;
      }

      public override string GetPgmdesc( )
      {
         return "Facturas" ;
      }

      protected void InitializeNonKey078( )
      {
         A18ClientesDocumento = 0;
         AssignAttri("", false, "A18ClientesDocumento", StringUtil.LTrimStr( (decimal)(A18ClientesDocumento), 8, 0));
         A12EmpleadosCodigo = 0;
         AssignAttri("", false, "A12EmpleadosCodigo", StringUtil.LTrimStr( (decimal)(A12EmpleadosCodigo), 8, 0));
         A30FacturasFecha = DateTime.MinValue;
         AssignAttri("", false, "A30FacturasFecha", context.localUtil.Format(A30FacturasFecha, "99/99/99"));
         A31FacturasTotal = 0;
         AssignAttri("", false, "A31FacturasTotal", StringUtil.LTrimStr( A31FacturasTotal, 9, 2));
         A19ClientesNombres = "";
         AssignAttri("", false, "A19ClientesNombres", A19ClientesNombres);
         A13EmpleadosNombres = "";
         AssignAttri("", false, "A13EmpleadosNombres", A13EmpleadosNombres);
         Z30FacturasFecha = DateTime.MinValue;
         Z31FacturasTotal = 0;
         Z18ClientesDocumento = 0;
         Z12EmpleadosCodigo = 0;
      }

      protected void InitAll078( )
      {
         A29FacturasCodigo = 0;
         AssignAttri("", false, "A29FacturasCodigo", StringUtil.LTrimStr( (decimal)(A29FacturasCodigo), 8, 0));
         InitializeNonKey078( ) ;
      }

      protected void StandaloneModalInsert( )
      {
      }

      protected void define_styles( )
      {
         AddStyleSheetFile("calendar-system.css", "");
         AddThemeStyleSheetFile("", context.GetTheme( )+".css", "?"+GetCacheInvalidationToken( ));
         bool outputEnabled = isOutputEnabled( );
         if ( context.isSpaRequest( ) )
         {
            enableOutput();
         }
         idxLst = 1;
         while ( idxLst <= Form.Jscriptsrc.Count )
         {
            context.AddJavascriptSource(StringUtil.RTrim( ((string)Form.Jscriptsrc.Item(idxLst))), "?2025111123264495", true, true);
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
         context.AddJavascriptSource("facturas.js", "?2025111123264495", false, true);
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
         edtFacturasCodigo_Internalname = "FACTURASCODIGO";
         edtFacturasFecha_Internalname = "FACTURASFECHA";
         edtFacturasTotal_Internalname = "FACTURASTOTAL";
         edtClientesDocumento_Internalname = "CLIENTESDOCUMENTO";
         edtClientesNombres_Internalname = "CLIENTESNOMBRES";
         edtEmpleadosCodigo_Internalname = "EMPLEADOSCODIGO";
         edtEmpleadosNombres_Internalname = "EMPLEADOSNOMBRES";
         divFormcontainer_Internalname = "FORMCONTAINER";
         bttBtn_enter_Internalname = "BTN_ENTER";
         bttBtn_cancel_Internalname = "BTN_CANCEL";
         bttBtn_delete_Internalname = "BTN_DELETE";
         divMaintable_Internalname = "MAINTABLE";
         Form.Internalname = "FORM";
         imgprompt_18_Internalname = "PROMPT_18";
         imgprompt_12_Internalname = "PROMPT_12";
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
         Form.Caption = "Facturas";
         bttBtn_delete_Enabled = 0;
         bttBtn_delete_Visible = 1;
         bttBtn_cancel_Visible = 1;
         bttBtn_enter_Tooltiptext = "Confirm";
         bttBtn_enter_Caption = "Confirm";
         bttBtn_enter_Enabled = 1;
         bttBtn_enter_Visible = 1;
         edtEmpleadosNombres_Jsonclick = "";
         edtEmpleadosNombres_Enabled = 0;
         imgprompt_12_Visible = 1;
         imgprompt_12_Link = "";
         edtEmpleadosCodigo_Jsonclick = "";
         edtEmpleadosCodigo_Enabled = 1;
         edtClientesNombres_Jsonclick = "";
         edtClientesNombres_Enabled = 0;
         imgprompt_18_Visible = 1;
         imgprompt_18_Link = "";
         edtClientesDocumento_Jsonclick = "";
         edtClientesDocumento_Enabled = 1;
         edtFacturasTotal_Jsonclick = "";
         edtFacturasTotal_Enabled = 1;
         edtFacturasFecha_Jsonclick = "";
         edtFacturasFecha_Enabled = 1;
         edtFacturasCodigo_Jsonclick = "";
         edtFacturasCodigo_Enabled = 0;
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

      public void Valid_Facturasfecha( )
      {
         if ( ! ( (DateTime.MinValue==A30FacturasFecha) || ( DateTimeUtil.ResetTime ( A30FacturasFecha ) >= DateTimeUtil.ResetTime ( context.localUtil.YMDToD( 1753, 1, 1) ) ) ) )
         {
            GX_msglist.addItem("Field Facturas Fecha is out of range", "OutOfRange", 1, "FACTURASFECHA");
            AnyError = 1;
            GX_FocusControl = edtFacturasFecha_Internalname;
         }
         if ( DateTimeUtil.ResetTime ( A30FacturasFecha ) < DateTimeUtil.ResetTime ( DateTimeUtil.Today( context) ) )
         {
            GX_msglist.addItem("La fecha no puede ser anterior a hoy", 1, "FACTURASFECHA");
            AnyError = 1;
            GX_FocusControl = edtFacturasFecha_Internalname;
         }
         dynload_actions( ) ;
         /*  Sending validation outputs */
      }

      public void Valid_Clientesdocumento( )
      {
         /* Using cursor T000715 */
         pr_default.execute(13, new Object[] {A18ClientesDocumento});
         if ( (pr_default.getStatus(13) == 101) )
         {
            GX_msglist.addItem("No matching 'Clientes'.", "ForeignKeyNotFound", 1, "CLIENTESDOCUMENTO");
            AnyError = 1;
            GX_FocusControl = edtClientesDocumento_Internalname;
         }
         A19ClientesNombres = T000715_A19ClientesNombres[0];
         pr_default.close(13);
         dynload_actions( ) ;
         /*  Sending validation outputs */
         AssignAttri("", false, "A19ClientesNombres", StringUtil.RTrim( A19ClientesNombres));
      }

      public void Valid_Empleadoscodigo( )
      {
         /* Using cursor T000716 */
         pr_default.execute(14, new Object[] {A12EmpleadosCodigo});
         if ( (pr_default.getStatus(14) == 101) )
         {
            GX_msglist.addItem("No matching 'Empleados'.", "ForeignKeyNotFound", 1, "EMPLEADOSCODIGO");
            AnyError = 1;
            GX_FocusControl = edtEmpleadosCodigo_Internalname;
         }
         A13EmpleadosNombres = T000716_A13EmpleadosNombres[0];
         pr_default.close(14);
         dynload_actions( ) ;
         /*  Sending validation outputs */
         AssignAttri("", false, "A13EmpleadosNombres", StringUtil.RTrim( A13EmpleadosNombres));
      }

      public override bool SupportAjaxEvent( )
      {
         return true ;
      }

      public override void InitializeDynEvents( )
      {
         setEventMetadata("ENTER","""{"handler":"UserMainFullajax","iparms":[{"postForm":true},{"av":"Gx_mode","fld":"vMODE","pic":"@!","hsh":true},{"av":"AV7FacturasCodigo","fld":"vFACTURASCODIGO","pic":"ZZZZZZZ9","hsh":true}]}""");
         setEventMetadata("REFRESH","""{"handler":"Refresh","iparms":[{"av":"Gx_mode","fld":"vMODE","pic":"@!","hsh":true},{"av":"AV9TrnContext","fld":"vTRNCONTEXT","hsh":true},{"av":"AV7FacturasCodigo","fld":"vFACTURASCODIGO","pic":"ZZZZZZZ9","hsh":true},{"av":"A29FacturasCodigo","fld":"FACTURASCODIGO","pic":"ZZZZZZZ9"}]}""");
         setEventMetadata("AFTER TRN","""{"handler":"E12072","iparms":[{"av":"Gx_mode","fld":"vMODE","pic":"@!","hsh":true},{"av":"AV9TrnContext","fld":"vTRNCONTEXT","hsh":true}]}""");
         setEventMetadata("VALID_FACTURASCODIGO","""{"handler":"Valid_Facturascodigo","iparms":[]}""");
         setEventMetadata("VALID_FACTURASFECHA","""{"handler":"Valid_Facturasfecha","iparms":[{"av":"A30FacturasFecha","fld":"FACTURASFECHA"}]}""");
         setEventMetadata("VALID_CLIENTESDOCUMENTO","""{"handler":"Valid_Clientesdocumento","iparms":[{"av":"A18ClientesDocumento","fld":"CLIENTESDOCUMENTO","pic":"ZZZZZZZ9"},{"av":"A19ClientesNombres","fld":"CLIENTESNOMBRES"}]""");
         setEventMetadata("VALID_CLIENTESDOCUMENTO",""","oparms":[{"av":"A19ClientesNombres","fld":"CLIENTESNOMBRES"}]}""");
         setEventMetadata("VALID_EMPLEADOSCODIGO","""{"handler":"Valid_Empleadoscodigo","iparms":[{"av":"A12EmpleadosCodigo","fld":"EMPLEADOSCODIGO","pic":"ZZZZZZZ9"},{"av":"A13EmpleadosNombres","fld":"EMPLEADOSNOMBRES"}]""");
         setEventMetadata("VALID_EMPLEADOSCODIGO",""","oparms":[{"av":"A13EmpleadosNombres","fld":"EMPLEADOSNOMBRES"}]}""");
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
         pr_default.close(13);
         pr_default.close(14);
      }

      public override void initialize( )
      {
         sPrefix = "";
         wcpOGx_mode = "";
         Z30FacturasFecha = DateTime.MinValue;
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
         A30FacturasFecha = DateTime.MinValue;
         imgprompt_18_gximage = "";
         sImgUrl = "";
         A19ClientesNombres = "";
         imgprompt_12_gximage = "";
         A13EmpleadosNombres = "";
         bttBtn_enter_Jsonclick = "";
         bttBtn_cancel_Jsonclick = "";
         bttBtn_delete_Jsonclick = "";
         AV14Pgmname = "";
         forbiddenHiddens = new GXProperties();
         hsh = "";
         sMode8 = "";
         sEvt = "";
         EvtGridId = "";
         EvtRowId = "";
         sEvtType = "";
         endTrnMsgTxt = "";
         endTrnMsgCod = "";
         AV9TrnContext = new GeneXus.Programs.general.ui.SdtTransactionContext(context);
         AV10WebSession = context.GetSession();
         AV13TrnContextAtt = new GeneXus.Programs.general.ui.SdtTransactionContext_Attribute(context);
         Z19ClientesNombres = "";
         Z13EmpleadosNombres = "";
         T00075_A13EmpleadosNombres = new string[] {""} ;
         T00074_A19ClientesNombres = new string[] {""} ;
         T00076_A29FacturasCodigo = new int[1] ;
         T00076_A30FacturasFecha = new DateTime[] {DateTime.MinValue} ;
         T00076_A31FacturasTotal = new decimal[1] ;
         T00076_A19ClientesNombres = new string[] {""} ;
         T00076_A13EmpleadosNombres = new string[] {""} ;
         T00076_A18ClientesDocumento = new int[1] ;
         T00076_A12EmpleadosCodigo = new int[1] ;
         T00077_A19ClientesNombres = new string[] {""} ;
         T00078_A13EmpleadosNombres = new string[] {""} ;
         T00079_A29FacturasCodigo = new int[1] ;
         T00073_A29FacturasCodigo = new int[1] ;
         T00073_A30FacturasFecha = new DateTime[] {DateTime.MinValue} ;
         T00073_A31FacturasTotal = new decimal[1] ;
         T00073_A18ClientesDocumento = new int[1] ;
         T00073_A12EmpleadosCodigo = new int[1] ;
         T000710_A29FacturasCodigo = new int[1] ;
         T000711_A29FacturasCodigo = new int[1] ;
         T00072_A29FacturasCodigo = new int[1] ;
         T00072_A30FacturasFecha = new DateTime[] {DateTime.MinValue} ;
         T00072_A31FacturasTotal = new decimal[1] ;
         T00072_A18ClientesDocumento = new int[1] ;
         T00072_A12EmpleadosCodigo = new int[1] ;
         T000712_A29FacturasCodigo = new int[1] ;
         T000715_A19ClientesNombres = new string[] {""} ;
         T000716_A13EmpleadosNombres = new string[] {""} ;
         T000717_A32DetalleFacturaCodigo = new int[1] ;
         T000718_A29FacturasCodigo = new int[1] ;
         sDynURL = "";
         FormProcess = "";
         bodyStyle = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.facturas__default(),
            new Object[][] {
                new Object[] {
               T00072_A29FacturasCodigo, T00072_A30FacturasFecha, T00072_A31FacturasTotal, T00072_A18ClientesDocumento, T00072_A12EmpleadosCodigo
               }
               , new Object[] {
               T00073_A29FacturasCodigo, T00073_A30FacturasFecha, T00073_A31FacturasTotal, T00073_A18ClientesDocumento, T00073_A12EmpleadosCodigo
               }
               , new Object[] {
               T00074_A19ClientesNombres
               }
               , new Object[] {
               T00075_A13EmpleadosNombres
               }
               , new Object[] {
               T00076_A29FacturasCodigo, T00076_A30FacturasFecha, T00076_A31FacturasTotal, T00076_A19ClientesNombres, T00076_A13EmpleadosNombres, T00076_A18ClientesDocumento, T00076_A12EmpleadosCodigo
               }
               , new Object[] {
               T00077_A19ClientesNombres
               }
               , new Object[] {
               T00078_A13EmpleadosNombres
               }
               , new Object[] {
               T00079_A29FacturasCodigo
               }
               , new Object[] {
               T000710_A29FacturasCodigo
               }
               , new Object[] {
               T000711_A29FacturasCodigo
               }
               , new Object[] {
               T000712_A29FacturasCodigo
               }
               , new Object[] {
               }
               , new Object[] {
               }
               , new Object[] {
               T000715_A19ClientesNombres
               }
               , new Object[] {
               T000716_A13EmpleadosNombres
               }
               , new Object[] {
               T000717_A32DetalleFacturaCodigo
               }
               , new Object[] {
               T000718_A29FacturasCodigo
               }
            }
         );
         AV14Pgmname = "Facturas";
      }

      private short GxWebError ;
      private short gxcookieaux ;
      private short AnyError ;
      private short IsModified ;
      private short IsConfirmed ;
      private short nKeyPressed ;
      private short RcdFound8 ;
      private short Gx_BScreen ;
      private short gxajaxcallmode ;
      private int wcpOAV7FacturasCodigo ;
      private int Z29FacturasCodigo ;
      private int Z18ClientesDocumento ;
      private int Z12EmpleadosCodigo ;
      private int N18ClientesDocumento ;
      private int N12EmpleadosCodigo ;
      private int A18ClientesDocumento ;
      private int A12EmpleadosCodigo ;
      private int AV7FacturasCodigo ;
      private int trnEnded ;
      private int bttBtn_first_Visible ;
      private int bttBtn_previous_Visible ;
      private int bttBtn_next_Visible ;
      private int bttBtn_last_Visible ;
      private int bttBtn_select_Visible ;
      private int A29FacturasCodigo ;
      private int edtFacturasCodigo_Enabled ;
      private int edtFacturasFecha_Enabled ;
      private int edtFacturasTotal_Enabled ;
      private int edtClientesDocumento_Enabled ;
      private int imgprompt_18_Visible ;
      private int edtClientesNombres_Enabled ;
      private int edtEmpleadosCodigo_Enabled ;
      private int imgprompt_12_Visible ;
      private int edtEmpleadosNombres_Enabled ;
      private int bttBtn_enter_Visible ;
      private int bttBtn_enter_Enabled ;
      private int bttBtn_cancel_Visible ;
      private int bttBtn_delete_Visible ;
      private int bttBtn_delete_Enabled ;
      private int AV11Insert_ClientesDocumento ;
      private int AV12Insert_EmpleadosCodigo ;
      private int AV15GXV1 ;
      private int idxLst ;
      private decimal Z31FacturasTotal ;
      private decimal A31FacturasTotal ;
      private string sPrefix ;
      private string wcpOGx_mode ;
      private string gxfirstwebparm ;
      private string gxfirstwebparm_bkp ;
      private string Gx_mode ;
      private string GXKey ;
      private string PreviousTooltip ;
      private string PreviousCaption ;
      private string GX_FocusControl ;
      private string edtFacturasFecha_Internalname ;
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
      private string edtFacturasCodigo_Internalname ;
      private string edtFacturasCodigo_Jsonclick ;
      private string edtFacturasFecha_Jsonclick ;
      private string edtFacturasTotal_Internalname ;
      private string edtFacturasTotal_Jsonclick ;
      private string edtClientesDocumento_Internalname ;
      private string edtClientesDocumento_Jsonclick ;
      private string imgprompt_18_gximage ;
      private string sImgUrl ;
      private string imgprompt_18_Internalname ;
      private string imgprompt_18_Link ;
      private string edtClientesNombres_Internalname ;
      private string A19ClientesNombres ;
      private string edtClientesNombres_Jsonclick ;
      private string edtEmpleadosCodigo_Internalname ;
      private string edtEmpleadosCodigo_Jsonclick ;
      private string imgprompt_12_gximage ;
      private string imgprompt_12_Internalname ;
      private string imgprompt_12_Link ;
      private string edtEmpleadosNombres_Internalname ;
      private string A13EmpleadosNombres ;
      private string edtEmpleadosNombres_Jsonclick ;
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
      private string sMode8 ;
      private string sEvt ;
      private string EvtGridId ;
      private string EvtRowId ;
      private string sEvtType ;
      private string endTrnMsgTxt ;
      private string endTrnMsgCod ;
      private string Z19ClientesNombres ;
      private string Z13EmpleadosNombres ;
      private string sDynURL ;
      private string FormProcess ;
      private string bodyStyle ;
      private DateTime Z30FacturasFecha ;
      private DateTime A30FacturasFecha ;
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
      private string[] T00075_A13EmpleadosNombres ;
      private string[] T00074_A19ClientesNombres ;
      private int[] T00076_A29FacturasCodigo ;
      private DateTime[] T00076_A30FacturasFecha ;
      private decimal[] T00076_A31FacturasTotal ;
      private string[] T00076_A19ClientesNombres ;
      private string[] T00076_A13EmpleadosNombres ;
      private int[] T00076_A18ClientesDocumento ;
      private int[] T00076_A12EmpleadosCodigo ;
      private string[] T00077_A19ClientesNombres ;
      private string[] T00078_A13EmpleadosNombres ;
      private int[] T00079_A29FacturasCodigo ;
      private int[] T00073_A29FacturasCodigo ;
      private DateTime[] T00073_A30FacturasFecha ;
      private decimal[] T00073_A31FacturasTotal ;
      private int[] T00073_A18ClientesDocumento ;
      private int[] T00073_A12EmpleadosCodigo ;
      private int[] T000710_A29FacturasCodigo ;
      private int[] T000711_A29FacturasCodigo ;
      private int[] T00072_A29FacturasCodigo ;
      private DateTime[] T00072_A30FacturasFecha ;
      private decimal[] T00072_A31FacturasTotal ;
      private int[] T00072_A18ClientesDocumento ;
      private int[] T00072_A12EmpleadosCodigo ;
      private int[] T000712_A29FacturasCodigo ;
      private string[] T000715_A19ClientesNombres ;
      private string[] T000716_A13EmpleadosNombres ;
      private int[] T000717_A32DetalleFacturaCodigo ;
      private int[] T000718_A29FacturasCodigo ;
   }

   public class facturas__default : DataStoreHelperBase, IDataStoreHelper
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
         ,new ForEachCursor(def[16])
       };
    }

    private static CursorDef[] def;
    private void cursorDefinitions( )
    {
       if ( def == null )
       {
          Object[] prmT00072;
          prmT00072 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmT00073;
          prmT00073 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmT00074;
          prmT00074 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmT00075;
          prmT00075 = new Object[] {
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          Object[] prmT00076;
          prmT00076 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmT00077;
          prmT00077 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmT00078;
          prmT00078 = new Object[] {
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          Object[] prmT00079;
          prmT00079 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmT000710;
          prmT000710 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmT000711;
          prmT000711 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmT000712;
          prmT000712 = new Object[] {
          new ParDef("@FacturasFecha",GXType.Date,8,0) ,
          new ParDef("@FacturasTotal",GXType.Decimal,9,2) ,
          new ParDef("@ClientesDocumento",GXType.Int32,8,0) ,
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          Object[] prmT000713;
          prmT000713 = new Object[] {
          new ParDef("@FacturasFecha",GXType.Date,8,0) ,
          new ParDef("@FacturasTotal",GXType.Decimal,9,2) ,
          new ParDef("@ClientesDocumento",GXType.Int32,8,0) ,
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0) ,
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmT000714;
          prmT000714 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmT000715;
          prmT000715 = new Object[] {
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          Object[] prmT000716;
          prmT000716 = new Object[] {
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          Object[] prmT000717;
          prmT000717 = new Object[] {
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          Object[] prmT000718;
          prmT000718 = new Object[] {
          };
          def= new CursorDef[] {
              new CursorDef("T00072", "SELECT [FacturasCodigo], [FacturasFecha], [FacturasTotal], [ClientesDocumento], [EmpleadosCodigo] FROM [Facturas] WITH (UPDLOCK) WHERE [FacturasCodigo] = @FacturasCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00072,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00073", "SELECT [FacturasCodigo], [FacturasFecha], [FacturasTotal], [ClientesDocumento], [EmpleadosCodigo] FROM [Facturas] WHERE [FacturasCodigo] = @FacturasCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00073,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00074", "SELECT [ClientesNombres] FROM [Clientes] WHERE [ClientesDocumento] = @ClientesDocumento ",true, GxErrorMask.GX_NOMASK, false, this,prmT00074,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00075", "SELECT [EmpleadosNombres] FROM [Empleados] WHERE [EmpleadosCodigo] = @EmpleadosCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00075,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00076", "SELECT TM1.[FacturasCodigo], TM1.[FacturasFecha], TM1.[FacturasTotal], T2.[ClientesNombres], T3.[EmpleadosNombres], TM1.[ClientesDocumento], TM1.[EmpleadosCodigo] FROM (([Facturas] TM1 INNER JOIN [Clientes] T2 ON T2.[ClientesDocumento] = TM1.[ClientesDocumento]) INNER JOIN [Empleados] T3 ON T3.[EmpleadosCodigo] = TM1.[EmpleadosCodigo]) WHERE TM1.[FacturasCodigo] = @FacturasCodigo ORDER BY TM1.[FacturasCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmT00076,100, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00077", "SELECT [ClientesNombres] FROM [Clientes] WHERE [ClientesDocumento] = @ClientesDocumento ",true, GxErrorMask.GX_NOMASK, false, this,prmT00077,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00078", "SELECT [EmpleadosNombres] FROM [Empleados] WHERE [EmpleadosCodigo] = @EmpleadosCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT00078,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T00079", "SELECT [FacturasCodigo] FROM [Facturas] WHERE [FacturasCodigo] = @FacturasCodigo  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmT00079,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T000710", "SELECT TOP 1 [FacturasCodigo] FROM [Facturas] WHERE ( [FacturasCodigo] > @FacturasCodigo) ORDER BY [FacturasCodigo]  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmT000710,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("T000711", "SELECT TOP 1 [FacturasCodigo] FROM [Facturas] WHERE ( [FacturasCodigo] < @FacturasCodigo) ORDER BY [FacturasCodigo] DESC  OPTION (FAST 1)",true, GxErrorMask.GX_NOMASK, false, this,prmT000711,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("T000712", "INSERT INTO [Facturas]([FacturasFecha], [FacturasTotal], [ClientesDocumento], [EmpleadosCodigo]) VALUES(@FacturasFecha, @FacturasTotal, @ClientesDocumento, @EmpleadosCodigo); SELECT SCOPE_IDENTITY()",true, GxErrorMask.GX_NOMASK, false, this,prmT000712,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("T000713", "UPDATE [Facturas] SET [FacturasFecha]=@FacturasFecha, [FacturasTotal]=@FacturasTotal, [ClientesDocumento]=@ClientesDocumento, [EmpleadosCodigo]=@EmpleadosCodigo  WHERE [FacturasCodigo] = @FacturasCodigo", GxErrorMask.GX_NOMASK,prmT000713)
             ,new CursorDef("T000714", "DELETE FROM [Facturas]  WHERE [FacturasCodigo] = @FacturasCodigo", GxErrorMask.GX_NOMASK,prmT000714)
             ,new CursorDef("T000715", "SELECT [ClientesNombres] FROM [Clientes] WHERE [ClientesDocumento] = @ClientesDocumento ",true, GxErrorMask.GX_NOMASK, false, this,prmT000715,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T000716", "SELECT [EmpleadosNombres] FROM [Empleados] WHERE [EmpleadosCodigo] = @EmpleadosCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT000716,1, GxCacheFrequency.OFF ,true,false )
             ,new CursorDef("T000717", "SELECT TOP 1 [DetalleFacturaCodigo] FROM [DetalleFactura] WHERE [FacturasCodigo] = @FacturasCodigo ",true, GxErrorMask.GX_NOMASK, false, this,prmT000717,1, GxCacheFrequency.OFF ,true,true )
             ,new CursorDef("T000718", "SELECT [FacturasCodigo] FROM [Facturas] ORDER BY [FacturasCodigo]  OPTION (FAST 100)",true, GxErrorMask.GX_NOMASK, false, this,prmT000718,100, GxCacheFrequency.OFF ,true,false )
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
                ((string[]) buf[0])[0] = rslt.getString(1, 30);
                return;
             case 6 :
                ((string[]) buf[0])[0] = rslt.getString(1, 30);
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
                ((string[]) buf[0])[0] = rslt.getString(1, 30);
                return;
             case 14 :
                ((string[]) buf[0])[0] = rslt.getString(1, 30);
                return;
             case 15 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
             case 16 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                return;
       }
    }

 }

}
