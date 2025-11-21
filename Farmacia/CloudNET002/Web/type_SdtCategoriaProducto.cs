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
   [XmlRoot(ElementName = "CategoriaProducto" )]
   [XmlType(TypeName =  "CategoriaProducto" , Namespace = "Farmacia" )]
   [Serializable]
   public class SdtCategoriaProducto : GxSilentTrnSdt
   {
      public SdtCategoriaProducto( )
      {
      }

      public SdtCategoriaProducto( IGxContext context )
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

      public void Load( short AV5CategoriaProductoCodigo )
      {
         IGxSilentTrn obj;
         obj = getTransaction();
         obj.LoadKey(new Object[] {(short)AV5CategoriaProductoCodigo});
         return  ;
      }

      public override Object[][] GetBCKey( )
      {
         return (Object[][])(new Object[][]{new Object[]{"CategoriaProductoCodigo", typeof(short)}}) ;
      }

      public override GXProperties GetMetadata( )
      {
         GXProperties metadata = new GXProperties();
         metadata.Set("Name", "CategoriaProducto");
         metadata.Set("BT", "CategoriaProducto");
         metadata.Set("PK", "[ \"CategoriaProductoCodigo\" ]");
         metadata.Set("PKAssigned", "[ \"CategoriaProductoCodigo\" ]");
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
         state.Add("gxTpr_Categoriaproductocodigo_Z");
         state.Add("gxTpr_Categoriaproductonombre_Z");
         return state ;
      }

      public override void Copy( GxUserType source )
      {
         SdtCategoriaProducto sdt;
         sdt = (SdtCategoriaProducto)(source);
         gxTv_SdtCategoriaProducto_Categoriaproductocodigo = sdt.gxTv_SdtCategoriaProducto_Categoriaproductocodigo ;
         gxTv_SdtCategoriaProducto_Categoriaproductonombre = sdt.gxTv_SdtCategoriaProducto_Categoriaproductonombre ;
         gxTv_SdtCategoriaProducto_Mode = sdt.gxTv_SdtCategoriaProducto_Mode ;
         gxTv_SdtCategoriaProducto_Initialized = sdt.gxTv_SdtCategoriaProducto_Initialized ;
         gxTv_SdtCategoriaProducto_Categoriaproductocodigo_Z = sdt.gxTv_SdtCategoriaProducto_Categoriaproductocodigo_Z ;
         gxTv_SdtCategoriaProducto_Categoriaproductonombre_Z = sdt.gxTv_SdtCategoriaProducto_Categoriaproductonombre_Z ;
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
         AddObjectProperty("CategoriaProductoCodigo", gxTv_SdtCategoriaProducto_Categoriaproductocodigo, false, includeNonInitialized);
         AddObjectProperty("CategoriaProductoNombre", gxTv_SdtCategoriaProducto_Categoriaproductonombre, false, includeNonInitialized);
         if ( includeState )
         {
            AddObjectProperty("Mode", gxTv_SdtCategoriaProducto_Mode, false, includeNonInitialized);
            AddObjectProperty("Initialized", gxTv_SdtCategoriaProducto_Initialized, false, includeNonInitialized);
            AddObjectProperty("CategoriaProductoCodigo_Z", gxTv_SdtCategoriaProducto_Categoriaproductocodigo_Z, false, includeNonInitialized);
            AddObjectProperty("CategoriaProductoNombre_Z", gxTv_SdtCategoriaProducto_Categoriaproductonombre_Z, false, includeNonInitialized);
         }
         return  ;
      }

      public void UpdateDirties( SdtCategoriaProducto sdt )
      {
         if ( sdt.IsDirty("CategoriaProductoCodigo") )
         {
            sdtIsNull = 0;
            gxTv_SdtCategoriaProducto_Categoriaproductocodigo = sdt.gxTv_SdtCategoriaProducto_Categoriaproductocodigo ;
         }
         if ( sdt.IsDirty("CategoriaProductoNombre") )
         {
            sdtIsNull = 0;
            gxTv_SdtCategoriaProducto_Categoriaproductonombre = sdt.gxTv_SdtCategoriaProducto_Categoriaproductonombre ;
         }
         return  ;
      }

      [  SoapElement( ElementName = "CategoriaProductoCodigo" )]
      [  XmlElement( ElementName = "CategoriaProductoCodigo"   )]
      public short gxTpr_Categoriaproductocodigo
      {
         get {
            return gxTv_SdtCategoriaProducto_Categoriaproductocodigo ;
         }

         set {
            sdtIsNull = 0;
            if ( gxTv_SdtCategoriaProducto_Categoriaproductocodigo != value )
            {
               gxTv_SdtCategoriaProducto_Mode = "INS";
               this.gxTv_SdtCategoriaProducto_Categoriaproductocodigo_Z_SetNull( );
               this.gxTv_SdtCategoriaProducto_Categoriaproductonombre_Z_SetNull( );
            }
            gxTv_SdtCategoriaProducto_Categoriaproductocodigo = value;
            SetDirty("Categoriaproductocodigo");
         }

      }

      [  SoapElement( ElementName = "CategoriaProductoNombre" )]
      [  XmlElement( ElementName = "CategoriaProductoNombre"   )]
      public string gxTpr_Categoriaproductonombre
      {
         get {
            return gxTv_SdtCategoriaProducto_Categoriaproductonombre ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtCategoriaProducto_Categoriaproductonombre = value;
            SetDirty("Categoriaproductonombre");
         }

      }

      [  SoapElement( ElementName = "Mode" )]
      [  XmlElement( ElementName = "Mode"   )]
      public string gxTpr_Mode
      {
         get {
            return gxTv_SdtCategoriaProducto_Mode ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtCategoriaProducto_Mode = value;
            SetDirty("Mode");
         }

      }

      public void gxTv_SdtCategoriaProducto_Mode_SetNull( )
      {
         gxTv_SdtCategoriaProducto_Mode = "";
         SetDirty("Mode");
         return  ;
      }

      public bool gxTv_SdtCategoriaProducto_Mode_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "Initialized" )]
      [  XmlElement( ElementName = "Initialized"   )]
      public short gxTpr_Initialized
      {
         get {
            return gxTv_SdtCategoriaProducto_Initialized ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtCategoriaProducto_Initialized = value;
            SetDirty("Initialized");
         }

      }

      public void gxTv_SdtCategoriaProducto_Initialized_SetNull( )
      {
         gxTv_SdtCategoriaProducto_Initialized = 0;
         SetDirty("Initialized");
         return  ;
      }

      public bool gxTv_SdtCategoriaProducto_Initialized_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "CategoriaProductoCodigo_Z" )]
      [  XmlElement( ElementName = "CategoriaProductoCodigo_Z"   )]
      public short gxTpr_Categoriaproductocodigo_Z
      {
         get {
            return gxTv_SdtCategoriaProducto_Categoriaproductocodigo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtCategoriaProducto_Categoriaproductocodigo_Z = value;
            SetDirty("Categoriaproductocodigo_Z");
         }

      }

      public void gxTv_SdtCategoriaProducto_Categoriaproductocodigo_Z_SetNull( )
      {
         gxTv_SdtCategoriaProducto_Categoriaproductocodigo_Z = 0;
         SetDirty("Categoriaproductocodigo_Z");
         return  ;
      }

      public bool gxTv_SdtCategoriaProducto_Categoriaproductocodigo_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "CategoriaProductoNombre_Z" )]
      [  XmlElement( ElementName = "CategoriaProductoNombre_Z"   )]
      public string gxTpr_Categoriaproductonombre_Z
      {
         get {
            return gxTv_SdtCategoriaProducto_Categoriaproductonombre_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtCategoriaProducto_Categoriaproductonombre_Z = value;
            SetDirty("Categoriaproductonombre_Z");
         }

      }

      public void gxTv_SdtCategoriaProducto_Categoriaproductonombre_Z_SetNull( )
      {
         gxTv_SdtCategoriaProducto_Categoriaproductonombre_Z = "";
         SetDirty("Categoriaproductonombre_Z");
         return  ;
      }

      public bool gxTv_SdtCategoriaProducto_Categoriaproductonombre_Z_IsNull( )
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
         gxTv_SdtCategoriaProducto_Categoriaproductonombre = "";
         gxTv_SdtCategoriaProducto_Mode = "";
         gxTv_SdtCategoriaProducto_Categoriaproductonombre_Z = "";
         IGxSilentTrn obj;
         obj = (IGxSilentTrn)ClassLoader.FindInstance( "categoriaproducto", "GeneXus.Programs.categoriaproducto_bc", new Object[] {context}, constructorCallingAssembly);;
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

      private short gxTv_SdtCategoriaProducto_Categoriaproductocodigo ;
      private short sdtIsNull ;
      private short gxTv_SdtCategoriaProducto_Initialized ;
      private short gxTv_SdtCategoriaProducto_Categoriaproductocodigo_Z ;
      private string gxTv_SdtCategoriaProducto_Categoriaproductonombre ;
      private string gxTv_SdtCategoriaProducto_Mode ;
      private string gxTv_SdtCategoriaProducto_Categoriaproductonombre_Z ;
   }

   [DataContract(Name = @"CategoriaProducto", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtCategoriaProducto_RESTInterface : GxGenericCollectionItem<SdtCategoriaProducto>
   {
      public SdtCategoriaProducto_RESTInterface( ) : base()
      {
      }

      public SdtCategoriaProducto_RESTInterface( SdtCategoriaProducto psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "CategoriaProductoCodigo" , Order = 0 )]
      [GxSeudo()]
      public Nullable<short> gxTpr_Categoriaproductocodigo
      {
         get {
            return sdt.gxTpr_Categoriaproductocodigo ;
         }

         set {
            sdt.gxTpr_Categoriaproductocodigo = (short)(value.HasValue ? value.Value : 0);
         }

      }

      [DataMember( Name = "CategoriaProductoNombre" , Order = 1 )]
      [GxSeudo()]
      public string gxTpr_Categoriaproductonombre
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Categoriaproductonombre) ;
         }

         set {
            sdt.gxTpr_Categoriaproductonombre = value;
         }

      }

      public SdtCategoriaProducto sdt
      {
         get {
            return (SdtCategoriaProducto)Sdt ;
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
            sdt = new SdtCategoriaProducto() ;
         }
      }

      [DataMember( Name = "gx_md5_hash", Order = 2 )]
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

   [DataContract(Name = @"CategoriaProducto", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtCategoriaProducto_RESTLInterface : GxGenericCollectionItem<SdtCategoriaProducto>
   {
      public SdtCategoriaProducto_RESTLInterface( ) : base()
      {
      }

      public SdtCategoriaProducto_RESTLInterface( SdtCategoriaProducto psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "CategoriaProductoNombre" , Order = 0 )]
      [GxSeudo()]
      public string gxTpr_Categoriaproductonombre
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Categoriaproductonombre) ;
         }

         set {
            sdt.gxTpr_Categoriaproductonombre = value;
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

      public SdtCategoriaProducto sdt
      {
         get {
            return (SdtCategoriaProducto)Sdt ;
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
            sdt = new SdtCategoriaProducto() ;
         }
      }

   }

}
