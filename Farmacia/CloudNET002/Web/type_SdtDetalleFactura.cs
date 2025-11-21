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
   [XmlRoot(ElementName = "DetalleFactura" )]
   [XmlType(TypeName =  "DetalleFactura" , Namespace = "Farmacia" )]
   [Serializable]
   public class SdtDetalleFactura : GxSilentTrnSdt
   {
      public SdtDetalleFactura( )
      {
      }

      public SdtDetalleFactura( IGxContext context )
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

      public void Load( int AV32DetalleFacturaCodigo )
      {
         IGxSilentTrn obj;
         obj = getTransaction();
         obj.LoadKey(new Object[] {(int)AV32DetalleFacturaCodigo});
         return  ;
      }

      public override Object[][] GetBCKey( )
      {
         return (Object[][])(new Object[][]{new Object[]{"DetalleFacturaCodigo", typeof(int)}}) ;
      }

      public override GXProperties GetMetadata( )
      {
         GXProperties metadata = new GXProperties();
         metadata.Set("Name", "DetalleFactura");
         metadata.Set("BT", "DetalleFactura");
         metadata.Set("PK", "[ \"DetalleFacturaCodigo\" ]");
         metadata.Set("PKAssigned", "[ \"DetalleFacturaCodigo\" ]");
         metadata.Set("FKList", "[ { \"FK\":[ \"FacturasCodigo\" ],\"FKMap\":[  ] },{ \"FK\":[ \"ProductoCodigo\" ],\"FKMap\":[  ] } ]");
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
         state.Add("gxTpr_Detallefacturacodigo_Z");
         state.Add("gxTpr_Facturascodigo_Z");
         state.Add("gxTpr_Productocodigo_Z");
         state.Add("gxTpr_Productonombre_Z");
         state.Add("gxTpr_Detallefacturacantidad_Z");
         state.Add("gxTpr_Productocantidaddisponible_Z");
         return state ;
      }

      public override void Copy( GxUserType source )
      {
         SdtDetalleFactura sdt;
         sdt = (SdtDetalleFactura)(source);
         gxTv_SdtDetalleFactura_Detallefacturacodigo = sdt.gxTv_SdtDetalleFactura_Detallefacturacodigo ;
         gxTv_SdtDetalleFactura_Facturascodigo = sdt.gxTv_SdtDetalleFactura_Facturascodigo ;
         gxTv_SdtDetalleFactura_Productocodigo = sdt.gxTv_SdtDetalleFactura_Productocodigo ;
         gxTv_SdtDetalleFactura_Productonombre = sdt.gxTv_SdtDetalleFactura_Productonombre ;
         gxTv_SdtDetalleFactura_Detallefacturacantidad = sdt.gxTv_SdtDetalleFactura_Detallefacturacantidad ;
         gxTv_SdtDetalleFactura_Productocantidaddisponible = sdt.gxTv_SdtDetalleFactura_Productocantidaddisponible ;
         gxTv_SdtDetalleFactura_Mode = sdt.gxTv_SdtDetalleFactura_Mode ;
         gxTv_SdtDetalleFactura_Initialized = sdt.gxTv_SdtDetalleFactura_Initialized ;
         gxTv_SdtDetalleFactura_Detallefacturacodigo_Z = sdt.gxTv_SdtDetalleFactura_Detallefacturacodigo_Z ;
         gxTv_SdtDetalleFactura_Facturascodigo_Z = sdt.gxTv_SdtDetalleFactura_Facturascodigo_Z ;
         gxTv_SdtDetalleFactura_Productocodigo_Z = sdt.gxTv_SdtDetalleFactura_Productocodigo_Z ;
         gxTv_SdtDetalleFactura_Productonombre_Z = sdt.gxTv_SdtDetalleFactura_Productonombre_Z ;
         gxTv_SdtDetalleFactura_Detallefacturacantidad_Z = sdt.gxTv_SdtDetalleFactura_Detallefacturacantidad_Z ;
         gxTv_SdtDetalleFactura_Productocantidaddisponible_Z = sdt.gxTv_SdtDetalleFactura_Productocantidaddisponible_Z ;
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
         AddObjectProperty("DetalleFacturaCodigo", gxTv_SdtDetalleFactura_Detallefacturacodigo, false, includeNonInitialized);
         AddObjectProperty("FacturasCodigo", gxTv_SdtDetalleFactura_Facturascodigo, false, includeNonInitialized);
         AddObjectProperty("ProductoCodigo", gxTv_SdtDetalleFactura_Productocodigo, false, includeNonInitialized);
         AddObjectProperty("productoNombre", gxTv_SdtDetalleFactura_Productonombre, false, includeNonInitialized);
         AddObjectProperty("DetalleFacturaCantidad", gxTv_SdtDetalleFactura_Detallefacturacantidad, false, includeNonInitialized);
         AddObjectProperty("ProductoCantidadDisponible", gxTv_SdtDetalleFactura_Productocantidaddisponible, false, includeNonInitialized);
         if ( includeState )
         {
            AddObjectProperty("Mode", gxTv_SdtDetalleFactura_Mode, false, includeNonInitialized);
            AddObjectProperty("Initialized", gxTv_SdtDetalleFactura_Initialized, false, includeNonInitialized);
            AddObjectProperty("DetalleFacturaCodigo_Z", gxTv_SdtDetalleFactura_Detallefacturacodigo_Z, false, includeNonInitialized);
            AddObjectProperty("FacturasCodigo_Z", gxTv_SdtDetalleFactura_Facturascodigo_Z, false, includeNonInitialized);
            AddObjectProperty("ProductoCodigo_Z", gxTv_SdtDetalleFactura_Productocodigo_Z, false, includeNonInitialized);
            AddObjectProperty("productoNombre_Z", gxTv_SdtDetalleFactura_Productonombre_Z, false, includeNonInitialized);
            AddObjectProperty("DetalleFacturaCantidad_Z", gxTv_SdtDetalleFactura_Detallefacturacantidad_Z, false, includeNonInitialized);
            AddObjectProperty("ProductoCantidadDisponible_Z", gxTv_SdtDetalleFactura_Productocantidaddisponible_Z, false, includeNonInitialized);
         }
         return  ;
      }

      public void UpdateDirties( SdtDetalleFactura sdt )
      {
         if ( sdt.IsDirty("DetalleFacturaCodigo") )
         {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Detallefacturacodigo = sdt.gxTv_SdtDetalleFactura_Detallefacturacodigo ;
         }
         if ( sdt.IsDirty("FacturasCodigo") )
         {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Facturascodigo = sdt.gxTv_SdtDetalleFactura_Facturascodigo ;
         }
         if ( sdt.IsDirty("ProductoCodigo") )
         {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Productocodigo = sdt.gxTv_SdtDetalleFactura_Productocodigo ;
         }
         if ( sdt.IsDirty("productoNombre") )
         {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Productonombre = sdt.gxTv_SdtDetalleFactura_Productonombre ;
         }
         if ( sdt.IsDirty("DetalleFacturaCantidad") )
         {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Detallefacturacantidad = sdt.gxTv_SdtDetalleFactura_Detallefacturacantidad ;
         }
         if ( sdt.IsDirty("ProductoCantidadDisponible") )
         {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Productocantidaddisponible = sdt.gxTv_SdtDetalleFactura_Productocantidaddisponible ;
         }
         return  ;
      }

      [  SoapElement( ElementName = "DetalleFacturaCodigo" )]
      [  XmlElement( ElementName = "DetalleFacturaCodigo"   )]
      public int gxTpr_Detallefacturacodigo
      {
         get {
            return gxTv_SdtDetalleFactura_Detallefacturacodigo ;
         }

         set {
            sdtIsNull = 0;
            if ( gxTv_SdtDetalleFactura_Detallefacturacodigo != value )
            {
               gxTv_SdtDetalleFactura_Mode = "INS";
               this.gxTv_SdtDetalleFactura_Detallefacturacodigo_Z_SetNull( );
               this.gxTv_SdtDetalleFactura_Facturascodigo_Z_SetNull( );
               this.gxTv_SdtDetalleFactura_Productocodigo_Z_SetNull( );
               this.gxTv_SdtDetalleFactura_Productonombre_Z_SetNull( );
               this.gxTv_SdtDetalleFactura_Detallefacturacantidad_Z_SetNull( );
               this.gxTv_SdtDetalleFactura_Productocantidaddisponible_Z_SetNull( );
            }
            gxTv_SdtDetalleFactura_Detallefacturacodigo = value;
            SetDirty("Detallefacturacodigo");
         }

      }

      [  SoapElement( ElementName = "FacturasCodigo" )]
      [  XmlElement( ElementName = "FacturasCodigo"   )]
      public int gxTpr_Facturascodigo
      {
         get {
            return gxTv_SdtDetalleFactura_Facturascodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Facturascodigo = value;
            SetDirty("Facturascodigo");
         }

      }

      [  SoapElement( ElementName = "ProductoCodigo" )]
      [  XmlElement( ElementName = "ProductoCodigo"   )]
      public long gxTpr_Productocodigo
      {
         get {
            return gxTv_SdtDetalleFactura_Productocodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Productocodigo = value;
            SetDirty("Productocodigo");
         }

      }

      [  SoapElement( ElementName = "productoNombre" )]
      [  XmlElement( ElementName = "productoNombre"   )]
      public string gxTpr_Productonombre
      {
         get {
            return gxTv_SdtDetalleFactura_Productonombre ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Productonombre = value;
            SetDirty("Productonombre");
         }

      }

      [  SoapElement( ElementName = "DetalleFacturaCantidad" )]
      [  XmlElement( ElementName = "DetalleFacturaCantidad"   )]
      public short gxTpr_Detallefacturacantidad
      {
         get {
            return gxTv_SdtDetalleFactura_Detallefacturacantidad ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Detallefacturacantidad = value;
            SetDirty("Detallefacturacantidad");
         }

      }

      [  SoapElement( ElementName = "ProductoCantidadDisponible" )]
      [  XmlElement( ElementName = "ProductoCantidadDisponible"   )]
      public short gxTpr_Productocantidaddisponible
      {
         get {
            return gxTv_SdtDetalleFactura_Productocantidaddisponible ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Productocantidaddisponible = value;
            SetDirty("Productocantidaddisponible");
         }

      }

      public void gxTv_SdtDetalleFactura_Productocantidaddisponible_SetNull( )
      {
         gxTv_SdtDetalleFactura_Productocantidaddisponible = 0;
         SetDirty("Productocantidaddisponible");
         return  ;
      }

      public bool gxTv_SdtDetalleFactura_Productocantidaddisponible_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "Mode" )]
      [  XmlElement( ElementName = "Mode"   )]
      public string gxTpr_Mode
      {
         get {
            return gxTv_SdtDetalleFactura_Mode ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Mode = value;
            SetDirty("Mode");
         }

      }

      public void gxTv_SdtDetalleFactura_Mode_SetNull( )
      {
         gxTv_SdtDetalleFactura_Mode = "";
         SetDirty("Mode");
         return  ;
      }

      public bool gxTv_SdtDetalleFactura_Mode_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "Initialized" )]
      [  XmlElement( ElementName = "Initialized"   )]
      public short gxTpr_Initialized
      {
         get {
            return gxTv_SdtDetalleFactura_Initialized ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Initialized = value;
            SetDirty("Initialized");
         }

      }

      public void gxTv_SdtDetalleFactura_Initialized_SetNull( )
      {
         gxTv_SdtDetalleFactura_Initialized = 0;
         SetDirty("Initialized");
         return  ;
      }

      public bool gxTv_SdtDetalleFactura_Initialized_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "DetalleFacturaCodigo_Z" )]
      [  XmlElement( ElementName = "DetalleFacturaCodigo_Z"   )]
      public int gxTpr_Detallefacturacodigo_Z
      {
         get {
            return gxTv_SdtDetalleFactura_Detallefacturacodigo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Detallefacturacodigo_Z = value;
            SetDirty("Detallefacturacodigo_Z");
         }

      }

      public void gxTv_SdtDetalleFactura_Detallefacturacodigo_Z_SetNull( )
      {
         gxTv_SdtDetalleFactura_Detallefacturacodigo_Z = 0;
         SetDirty("Detallefacturacodigo_Z");
         return  ;
      }

      public bool gxTv_SdtDetalleFactura_Detallefacturacodigo_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "FacturasCodigo_Z" )]
      [  XmlElement( ElementName = "FacturasCodigo_Z"   )]
      public int gxTpr_Facturascodigo_Z
      {
         get {
            return gxTv_SdtDetalleFactura_Facturascodigo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Facturascodigo_Z = value;
            SetDirty("Facturascodigo_Z");
         }

      }

      public void gxTv_SdtDetalleFactura_Facturascodigo_Z_SetNull( )
      {
         gxTv_SdtDetalleFactura_Facturascodigo_Z = 0;
         SetDirty("Facturascodigo_Z");
         return  ;
      }

      public bool gxTv_SdtDetalleFactura_Facturascodigo_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ProductoCodigo_Z" )]
      [  XmlElement( ElementName = "ProductoCodigo_Z"   )]
      public long gxTpr_Productocodigo_Z
      {
         get {
            return gxTv_SdtDetalleFactura_Productocodigo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Productocodigo_Z = value;
            SetDirty("Productocodigo_Z");
         }

      }

      public void gxTv_SdtDetalleFactura_Productocodigo_Z_SetNull( )
      {
         gxTv_SdtDetalleFactura_Productocodigo_Z = 0;
         SetDirty("Productocodigo_Z");
         return  ;
      }

      public bool gxTv_SdtDetalleFactura_Productocodigo_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "productoNombre_Z" )]
      [  XmlElement( ElementName = "productoNombre_Z"   )]
      public string gxTpr_Productonombre_Z
      {
         get {
            return gxTv_SdtDetalleFactura_Productonombre_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Productonombre_Z = value;
            SetDirty("Productonombre_Z");
         }

      }

      public void gxTv_SdtDetalleFactura_Productonombre_Z_SetNull( )
      {
         gxTv_SdtDetalleFactura_Productonombre_Z = "";
         SetDirty("Productonombre_Z");
         return  ;
      }

      public bool gxTv_SdtDetalleFactura_Productonombre_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "DetalleFacturaCantidad_Z" )]
      [  XmlElement( ElementName = "DetalleFacturaCantidad_Z"   )]
      public short gxTpr_Detallefacturacantidad_Z
      {
         get {
            return gxTv_SdtDetalleFactura_Detallefacturacantidad_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Detallefacturacantidad_Z = value;
            SetDirty("Detallefacturacantidad_Z");
         }

      }

      public void gxTv_SdtDetalleFactura_Detallefacturacantidad_Z_SetNull( )
      {
         gxTv_SdtDetalleFactura_Detallefacturacantidad_Z = 0;
         SetDirty("Detallefacturacantidad_Z");
         return  ;
      }

      public bool gxTv_SdtDetalleFactura_Detallefacturacantidad_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ProductoCantidadDisponible_Z" )]
      [  XmlElement( ElementName = "ProductoCantidadDisponible_Z"   )]
      public short gxTpr_Productocantidaddisponible_Z
      {
         get {
            return gxTv_SdtDetalleFactura_Productocantidaddisponible_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtDetalleFactura_Productocantidaddisponible_Z = value;
            SetDirty("Productocantidaddisponible_Z");
         }

      }

      public void gxTv_SdtDetalleFactura_Productocantidaddisponible_Z_SetNull( )
      {
         gxTv_SdtDetalleFactura_Productocantidaddisponible_Z = 0;
         SetDirty("Productocantidaddisponible_Z");
         return  ;
      }

      public bool gxTv_SdtDetalleFactura_Productocantidaddisponible_Z_IsNull( )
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
         gxTv_SdtDetalleFactura_Productonombre = "";
         gxTv_SdtDetalleFactura_Mode = "";
         gxTv_SdtDetalleFactura_Productonombre_Z = "";
         IGxSilentTrn obj;
         obj = (IGxSilentTrn)ClassLoader.FindInstance( "detallefactura", "GeneXus.Programs.detallefactura_bc", new Object[] {context}, constructorCallingAssembly);;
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
      private short gxTv_SdtDetalleFactura_Detallefacturacantidad ;
      private short gxTv_SdtDetalleFactura_Productocantidaddisponible ;
      private short gxTv_SdtDetalleFactura_Initialized ;
      private short gxTv_SdtDetalleFactura_Detallefacturacantidad_Z ;
      private short gxTv_SdtDetalleFactura_Productocantidaddisponible_Z ;
      private int gxTv_SdtDetalleFactura_Detallefacturacodigo ;
      private int gxTv_SdtDetalleFactura_Facturascodigo ;
      private int gxTv_SdtDetalleFactura_Detallefacturacodigo_Z ;
      private int gxTv_SdtDetalleFactura_Facturascodigo_Z ;
      private long gxTv_SdtDetalleFactura_Productocodigo ;
      private long gxTv_SdtDetalleFactura_Productocodigo_Z ;
      private string gxTv_SdtDetalleFactura_Productonombre ;
      private string gxTv_SdtDetalleFactura_Mode ;
      private string gxTv_SdtDetalleFactura_Productonombre_Z ;
   }

   [DataContract(Name = @"DetalleFactura", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtDetalleFactura_RESTInterface : GxGenericCollectionItem<SdtDetalleFactura>
   {
      public SdtDetalleFactura_RESTInterface( ) : base()
      {
      }

      public SdtDetalleFactura_RESTInterface( SdtDetalleFactura psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "DetalleFacturaCodigo" , Order = 0 )]
      [GxSeudo()]
      public string gxTpr_Detallefacturacodigo
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( (decimal)(sdt.gxTpr_Detallefacturacodigo), 9, 0)) ;
         }

         set {
            sdt.gxTpr_Detallefacturacodigo = (int)(Math.Round(NumberUtil.Val( value, "."), 18, MidpointRounding.ToEven));
         }

      }

      [DataMember( Name = "FacturasCodigo" , Order = 1 )]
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

      [DataMember( Name = "ProductoCodigo" , Order = 2 )]
      [GxSeudo()]
      public string gxTpr_Productocodigo
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( (decimal)(sdt.gxTpr_Productocodigo), 10, 0)) ;
         }

         set {
            sdt.gxTpr_Productocodigo = (long)(Math.Round(NumberUtil.Val( value, "."), 18, MidpointRounding.ToEven));
         }

      }

      [DataMember( Name = "productoNombre" , Order = 3 )]
      [GxSeudo()]
      public string gxTpr_Productonombre
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Productonombre) ;
         }

         set {
            sdt.gxTpr_Productonombre = value;
         }

      }

      [DataMember( Name = "DetalleFacturaCantidad" , Order = 4 )]
      [GxSeudo()]
      public Nullable<short> gxTpr_Detallefacturacantidad
      {
         get {
            return sdt.gxTpr_Detallefacturacantidad ;
         }

         set {
            sdt.gxTpr_Detallefacturacantidad = (short)(value.HasValue ? value.Value : 0);
         }

      }

      [DataMember( Name = "ProductoCantidadDisponible" , Order = 5 )]
      [GxSeudo()]
      public Nullable<short> gxTpr_Productocantidaddisponible
      {
         get {
            return sdt.gxTpr_Productocantidaddisponible ;
         }

         set {
            sdt.gxTpr_Productocantidaddisponible = (short)(value.HasValue ? value.Value : 0);
         }

      }

      public SdtDetalleFactura sdt
      {
         get {
            return (SdtDetalleFactura)Sdt ;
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
            sdt = new SdtDetalleFactura() ;
         }
      }

      [DataMember( Name = "gx_md5_hash", Order = 6 )]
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

   [DataContract(Name = @"DetalleFactura", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtDetalleFactura_RESTLInterface : GxGenericCollectionItem<SdtDetalleFactura>
   {
      public SdtDetalleFactura_RESTLInterface( ) : base()
      {
      }

      public SdtDetalleFactura_RESTLInterface( SdtDetalleFactura psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "DetalleFacturaCantidad" , Order = 0 )]
      [GxSeudo()]
      public Nullable<short> gxTpr_Detallefacturacantidad
      {
         get {
            return sdt.gxTpr_Detallefacturacantidad ;
         }

         set {
            sdt.gxTpr_Detallefacturacantidad = (short)(value.HasValue ? value.Value : 0);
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

      public SdtDetalleFactura sdt
      {
         get {
            return (SdtDetalleFactura)Sdt ;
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
            sdt = new SdtDetalleFactura() ;
         }
      }

   }

}
