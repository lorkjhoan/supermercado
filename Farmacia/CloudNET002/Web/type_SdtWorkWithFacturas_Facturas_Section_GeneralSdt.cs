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
   [XmlRoot(ElementName = "WorkWithFacturas_Facturas_Section_GeneralSdt" )]
   [XmlType(TypeName =  "WorkWithFacturas_Facturas_Section_GeneralSdt" , Namespace = "http://tempuri.org/" )]
   [Serializable]
   public class SdtWorkWithFacturas_Facturas_Section_GeneralSdt : GxUserType
   {
      public SdtWorkWithFacturas_Facturas_Section_GeneralSdt( )
      {
         /* Constructor for serialization */
         gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturasfecha = DateTime.MinValue;
         gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Clientesnombres = "";
         gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Empleadosnombres = "";
      }

      public SdtWorkWithFacturas_Facturas_Section_GeneralSdt( IGxContext context )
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
         AddObjectProperty("FacturasCodigo", gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturascodigo, false, false);
         sDateCnv = "";
         sNumToPad = StringUtil.Trim( StringUtil.Str( (decimal)(DateTimeUtil.Year( gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturasfecha)), 10, 0));
         sDateCnv += StringUtil.Substring( "0000", 1, 4-StringUtil.Len( sNumToPad)) + sNumToPad;
         sDateCnv += "-";
         sNumToPad = StringUtil.Trim( StringUtil.Str( (decimal)(DateTimeUtil.Month( gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturasfecha)), 10, 0));
         sDateCnv += StringUtil.Substring( "00", 1, 2-StringUtil.Len( sNumToPad)) + sNumToPad;
         sDateCnv += "-";
         sNumToPad = StringUtil.Trim( StringUtil.Str( (decimal)(DateTimeUtil.Day( gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturasfecha)), 10, 0));
         sDateCnv += StringUtil.Substring( "00", 1, 2-StringUtil.Len( sNumToPad)) + sNumToPad;
         AddObjectProperty("FacturasFecha", sDateCnv, false, false);
         AddObjectProperty("FacturasTotal", gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturastotal, false, false);
         AddObjectProperty("ClientesDocumento", gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Clientesdocumento, false, false);
         AddObjectProperty("ClientesNombres", gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Clientesnombres, false, false);
         AddObjectProperty("EmpleadosNombres", gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Empleadosnombres, false, false);
         AddObjectProperty("EmpleadosCodigo", gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Empleadoscodigo, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "FacturasCodigo" )]
      [  XmlElement( ElementName = "FacturasCodigo"   )]
      public int gxTpr_Facturascodigo
      {
         get {
            return gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturascodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturascodigo = value;
            SetDirty("Facturascodigo");
         }

      }

      [  SoapElement( ElementName = "FacturasFecha" )]
      [  XmlElement( ElementName = "FacturasFecha"  , IsNullable=true )]
      public string gxTpr_Facturasfecha_Nullable
      {
         get {
            if ( gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturasfecha == DateTime.MinValue)
               return null;
            return new GxDateString(gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturasfecha).value ;
         }

         set {
            sdtIsNull = 0;
            if (String.IsNullOrEmpty(value) || value == GxDateString.NullValue )
               gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturasfecha = DateTime.MinValue;
            else
               gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturasfecha = DateTime.Parse( value);
         }

      }

      [XmlIgnore]
      public DateTime gxTpr_Facturasfecha
      {
         get {
            return gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturasfecha ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturasfecha = value;
            SetDirty("Facturasfecha");
         }

      }

      [  SoapElement( ElementName = "FacturasTotal" )]
      [  XmlElement( ElementName = "FacturasTotal"   )]
      public decimal gxTpr_Facturastotal
      {
         get {
            return gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturastotal ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturastotal = value;
            SetDirty("Facturastotal");
         }

      }

      [  SoapElement( ElementName = "ClientesDocumento" )]
      [  XmlElement( ElementName = "ClientesDocumento"   )]
      public int gxTpr_Clientesdocumento
      {
         get {
            return gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Clientesdocumento ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Clientesdocumento = value;
            SetDirty("Clientesdocumento");
         }

      }

      [  SoapElement( ElementName = "ClientesNombres" )]
      [  XmlElement( ElementName = "ClientesNombres"   )]
      public string gxTpr_Clientesnombres
      {
         get {
            return gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Clientesnombres ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Clientesnombres = value;
            SetDirty("Clientesnombres");
         }

      }

      [  SoapElement( ElementName = "EmpleadosNombres" )]
      [  XmlElement( ElementName = "EmpleadosNombres"   )]
      public string gxTpr_Empleadosnombres
      {
         get {
            return gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Empleadosnombres ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Empleadosnombres = value;
            SetDirty("Empleadosnombres");
         }

      }

      [  SoapElement( ElementName = "EmpleadosCodigo" )]
      [  XmlElement( ElementName = "EmpleadosCodigo"   )]
      public int gxTpr_Empleadoscodigo
      {
         get {
            return gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Empleadoscodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Empleadoscodigo = value;
            SetDirty("Empleadoscodigo");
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
         gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturasfecha = DateTime.MinValue;
         gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Clientesnombres = "";
         gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Empleadosnombres = "";
         sdtIsNull = 1;
         sDateCnv = "";
         sNumToPad = "";
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short sdtIsNull ;
      protected int gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturascodigo ;
      protected int gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Clientesdocumento ;
      protected int gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Empleadoscodigo ;
      protected decimal gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturastotal ;
      protected string gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Clientesnombres ;
      protected string gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Empleadosnombres ;
      protected string sDateCnv ;
      protected string sNumToPad ;
      protected DateTime gxTv_SdtWorkWithFacturas_Facturas_Section_GeneralSdt_Facturasfecha ;
   }

   [DataContract(Name = @"WorkWithFacturas_Facturas_Section_GeneralSdt", Namespace = "http://tempuri.org/")]
   public class SdtWorkWithFacturas_Facturas_Section_GeneralSdt_RESTInterface : GxGenericCollectionItem<SdtWorkWithFacturas_Facturas_Section_GeneralSdt>
   {
      public SdtWorkWithFacturas_Facturas_Section_GeneralSdt_RESTInterface( ) : base()
      {
      }

      public SdtWorkWithFacturas_Facturas_Section_GeneralSdt_RESTInterface( SdtWorkWithFacturas_Facturas_Section_GeneralSdt psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "FacturasCodigo" , Order = 0 )]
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
      public string gxTpr_Clientesnombres
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Clientesnombres) ;
         }

         set {
            sdt.gxTpr_Clientesnombres = value;
         }

      }

      [DataMember( Name = "EmpleadosNombres" , Order = 5 )]
      public string gxTpr_Empleadosnombres
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Empleadosnombres) ;
         }

         set {
            sdt.gxTpr_Empleadosnombres = value;
         }

      }

      [DataMember( Name = "EmpleadosCodigo" , Order = 6 )]
      public string gxTpr_Empleadoscodigo
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( (decimal)(sdt.gxTpr_Empleadoscodigo), 8, 0)) ;
         }

         set {
            sdt.gxTpr_Empleadoscodigo = (int)(Math.Round(NumberUtil.Val( value, "."), 18, MidpointRounding.ToEven));
         }

      }

      public SdtWorkWithFacturas_Facturas_Section_GeneralSdt sdt
      {
         get {
            return (SdtWorkWithFacturas_Facturas_Section_GeneralSdt)Sdt ;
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
            sdt = new SdtWorkWithFacturas_Facturas_Section_GeneralSdt() ;
         }
      }

   }

}
