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
   [XmlRoot(ElementName = "Clientes" )]
   [XmlType(TypeName =  "Clientes" , Namespace = "Farmacia" )]
   [Serializable]
   public class SdtClientes : GxSilentTrnSdt
   {
      public SdtClientes( )
      {
      }

      public SdtClientes( IGxContext context )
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

      public void Load( int AV18ClientesDocumento )
      {
         IGxSilentTrn obj;
         obj = getTransaction();
         obj.LoadKey(new Object[] {(int)AV18ClientesDocumento});
         return  ;
      }

      public override Object[][] GetBCKey( )
      {
         return (Object[][])(new Object[][]{new Object[]{"ClientesDocumento", typeof(int)}}) ;
      }

      public override GXProperties GetMetadata( )
      {
         GXProperties metadata = new GXProperties();
         metadata.Set("Name", "Clientes");
         metadata.Set("BT", "Clientes");
         metadata.Set("PK", "[ \"ClientesDocumento\" ]");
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
         state.Add("gxTpr_Clientesdocumento_Z");
         state.Add("gxTpr_Clientesnombres_Z");
         state.Add("gxTpr_Clientesapellidos_Z");
         state.Add("gxTpr_Clientescorreo_Z");
         state.Add("gxTpr_Clientestelefono_Z");
         return state ;
      }

      public override void Copy( GxUserType source )
      {
         SdtClientes sdt;
         sdt = (SdtClientes)(source);
         gxTv_SdtClientes_Clientesdocumento = sdt.gxTv_SdtClientes_Clientesdocumento ;
         gxTv_SdtClientes_Clientesnombres = sdt.gxTv_SdtClientes_Clientesnombres ;
         gxTv_SdtClientes_Clientesapellidos = sdt.gxTv_SdtClientes_Clientesapellidos ;
         gxTv_SdtClientes_Clientescorreo = sdt.gxTv_SdtClientes_Clientescorreo ;
         gxTv_SdtClientes_Clientestelefono = sdt.gxTv_SdtClientes_Clientestelefono ;
         gxTv_SdtClientes_Mode = sdt.gxTv_SdtClientes_Mode ;
         gxTv_SdtClientes_Initialized = sdt.gxTv_SdtClientes_Initialized ;
         gxTv_SdtClientes_Clientesdocumento_Z = sdt.gxTv_SdtClientes_Clientesdocumento_Z ;
         gxTv_SdtClientes_Clientesnombres_Z = sdt.gxTv_SdtClientes_Clientesnombres_Z ;
         gxTv_SdtClientes_Clientesapellidos_Z = sdt.gxTv_SdtClientes_Clientesapellidos_Z ;
         gxTv_SdtClientes_Clientescorreo_Z = sdt.gxTv_SdtClientes_Clientescorreo_Z ;
         gxTv_SdtClientes_Clientestelefono_Z = sdt.gxTv_SdtClientes_Clientestelefono_Z ;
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
         AddObjectProperty("ClientesDocumento", gxTv_SdtClientes_Clientesdocumento, false, includeNonInitialized);
         AddObjectProperty("ClientesNombres", gxTv_SdtClientes_Clientesnombres, false, includeNonInitialized);
         AddObjectProperty("ClientesApellidos", gxTv_SdtClientes_Clientesapellidos, false, includeNonInitialized);
         AddObjectProperty("ClientesCorreo", gxTv_SdtClientes_Clientescorreo, false, includeNonInitialized);
         AddObjectProperty("ClientesTelefono", gxTv_SdtClientes_Clientestelefono, false, includeNonInitialized);
         if ( includeState )
         {
            AddObjectProperty("Mode", gxTv_SdtClientes_Mode, false, includeNonInitialized);
            AddObjectProperty("Initialized", gxTv_SdtClientes_Initialized, false, includeNonInitialized);
            AddObjectProperty("ClientesDocumento_Z", gxTv_SdtClientes_Clientesdocumento_Z, false, includeNonInitialized);
            AddObjectProperty("ClientesNombres_Z", gxTv_SdtClientes_Clientesnombres_Z, false, includeNonInitialized);
            AddObjectProperty("ClientesApellidos_Z", gxTv_SdtClientes_Clientesapellidos_Z, false, includeNonInitialized);
            AddObjectProperty("ClientesCorreo_Z", gxTv_SdtClientes_Clientescorreo_Z, false, includeNonInitialized);
            AddObjectProperty("ClientesTelefono_Z", gxTv_SdtClientes_Clientestelefono_Z, false, includeNonInitialized);
         }
         return  ;
      }

      public void UpdateDirties( SdtClientes sdt )
      {
         if ( sdt.IsDirty("ClientesDocumento") )
         {
            sdtIsNull = 0;
            gxTv_SdtClientes_Clientesdocumento = sdt.gxTv_SdtClientes_Clientesdocumento ;
         }
         if ( sdt.IsDirty("ClientesNombres") )
         {
            sdtIsNull = 0;
            gxTv_SdtClientes_Clientesnombres = sdt.gxTv_SdtClientes_Clientesnombres ;
         }
         if ( sdt.IsDirty("ClientesApellidos") )
         {
            sdtIsNull = 0;
            gxTv_SdtClientes_Clientesapellidos = sdt.gxTv_SdtClientes_Clientesapellidos ;
         }
         if ( sdt.IsDirty("ClientesCorreo") )
         {
            sdtIsNull = 0;
            gxTv_SdtClientes_Clientescorreo = sdt.gxTv_SdtClientes_Clientescorreo ;
         }
         if ( sdt.IsDirty("ClientesTelefono") )
         {
            sdtIsNull = 0;
            gxTv_SdtClientes_Clientestelefono = sdt.gxTv_SdtClientes_Clientestelefono ;
         }
         return  ;
      }

      [  SoapElement( ElementName = "ClientesDocumento" )]
      [  XmlElement( ElementName = "ClientesDocumento"   )]
      public int gxTpr_Clientesdocumento
      {
         get {
            return gxTv_SdtClientes_Clientesdocumento ;
         }

         set {
            sdtIsNull = 0;
            if ( gxTv_SdtClientes_Clientesdocumento != value )
            {
               gxTv_SdtClientes_Mode = "INS";
               this.gxTv_SdtClientes_Clientesdocumento_Z_SetNull( );
               this.gxTv_SdtClientes_Clientesnombres_Z_SetNull( );
               this.gxTv_SdtClientes_Clientesapellidos_Z_SetNull( );
               this.gxTv_SdtClientes_Clientescorreo_Z_SetNull( );
               this.gxTv_SdtClientes_Clientestelefono_Z_SetNull( );
            }
            gxTv_SdtClientes_Clientesdocumento = value;
            SetDirty("Clientesdocumento");
         }

      }

      [  SoapElement( ElementName = "ClientesNombres" )]
      [  XmlElement( ElementName = "ClientesNombres"   )]
      public string gxTpr_Clientesnombres
      {
         get {
            return gxTv_SdtClientes_Clientesnombres ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtClientes_Clientesnombres = value;
            SetDirty("Clientesnombres");
         }

      }

      [  SoapElement( ElementName = "ClientesApellidos" )]
      [  XmlElement( ElementName = "ClientesApellidos"   )]
      public string gxTpr_Clientesapellidos
      {
         get {
            return gxTv_SdtClientes_Clientesapellidos ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtClientes_Clientesapellidos = value;
            SetDirty("Clientesapellidos");
         }

      }

      [  SoapElement( ElementName = "ClientesCorreo" )]
      [  XmlElement( ElementName = "ClientesCorreo"   )]
      public string gxTpr_Clientescorreo
      {
         get {
            return gxTv_SdtClientes_Clientescorreo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtClientes_Clientescorreo = value;
            SetDirty("Clientescorreo");
         }

      }

      [  SoapElement( ElementName = "ClientesTelefono" )]
      [  XmlElement( ElementName = "ClientesTelefono"   )]
      public string gxTpr_Clientestelefono
      {
         get {
            return gxTv_SdtClientes_Clientestelefono ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtClientes_Clientestelefono = value;
            SetDirty("Clientestelefono");
         }

      }

      [  SoapElement( ElementName = "Mode" )]
      [  XmlElement( ElementName = "Mode"   )]
      public string gxTpr_Mode
      {
         get {
            return gxTv_SdtClientes_Mode ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtClientes_Mode = value;
            SetDirty("Mode");
         }

      }

      public void gxTv_SdtClientes_Mode_SetNull( )
      {
         gxTv_SdtClientes_Mode = "";
         SetDirty("Mode");
         return  ;
      }

      public bool gxTv_SdtClientes_Mode_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "Initialized" )]
      [  XmlElement( ElementName = "Initialized"   )]
      public short gxTpr_Initialized
      {
         get {
            return gxTv_SdtClientes_Initialized ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtClientes_Initialized = value;
            SetDirty("Initialized");
         }

      }

      public void gxTv_SdtClientes_Initialized_SetNull( )
      {
         gxTv_SdtClientes_Initialized = 0;
         SetDirty("Initialized");
         return  ;
      }

      public bool gxTv_SdtClientes_Initialized_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ClientesDocumento_Z" )]
      [  XmlElement( ElementName = "ClientesDocumento_Z"   )]
      public int gxTpr_Clientesdocumento_Z
      {
         get {
            return gxTv_SdtClientes_Clientesdocumento_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtClientes_Clientesdocumento_Z = value;
            SetDirty("Clientesdocumento_Z");
         }

      }

      public void gxTv_SdtClientes_Clientesdocumento_Z_SetNull( )
      {
         gxTv_SdtClientes_Clientesdocumento_Z = 0;
         SetDirty("Clientesdocumento_Z");
         return  ;
      }

      public bool gxTv_SdtClientes_Clientesdocumento_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ClientesNombres_Z" )]
      [  XmlElement( ElementName = "ClientesNombres_Z"   )]
      public string gxTpr_Clientesnombres_Z
      {
         get {
            return gxTv_SdtClientes_Clientesnombres_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtClientes_Clientesnombres_Z = value;
            SetDirty("Clientesnombres_Z");
         }

      }

      public void gxTv_SdtClientes_Clientesnombres_Z_SetNull( )
      {
         gxTv_SdtClientes_Clientesnombres_Z = "";
         SetDirty("Clientesnombres_Z");
         return  ;
      }

      public bool gxTv_SdtClientes_Clientesnombres_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ClientesApellidos_Z" )]
      [  XmlElement( ElementName = "ClientesApellidos_Z"   )]
      public string gxTpr_Clientesapellidos_Z
      {
         get {
            return gxTv_SdtClientes_Clientesapellidos_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtClientes_Clientesapellidos_Z = value;
            SetDirty("Clientesapellidos_Z");
         }

      }

      public void gxTv_SdtClientes_Clientesapellidos_Z_SetNull( )
      {
         gxTv_SdtClientes_Clientesapellidos_Z = "";
         SetDirty("Clientesapellidos_Z");
         return  ;
      }

      public bool gxTv_SdtClientes_Clientesapellidos_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ClientesCorreo_Z" )]
      [  XmlElement( ElementName = "ClientesCorreo_Z"   )]
      public string gxTpr_Clientescorreo_Z
      {
         get {
            return gxTv_SdtClientes_Clientescorreo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtClientes_Clientescorreo_Z = value;
            SetDirty("Clientescorreo_Z");
         }

      }

      public void gxTv_SdtClientes_Clientescorreo_Z_SetNull( )
      {
         gxTv_SdtClientes_Clientescorreo_Z = "";
         SetDirty("Clientescorreo_Z");
         return  ;
      }

      public bool gxTv_SdtClientes_Clientescorreo_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ClientesTelefono_Z" )]
      [  XmlElement( ElementName = "ClientesTelefono_Z"   )]
      public string gxTpr_Clientestelefono_Z
      {
         get {
            return gxTv_SdtClientes_Clientestelefono_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtClientes_Clientestelefono_Z = value;
            SetDirty("Clientestelefono_Z");
         }

      }

      public void gxTv_SdtClientes_Clientestelefono_Z_SetNull( )
      {
         gxTv_SdtClientes_Clientestelefono_Z = "";
         SetDirty("Clientestelefono_Z");
         return  ;
      }

      public bool gxTv_SdtClientes_Clientestelefono_Z_IsNull( )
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
         gxTv_SdtClientes_Clientesnombres = "";
         gxTv_SdtClientes_Clientesapellidos = "";
         gxTv_SdtClientes_Clientescorreo = "";
         gxTv_SdtClientes_Clientestelefono = "";
         gxTv_SdtClientes_Mode = "";
         gxTv_SdtClientes_Clientesnombres_Z = "";
         gxTv_SdtClientes_Clientesapellidos_Z = "";
         gxTv_SdtClientes_Clientescorreo_Z = "";
         gxTv_SdtClientes_Clientestelefono_Z = "";
         IGxSilentTrn obj;
         obj = (IGxSilentTrn)ClassLoader.FindInstance( "clientes", "GeneXus.Programs.clientes_bc", new Object[] {context}, constructorCallingAssembly);;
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
      private short gxTv_SdtClientes_Initialized ;
      private int gxTv_SdtClientes_Clientesdocumento ;
      private int gxTv_SdtClientes_Clientesdocumento_Z ;
      private string gxTv_SdtClientes_Clientesnombres ;
      private string gxTv_SdtClientes_Clientesapellidos ;
      private string gxTv_SdtClientes_Clientescorreo ;
      private string gxTv_SdtClientes_Clientestelefono ;
      private string gxTv_SdtClientes_Mode ;
      private string gxTv_SdtClientes_Clientesnombres_Z ;
      private string gxTv_SdtClientes_Clientesapellidos_Z ;
      private string gxTv_SdtClientes_Clientescorreo_Z ;
      private string gxTv_SdtClientes_Clientestelefono_Z ;
   }

   [DataContract(Name = @"Clientes", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtClientes_RESTInterface : GxGenericCollectionItem<SdtClientes>
   {
      public SdtClientes_RESTInterface( ) : base()
      {
      }

      public SdtClientes_RESTInterface( SdtClientes psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "ClientesDocumento" , Order = 0 )]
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

      [DataMember( Name = "ClientesNombres" , Order = 1 )]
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

      [DataMember( Name = "ClientesApellidos" , Order = 2 )]
      [GxSeudo()]
      public string gxTpr_Clientesapellidos
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Clientesapellidos) ;
         }

         set {
            sdt.gxTpr_Clientesapellidos = value;
         }

      }

      [DataMember( Name = "ClientesCorreo" , Order = 3 )]
      [GxSeudo()]
      public string gxTpr_Clientescorreo
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Clientescorreo) ;
         }

         set {
            sdt.gxTpr_Clientescorreo = value;
         }

      }

      [DataMember( Name = "ClientesTelefono" , Order = 4 )]
      [GxSeudo()]
      public string gxTpr_Clientestelefono
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Clientestelefono) ;
         }

         set {
            sdt.gxTpr_Clientestelefono = value;
         }

      }

      public SdtClientes sdt
      {
         get {
            return (SdtClientes)Sdt ;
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
            sdt = new SdtClientes() ;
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

   [DataContract(Name = @"Clientes", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtClientes_RESTLInterface : GxGenericCollectionItem<SdtClientes>
   {
      public SdtClientes_RESTLInterface( ) : base()
      {
      }

      public SdtClientes_RESTLInterface( SdtClientes psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "ClientesNombres" , Order = 0 )]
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

      [DataMember( Name = "uri", Order = 1 )]
      public string Uri
      {
         get {
            return "" ;
         }

         set {
         }

      }

      public SdtClientes sdt
      {
         get {
            return (SdtClientes)Sdt ;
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
            sdt = new SdtClientes() ;
         }
      }

   }

}
