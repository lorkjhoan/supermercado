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
   public class SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item : GxUserType
   {
      public SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item( )
      {
         /* Constructor for serialization */
         gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productoimagen = "";
         gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productoimagen_gxi = "";
         gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productonombre = "";
      }

      public SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item( IGxContext context )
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
         AddObjectProperty("ProductoCodigo", gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productocodigo, false, false);
         AddObjectProperty("ProductoImagen", gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productoimagen, false, false);
         AddObjectProperty("ProductoImagen_GXI", gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productoimagen_gxi, false, false);
         AddObjectProperty("productoNombre", gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productonombre, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "ProductoCodigo" )]
      [  XmlElement( ElementName = "ProductoCodigo"   )]
      public long gxTpr_Productocodigo
      {
         get {
            return gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productocodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productocodigo = value;
            SetDirty("Productocodigo");
         }

      }

      [  SoapElement( ElementName = "ProductoImagen" )]
      [  XmlElement( ElementName = "ProductoImagen"   )]
      [GxUpload()]
      public string gxTpr_Productoimagen
      {
         get {
            return gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productoimagen ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productoimagen = value;
            SetDirty("Productoimagen");
         }

      }

      [  SoapElement( ElementName = "ProductoImagen_GXI" )]
      [  XmlElement( ElementName = "ProductoImagen_GXI"   )]
      public string gxTpr_Productoimagen_gxi
      {
         get {
            return gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productoimagen_gxi ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productoimagen_gxi = value;
            SetDirty("Productoimagen_gxi");
         }

      }

      [  SoapElement( ElementName = "productoNombre" )]
      [  XmlElement( ElementName = "productoNombre"   )]
      public string gxTpr_Productonombre
      {
         get {
            return gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productonombre ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productonombre = value;
            SetDirty("Productonombre");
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
         gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productoimagen = "";
         gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productoimagen_gxi = "";
         gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productonombre = "";
         sdtIsNull = 1;
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short sdtIsNull ;
      protected long gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productocodigo ;
      protected string gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productonombre ;
      protected string gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productoimagen_gxi ;
      protected string gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_Productoimagen ;
   }

   [DataContract(Name = @"WorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt.Item", Namespace = "http://tempuri.org/")]
   [GxJsonSerialization("unwrapped")]
   public class SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_RESTInterface : GxGenericCollectionItem<SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item>
   {
      public SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_RESTInterface( ) : base()
      {
      }

      public SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item_RESTInterface( SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "ProductoCodigo" , Order = 0 )]
      public string gxTpr_Productocodigo
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( (decimal)(sdt.gxTpr_Productocodigo), 10, 0)) ;
         }

         set {
            sdt.gxTpr_Productocodigo = (long)(Math.Round(NumberUtil.Val( value, "."), 18, MidpointRounding.ToEven));
         }

      }

      [DataMember( Name = "ProductoImagen" , Order = 1 )]
      [GxUpload()]
      public string gxTpr_Productoimagen
      {
         get {
            return (!String.IsNullOrEmpty(StringUtil.RTrim( sdt.gxTpr_Productoimagen)) ? PathUtil.RelativeURL( sdt.gxTpr_Productoimagen) : StringUtil.RTrim( sdt.gxTpr_Productoimagen_gxi)) ;
         }

         set {
            sdt.gxTpr_Productoimagen = value;
         }

      }

      [DataMember( Name = "productoNombre" , Order = 2 )]
      public string gxTpr_Productonombre
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Productonombre) ;
         }

         set {
            sdt.gxTpr_Productonombre = value;
         }

      }

      public SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item sdt
      {
         get {
            return (SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item)Sdt ;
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
            sdt = new SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item() ;
         }
      }

   }

}
