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
   public class SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item : GxUserType
   {
      public SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item( )
      {
         /* Constructor for serialization */
      }

      public SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item( IGxContext context )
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
         AddObjectProperty("DetalleFacturaCodigo", gxTv_SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item_Detallefacturacodigo, false, false);
         AddObjectProperty("DetalleFacturaCantidad", gxTv_SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item_Detallefacturacantidad, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "DetalleFacturaCodigo" )]
      [  XmlElement( ElementName = "DetalleFacturaCodigo"   )]
      public int gxTpr_Detallefacturacodigo
      {
         get {
            return gxTv_SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item_Detallefacturacodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item_Detallefacturacodigo = value;
            SetDirty("Detallefacturacodigo");
         }

      }

      [  SoapElement( ElementName = "DetalleFacturaCantidad" )]
      [  XmlElement( ElementName = "DetalleFacturaCantidad"   )]
      public short gxTpr_Detallefacturacantidad
      {
         get {
            return gxTv_SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item_Detallefacturacantidad ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item_Detallefacturacantidad = value;
            SetDirty("Detallefacturacantidad");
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
         sdtIsNull = 1;
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short sdtIsNull ;
      protected short gxTv_SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item_Detallefacturacantidad ;
      protected int gxTv_SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item_Detallefacturacodigo ;
   }

   [DataContract(Name = @"WorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt.Item", Namespace = "http://tempuri.org/")]
   [GxJsonSerialization("unwrapped")]
   public class SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item_RESTInterface : GxGenericCollectionItem<SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item>
   {
      public SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item_RESTInterface( ) : base()
      {
      }

      public SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item_RESTInterface( SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item psdt ) : base(psdt)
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

      [DataMember( Name = "DetalleFacturaCantidad" , Order = 1 )]
      public Nullable<short> gxTpr_Detallefacturacantidad
      {
         get {
            return sdt.gxTpr_Detallefacturacantidad ;
         }

         set {
            sdt.gxTpr_Detallefacturacantidad = (short)(value.HasValue ? value.Value : 0);
         }

      }

      public SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item sdt
      {
         get {
            return (SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item)Sdt ;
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
            sdt = new SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item() ;
         }
      }

   }

}
