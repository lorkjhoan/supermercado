using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Reflection;
using System.Xml.Serialization;
using System.Runtime.Serialization;
namespace GeneXus.Programs {
   [XmlRoot(ElementName = "Facturas" )]
   [XmlType(TypeName =  "Facturas" , Namespace = "Farmacia" )]
   [Serializable]
   public class SdtFacturas : GxSilentTrnSdt
   {
      public SdtFacturas( )
      {
      }

      public SdtFacturas( IGxContext context )
      {
         this.context = context;
         constructorCallingAssembly = Assembly.GetEntryAssembly();
         initialize();
      }

      private static Hashtable mapper;
      public override string JsonMap( string value )
      {
         if ( mapper == null )
         {
            mapper = new Hashtable();
         }
         return (string)mapper[value]; ;
      }

      public void Load( int AV29FacturasCodigo )
      {
         IGxSilentTrn obj;
         obj = getTransaction();
         obj.LoadKey(new Object[] {(int)AV29FacturasCodigo});
         return  ;
      }

      public override Object[][] GetBCKey( )
      {
         return (Object[][])(new Object[][]{new Object[]{"FacturasCodigo", typeof(int)}}) ;
      }

      public override GXProperties GetMetadata( )
      {
         GXProperties metadata = new GXProperties();
         metadata.Set("Name", "Facturas");
         metadata.Set("BT", "Facturas");
         metadata.Set("PK", "[ \"FacturasCodigo\" ]");
         metadata.Set("PKAssigned", "[ \"FacturasCodigo\" ]");
         metadata.Set("FKList", "[ { \"FK\":[ \"ClientesDocumento\" ],\"FKMap\":[  ] },{ \"FK\":[ \"EmpleadosCodigo\" ],\"FKMap\":[  ] } ]");
         metadata.Set("AllowInsert", "True");
         metadata.Set("AllowUpdate", "True");
         metadata.Set("AllowDelete", "True");
         return metadata ;
      }

      public override GeneXus.Utils.GxStringCollection StateAttributes( )
      {
         GeneXus.Utils.GxStringCollection state = new GeneXus.Utils.GxStringCollection();
         state.Add("gxTpr_Mode");
         state.Add("gxTpr_Initialized");
         state.Add("gxTpr_Facturascodigo_Z");
         state.Add("gxTpr_Facturasfecha_Z_Nullable");
         state.Add("gxTpr_Facturastotal_Z");
         state.Add("gxTpr_Clientesdocumento_Z");
         state.Add("gxTpr_Clientesnombres_Z");
         state.Add("gxTpr_Empleadoscodigo_Z");
         state.Add("gxTpr_Empleadosnombres_Z");
         return state ;
      }

      public override void Copy( GxUserType source )
      {
         SdtFacturas sdt;
         sdt = (SdtFacturas)(source);
         gxTv_SdtFacturas_Facturascodigo = sdt.gxTv_SdtFacturas_Facturascodigo ;
         gxTv_SdtFacturas_Facturasfecha = sdt.gxTv_SdtFacturas_Facturasfecha ;
         gxTv_SdtFacturas_Facturastotal = sdt.gxTv_SdtFacturas_Facturastotal ;
         gxTv_SdtFacturas_Clientesdocumento = sdt.gxTv_SdtFacturas_Clientesdocumento ;
         gxTv_SdtFacturas_Clientesnombres = sdt.gxTv_SdtFacturas_Clientesnombres ;
         gxTv_SdtFacturas_Empleadoscodigo = sdt.gxTv_SdtFacturas_Empleadoscodigo ;
         gxTv_SdtFacturas_Empleadosnombres = sdt.gxTv_SdtFacturas_Empleadosnombres ;
         gxTv_SdtFacturas_Mode = sdt.gxTv_SdtFacturas_Mode ;
         gxTv_SdtFacturas_Initialized = sdt.gxTv_SdtFacturas_Initialized ;
         gxTv_SdtFacturas_Facturascodigo_Z = sdt.gxTv_SdtFacturas_Facturascodigo_Z ;
         gxTv_SdtFacturas_Facturasfecha_Z = sdt.gxTv_SdtFacturas_Facturasfecha_Z ;
         gxTv_SdtFacturas_Facturastotal_Z = sdt.gxTv_SdtFacturas_Facturastotal_Z ;
         gxTv_SdtFacturas_Clientesdocumento_Z = sdt.gxTv_SdtFacturas_Clientesdocumento_Z ;
         gxTv_SdtFacturas_Clientesnombres_Z = sdt.gxTv_SdtFacturas_Clientesnombres_Z ;
         gxTv_SdtFacturas_Empleadoscodigo_Z = sdt.gxTv_SdtFacturas_Empleadoscodigo_Z ;
         gxTv_SdtFacturas_Empleadosnombres_Z = sdt.gxTv_SdtFacturas_Empleadosnombres_Z ;
         return  ;
      }

      public override void ToJSON( )
      {
         ToJSON( true) ;
         return  ;
      }

      public override void ToJSON( bool includeState )
      {
         ToJSON( includeState, true) ;
         return  ;
      }

      public override void ToJSON( bool includeState ,
                                   bool includeNonInitialized )
      {
         AddObjectProperty("FacturasCodigo", gxTv_SdtFacturas_Facturascodigo, false, includeNonInitialized);
         sDateCnv = "";
         sNumToPad = StringUtil.Trim( StringUtil.Str( (decimal)(DateTimeUtil.Year( gxTv_SdtFacturas_Facturasfecha)), 10, 0));
         sDateCnv += StringUtil.Substring( "0000", 1, 4-StringUtil.Len( sNumToPad)) + sNumToPad;
         sDateCnv += "-";
         sNumToPad = StringUtil.Trim( StringUtil.Str( (decimal)(DateTimeUtil.Month( gxTv_SdtFacturas_Facturasfecha)), 10, 0));
         sDateCnv += StringUtil.Substring( "00", 1, 2-StringUtil.Len( sNumToPad)) + sNumToPad;
         sDateCnv += "-";
         sNumToPad = StringUtil.Trim( StringUtil.Str( (decimal)(DateTimeUtil.Day( gxTv_SdtFacturas_Facturasfecha)), 10, 0));
         sDateCnv += StringUtil.Substring( "00", 1, 2-StringUtil.Len( sNumToPad)) + sNumToPad;
         AddObjectProperty("FacturasFecha", sDateCnv, false, includeNonInitialized);
         AddObjectProperty("FacturasTotal", gxTv_SdtFacturas_Facturastotal, false, includeNonInitialized);
         AddObjectProperty("ClientesDocumento", gxTv_SdtFacturas_Clientesdocumento, false, includeNonInitialized);
         AddObjectProperty("ClientesNombres", gxTv_SdtFacturas_Clientesnombres, false, includeNonInitialized);
         AddObjectProperty("EmpleadosCodigo", gxTv_SdtFacturas_Empleadoscodigo, false, includeNonInitialized);
         AddObjectProperty("EmpleadosNombres", gxTv_SdtFacturas_Empleadosnombres, false, includeNonInitialized);
         if ( includeState )
         {
            AddObjectProperty("Mode", gxTv_SdtFacturas_Mode, false, includeNonInitialized);
            AddObjectProperty("Initialized", gxTv_SdtFacturas_Initialized, false, includeNonInitialized);
            AddObjectProperty("FacturasCodigo_Z", gxTv_SdtFacturas_Facturascodigo_Z, false, includeNonInitialized);
            sDateCnv = "";
            sNumToPad = StringUtil.Trim( StringUtil.Str( (decimal)(DateTimeUtil.Year( gxTv_SdtFacturas_Facturasfecha_Z)), 10, 0));
            sDateCnv += StringUtil.Substring( "0000", 1, 4-StringUtil.Len( sNumToPad)) + sNumToPad;
            sDateCnv += "-";
            sNumToPad = StringUtil.Trim( StringUtil.Str( (decimal)(DateTimeUtil.Month( gxTv_SdtFacturas_Facturasfecha_Z)), 10, 0));
            sDateCnv += StringUtil.Substring( "00", 1, 2-StringUtil.Len( sNumToPad)) + sNumToPad;
            sDateCnv += "-";
            sNumToPad = StringUtil.Trim( StringUtil.Str( (decimal)(DateTimeUtil.Day( gxTv_SdtFacturas_Facturasfecha_Z)), 10, 0));
            sDateCnv += StringUtil.Substring( "00", 1, 2-StringUtil.Len( sNumToPad)) + sNumToPad;
            AddObjectProperty("FacturasFecha_Z", sDateCnv, false, includeNonInitialized);
            AddObjectProperty("FacturasTotal_Z", gxTv_SdtFacturas_Facturastotal_Z, false, includeNonInitialized);
            AddObjectProperty("ClientesDocumento_Z", gxTv_SdtFacturas_Clientesdocumento_Z, false, includeNonInitialized);
            AddObjectProperty("ClientesNombres_Z", gxTv_SdtFacturas_Clientesnombres_Z, false, includeNonInitialized);
            AddObjectProperty("EmpleadosCodigo_Z", gxTv_SdtFacturas_Empleadoscodigo_Z, false, includeNonInitialized);
            AddObjectProperty("EmpleadosNombres_Z", gxTv_SdtFacturas_Empleadosnombres_Z, false, includeNonInitialized);
         }
         return  ;
      }

      public void UpdateDirties( SdtFacturas sdt )
      {
         if ( sdt.IsDirty("FacturasCodigo") )
         {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Facturascodigo = sdt.gxTv_SdtFacturas_Facturascodigo ;
         }
         if ( sdt.IsDirty("FacturasFecha") )
         {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Facturasfecha = sdt.gxTv_SdtFacturas_Facturasfecha ;
         }
         if ( sdt.IsDirty("FacturasTotal") )
         {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Facturastotal = sdt.gxTv_SdtFacturas_Facturastotal ;
         }
         if ( sdt.IsDirty("ClientesDocumento") )
         {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Clientesdocumento = sdt.gxTv_SdtFacturas_Clientesdocumento ;
         }
         if ( sdt.IsDirty("ClientesNombres") )
         {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Clientesnombres = sdt.gxTv_SdtFacturas_Clientesnombres ;
         }
         if ( sdt.IsDirty("EmpleadosCodigo") )
         {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Empleadoscodigo = sdt.gxTv_SdtFacturas_Empleadoscodigo ;
         }
         if ( sdt.IsDirty("EmpleadosNombres") )
         {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Empleadosnombres = sdt.gxTv_SdtFacturas_Empleadosnombres ;
         }
         return  ;
      }

      [  SoapElement( ElementName = "FacturasCodigo" )]
      [  XmlElement( ElementName = "FacturasCodigo"   )]
      public int gxTpr_Facturascodigo
      {
         get {
            return gxTv_SdtFacturas_Facturascodigo ;
         }

         set {
            sdtIsNull = 0;
            if ( gxTv_SdtFacturas_Facturascodigo != value )
            {
               gxTv_SdtFacturas_Mode = "INS";
               this.gxTv_SdtFacturas_Facturascodigo_Z_SetNull( );
               this.gxTv_SdtFacturas_Facturasfecha_Z_SetNull( );
               this.gxTv_SdtFacturas_Facturastotal_Z_SetNull( );
               this.gxTv_SdtFacturas_Clientesdocumento_Z_SetNull( );
               this.gxTv_SdtFacturas_Clientesnombres_Z_SetNull( );
               this.gxTv_SdtFacturas_Empleadoscodigo_Z_SetNull( );
               this.gxTv_SdtFacturas_Empleadosnombres_Z_SetNull( );
            }
            gxTv_SdtFacturas_Facturascodigo = value;
            SetDirty("Facturascodigo");
         }

      }

      [  SoapElement( ElementName = "FacturasFecha" )]
      [  XmlElement( ElementName = "FacturasFecha"  , IsNullable=true )]
      public string gxTpr_Facturasfecha_Nullable
      {
         get {
            if ( gxTv_SdtFacturas_Facturasfecha == DateTime.MinValue)
               return null;
            return new GxDateString(gxTv_SdtFacturas_Facturasfecha).value ;
         }

         set {
            sdtIsNull = 0;
            if (String.IsNullOrEmpty(value) || value == GxDateString.NullValue )
               gxTv_SdtFacturas_Facturasfecha = DateTime.MinValue;
            else
               gxTv_SdtFacturas_Facturasfecha = DateTime.Parse( value);
         }

      }

      [XmlIgnore]
      public DateTime gxTpr_Facturasfecha
      {
         get {
            return gxTv_SdtFacturas_Facturasfecha ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Facturasfecha = value;
            SetDirty("Facturasfecha");
         }

      }

      [  SoapElement( ElementName = "FacturasTotal" )]
      [  XmlElement( ElementName = "FacturasTotal"   )]
      public decimal gxTpr_Facturastotal
      {
         get {
            return gxTv_SdtFacturas_Facturastotal ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Facturastotal = value;
            SetDirty("Facturastotal");
         }

      }

      [  SoapElement( ElementName = "ClientesDocumento" )]
      [  XmlElement( ElementName = "ClientesDocumento"   )]
      public int gxTpr_Clientesdocumento
      {
         get {
            return gxTv_SdtFacturas_Clientesdocumento ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Clientesdocumento = value;
            SetDirty("Clientesdocumento");
         }

      }

      [  SoapElement( ElementName = "ClientesNombres" )]
      [  XmlElement( ElementName = "ClientesNombres"   )]
      public string gxTpr_Clientesnombres
      {
         get {
            return gxTv_SdtFacturas_Clientesnombres ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Clientesnombres = value;
            SetDirty("Clientesnombres");
         }

      }

      [  SoapElement( ElementName = "EmpleadosCodigo" )]
      [  XmlElement( ElementName = "EmpleadosCodigo"   )]
      public int gxTpr_Empleadoscodigo
      {
         get {
            return gxTv_SdtFacturas_Empleadoscodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Empleadoscodigo = value;
            SetDirty("Empleadoscodigo");
         }

      }

      [  SoapElement( ElementName = "EmpleadosNombres" )]
      [  XmlElement( ElementName = "EmpleadosNombres"   )]
      public string gxTpr_Empleadosnombres
      {
         get {
            return gxTv_SdtFacturas_Empleadosnombres ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Empleadosnombres = value;
            SetDirty("Empleadosnombres");
         }

      }

      [  SoapElement( ElementName = "Mode" )]
      [  XmlElement( ElementName = "Mode"   )]
      public string gxTpr_Mode
      {
         get {
            return gxTv_SdtFacturas_Mode ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Mode = value;
            SetDirty("Mode");
         }

      }

      public void gxTv_SdtFacturas_Mode_SetNull( )
      {
         gxTv_SdtFacturas_Mode = "";
         SetDirty("Mode");
         return  ;
      }

      public bool gxTv_SdtFacturas_Mode_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "Initialized" )]
      [  XmlElement( ElementName = "Initialized"   )]
      public short gxTpr_Initialized
      {
         get {
            return gxTv_SdtFacturas_Initialized ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Initialized = value;
            SetDirty("Initialized");
         }

      }

      public void gxTv_SdtFacturas_Initialized_SetNull( )
      {
         gxTv_SdtFacturas_Initialized = 0;
         SetDirty("Initialized");
         return  ;
      }

      public bool gxTv_SdtFacturas_Initialized_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "FacturasCodigo_Z" )]
      [  XmlElement( ElementName = "FacturasCodigo_Z"   )]
      public int gxTpr_Facturascodigo_Z
      {
         get {
            return gxTv_SdtFacturas_Facturascodigo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Facturascodigo_Z = value;
            SetDirty("Facturascodigo_Z");
         }

      }

      public void gxTv_SdtFacturas_Facturascodigo_Z_SetNull( )
      {
         gxTv_SdtFacturas_Facturascodigo_Z = 0;
         SetDirty("Facturascodigo_Z");
         return  ;
      }

      public bool gxTv_SdtFacturas_Facturascodigo_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "FacturasFecha_Z" )]
      [  XmlElement( ElementName = "FacturasFecha_Z"  , IsNullable=true )]
      public string gxTpr_Facturasfecha_Z_Nullable
      {
         get {
            if ( gxTv_SdtFacturas_Facturasfecha_Z == DateTime.MinValue)
               return null;
            return new GxDateString(gxTv_SdtFacturas_Facturasfecha_Z).value ;
         }

         set {
            sdtIsNull = 0;
            if (String.IsNullOrEmpty(value) || value == GxDateString.NullValue )
               gxTv_SdtFacturas_Facturasfecha_Z = DateTime.MinValue;
            else
               gxTv_SdtFacturas_Facturasfecha_Z = DateTime.Parse( value);
         }

      }

      [XmlIgnore]
      public DateTime gxTpr_Facturasfecha_Z
      {
         get {
            return gxTv_SdtFacturas_Facturasfecha_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Facturasfecha_Z = value;
            SetDirty("Facturasfecha_Z");
         }

      }

      public void gxTv_SdtFacturas_Facturasfecha_Z_SetNull( )
      {
         gxTv_SdtFacturas_Facturasfecha_Z = (DateTime)(DateTime.MinValue);
         SetDirty("Facturasfecha_Z");
         return  ;
      }

      public bool gxTv_SdtFacturas_Facturasfecha_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "FacturasTotal_Z" )]
      [  XmlElement( ElementName = "FacturasTotal_Z"   )]
      public decimal gxTpr_Facturastotal_Z
      {
         get {
            return gxTv_SdtFacturas_Facturastotal_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Facturastotal_Z = value;
            SetDirty("Facturastotal_Z");
         }

      }

      public void gxTv_SdtFacturas_Facturastotal_Z_SetNull( )
      {
         gxTv_SdtFacturas_Facturastotal_Z = 0;
         SetDirty("Facturastotal_Z");
         return  ;
      }

      public bool gxTv_SdtFacturas_Facturastotal_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ClientesDocumento_Z" )]
      [  XmlElement( ElementName = "ClientesDocumento_Z"   )]
      public int gxTpr_Clientesdocumento_Z
      {
         get {
            return gxTv_SdtFacturas_Clientesdocumento_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Clientesdocumento_Z = value;
            SetDirty("Clientesdocumento_Z");
         }

      }

      public void gxTv_SdtFacturas_Clientesdocumento_Z_SetNull( )
      {
         gxTv_SdtFacturas_Clientesdocumento_Z = 0;
         SetDirty("Clientesdocumento_Z");
         return  ;
      }

      public bool gxTv_SdtFacturas_Clientesdocumento_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ClientesNombres_Z" )]
      [  XmlElement( ElementName = "ClientesNombres_Z"   )]
      public string gxTpr_Clientesnombres_Z
      {
         get {
            return gxTv_SdtFacturas_Clientesnombres_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Clientesnombres_Z = value;
            SetDirty("Clientesnombres_Z");
         }

      }

      public void gxTv_SdtFacturas_Clientesnombres_Z_SetNull( )
      {
         gxTv_SdtFacturas_Clientesnombres_Z = "";
         SetDirty("Clientesnombres_Z");
         return  ;
      }

      public bool gxTv_SdtFacturas_Clientesnombres_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "EmpleadosCodigo_Z" )]
      [  XmlElement( ElementName = "EmpleadosCodigo_Z"   )]
      public int gxTpr_Empleadoscodigo_Z
      {
         get {
            return gxTv_SdtFacturas_Empleadoscodigo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Empleadoscodigo_Z = value;
            SetDirty("Empleadoscodigo_Z");
         }

      }

      public void gxTv_SdtFacturas_Empleadoscodigo_Z_SetNull( )
      {
         gxTv_SdtFacturas_Empleadoscodigo_Z = 0;
         SetDirty("Empleadoscodigo_Z");
         return  ;
      }

      public bool gxTv_SdtFacturas_Empleadoscodigo_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "EmpleadosNombres_Z" )]
      [  XmlElement( ElementName = "EmpleadosNombres_Z"   )]
      public string gxTpr_Empleadosnombres_Z
      {
         get {
            return gxTv_SdtFacturas_Empleadosnombres_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtFacturas_Empleadosnombres_Z = value;
            SetDirty("Empleadosnombres_Z");
         }

      }

      public void gxTv_SdtFacturas_Empleadosnombres_Z_SetNull( )
      {
         gxTv_SdtFacturas_Empleadosnombres_Z = "";
         SetDirty("Empleadosnombres_Z");
         return  ;
      }

      public bool gxTv_SdtFacturas_Empleadosnombres_Z_IsNull( )
      {
         return false ;
      }

      [XmlIgnore]
      private static GXTypeInfo _typeProps;
      protected override GXTypeInfo TypeInfo
      {
         get {
            return _typeProps ;
         }

         set {
            _typeProps = value ;
         }

      }

      public void initialize( )
      {
         sdtIsNull = 1;
         gxTv_SdtFacturas_Facturasfecha = DateTime.MinValue;
         gxTv_SdtFacturas_Clientesnombres = "";
         gxTv_SdtFacturas_Empleadosnombres = "";
         gxTv_SdtFacturas_Mode = "";
         gxTv_SdtFacturas_Facturasfecha_Z = DateTime.MinValue;
         gxTv_SdtFacturas_Clientesnombres_Z = "";
         gxTv_SdtFacturas_Empleadosnombres_Z = "";
         sDateCnv = "";
         sNumToPad = "";
         IGxSilentTrn obj;
         obj = (IGxSilentTrn)ClassLoader.FindInstance( "facturas", "GeneXus.Programs.facturas_bc", new Object[] {context}, constructorCallingAssembly);;
         obj.initialize();
         obj.SetSDT(this, 1);
         setTransaction( obj) ;
         obj.SetMode("INS");
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      private short sdtIsNull ;
      private short gxTv_SdtFacturas_Initialized ;
      private int gxTv_SdtFacturas_Facturascodigo ;
      private int gxTv_SdtFacturas_Clientesdocumento ;
      private int gxTv_SdtFacturas_Empleadoscodigo ;
      private int gxTv_SdtFacturas_Facturascodigo_Z ;
      private int gxTv_SdtFacturas_Clientesdocumento_Z ;
      private int gxTv_SdtFacturas_Empleadoscodigo_Z ;
      private decimal gxTv_SdtFacturas_Facturastotal ;
      private decimal gxTv_SdtFacturas_Facturastotal_Z ;
      private string gxTv_SdtFacturas_Clientesnombres ;
      private string gxTv_SdtFacturas_Empleadosnombres ;
      private string gxTv_SdtFacturas_Mode ;
      private string gxTv_SdtFacturas_Clientesnombres_Z ;
      private string gxTv_SdtFacturas_Empleadosnombres_Z ;
      private string sDateCnv ;
      private string sNumToPad ;
      private DateTime gxTv_SdtFacturas_Facturasfecha ;
      private DateTime gxTv_SdtFacturas_Facturasfecha_Z ;
   }

   [DataContract(Name = @"Facturas", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtFacturas_RESTInterface : GxGenericCollectionItem<SdtFacturas>
   {
      public SdtFacturas_RESTInterface( ) : base()
      {
      }

      public SdtFacturas_RESTInterface( SdtFacturas psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "FacturasCodigo" , Order = 0 )]
      [GxSeudo()]
      public string gxTpr_Facturascodigo
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( (decimal)(sdt.gxTpr_Facturascodigo), 8, 0)) ;
         }

         set {
            sdt.gxTpr_Facturascodigo = (int)(Math.Round(NumberUtil.Val( value, "."), 18, MidpointRounding.ToEven));
         }

      }

      [DataMember( Name = "FacturasFecha" , Order = 1 )]
      [GxSeudo()]
      public string gxTpr_Facturasfecha
      {
         get {
            return DateTimeUtil.DToC2( sdt.gxTpr_Facturasfecha) ;
         }

         set {
            sdt.gxTpr_Facturasfecha = DateTimeUtil.CToD2( value);
         }

      }

      [DataMember( Name = "FacturasTotal" , Order = 2 )]
      [GxSeudo()]
      public string gxTpr_Facturastotal
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( sdt.gxTpr_Facturastotal, 9, 2)) ;
         }

         set {
            sdt.gxTpr_Facturastotal = NumberUtil.Val( value, ".");
         }

      }

      [DataMember( Name = "ClientesDocumento" , Order = 3 )]
      [GxSeudo()]
      public string gxTpr_Clientesdocumento
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( (decimal)(sdt.gxTpr_Clientesdocumento), 8, 0)) ;
         }

         set {
            sdt.gxTpr_Clientesdocumento = (int)(Math.Round(NumberUtil.Val( value, "."), 18, MidpointRounding.ToEven));
         }

      }

      [DataMember( Name = "ClientesNombres" , Order = 4 )]
      [GxSeudo()]
      public string gxTpr_Clientesnombres
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Clientesnombres) ;
         }

         set {
            sdt.gxTpr_Clientesnombres = value;
         }

      }

      [DataMember( Name = "EmpleadosCodigo" , Order = 5 )]
      [GxSeudo()]
      public string gxTpr_Empleadoscodigo
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( (decimal)(sdt.gxTpr_Empleadoscodigo), 8, 0)) ;
         }

         set {
            sdt.gxTpr_Empleadoscodigo = (int)(Math.Round(NumberUtil.Val( value, "."), 18, MidpointRounding.ToEven));
         }

      }

      [DataMember( Name = "EmpleadosNombres" , Order = 6 )]
      [GxSeudo()]
      public string gxTpr_Empleadosnombres
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Empleadosnombres) ;
         }

         set {
            sdt.gxTpr_Empleadosnombres = value;
         }

      }

      public SdtFacturas sdt
      {
         get {
            return (SdtFacturas)Sdt ;
         }

         set {
            Sdt = value ;
         }

      }

      [OnDeserializing]
      void checkSdt( StreamingContext ctx )
      {
         if ( sdt == null )
         {
            sdt = new SdtFacturas() ;
         }
      }

      [DataMember( Name = "gx_md5_hash", Order = 7 )]
      public string Hash
      {
         get {
            if ( StringUtil.StrCmp(md5Hash, null) == 0 )
            {
               md5Hash = (string)(getHash());
            }
            return md5Hash ;
         }

         set {
            md5Hash = value ;
         }

      }

      private string md5Hash ;
   }

   [DataContract(Name = @"Facturas", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtFacturas_RESTLInterface : GxGenericCollectionItem<SdtFacturas>
   {
      public SdtFacturas_RESTLInterface( ) : base()
      {
      }

      public SdtFacturas_RESTLInterface( SdtFacturas psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "FacturasFecha" , Order = 0 )]
      [GxSeudo()]
      public string gxTpr_Facturasfecha
      {
         get {
            return DateTimeUtil.DToC2( sdt.gxTpr_Facturasfecha) ;
         }

         set {
            sdt.gxTpr_Facturasfecha = DateTimeUtil.CToD2( value);
         }

      }

      [DataMember( Name = "uri", Order = 1 )]
      public string Uri
      {
         get {
            return "" ;
         }

         set {
         }

      }

      public SdtFacturas sdt
      {
         get {
            return (SdtFacturas)Sdt ;
         }

         set {
            Sdt = value ;
         }

      }

      [OnDeserializing]
      void checkSdt( StreamingContext ctx )
      {
         if ( sdt == null )
         {
            sdt = new SdtFacturas() ;
         }
      }

   }

}
