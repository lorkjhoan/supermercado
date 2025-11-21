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
   [XmlRoot(ElementName = "WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt" )]
   [XmlType(TypeName =  "WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt" , Namespace = "http://tempuri.org/" )]
   [Serializable]
   public class SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt : GxUserType
   {
      public SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt( )
      {
         /* Constructor for serialization */
         gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Productonombre = "";
      }

      public SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt( IGxContext context )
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
         AddObjectProperty("DetalleFacturaCodigo", gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Detallefacturacodigo, false, false);
         AddObjectProperty("FacturasCodigo", gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Facturascodigo, false, false);
         AddObjectProperty("ProductoCodigo", gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Productocodigo, false, false);
         AddObjectProperty("productoNombre", gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Productonombre, false, false);
         AddObjectProperty("DetalleFacturaCantidad", gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Detallefacturacantidad, false, false);
         AddObjectProperty("ProductoCantidadDisponible", gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Productocantidaddisponible, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "DetalleFacturaCodigo" )]
      [  XmlElement( ElementName = "DetalleFacturaCodigo"   )]
      public int gxTpr_Detallefacturacodigo
      {
         get {
            return gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Detallefacturacodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Detallefacturacodigo = value;
            SetDirty("Detallefacturacodigo");
         }

      }

      [  SoapElement( ElementName = "FacturasCodigo" )]
      [  XmlElement( ElementName = "FacturasCodigo"   )]
      public int gxTpr_Facturascodigo
      {
         get {
            return gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Facturascodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Facturascodigo = value;
            SetDirty("Facturascodigo");
         }

      }

      [  SoapElement( ElementName = "ProductoCodigo" )]
      [  XmlElement( ElementName = "ProductoCodigo"   )]
      public long gxTpr_Productocodigo
      {
         get {
            return gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Productocodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Productocodigo = value;
            SetDirty("Productocodigo");
         }

      }

      [  SoapElement( ElementName = "productoNombre" )]
      [  XmlElement( ElementName = "productoNombre"   )]
      public string gxTpr_Productonombre
      {
         get {
            return gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Productonombre ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Productonombre = value;
            SetDirty("Productonombre");
         }

      }

      [  SoapElement( ElementName = "DetalleFacturaCantidad" )]
      [  XmlElement( ElementName = "DetalleFacturaCantidad"   )]
      public short gxTpr_Detallefacturacantidad
      {
         get {
            return gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Detallefacturacantidad ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Detallefacturacantidad = value;
            SetDirty("Detallefacturacantidad");
         }

      }

      [  SoapElement( ElementName = "ProductoCantidadDisponible" )]
      [  XmlElement( ElementName = "ProductoCantidadDisponible"   )]
      public short gxTpr_Productocantidaddisponible
      {
         get {
            return gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Productocantidaddisponible ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Productocantidaddisponible = value;
            SetDirty("Productocantidaddisponible");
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
         gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Productonombre = "";
         sdtIsNull = 1;
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short sdtIsNull ;
      protected short gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Detallefacturacantidad ;
      protected short gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Productocantidaddisponible ;
      protected int gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Detallefacturacodigo ;
      protected int gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Facturascodigo ;
      protected long gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Productocodigo ;
      protected string gxTv_SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_Productonombre ;
   }

   [DataContract(Name = @"WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt", Namespace = "http://tempuri.org/")]
   public class SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_RESTInterface : GxGenericCollectionItem<SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt>
   {
      public SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_RESTInterface( ) : base()
      {
      }

      public SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt_RESTInterface( SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "DetalleFacturaCodigo" , Order = 0 )]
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
      public Nullable<short> gxTpr_Productocantidaddisponible
      {
         get {
            return sdt.gxTpr_Productocantidaddisponible ;
         }

         set {
            sdt.gxTpr_Productocantidaddisponible = (short)(value.HasValue ? value.Value : 0);
         }

      }

      public SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt sdt
      {
         get {
            return (SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt)Sdt ;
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
            sdt = new SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt() ;
         }
      }

   }

}
