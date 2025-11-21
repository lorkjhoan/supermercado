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
   [XmlRoot(ElementName = "WorkWithProducto_Producto_Section_GeneralSdt" )]
   [XmlType(TypeName =  "WorkWithProducto_Producto_Section_GeneralSdt" , Namespace = "http://tempuri.org/" )]
   [Serializable]
   public class SdtWorkWithProducto_Producto_Section_GeneralSdt : GxUserType
   {
      public SdtWorkWithProducto_Producto_Section_GeneralSdt( )
      {
         /* Constructor for serialization */
         gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productonombre = "";
         gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productocodigobarras = "";
         gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Categoriaproductonombre = "";
         gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoimagen = "";
         gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoimagen_gxi = "";
         gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Proveedoresnombre = "";
      }

      public SdtWorkWithProducto_Producto_Section_GeneralSdt( IGxContext context )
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
         AddObjectProperty("ProductoCodigo", gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productocodigo, false, false);
         AddObjectProperty("productoNombre", gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productonombre, false, false);
         AddObjectProperty("ProductoCodigoBarras", gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productocodigobarras, false, false);
         AddObjectProperty("ProductoPrecio", gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoprecio, false, false);
         AddObjectProperty("ProductoCantidad", gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productocantidad, false, false);
         AddObjectProperty("CategoriaProductoCodigo", gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Categoriaproductocodigo, false, false);
         AddObjectProperty("CategoriaProductoNombre", gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Categoriaproductonombre, false, false);
         AddObjectProperty("ProductoImagen", gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoimagen, false, false);
         AddObjectProperty("ProductoImagen_GXI", gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoimagen_gxi, false, false);
         AddObjectProperty("ProveedoresCodigo", gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Proveedorescodigo, false, false);
         AddObjectProperty("ProveedoresNombre", gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Proveedoresnombre, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "ProductoCodigo" )]
      [  XmlElement( ElementName = "ProductoCodigo"   )]
      public long gxTpr_Productocodigo
      {
         get {
            return gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productocodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productocodigo = value;
            SetDirty("Productocodigo");
         }

      }

      [  SoapElement( ElementName = "productoNombre" )]
      [  XmlElement( ElementName = "productoNombre"   )]
      public string gxTpr_Productonombre
      {
         get {
            return gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productonombre ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productonombre = value;
            SetDirty("Productonombre");
         }

      }

      [  SoapElement( ElementName = "ProductoCodigoBarras" )]
      [  XmlElement( ElementName = "ProductoCodigoBarras"   )]
      public string gxTpr_Productocodigobarras
      {
         get {
            return gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productocodigobarras ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productocodigobarras = value;
            SetDirty("Productocodigobarras");
         }

      }

      [  SoapElement( ElementName = "ProductoPrecio" )]
      [  XmlElement( ElementName = "ProductoPrecio"   )]
      public decimal gxTpr_Productoprecio
      {
         get {
            return gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoprecio ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoprecio = value;
            SetDirty("Productoprecio");
         }

      }

      [  SoapElement( ElementName = "ProductoCantidad" )]
      [  XmlElement( ElementName = "ProductoCantidad"   )]
      public short gxTpr_Productocantidad
      {
         get {
            return gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productocantidad ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productocantidad = value;
            SetDirty("Productocantidad");
         }

      }

      [  SoapElement( ElementName = "CategoriaProductoCodigo" )]
      [  XmlElement( ElementName = "CategoriaProductoCodigo"   )]
      public short gxTpr_Categoriaproductocodigo
      {
         get {
            return gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Categoriaproductocodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Categoriaproductocodigo = value;
            SetDirty("Categoriaproductocodigo");
         }

      }

      [  SoapElement( ElementName = "CategoriaProductoNombre" )]
      [  XmlElement( ElementName = "CategoriaProductoNombre"   )]
      public string gxTpr_Categoriaproductonombre
      {
         get {
            return gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Categoriaproductonombre ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Categoriaproductonombre = value;
            SetDirty("Categoriaproductonombre");
         }

      }

      [  SoapElement( ElementName = "ProductoImagen" )]
      [  XmlElement( ElementName = "ProductoImagen"   )]
      [GxUpload()]
      public string gxTpr_Productoimagen
      {
         get {
            return gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoimagen ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoimagen = value;
            SetDirty("Productoimagen");
         }

      }

      [  SoapElement( ElementName = "ProductoImagen_GXI" )]
      [  XmlElement( ElementName = "ProductoImagen_GXI"   )]
      public string gxTpr_Productoimagen_gxi
      {
         get {
            return gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoimagen_gxi ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoimagen_gxi = value;
            SetDirty("Productoimagen_gxi");
         }

      }

      [  SoapElement( ElementName = "ProveedoresCodigo" )]
      [  XmlElement( ElementName = "ProveedoresCodigo"   )]
      public int gxTpr_Proveedorescodigo
      {
         get {
            return gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Proveedorescodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Proveedorescodigo = value;
            SetDirty("Proveedorescodigo");
         }

      }

      [  SoapElement( ElementName = "ProveedoresNombre" )]
      [  XmlElement( ElementName = "ProveedoresNombre"   )]
      public string gxTpr_Proveedoresnombre
      {
         get {
            return gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Proveedoresnombre ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Proveedoresnombre = value;
            SetDirty("Proveedoresnombre");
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
         gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productonombre = "";
         gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productocodigobarras = "";
         gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Categoriaproductonombre = "";
         gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoimagen = "";
         gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoimagen_gxi = "";
         gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Proveedoresnombre = "";
         sdtIsNull = 1;
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short sdtIsNull ;
      protected short gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productocantidad ;
      protected short gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Categoriaproductocodigo ;
      protected int gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Proveedorescodigo ;
      protected long gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productocodigo ;
      protected decimal gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoprecio ;
      protected string gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productonombre ;
      protected string gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productocodigobarras ;
      protected string gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Categoriaproductonombre ;
      protected string gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Proveedoresnombre ;
      protected string gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoimagen_gxi ;
      protected string gxTv_SdtWorkWithProducto_Producto_Section_GeneralSdt_Productoimagen ;
   }

   [DataContract(Name = @"WorkWithProducto_Producto_Section_GeneralSdt", Namespace = "http://tempuri.org/")]
   public class SdtWorkWithProducto_Producto_Section_GeneralSdt_RESTInterface : GxGenericCollectionItem<SdtWorkWithProducto_Producto_Section_GeneralSdt>
   {
      public SdtWorkWithProducto_Producto_Section_GeneralSdt_RESTInterface( ) : base()
      {
      }

      public SdtWorkWithProducto_Producto_Section_GeneralSdt_RESTInterface( SdtWorkWithProducto_Producto_Section_GeneralSdt psdt ) : base(psdt)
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

      [DataMember( Name = "productoNombre" , Order = 1 )]
      public string gxTpr_Productonombre
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Productonombre) ;
         }

         set {
            sdt.gxTpr_Productonombre = value;
         }

      }

      [DataMember( Name = "ProductoCodigoBarras" , Order = 2 )]
      public string gxTpr_Productocodigobarras
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Productocodigobarras) ;
         }

         set {
            sdt.gxTpr_Productocodigobarras = value;
         }

      }

      [DataMember( Name = "ProductoPrecio" , Order = 3 )]
      public string gxTpr_Productoprecio
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( sdt.gxTpr_Productoprecio, 9, 2)) ;
         }

         set {
            sdt.gxTpr_Productoprecio = NumberUtil.Val( value, ".");
         }

      }

      [DataMember( Name = "ProductoCantidad" , Order = 4 )]
      public Nullable<short> gxTpr_Productocantidad
      {
         get {
            return sdt.gxTpr_Productocantidad ;
         }

         set {
            sdt.gxTpr_Productocantidad = (short)(value.HasValue ? value.Value : 0);
         }

      }

      [DataMember( Name = "CategoriaProductoCodigo" , Order = 5 )]
      public Nullable<short> gxTpr_Categoriaproductocodigo
      {
         get {
            return sdt.gxTpr_Categoriaproductocodigo ;
         }

         set {
            sdt.gxTpr_Categoriaproductocodigo = (short)(value.HasValue ? value.Value : 0);
         }

      }

      [DataMember( Name = "CategoriaProductoNombre" , Order = 6 )]
      public string gxTpr_Categoriaproductonombre
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Categoriaproductonombre) ;
         }

         set {
            sdt.gxTpr_Categoriaproductonombre = value;
         }

      }

      [DataMember( Name = "ProductoImagen" , Order = 7 )]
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

      [DataMember( Name = "ProveedoresCodigo" , Order = 8 )]
      public string gxTpr_Proveedorescodigo
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( (decimal)(sdt.gxTpr_Proveedorescodigo), 8, 0)) ;
         }

         set {
            sdt.gxTpr_Proveedorescodigo = (int)(Math.Round(NumberUtil.Val( value, "."), 18, MidpointRounding.ToEven));
         }

      }

      [DataMember( Name = "ProveedoresNombre" , Order = 9 )]
      public string gxTpr_Proveedoresnombre
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Proveedoresnombre) ;
         }

         set {
            sdt.gxTpr_Proveedoresnombre = value;
         }

      }

      public SdtWorkWithProducto_Producto_Section_GeneralSdt sdt
      {
         get {
            return (SdtWorkWithProducto_Producto_Section_GeneralSdt)Sdt ;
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
            sdt = new SdtWorkWithProducto_Producto_Section_GeneralSdt() ;
         }
      }

   }

}
