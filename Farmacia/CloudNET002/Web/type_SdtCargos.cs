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
   [XmlRoot(ElementName = "Cargos" )]
   [XmlType(TypeName =  "Cargos" , Namespace = "Farmacia" )]
   [Serializable]
   public class SdtCargos : GxSilentTrnSdt
   {
      public SdtCargos( )
      {
      }

      public SdtCargos( IGxContext context )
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

      public void Load( int AV17CargosCodigo )
      {
         IGxSilentTrn obj;
         obj = getTransaction();
         obj.LoadKey(new Object[] {(int)AV17CargosCodigo});
         return  ;
      }

      public override Object[][] GetBCKey( )
      {
         return (Object[][])(new Object[][]{new Object[]{"CargosCodigo", typeof(int)}}) ;
      }

      public override GXProperties GetMetadata( )
      {
         GXProperties metadata = new GXProperties();
         metadata.Set("Name", "Cargos");
         metadata.Set("BT", "Cargos");
         metadata.Set("PK", "[ \"CargosCodigo\" ]");
         metadata.Set("PKAssigned", "[ \"CargosCodigo\" ]");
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
         state.Add("gxTpr_Cargoscodigo_Z");
         state.Add("gxTpr_Cargoscargo_Z");
         return state ;
      }

      public override void Copy( GxUserType source )
      {
         SdtCargos sdt;
         sdt = (SdtCargos)(source);
         gxTv_SdtCargos_Cargoscodigo = sdt.gxTv_SdtCargos_Cargoscodigo ;
         gxTv_SdtCargos_Cargoscargo = sdt.gxTv_SdtCargos_Cargoscargo ;
         gxTv_SdtCargos_Mode = sdt.gxTv_SdtCargos_Mode ;
         gxTv_SdtCargos_Initialized = sdt.gxTv_SdtCargos_Initialized ;
         gxTv_SdtCargos_Cargoscodigo_Z = sdt.gxTv_SdtCargos_Cargoscodigo_Z ;
         gxTv_SdtCargos_Cargoscargo_Z = sdt.gxTv_SdtCargos_Cargoscargo_Z ;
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
         AddObjectProperty("CargosCodigo", gxTv_SdtCargos_Cargoscodigo, false, includeNonInitialized);
         AddObjectProperty("CargosCargo", gxTv_SdtCargos_Cargoscargo, false, includeNonInitialized);
         if ( includeState )
         {
            AddObjectProperty("Mode", gxTv_SdtCargos_Mode, false, includeNonInitialized);
            AddObjectProperty("Initialized", gxTv_SdtCargos_Initialized, false, includeNonInitialized);
            AddObjectProperty("CargosCodigo_Z", gxTv_SdtCargos_Cargoscodigo_Z, false, includeNonInitialized);
            AddObjectProperty("CargosCargo_Z", gxTv_SdtCargos_Cargoscargo_Z, false, includeNonInitialized);
         }
         return  ;
      }

      public void UpdateDirties( SdtCargos sdt )
      {
         if ( sdt.IsDirty("CargosCodigo") )
         {
            sdtIsNull = 0;
            gxTv_SdtCargos_Cargoscodigo = sdt.gxTv_SdtCargos_Cargoscodigo ;
         }
         if ( sdt.IsDirty("CargosCargo") )
         {
            sdtIsNull = 0;
            gxTv_SdtCargos_Cargoscargo = sdt.gxTv_SdtCargos_Cargoscargo ;
         }
         return  ;
      }

      [  SoapElement( ElementName = "CargosCodigo" )]
      [  XmlElement( ElementName = "CargosCodigo"   )]
      public int gxTpr_Cargoscodigo
      {
         get {
            return gxTv_SdtCargos_Cargoscodigo ;
         }

         set {
            sdtIsNull = 0;
            if ( gxTv_SdtCargos_Cargoscodigo != value )
            {
               gxTv_SdtCargos_Mode = "INS";
               this.gxTv_SdtCargos_Cargoscodigo_Z_SetNull( );
               this.gxTv_SdtCargos_Cargoscargo_Z_SetNull( );
            }
            gxTv_SdtCargos_Cargoscodigo = value;
            SetDirty("Cargoscodigo");
         }

      }

      [  SoapElement( ElementName = "CargosCargo" )]
      [  XmlElement( ElementName = "CargosCargo"   )]
      public string gxTpr_Cargoscargo
      {
         get {
            return gxTv_SdtCargos_Cargoscargo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtCargos_Cargoscargo = value;
            SetDirty("Cargoscargo");
         }

      }

      [  SoapElement( ElementName = "Mode" )]
      [  XmlElement( ElementName = "Mode"   )]
      public string gxTpr_Mode
      {
         get {
            return gxTv_SdtCargos_Mode ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtCargos_Mode = value;
            SetDirty("Mode");
         }

      }

      public void gxTv_SdtCargos_Mode_SetNull( )
      {
         gxTv_SdtCargos_Mode = "";
         SetDirty("Mode");
         return  ;
      }

      public bool gxTv_SdtCargos_Mode_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "Initialized" )]
      [  XmlElement( ElementName = "Initialized"   )]
      public short gxTpr_Initialized
      {
         get {
            return gxTv_SdtCargos_Initialized ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtCargos_Initialized = value;
            SetDirty("Initialized");
         }

      }

      public void gxTv_SdtCargos_Initialized_SetNull( )
      {
         gxTv_SdtCargos_Initialized = 0;
         SetDirty("Initialized");
         return  ;
      }

      public bool gxTv_SdtCargos_Initialized_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "CargosCodigo_Z" )]
      [  XmlElement( ElementName = "CargosCodigo_Z"   )]
      public int gxTpr_Cargoscodigo_Z
      {
         get {
            return gxTv_SdtCargos_Cargoscodigo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtCargos_Cargoscodigo_Z = value;
            SetDirty("Cargoscodigo_Z");
         }

      }

      public void gxTv_SdtCargos_Cargoscodigo_Z_SetNull( )
      {
         gxTv_SdtCargos_Cargoscodigo_Z = 0;
         SetDirty("Cargoscodigo_Z");
         return  ;
      }

      public bool gxTv_SdtCargos_Cargoscodigo_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "CargosCargo_Z" )]
      [  XmlElement( ElementName = "CargosCargo_Z"   )]
      public string gxTpr_Cargoscargo_Z
      {
         get {
            return gxTv_SdtCargos_Cargoscargo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtCargos_Cargoscargo_Z = value;
            SetDirty("Cargoscargo_Z");
         }

      }

      public void gxTv_SdtCargos_Cargoscargo_Z_SetNull( )
      {
         gxTv_SdtCargos_Cargoscargo_Z = "";
         SetDirty("Cargoscargo_Z");
         return  ;
      }

      public bool gxTv_SdtCargos_Cargoscargo_Z_IsNull( )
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
         gxTv_SdtCargos_Cargoscargo = "";
         gxTv_SdtCargos_Mode = "";
         gxTv_SdtCargos_Cargoscargo_Z = "";
         IGxSilentTrn obj;
         obj = (IGxSilentTrn)ClassLoader.FindInstance( "cargos", "GeneXus.Programs.cargos_bc", new Object[] {context}, constructorCallingAssembly);;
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
      private short gxTv_SdtCargos_Initialized ;
      private int gxTv_SdtCargos_Cargoscodigo ;
      private int gxTv_SdtCargos_Cargoscodigo_Z ;
      private string gxTv_SdtCargos_Cargoscargo ;
      private string gxTv_SdtCargos_Mode ;
      private string gxTv_SdtCargos_Cargoscargo_Z ;
   }

   [DataContract(Name = @"Cargos", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtCargos_RESTInterface : GxGenericCollectionItem<SdtCargos>
   {
      public SdtCargos_RESTInterface( ) : base()
      {
      }

      public SdtCargos_RESTInterface( SdtCargos psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "CargosCodigo" , Order = 0 )]
      [GxSeudo()]
      public string gxTpr_Cargoscodigo
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( (decimal)(sdt.gxTpr_Cargoscodigo), 8, 0)) ;
         }

         set {
            sdt.gxTpr_Cargoscodigo = (int)(Math.Round(NumberUtil.Val( value, "."), 18, MidpointRounding.ToEven));
         }

      }

      [DataMember( Name = "CargosCargo" , Order = 1 )]
      [GxSeudo()]
      public string gxTpr_Cargoscargo
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Cargoscargo) ;
         }

         set {
            sdt.gxTpr_Cargoscargo = value;
         }

      }

      public SdtCargos sdt
      {
         get {
            return (SdtCargos)Sdt ;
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
            sdt = new SdtCargos() ;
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

   [DataContract(Name = @"Cargos", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtCargos_RESTLInterface : GxGenericCollectionItem<SdtCargos>
   {
      public SdtCargos_RESTLInterface( ) : base()
      {
      }

      public SdtCargos_RESTLInterface( SdtCargos psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "CargosCargo" , Order = 0 )]
      [GxSeudo()]
      public string gxTpr_Cargoscargo
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Cargoscargo) ;
         }

         set {
            sdt.gxTpr_Cargoscargo = value;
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

      public SdtCargos sdt
      {
         get {
            return (SdtCargos)Sdt ;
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
            sdt = new SdtCargos() ;
         }
      }

   }

}
