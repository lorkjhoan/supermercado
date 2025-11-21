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
   [XmlRoot(ElementName = "Empleados" )]
   [XmlType(TypeName =  "Empleados" , Namespace = "Farmacia" )]
   [Serializable]
   public class SdtEmpleados : GxSilentTrnSdt
   {
      public SdtEmpleados( )
      {
      }

      public SdtEmpleados( IGxContext context )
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

      public void Load( int AV12EmpleadosCodigo )
      {
         IGxSilentTrn obj;
         obj = getTransaction();
         obj.LoadKey(new Object[] {(int)AV12EmpleadosCodigo});
         return  ;
      }

      public override Object[][] GetBCKey( )
      {
         return (Object[][])(new Object[][]{new Object[]{"EmpleadosCodigo", typeof(int)}}) ;
      }

      public override GXProperties GetMetadata( )
      {
         GXProperties metadata = new GXProperties();
         metadata.Set("Name", "Empleados");
         metadata.Set("BT", "Empleados");
         metadata.Set("PK", "[ \"EmpleadosCodigo\" ]");
         metadata.Set("PKAssigned", "[ \"EmpleadosCodigo\" ]");
         metadata.Set("FKList", "[ { \"FK\":[ \"CargosCodigo\" ],\"FKMap\":[  ] } ]");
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
         state.Add("gxTpr_Empleadoscodigo_Z");
         state.Add("gxTpr_Empleadosnombres_Z");
         state.Add("gxTpr_Empleadosapellidos_Z");
         state.Add("gxTpr_Cargoscodigo_Z");
         state.Add("gxTpr_Cargoscargo_Z");
         return state ;
      }

      public override void Copy( GxUserType source )
      {
         SdtEmpleados sdt;
         sdt = (SdtEmpleados)(source);
         gxTv_SdtEmpleados_Empleadoscodigo = sdt.gxTv_SdtEmpleados_Empleadoscodigo ;
         gxTv_SdtEmpleados_Empleadosnombres = sdt.gxTv_SdtEmpleados_Empleadosnombres ;
         gxTv_SdtEmpleados_Empleadosapellidos = sdt.gxTv_SdtEmpleados_Empleadosapellidos ;
         gxTv_SdtEmpleados_Cargoscodigo = sdt.gxTv_SdtEmpleados_Cargoscodigo ;
         gxTv_SdtEmpleados_Cargoscargo = sdt.gxTv_SdtEmpleados_Cargoscargo ;
         gxTv_SdtEmpleados_Mode = sdt.gxTv_SdtEmpleados_Mode ;
         gxTv_SdtEmpleados_Initialized = sdt.gxTv_SdtEmpleados_Initialized ;
         gxTv_SdtEmpleados_Empleadoscodigo_Z = sdt.gxTv_SdtEmpleados_Empleadoscodigo_Z ;
         gxTv_SdtEmpleados_Empleadosnombres_Z = sdt.gxTv_SdtEmpleados_Empleadosnombres_Z ;
         gxTv_SdtEmpleados_Empleadosapellidos_Z = sdt.gxTv_SdtEmpleados_Empleadosapellidos_Z ;
         gxTv_SdtEmpleados_Cargoscodigo_Z = sdt.gxTv_SdtEmpleados_Cargoscodigo_Z ;
         gxTv_SdtEmpleados_Cargoscargo_Z = sdt.gxTv_SdtEmpleados_Cargoscargo_Z ;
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
         AddObjectProperty("EmpleadosCodigo", gxTv_SdtEmpleados_Empleadoscodigo, false, includeNonInitialized);
         AddObjectProperty("EmpleadosNombres", gxTv_SdtEmpleados_Empleadosnombres, false, includeNonInitialized);
         AddObjectProperty("EmpleadosApellidos", gxTv_SdtEmpleados_Empleadosapellidos, false, includeNonInitialized);
         AddObjectProperty("CargosCodigo", gxTv_SdtEmpleados_Cargoscodigo, false, includeNonInitialized);
         AddObjectProperty("CargosCargo", gxTv_SdtEmpleados_Cargoscargo, false, includeNonInitialized);
         if ( includeState )
         {
            AddObjectProperty("Mode", gxTv_SdtEmpleados_Mode, false, includeNonInitialized);
            AddObjectProperty("Initialized", gxTv_SdtEmpleados_Initialized, false, includeNonInitialized);
            AddObjectProperty("EmpleadosCodigo_Z", gxTv_SdtEmpleados_Empleadoscodigo_Z, false, includeNonInitialized);
            AddObjectProperty("EmpleadosNombres_Z", gxTv_SdtEmpleados_Empleadosnombres_Z, false, includeNonInitialized);
            AddObjectProperty("EmpleadosApellidos_Z", gxTv_SdtEmpleados_Empleadosapellidos_Z, false, includeNonInitialized);
            AddObjectProperty("CargosCodigo_Z", gxTv_SdtEmpleados_Cargoscodigo_Z, false, includeNonInitialized);
            AddObjectProperty("CargosCargo_Z", gxTv_SdtEmpleados_Cargoscargo_Z, false, includeNonInitialized);
         }
         return  ;
      }

      public void UpdateDirties( SdtEmpleados sdt )
      {
         if ( sdt.IsDirty("EmpleadosCodigo") )
         {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Empleadoscodigo = sdt.gxTv_SdtEmpleados_Empleadoscodigo ;
         }
         if ( sdt.IsDirty("EmpleadosNombres") )
         {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Empleadosnombres = sdt.gxTv_SdtEmpleados_Empleadosnombres ;
         }
         if ( sdt.IsDirty("EmpleadosApellidos") )
         {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Empleadosapellidos = sdt.gxTv_SdtEmpleados_Empleadosapellidos ;
         }
         if ( sdt.IsDirty("CargosCodigo") )
         {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Cargoscodigo = sdt.gxTv_SdtEmpleados_Cargoscodigo ;
         }
         if ( sdt.IsDirty("CargosCargo") )
         {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Cargoscargo = sdt.gxTv_SdtEmpleados_Cargoscargo ;
         }
         return  ;
      }

      [  SoapElement( ElementName = "EmpleadosCodigo" )]
      [  XmlElement( ElementName = "EmpleadosCodigo"   )]
      public int gxTpr_Empleadoscodigo
      {
         get {
            return gxTv_SdtEmpleados_Empleadoscodigo ;
         }

         set {
            sdtIsNull = 0;
            if ( gxTv_SdtEmpleados_Empleadoscodigo != value )
            {
               gxTv_SdtEmpleados_Mode = "INS";
               this.gxTv_SdtEmpleados_Empleadoscodigo_Z_SetNull( );
               this.gxTv_SdtEmpleados_Empleadosnombres_Z_SetNull( );
               this.gxTv_SdtEmpleados_Empleadosapellidos_Z_SetNull( );
               this.gxTv_SdtEmpleados_Cargoscodigo_Z_SetNull( );
               this.gxTv_SdtEmpleados_Cargoscargo_Z_SetNull( );
            }
            gxTv_SdtEmpleados_Empleadoscodigo = value;
            SetDirty("Empleadoscodigo");
         }

      }

      [  SoapElement( ElementName = "EmpleadosNombres" )]
      [  XmlElement( ElementName = "EmpleadosNombres"   )]
      public string gxTpr_Empleadosnombres
      {
         get {
            return gxTv_SdtEmpleados_Empleadosnombres ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Empleadosnombres = value;
            SetDirty("Empleadosnombres");
         }

      }

      [  SoapElement( ElementName = "EmpleadosApellidos" )]
      [  XmlElement( ElementName = "EmpleadosApellidos"   )]
      public string gxTpr_Empleadosapellidos
      {
         get {
            return gxTv_SdtEmpleados_Empleadosapellidos ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Empleadosapellidos = value;
            SetDirty("Empleadosapellidos");
         }

      }

      [  SoapElement( ElementName = "CargosCodigo" )]
      [  XmlElement( ElementName = "CargosCodigo"   )]
      public int gxTpr_Cargoscodigo
      {
         get {
            return gxTv_SdtEmpleados_Cargoscodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Cargoscodigo = value;
            SetDirty("Cargoscodigo");
         }

      }

      [  SoapElement( ElementName = "CargosCargo" )]
      [  XmlElement( ElementName = "CargosCargo"   )]
      public string gxTpr_Cargoscargo
      {
         get {
            return gxTv_SdtEmpleados_Cargoscargo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Cargoscargo = value;
            SetDirty("Cargoscargo");
         }

      }

      [  SoapElement( ElementName = "Mode" )]
      [  XmlElement( ElementName = "Mode"   )]
      public string gxTpr_Mode
      {
         get {
            return gxTv_SdtEmpleados_Mode ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Mode = value;
            SetDirty("Mode");
         }

      }

      public void gxTv_SdtEmpleados_Mode_SetNull( )
      {
         gxTv_SdtEmpleados_Mode = "";
         SetDirty("Mode");
         return  ;
      }

      public bool gxTv_SdtEmpleados_Mode_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "Initialized" )]
      [  XmlElement( ElementName = "Initialized"   )]
      public short gxTpr_Initialized
      {
         get {
            return gxTv_SdtEmpleados_Initialized ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Initialized = value;
            SetDirty("Initialized");
         }

      }

      public void gxTv_SdtEmpleados_Initialized_SetNull( )
      {
         gxTv_SdtEmpleados_Initialized = 0;
         SetDirty("Initialized");
         return  ;
      }

      public bool gxTv_SdtEmpleados_Initialized_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "EmpleadosCodigo_Z" )]
      [  XmlElement( ElementName = "EmpleadosCodigo_Z"   )]
      public int gxTpr_Empleadoscodigo_Z
      {
         get {
            return gxTv_SdtEmpleados_Empleadoscodigo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Empleadoscodigo_Z = value;
            SetDirty("Empleadoscodigo_Z");
         }

      }

      public void gxTv_SdtEmpleados_Empleadoscodigo_Z_SetNull( )
      {
         gxTv_SdtEmpleados_Empleadoscodigo_Z = 0;
         SetDirty("Empleadoscodigo_Z");
         return  ;
      }

      public bool gxTv_SdtEmpleados_Empleadoscodigo_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "EmpleadosNombres_Z" )]
      [  XmlElement( ElementName = "EmpleadosNombres_Z"   )]
      public string gxTpr_Empleadosnombres_Z
      {
         get {
            return gxTv_SdtEmpleados_Empleadosnombres_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Empleadosnombres_Z = value;
            SetDirty("Empleadosnombres_Z");
         }

      }

      public void gxTv_SdtEmpleados_Empleadosnombres_Z_SetNull( )
      {
         gxTv_SdtEmpleados_Empleadosnombres_Z = "";
         SetDirty("Empleadosnombres_Z");
         return  ;
      }

      public bool gxTv_SdtEmpleados_Empleadosnombres_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "EmpleadosApellidos_Z" )]
      [  XmlElement( ElementName = "EmpleadosApellidos_Z"   )]
      public string gxTpr_Empleadosapellidos_Z
      {
         get {
            return gxTv_SdtEmpleados_Empleadosapellidos_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Empleadosapellidos_Z = value;
            SetDirty("Empleadosapellidos_Z");
         }

      }

      public void gxTv_SdtEmpleados_Empleadosapellidos_Z_SetNull( )
      {
         gxTv_SdtEmpleados_Empleadosapellidos_Z = "";
         SetDirty("Empleadosapellidos_Z");
         return  ;
      }

      public bool gxTv_SdtEmpleados_Empleadosapellidos_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "CargosCodigo_Z" )]
      [  XmlElement( ElementName = "CargosCodigo_Z"   )]
      public int gxTpr_Cargoscodigo_Z
      {
         get {
            return gxTv_SdtEmpleados_Cargoscodigo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Cargoscodigo_Z = value;
            SetDirty("Cargoscodigo_Z");
         }

      }

      public void gxTv_SdtEmpleados_Cargoscodigo_Z_SetNull( )
      {
         gxTv_SdtEmpleados_Cargoscodigo_Z = 0;
         SetDirty("Cargoscodigo_Z");
         return  ;
      }

      public bool gxTv_SdtEmpleados_Cargoscodigo_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "CargosCargo_Z" )]
      [  XmlElement( ElementName = "CargosCargo_Z"   )]
      public string gxTpr_Cargoscargo_Z
      {
         get {
            return gxTv_SdtEmpleados_Cargoscargo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtEmpleados_Cargoscargo_Z = value;
            SetDirty("Cargoscargo_Z");
         }

      }

      public void gxTv_SdtEmpleados_Cargoscargo_Z_SetNull( )
      {
         gxTv_SdtEmpleados_Cargoscargo_Z = "";
         SetDirty("Cargoscargo_Z");
         return  ;
      }

      public bool gxTv_SdtEmpleados_Cargoscargo_Z_IsNull( )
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
         gxTv_SdtEmpleados_Empleadosnombres = "";
         gxTv_SdtEmpleados_Empleadosapellidos = "";
         gxTv_SdtEmpleados_Cargoscargo = "";
         gxTv_SdtEmpleados_Mode = "";
         gxTv_SdtEmpleados_Empleadosnombres_Z = "";
         gxTv_SdtEmpleados_Empleadosapellidos_Z = "";
         gxTv_SdtEmpleados_Cargoscargo_Z = "";
         IGxSilentTrn obj;
         obj = (IGxSilentTrn)ClassLoader.FindInstance( "empleados", "GeneXus.Programs.empleados_bc", new Object[] {context}, constructorCallingAssembly);;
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
      private short gxTv_SdtEmpleados_Initialized ;
      private int gxTv_SdtEmpleados_Empleadoscodigo ;
      private int gxTv_SdtEmpleados_Cargoscodigo ;
      private int gxTv_SdtEmpleados_Empleadoscodigo_Z ;
      private int gxTv_SdtEmpleados_Cargoscodigo_Z ;
      private string gxTv_SdtEmpleados_Empleadosnombres ;
      private string gxTv_SdtEmpleados_Empleadosapellidos ;
      private string gxTv_SdtEmpleados_Cargoscargo ;
      private string gxTv_SdtEmpleados_Mode ;
      private string gxTv_SdtEmpleados_Empleadosnombres_Z ;
      private string gxTv_SdtEmpleados_Empleadosapellidos_Z ;
      private string gxTv_SdtEmpleados_Cargoscargo_Z ;
   }

   [DataContract(Name = @"Empleados", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtEmpleados_RESTInterface : GxGenericCollectionItem<SdtEmpleados>
   {
      public SdtEmpleados_RESTInterface( ) : base()
      {
      }

      public SdtEmpleados_RESTInterface( SdtEmpleados psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "EmpleadosCodigo" , Order = 0 )]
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

      [DataMember( Name = "EmpleadosNombres" , Order = 1 )]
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

      [DataMember( Name = "EmpleadosApellidos" , Order = 2 )]
      [GxSeudo()]
      public string gxTpr_Empleadosapellidos
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Empleadosapellidos) ;
         }

         set {
            sdt.gxTpr_Empleadosapellidos = value;
         }

      }

      [DataMember( Name = "CargosCodigo" , Order = 3 )]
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

      [DataMember( Name = "CargosCargo" , Order = 4 )]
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

      public SdtEmpleados sdt
      {
         get {
            return (SdtEmpleados)Sdt ;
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
            sdt = new SdtEmpleados() ;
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

   [DataContract(Name = @"Empleados", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtEmpleados_RESTLInterface : GxGenericCollectionItem<SdtEmpleados>
   {
      public SdtEmpleados_RESTLInterface( ) : base()
      {
      }

      public SdtEmpleados_RESTLInterface( SdtEmpleados psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "EmpleadosNombres" , Order = 0 )]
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

      [DataMember( Name = "uri", Order = 1 )]
      public string Uri
      {
         get {
            return "" ;
         }

         set {
         }

      }

      public SdtEmpleados sdt
      {
         get {
            return (SdtEmpleados)Sdt ;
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
            sdt = new SdtEmpleados() ;
         }
      }

   }

}
