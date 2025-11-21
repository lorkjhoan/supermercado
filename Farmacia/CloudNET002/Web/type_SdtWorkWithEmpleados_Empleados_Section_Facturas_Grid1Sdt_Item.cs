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
   [XmlRoot(ElementName = "Item" )]
   [XmlType(TypeName =  "Item" , Namespace = "http://tempuri.org/" )]
   [Serializable]
   public class SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item : GxUserType
   {
      public SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item( )
      {
         /* Constructor for serialization */
         gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturasfecha = DateTime.MinValue;
      }

      public SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item( IGxContext context )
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
         AddObjectProperty("FacturasCodigo", gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturascodigo, false, false);
         sDateCnv = "";
         sNumToPad = StringUtil.Trim( StringUtil.Str( (decimal)(DateTimeUtil.Year( gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturasfecha)), 10, 0));
         sDateCnv += StringUtil.Substring( "0000", 1, 4-StringUtil.Len( sNumToPad)) + sNumToPad;
         sDateCnv += "-";
         sNumToPad = StringUtil.Trim( StringUtil.Str( (decimal)(DateTimeUtil.Month( gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturasfecha)), 10, 0));
         sDateCnv += StringUtil.Substring( "00", 1, 2-StringUtil.Len( sNumToPad)) + sNumToPad;
         sDateCnv += "-";
         sNumToPad = StringUtil.Trim( StringUtil.Str( (decimal)(DateTimeUtil.Day( gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturasfecha)), 10, 0));
         sDateCnv += StringUtil.Substring( "00", 1, 2-StringUtil.Len( sNumToPad)) + sNumToPad;
         AddObjectProperty("FacturasFecha", sDateCnv, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "FacturasCodigo" )]
      [  XmlElement( ElementName = "FacturasCodigo"   )]
      public int gxTpr_Facturascodigo
      {
         get {
            return gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturascodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturascodigo = value;
            SetDirty("Facturascodigo");
         }

      }

      [  SoapElement( ElementName = "FacturasFecha" )]
      [  XmlElement( ElementName = "FacturasFecha"  , IsNullable=true )]
      public string gxTpr_Facturasfecha_Nullable
      {
         get {
            if ( gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturasfecha == DateTime.MinValue)
               return null;
            return new GxDateString(gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturasfecha).value ;
         }

         set {
            sdtIsNull = 0;
            if (String.IsNullOrEmpty(value) || value == GxDateString.NullValue )
               gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturasfecha = DateTime.MinValue;
            else
               gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturasfecha = DateTime.Parse( value);
         }

      }

      [XmlIgnore]
      public DateTime gxTpr_Facturasfecha
      {
         get {
            return gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturasfecha ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturasfecha = value;
            SetDirty("Facturasfecha");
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
         gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturasfecha = DateTime.MinValue;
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
      protected int gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturascodigo ;
      protected string sDateCnv ;
      protected string sNumToPad ;
      protected DateTime gxTv_SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_Facturasfecha ;
   }

   [DataContract(Name = @"WorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt.Item", Namespace = "http://tempuri.org/")]
   [GxJsonSerialization("unwrapped")]
   public class SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_RESTInterface : GxGenericCollectionItem<SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item>
   {
      public SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_RESTInterface( ) : base()
      {
      }

      public SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item_RESTInterface( SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item psdt ) : base(psdt)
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

      public SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item sdt
      {
         get {
            return (SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item)Sdt ;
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
            sdt = new SdtWorkWithEmpleados_Empleados_Section_Facturas_Grid1Sdt_Item() ;
         }
      }

   }

}
