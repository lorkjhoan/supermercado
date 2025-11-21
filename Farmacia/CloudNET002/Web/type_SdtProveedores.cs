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
   [XmlRoot(ElementName = "Proveedores" )]
   [XmlType(TypeName =  "Proveedores" , Namespace = "Farmacia" )]
   [Serializable]
   public class SdtProveedores : GxSilentTrnSdt
   {
      public SdtProveedores( )
      {
      }

      public SdtProveedores( IGxContext context )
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

      public void Load( int AV23ProveedoresCodigo )
      {
         IGxSilentTrn obj;
         obj = getTransaction();
         obj.LoadKey(new Object[] {(int)AV23ProveedoresCodigo});
         return  ;
      }

      public override Object[][] GetBCKey( )
      {
         return (Object[][])(new Object[][]{new Object[]{"ProveedoresCodigo", typeof(int)}}) ;
      }

      public override GXProperties GetMetadata( )
      {
         GXProperties metadata = new GXProperties();
         metadata.Set("Name", "Proveedores");
         metadata.Set("BT", "Proveedores");
         metadata.Set("PK", "[ \"ProveedoresCodigo\" ]");
         metadata.Set("PKAssigned", "[ \"ProveedoresCodigo\" ]");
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
         state.Add("gxTpr_Proveedorescodigo_Z");
         state.Add("gxTpr_Proveedoresnombre_Z");
         state.Add("gxTpr_Proveedorestelefono_Z");
         state.Add("gxTpr_Proveedorescorreo_Z");
         state.Add("gxTpr_Proveedoresdireccion_Z");
         return state ;
      }

      public override void Copy( GxUserType source )
      {
         SdtProveedores sdt;
         sdt = (SdtProveedores)(source);
         gxTv_SdtProveedores_Proveedorescodigo = sdt.gxTv_SdtProveedores_Proveedorescodigo ;
         gxTv_SdtProveedores_Proveedoresnombre = sdt.gxTv_SdtProveedores_Proveedoresnombre ;
         gxTv_SdtProveedores_Proveedorestelefono = sdt.gxTv_SdtProveedores_Proveedorestelefono ;
         gxTv_SdtProveedores_Proveedorescorreo = sdt.gxTv_SdtProveedores_Proveedorescorreo ;
         gxTv_SdtProveedores_Proveedoresdireccion = sdt.gxTv_SdtProveedores_Proveedoresdireccion ;
         gxTv_SdtProveedores_Mode = sdt.gxTv_SdtProveedores_Mode ;
         gxTv_SdtProveedores_Initialized = sdt.gxTv_SdtProveedores_Initialized ;
         gxTv_SdtProveedores_Proveedorescodigo_Z = sdt.gxTv_SdtProveedores_Proveedorescodigo_Z ;
         gxTv_SdtProveedores_Proveedoresnombre_Z = sdt.gxTv_SdtProveedores_Proveedoresnombre_Z ;
         gxTv_SdtProveedores_Proveedorestelefono_Z = sdt.gxTv_SdtProveedores_Proveedorestelefono_Z ;
         gxTv_SdtProveedores_Proveedorescorreo_Z = sdt.gxTv_SdtProveedores_Proveedorescorreo_Z ;
         gxTv_SdtProveedores_Proveedoresdireccion_Z = sdt.gxTv_SdtProveedores_Proveedoresdireccion_Z ;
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
         AddObjectProperty("ProveedoresCodigo", gxTv_SdtProveedores_Proveedorescodigo, false, includeNonInitialized);
         AddObjectProperty("ProveedoresNombre", gxTv_SdtProveedores_Proveedoresnombre, false, includeNonInitialized);
         AddObjectProperty("ProveedoresTelefono", gxTv_SdtProveedores_Proveedorestelefono, false, includeNonInitialized);
         AddObjectProperty("ProveedoresCorreo", gxTv_SdtProveedores_Proveedorescorreo, false, includeNonInitialized);
         AddObjectProperty("ProveedoresDireccion", gxTv_SdtProveedores_Proveedoresdireccion, false, includeNonInitialized);
         if ( includeState )
         {
            AddObjectProperty("Mode", gxTv_SdtProveedores_Mode, false, includeNonInitialized);
            AddObjectProperty("Initialized", gxTv_SdtProveedores_Initialized, false, includeNonInitialized);
            AddObjectProperty("ProveedoresCodigo_Z", gxTv_SdtProveedores_Proveedorescodigo_Z, false, includeNonInitialized);
            AddObjectProperty("ProveedoresNombre_Z", gxTv_SdtProveedores_Proveedoresnombre_Z, false, includeNonInitialized);
            AddObjectProperty("ProveedoresTelefono_Z", gxTv_SdtProveedores_Proveedorestelefono_Z, false, includeNonInitialized);
            AddObjectProperty("ProveedoresCorreo_Z", gxTv_SdtProveedores_Proveedorescorreo_Z, false, includeNonInitialized);
            AddObjectProperty("ProveedoresDireccion_Z", gxTv_SdtProveedores_Proveedoresdireccion_Z, false, includeNonInitialized);
         }
         return  ;
      }

      public void UpdateDirties( SdtProveedores sdt )
      {
         if ( sdt.IsDirty("ProveedoresCodigo") )
         {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Proveedorescodigo = sdt.gxTv_SdtProveedores_Proveedorescodigo ;
         }
         if ( sdt.IsDirty("ProveedoresNombre") )
         {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Proveedoresnombre = sdt.gxTv_SdtProveedores_Proveedoresnombre ;
         }
         if ( sdt.IsDirty("ProveedoresTelefono") )
         {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Proveedorestelefono = sdt.gxTv_SdtProveedores_Proveedorestelefono ;
         }
         if ( sdt.IsDirty("ProveedoresCorreo") )
         {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Proveedorescorreo = sdt.gxTv_SdtProveedores_Proveedorescorreo ;
         }
         if ( sdt.IsDirty("ProveedoresDireccion") )
         {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Proveedoresdireccion = sdt.gxTv_SdtProveedores_Proveedoresdireccion ;
         }
         return  ;
      }

      [  SoapElement( ElementName = "ProveedoresCodigo" )]
      [  XmlElement( ElementName = "ProveedoresCodigo"   )]
      public int gxTpr_Proveedorescodigo
      {
         get {
            return gxTv_SdtProveedores_Proveedorescodigo ;
         }

         set {
            sdtIsNull = 0;
            if ( gxTv_SdtProveedores_Proveedorescodigo != value )
            {
               gxTv_SdtProveedores_Mode = "INS";
               this.gxTv_SdtProveedores_Proveedorescodigo_Z_SetNull( );
               this.gxTv_SdtProveedores_Proveedoresnombre_Z_SetNull( );
               this.gxTv_SdtProveedores_Proveedorestelefono_Z_SetNull( );
               this.gxTv_SdtProveedores_Proveedorescorreo_Z_SetNull( );
               this.gxTv_SdtProveedores_Proveedoresdireccion_Z_SetNull( );
            }
            gxTv_SdtProveedores_Proveedorescodigo = value;
            SetDirty("Proveedorescodigo");
         }

      }

      [  SoapElement( ElementName = "ProveedoresNombre" )]
      [  XmlElement( ElementName = "ProveedoresNombre"   )]
      public string gxTpr_Proveedoresnombre
      {
         get {
            return gxTv_SdtProveedores_Proveedoresnombre ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Proveedoresnombre = value;
            SetDirty("Proveedoresnombre");
         }

      }

      [  SoapElement( ElementName = "ProveedoresTelefono" )]
      [  XmlElement( ElementName = "ProveedoresTelefono"   )]
      public string gxTpr_Proveedorestelefono
      {
         get {
            return gxTv_SdtProveedores_Proveedorestelefono ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Proveedorestelefono = value;
            SetDirty("Proveedorestelefono");
         }

      }

      [  SoapElement( ElementName = "ProveedoresCorreo" )]
      [  XmlElement( ElementName = "ProveedoresCorreo"   )]
      public string gxTpr_Proveedorescorreo
      {
         get {
            return gxTv_SdtProveedores_Proveedorescorreo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Proveedorescorreo = value;
            SetDirty("Proveedorescorreo");
         }

      }

      [  SoapElement( ElementName = "ProveedoresDireccion" )]
      [  XmlElement( ElementName = "ProveedoresDireccion"   )]
      public string gxTpr_Proveedoresdireccion
      {
         get {
            return gxTv_SdtProveedores_Proveedoresdireccion ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Proveedoresdireccion = value;
            SetDirty("Proveedoresdireccion");
         }

      }

      [  SoapElement( ElementName = "Mode" )]
      [  XmlElement( ElementName = "Mode"   )]
      public string gxTpr_Mode
      {
         get {
            return gxTv_SdtProveedores_Mode ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Mode = value;
            SetDirty("Mode");
         }

      }

      public void gxTv_SdtProveedores_Mode_SetNull( )
      {
         gxTv_SdtProveedores_Mode = "";
         SetDirty("Mode");
         return  ;
      }

      public bool gxTv_SdtProveedores_Mode_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "Initialized" )]
      [  XmlElement( ElementName = "Initialized"   )]
      public short gxTpr_Initialized
      {
         get {
            return gxTv_SdtProveedores_Initialized ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Initialized = value;
            SetDirty("Initialized");
         }

      }

      public void gxTv_SdtProveedores_Initialized_SetNull( )
      {
         gxTv_SdtProveedores_Initialized = 0;
         SetDirty("Initialized");
         return  ;
      }

      public bool gxTv_SdtProveedores_Initialized_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ProveedoresCodigo_Z" )]
      [  XmlElement( ElementName = "ProveedoresCodigo_Z"   )]
      public int gxTpr_Proveedorescodigo_Z
      {
         get {
            return gxTv_SdtProveedores_Proveedorescodigo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Proveedorescodigo_Z = value;
            SetDirty("Proveedorescodigo_Z");
         }

      }

      public void gxTv_SdtProveedores_Proveedorescodigo_Z_SetNull( )
      {
         gxTv_SdtProveedores_Proveedorescodigo_Z = 0;
         SetDirty("Proveedorescodigo_Z");
         return  ;
      }

      public bool gxTv_SdtProveedores_Proveedorescodigo_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ProveedoresNombre_Z" )]
      [  XmlElement( ElementName = "ProveedoresNombre_Z"   )]
      public string gxTpr_Proveedoresnombre_Z
      {
         get {
            return gxTv_SdtProveedores_Proveedoresnombre_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Proveedoresnombre_Z = value;
            SetDirty("Proveedoresnombre_Z");
         }

      }

      public void gxTv_SdtProveedores_Proveedoresnombre_Z_SetNull( )
      {
         gxTv_SdtProveedores_Proveedoresnombre_Z = "";
         SetDirty("Proveedoresnombre_Z");
         return  ;
      }

      public bool gxTv_SdtProveedores_Proveedoresnombre_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ProveedoresTelefono_Z" )]
      [  XmlElement( ElementName = "ProveedoresTelefono_Z"   )]
      public string gxTpr_Proveedorestelefono_Z
      {
         get {
            return gxTv_SdtProveedores_Proveedorestelefono_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Proveedorestelefono_Z = value;
            SetDirty("Proveedorestelefono_Z");
         }

      }

      public void gxTv_SdtProveedores_Proveedorestelefono_Z_SetNull( )
      {
         gxTv_SdtProveedores_Proveedorestelefono_Z = "";
         SetDirty("Proveedorestelefono_Z");
         return  ;
      }

      public bool gxTv_SdtProveedores_Proveedorestelefono_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ProveedoresCorreo_Z" )]
      [  XmlElement( ElementName = "ProveedoresCorreo_Z"   )]
      public string gxTpr_Proveedorescorreo_Z
      {
         get {
            return gxTv_SdtProveedores_Proveedorescorreo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Proveedorescorreo_Z = value;
            SetDirty("Proveedorescorreo_Z");
         }

      }

      public void gxTv_SdtProveedores_Proveedorescorreo_Z_SetNull( )
      {
         gxTv_SdtProveedores_Proveedorescorreo_Z = "";
         SetDirty("Proveedorescorreo_Z");
         return  ;
      }

      public bool gxTv_SdtProveedores_Proveedorescorreo_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ProveedoresDireccion_Z" )]
      [  XmlElement( ElementName = "ProveedoresDireccion_Z"   )]
      public string gxTpr_Proveedoresdireccion_Z
      {
         get {
            return gxTv_SdtProveedores_Proveedoresdireccion_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProveedores_Proveedoresdireccion_Z = value;
            SetDirty("Proveedoresdireccion_Z");
         }

      }

      public void gxTv_SdtProveedores_Proveedoresdireccion_Z_SetNull( )
      {
         gxTv_SdtProveedores_Proveedoresdireccion_Z = "";
         SetDirty("Proveedoresdireccion_Z");
         return  ;
      }

      public bool gxTv_SdtProveedores_Proveedoresdireccion_Z_IsNull( )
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
         gxTv_SdtProveedores_Proveedoresnombre = "";
         gxTv_SdtProveedores_Proveedorestelefono = "";
         gxTv_SdtProveedores_Proveedorescorreo = "";
         gxTv_SdtProveedores_Proveedoresdireccion = "";
         gxTv_SdtProveedores_Mode = "";
         gxTv_SdtProveedores_Proveedoresnombre_Z = "";
         gxTv_SdtProveedores_Proveedorestelefono_Z = "";
         gxTv_SdtProveedores_Proveedorescorreo_Z = "";
         gxTv_SdtProveedores_Proveedoresdireccion_Z = "";
         IGxSilentTrn obj;
         obj = (IGxSilentTrn)ClassLoader.FindInstance( "proveedores", "GeneXus.Programs.proveedores_bc", new Object[] {context}, constructorCallingAssembly);;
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
      private short gxTv_SdtProveedores_Initialized ;
      private int gxTv_SdtProveedores_Proveedorescodigo ;
      private int gxTv_SdtProveedores_Proveedorescodigo_Z ;
      private string gxTv_SdtProveedores_Proveedoresnombre ;
      private string gxTv_SdtProveedores_Proveedorestelefono ;
      private string gxTv_SdtProveedores_Proveedorescorreo ;
      private string gxTv_SdtProveedores_Proveedoresdireccion ;
      private string gxTv_SdtProveedores_Mode ;
      private string gxTv_SdtProveedores_Proveedoresnombre_Z ;
      private string gxTv_SdtProveedores_Proveedorestelefono_Z ;
      private string gxTv_SdtProveedores_Proveedorescorreo_Z ;
      private string gxTv_SdtProveedores_Proveedoresdireccion_Z ;
   }

   [DataContract(Name = @"Proveedores", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtProveedores_RESTInterface : GxGenericCollectionItem<SdtProveedores>
   {
      public SdtProveedores_RESTInterface( ) : base()
      {
      }

      public SdtProveedores_RESTInterface( SdtProveedores psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "ProveedoresCodigo" , Order = 0 )]
      [GxSeudo()]
      public string gxTpr_Proveedorescodigo
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( (decimal)(sdt.gxTpr_Proveedorescodigo), 8, 0)) ;
         }

         set {
            sdt.gxTpr_Proveedorescodigo = (int)(Math.Round(NumberUtil.Val( value, "."), 18, MidpointRounding.ToEven));
         }

      }

      [DataMember( Name = "ProveedoresNombre" , Order = 1 )]
      [GxSeudo()]
      public string gxTpr_Proveedoresnombre
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Proveedoresnombre) ;
         }

         set {
            sdt.gxTpr_Proveedoresnombre = value;
         }

      }

      [DataMember( Name = "ProveedoresTelefono" , Order = 2 )]
      [GxSeudo()]
      public string gxTpr_Proveedorestelefono
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Proveedorestelefono) ;
         }

         set {
            sdt.gxTpr_Proveedorestelefono = value;
         }

      }

      [DataMember( Name = "ProveedoresCorreo" , Order = 3 )]
      [GxSeudo()]
      public string gxTpr_Proveedorescorreo
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Proveedorescorreo) ;
         }

         set {
            sdt.gxTpr_Proveedorescorreo = value;
         }

      }

      [DataMember( Name = "ProveedoresDireccion" , Order = 4 )]
      [GxSeudo()]
      public string gxTpr_Proveedoresdireccion
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Proveedoresdireccion) ;
         }

         set {
            sdt.gxTpr_Proveedoresdireccion = value;
         }

      }

      public SdtProveedores sdt
      {
         get {
            return (SdtProveedores)Sdt ;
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
            sdt = new SdtProveedores() ;
         }
      }

      [DataMember( Name = "gx_md5_hash", Order = 5 )]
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

   [DataContract(Name = @"Proveedores", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtProveedores_RESTLInterface : GxGenericCollectionItem<SdtProveedores>
   {
      public SdtProveedores_RESTLInterface( ) : base()
      {
      }

      public SdtProveedores_RESTLInterface( SdtProveedores psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "ProveedoresNombre" , Order = 0 )]
      [GxSeudo()]
      public string gxTpr_Proveedoresnombre
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Proveedoresnombre) ;
         }

         set {
            sdt.gxTpr_Proveedoresnombre = value;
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

      public SdtProveedores sdt
      {
         get {
            return (SdtProveedores)Sdt ;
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
            sdt = new SdtProveedores() ;
         }
      }

   }

}
