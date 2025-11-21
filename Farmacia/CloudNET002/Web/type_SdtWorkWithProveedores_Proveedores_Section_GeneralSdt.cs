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
   [XmlRoot(ElementName = "WorkWithProveedores_Proveedores_Section_GeneralSdt" )]
   [XmlType(TypeName =  "WorkWithProveedores_Proveedores_Section_GeneralSdt" , Namespace = "http://tempuri.org/" )]
   [Serializable]
   public class SdtWorkWithProveedores_Proveedores_Section_GeneralSdt : GxUserType
   {
      public SdtWorkWithProveedores_Proveedores_Section_GeneralSdt( )
      {
         /* Constructor for serialization */
         gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedoresnombre = "";
         gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorestelefono = "";
         gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorescorreo = "";
         gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedoresdireccion = "";
      }

      public SdtWorkWithProveedores_Proveedores_Section_GeneralSdt( IGxContext context )
      {
         this.context = context;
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
         AddObjectProperty("ProveedoresCodigo", gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorescodigo, false, false);
         AddObjectProperty("ProveedoresNombre", gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedoresnombre, false, false);
         AddObjectProperty("ProveedoresTelefono", gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorestelefono, false, false);
         AddObjectProperty("ProveedoresCorreo", gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorescorreo, false, false);
         AddObjectProperty("ProveedoresDireccion", gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedoresdireccion, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "ProveedoresCodigo" )]
      [  XmlElement( ElementName = "ProveedoresCodigo"   )]
      public int gxTpr_Proveedorescodigo
      {
         get {
            return gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorescodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorescodigo = value;
            SetDirty("Proveedorescodigo");
         }

      }

      [  SoapElement( ElementName = "ProveedoresNombre" )]
      [  XmlElement( ElementName = "ProveedoresNombre"   )]
      public string gxTpr_Proveedoresnombre
      {
         get {
            return gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedoresnombre ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedoresnombre = value;
            SetDirty("Proveedoresnombre");
         }

      }

      [  SoapElement( ElementName = "ProveedoresTelefono" )]
      [  XmlElement( ElementName = "ProveedoresTelefono"   )]
      public string gxTpr_Proveedorestelefono
      {
         get {
            return gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorestelefono ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorestelefono = value;
            SetDirty("Proveedorestelefono");
         }

      }

      [  SoapElement( ElementName = "ProveedoresCorreo" )]
      [  XmlElement( ElementName = "ProveedoresCorreo"   )]
      public string gxTpr_Proveedorescorreo
      {
         get {
            return gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorescorreo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorescorreo = value;
            SetDirty("Proveedorescorreo");
         }

      }

      [  SoapElement( ElementName = "ProveedoresDireccion" )]
      [  XmlElement( ElementName = "ProveedoresDireccion"   )]
      public string gxTpr_Proveedoresdireccion
      {
         get {
            return gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedoresdireccion ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedoresdireccion = value;
            SetDirty("Proveedoresdireccion");
         }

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
         gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedoresnombre = "";
         gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorestelefono = "";
         gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorescorreo = "";
         gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedoresdireccion = "";
         sdtIsNull = 1;
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short sdtIsNull ;
      protected int gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorescodigo ;
      protected string gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedoresnombre ;
      protected string gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorestelefono ;
      protected string gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedorescorreo ;
      protected string gxTv_SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_Proveedoresdireccion ;
   }

   [DataContract(Name = @"WorkWithProveedores_Proveedores_Section_GeneralSdt", Namespace = "http://tempuri.org/")]
   public class SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_RESTInterface : GxGenericCollectionItem<SdtWorkWithProveedores_Proveedores_Section_GeneralSdt>
   {
      public SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_RESTInterface( ) : base()
      {
      }

      public SdtWorkWithProveedores_Proveedores_Section_GeneralSdt_RESTInterface( SdtWorkWithProveedores_Proveedores_Section_GeneralSdt psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "ProveedoresCodigo" , Order = 0 )]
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
      public string gxTpr_Proveedoresdireccion
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Proveedoresdireccion) ;
         }

         set {
            sdt.gxTpr_Proveedoresdireccion = value;
         }

      }

      public SdtWorkWithProveedores_Proveedores_Section_GeneralSdt sdt
      {
         get {
            return (SdtWorkWithProveedores_Proveedores_Section_GeneralSdt)Sdt ;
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
            sdt = new SdtWorkWithProveedores_Proveedores_Section_GeneralSdt() ;
         }
      }

   }

}
