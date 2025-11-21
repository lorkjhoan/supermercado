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
   [XmlRoot(ElementName = "Producto" )]
   [XmlType(TypeName =  "Producto" , Namespace = "Farmacia" )]
   [Serializable]
   public class SdtProducto : GxSilentTrnSdt
   {
      public SdtProducto( )
      {
      }

      public SdtProducto( IGxContext context )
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

      public void Load( long AV1ProductoCodigo )
      {
         IGxSilentTrn obj;
         obj = getTransaction();
         obj.LoadKey(new Object[] {(long)AV1ProductoCodigo});
         return  ;
      }

      public override Object[][] GetBCKey( )
      {
         return (Object[][])(new Object[][]{new Object[]{"ProductoCodigo", typeof(long)}}) ;
      }

      public override GXProperties GetMetadata( )
      {
         GXProperties metadata = new GXProperties();
         metadata.Set("Name", "Producto");
         metadata.Set("BT", "Producto");
         metadata.Set("PK", "[ \"ProductoCodigo\" ]");
         metadata.Set("PKAssigned", "[ \"ProductoCodigo\" ]");
         metadata.Set("FKList", "[ { \"FK\":[ \"CategoriaProductoCodigo\" ],\"FKMap\":[  ] },{ \"FK\":[ \"ProveedoresCodigo\" ],\"FKMap\":[  ] } ]");
         metadata.Set("AllowInsert", "True");
         metadata.Set("AllowUpdate", "True");
         metadata.Set("AllowDelete", "True");
         return metadata ;
      }

      public override GeneXus.Utils.GxStringCollection StateAttributes( )
      {
         GeneXus.Utils.GxStringCollection state = new GeneXus.Utils.GxStringCollection();
         state.Add("gxTpr_Productoimagen_gxi");
         state.Add("gxTpr_Mode");
         state.Add("gxTpr_Initialized");
         state.Add("gxTpr_Productocodigo_Z");
         state.Add("gxTpr_Productonombre_Z");
         state.Add("gxTpr_Productocodigobarras_Z");
         state.Add("gxTpr_Productoprecio_Z");
         state.Add("gxTpr_Productocantidad_Z");
         state.Add("gxTpr_Categoriaproductocodigo_Z");
         state.Add("gxTpr_Categoriaproductonombre_Z");
         state.Add("gxTpr_Proveedorescodigo_Z");
         state.Add("gxTpr_Proveedoresnombre_Z");
         state.Add("gxTpr_Productoimagen_gxi_Z");
         return state ;
      }

      public override void Copy( GxUserType source )
      {
         SdtProducto sdt;
         sdt = (SdtProducto)(source);
         gxTv_SdtProducto_Productocodigo = sdt.gxTv_SdtProducto_Productocodigo ;
         gxTv_SdtProducto_Productonombre = sdt.gxTv_SdtProducto_Productonombre ;
         gxTv_SdtProducto_Productocodigobarras = sdt.gxTv_SdtProducto_Productocodigobarras ;
         gxTv_SdtProducto_Productoprecio = sdt.gxTv_SdtProducto_Productoprecio ;
         gxTv_SdtProducto_Productocantidad = sdt.gxTv_SdtProducto_Productocantidad ;
         gxTv_SdtProducto_Categoriaproductocodigo = sdt.gxTv_SdtProducto_Categoriaproductocodigo ;
         gxTv_SdtProducto_Categoriaproductonombre = sdt.gxTv_SdtProducto_Categoriaproductonombre ;
         gxTv_SdtProducto_Productoimagen = sdt.gxTv_SdtProducto_Productoimagen ;
         gxTv_SdtProducto_Productoimagen_gxi = sdt.gxTv_SdtProducto_Productoimagen_gxi ;
         gxTv_SdtProducto_Proveedorescodigo = sdt.gxTv_SdtProducto_Proveedorescodigo ;
         gxTv_SdtProducto_Proveedoresnombre = sdt.gxTv_SdtProducto_Proveedoresnombre ;
         gxTv_SdtProducto_Mode = sdt.gxTv_SdtProducto_Mode ;
         gxTv_SdtProducto_Initialized = sdt.gxTv_SdtProducto_Initialized ;
         gxTv_SdtProducto_Productocodigo_Z = sdt.gxTv_SdtProducto_Productocodigo_Z ;
         gxTv_SdtProducto_Productonombre_Z = sdt.gxTv_SdtProducto_Productonombre_Z ;
         gxTv_SdtProducto_Productocodigobarras_Z = sdt.gxTv_SdtProducto_Productocodigobarras_Z ;
         gxTv_SdtProducto_Productoprecio_Z = sdt.gxTv_SdtProducto_Productoprecio_Z ;
         gxTv_SdtProducto_Productocantidad_Z = sdt.gxTv_SdtProducto_Productocantidad_Z ;
         gxTv_SdtProducto_Categoriaproductocodigo_Z = sdt.gxTv_SdtProducto_Categoriaproductocodigo_Z ;
         gxTv_SdtProducto_Categoriaproductonombre_Z = sdt.gxTv_SdtProducto_Categoriaproductonombre_Z ;
         gxTv_SdtProducto_Proveedorescodigo_Z = sdt.gxTv_SdtProducto_Proveedorescodigo_Z ;
         gxTv_SdtProducto_Proveedoresnombre_Z = sdt.gxTv_SdtProducto_Proveedoresnombre_Z ;
         gxTv_SdtProducto_Productoimagen_gxi_Z = sdt.gxTv_SdtProducto_Productoimagen_gxi_Z ;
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
         AddObjectProperty("ProductoCodigo", gxTv_SdtProducto_Productocodigo, false, includeNonInitialized);
         AddObjectProperty("productoNombre", gxTv_SdtProducto_Productonombre, false, includeNonInitialized);
         AddObjectProperty("ProductoCodigoBarras", gxTv_SdtProducto_Productocodigobarras, false, includeNonInitialized);
         AddObjectProperty("ProductoPrecio", gxTv_SdtProducto_Productoprecio, false, includeNonInitialized);
         AddObjectProperty("ProductoCantidad", gxTv_SdtProducto_Productocantidad, false, includeNonInitialized);
         AddObjectProperty("CategoriaProductoCodigo", gxTv_SdtProducto_Categoriaproductocodigo, false, includeNonInitialized);
         AddObjectProperty("CategoriaProductoNombre", gxTv_SdtProducto_Categoriaproductonombre, false, includeNonInitialized);
         AddObjectProperty("ProductoImagen", gxTv_SdtProducto_Productoimagen, false, includeNonInitialized);
         AddObjectProperty("ProveedoresCodigo", gxTv_SdtProducto_Proveedorescodigo, false, includeNonInitialized);
         AddObjectProperty("ProveedoresNombre", gxTv_SdtProducto_Proveedoresnombre, false, includeNonInitialized);
         if ( includeState )
         {
            AddObjectProperty("ProductoImagen_GXI", gxTv_SdtProducto_Productoimagen_gxi, false, includeNonInitialized);
            AddObjectProperty("Mode", gxTv_SdtProducto_Mode, false, includeNonInitialized);
            AddObjectProperty("Initialized", gxTv_SdtProducto_Initialized, false, includeNonInitialized);
            AddObjectProperty("ProductoCodigo_Z", gxTv_SdtProducto_Productocodigo_Z, false, includeNonInitialized);
            AddObjectProperty("productoNombre_Z", gxTv_SdtProducto_Productonombre_Z, false, includeNonInitialized);
            AddObjectProperty("ProductoCodigoBarras_Z", gxTv_SdtProducto_Productocodigobarras_Z, false, includeNonInitialized);
            AddObjectProperty("ProductoPrecio_Z", gxTv_SdtProducto_Productoprecio_Z, false, includeNonInitialized);
            AddObjectProperty("ProductoCantidad_Z", gxTv_SdtProducto_Productocantidad_Z, false, includeNonInitialized);
            AddObjectProperty("CategoriaProductoCodigo_Z", gxTv_SdtProducto_Categoriaproductocodigo_Z, false, includeNonInitialized);
            AddObjectProperty("CategoriaProductoNombre_Z", gxTv_SdtProducto_Categoriaproductonombre_Z, false, includeNonInitialized);
            AddObjectProperty("ProveedoresCodigo_Z", gxTv_SdtProducto_Proveedorescodigo_Z, false, includeNonInitialized);
            AddObjectProperty("ProveedoresNombre_Z", gxTv_SdtProducto_Proveedoresnombre_Z, false, includeNonInitialized);
            AddObjectProperty("ProductoImagen_GXI_Z", gxTv_SdtProducto_Productoimagen_gxi_Z, false, includeNonInitialized);
         }
         return  ;
      }

      public void UpdateDirties( SdtProducto sdt )
      {
         if ( sdt.IsDirty("ProductoCodigo") )
         {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productocodigo = sdt.gxTv_SdtProducto_Productocodigo ;
         }
         if ( sdt.IsDirty("productoNombre") )
         {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productonombre = sdt.gxTv_SdtProducto_Productonombre ;
         }
         if ( sdt.IsDirty("ProductoCodigoBarras") )
         {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productocodigobarras = sdt.gxTv_SdtProducto_Productocodigobarras ;
         }
         if ( sdt.IsDirty("ProductoPrecio") )
         {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productoprecio = sdt.gxTv_SdtProducto_Productoprecio ;
         }
         if ( sdt.IsDirty("ProductoCantidad") )
         {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productocantidad = sdt.gxTv_SdtProducto_Productocantidad ;
         }
         if ( sdt.IsDirty("CategoriaProductoCodigo") )
         {
            sdtIsNull = 0;
            gxTv_SdtProducto_Categoriaproductocodigo = sdt.gxTv_SdtProducto_Categoriaproductocodigo ;
         }
         if ( sdt.IsDirty("CategoriaProductoNombre") )
         {
            sdtIsNull = 0;
            gxTv_SdtProducto_Categoriaproductonombre = sdt.gxTv_SdtProducto_Categoriaproductonombre ;
         }
         if ( sdt.IsDirty("ProductoImagen") )
         {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productoimagen = sdt.gxTv_SdtProducto_Productoimagen ;
         }
         if ( sdt.IsDirty("ProductoImagen") )
         {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productoimagen_gxi = sdt.gxTv_SdtProducto_Productoimagen_gxi ;
         }
         if ( sdt.IsDirty("ProveedoresCodigo") )
         {
            sdtIsNull = 0;
            gxTv_SdtProducto_Proveedorescodigo = sdt.gxTv_SdtProducto_Proveedorescodigo ;
         }
         if ( sdt.IsDirty("ProveedoresNombre") )
         {
            sdtIsNull = 0;
            gxTv_SdtProducto_Proveedoresnombre = sdt.gxTv_SdtProducto_Proveedoresnombre ;
         }
         return  ;
      }

      [  SoapElement( ElementName = "ProductoCodigo" )]
      [  XmlElement( ElementName = "ProductoCodigo"   )]
      public long gxTpr_Productocodigo
      {
         get {
            return gxTv_SdtProducto_Productocodigo ;
         }

         set {
            sdtIsNull = 0;
            if ( gxTv_SdtProducto_Productocodigo != value )
            {
               gxTv_SdtProducto_Mode = "INS";
               this.gxTv_SdtProducto_Productocodigo_Z_SetNull( );
               this.gxTv_SdtProducto_Productonombre_Z_SetNull( );
               this.gxTv_SdtProducto_Productocodigobarras_Z_SetNull( );
               this.gxTv_SdtProducto_Productoprecio_Z_SetNull( );
               this.gxTv_SdtProducto_Productocantidad_Z_SetNull( );
               this.gxTv_SdtProducto_Categoriaproductocodigo_Z_SetNull( );
               this.gxTv_SdtProducto_Categoriaproductonombre_Z_SetNull( );
               this.gxTv_SdtProducto_Proveedorescodigo_Z_SetNull( );
               this.gxTv_SdtProducto_Proveedoresnombre_Z_SetNull( );
               this.gxTv_SdtProducto_Productoimagen_gxi_Z_SetNull( );
            }
            gxTv_SdtProducto_Productocodigo = value;
            SetDirty("Productocodigo");
         }

      }

      [  SoapElement( ElementName = "productoNombre" )]
      [  XmlElement( ElementName = "productoNombre"   )]
      public string gxTpr_Productonombre
      {
         get {
            return gxTv_SdtProducto_Productonombre ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productonombre = value;
            SetDirty("Productonombre");
         }

      }

      [  SoapElement( ElementName = "ProductoCodigoBarras" )]
      [  XmlElement( ElementName = "ProductoCodigoBarras"   )]
      public string gxTpr_Productocodigobarras
      {
         get {
            return gxTv_SdtProducto_Productocodigobarras ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productocodigobarras = value;
            SetDirty("Productocodigobarras");
         }

      }

      [  SoapElement( ElementName = "ProductoPrecio" )]
      [  XmlElement( ElementName = "ProductoPrecio"   )]
      public decimal gxTpr_Productoprecio
      {
         get {
            return gxTv_SdtProducto_Productoprecio ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productoprecio = value;
            SetDirty("Productoprecio");
         }

      }

      [  SoapElement( ElementName = "ProductoCantidad" )]
      [  XmlElement( ElementName = "ProductoCantidad"   )]
      public short gxTpr_Productocantidad
      {
         get {
            return gxTv_SdtProducto_Productocantidad ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productocantidad = value;
            SetDirty("Productocantidad");
         }

      }

      [  SoapElement( ElementName = "CategoriaProductoCodigo" )]
      [  XmlElement( ElementName = "CategoriaProductoCodigo"   )]
      public short gxTpr_Categoriaproductocodigo
      {
         get {
            return gxTv_SdtProducto_Categoriaproductocodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Categoriaproductocodigo = value;
            SetDirty("Categoriaproductocodigo");
         }

      }

      [  SoapElement( ElementName = "CategoriaProductoNombre" )]
      [  XmlElement( ElementName = "CategoriaProductoNombre"   )]
      public string gxTpr_Categoriaproductonombre
      {
         get {
            return gxTv_SdtProducto_Categoriaproductonombre ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Categoriaproductonombre = value;
            SetDirty("Categoriaproductonombre");
         }

      }

      [  SoapElement( ElementName = "ProductoImagen" )]
      [  XmlElement( ElementName = "ProductoImagen"   )]
      [GxUpload()]
      public string gxTpr_Productoimagen
      {
         get {
            return gxTv_SdtProducto_Productoimagen ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productoimagen = value;
            SetDirty("Productoimagen");
         }

      }

      [  SoapElement( ElementName = "ProductoImagen_GXI" )]
      [  XmlElement( ElementName = "ProductoImagen_GXI"   )]
      public string gxTpr_Productoimagen_gxi
      {
         get {
            return gxTv_SdtProducto_Productoimagen_gxi ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productoimagen_gxi = value;
            SetDirty("Productoimagen_gxi");
         }

      }

      [  SoapElement( ElementName = "ProveedoresCodigo" )]
      [  XmlElement( ElementName = "ProveedoresCodigo"   )]
      public int gxTpr_Proveedorescodigo
      {
         get {
            return gxTv_SdtProducto_Proveedorescodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Proveedorescodigo = value;
            SetDirty("Proveedorescodigo");
         }

      }

      [  SoapElement( ElementName = "ProveedoresNombre" )]
      [  XmlElement( ElementName = "ProveedoresNombre"   )]
      public string gxTpr_Proveedoresnombre
      {
         get {
            return gxTv_SdtProducto_Proveedoresnombre ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Proveedoresnombre = value;
            SetDirty("Proveedoresnombre");
         }

      }

      [  SoapElement( ElementName = "Mode" )]
      [  XmlElement( ElementName = "Mode"   )]
      public string gxTpr_Mode
      {
         get {
            return gxTv_SdtProducto_Mode ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Mode = value;
            SetDirty("Mode");
         }

      }

      public void gxTv_SdtProducto_Mode_SetNull( )
      {
         gxTv_SdtProducto_Mode = "";
         SetDirty("Mode");
         return  ;
      }

      public bool gxTv_SdtProducto_Mode_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "Initialized" )]
      [  XmlElement( ElementName = "Initialized"   )]
      public short gxTpr_Initialized
      {
         get {
            return gxTv_SdtProducto_Initialized ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Initialized = value;
            SetDirty("Initialized");
         }

      }

      public void gxTv_SdtProducto_Initialized_SetNull( )
      {
         gxTv_SdtProducto_Initialized = 0;
         SetDirty("Initialized");
         return  ;
      }

      public bool gxTv_SdtProducto_Initialized_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ProductoCodigo_Z" )]
      [  XmlElement( ElementName = "ProductoCodigo_Z"   )]
      public long gxTpr_Productocodigo_Z
      {
         get {
            return gxTv_SdtProducto_Productocodigo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productocodigo_Z = value;
            SetDirty("Productocodigo_Z");
         }

      }

      public void gxTv_SdtProducto_Productocodigo_Z_SetNull( )
      {
         gxTv_SdtProducto_Productocodigo_Z = 0;
         SetDirty("Productocodigo_Z");
         return  ;
      }

      public bool gxTv_SdtProducto_Productocodigo_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "productoNombre_Z" )]
      [  XmlElement( ElementName = "productoNombre_Z"   )]
      public string gxTpr_Productonombre_Z
      {
         get {
            return gxTv_SdtProducto_Productonombre_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productonombre_Z = value;
            SetDirty("Productonombre_Z");
         }

      }

      public void gxTv_SdtProducto_Productonombre_Z_SetNull( )
      {
         gxTv_SdtProducto_Productonombre_Z = "";
         SetDirty("Productonombre_Z");
         return  ;
      }

      public bool gxTv_SdtProducto_Productonombre_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ProductoCodigoBarras_Z" )]
      [  XmlElement( ElementName = "ProductoCodigoBarras_Z"   )]
      public string gxTpr_Productocodigobarras_Z
      {
         get {
            return gxTv_SdtProducto_Productocodigobarras_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productocodigobarras_Z = value;
            SetDirty("Productocodigobarras_Z");
         }

      }

      public void gxTv_SdtProducto_Productocodigobarras_Z_SetNull( )
      {
         gxTv_SdtProducto_Productocodigobarras_Z = "";
         SetDirty("Productocodigobarras_Z");
         return  ;
      }

      public bool gxTv_SdtProducto_Productocodigobarras_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ProductoPrecio_Z" )]
      [  XmlElement( ElementName = "ProductoPrecio_Z"   )]
      public decimal gxTpr_Productoprecio_Z
      {
         get {
            return gxTv_SdtProducto_Productoprecio_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productoprecio_Z = value;
            SetDirty("Productoprecio_Z");
         }

      }

      public void gxTv_SdtProducto_Productoprecio_Z_SetNull( )
      {
         gxTv_SdtProducto_Productoprecio_Z = 0;
         SetDirty("Productoprecio_Z");
         return  ;
      }

      public bool gxTv_SdtProducto_Productoprecio_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ProductoCantidad_Z" )]
      [  XmlElement( ElementName = "ProductoCantidad_Z"   )]
      public short gxTpr_Productocantidad_Z
      {
         get {
            return gxTv_SdtProducto_Productocantidad_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productocantidad_Z = value;
            SetDirty("Productocantidad_Z");
         }

      }

      public void gxTv_SdtProducto_Productocantidad_Z_SetNull( )
      {
         gxTv_SdtProducto_Productocantidad_Z = 0;
         SetDirty("Productocantidad_Z");
         return  ;
      }

      public bool gxTv_SdtProducto_Productocantidad_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "CategoriaProductoCodigo_Z" )]
      [  XmlElement( ElementName = "CategoriaProductoCodigo_Z"   )]
      public short gxTpr_Categoriaproductocodigo_Z
      {
         get {
            return gxTv_SdtProducto_Categoriaproductocodigo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Categoriaproductocodigo_Z = value;
            SetDirty("Categoriaproductocodigo_Z");
         }

      }

      public void gxTv_SdtProducto_Categoriaproductocodigo_Z_SetNull( )
      {
         gxTv_SdtProducto_Categoriaproductocodigo_Z = 0;
         SetDirty("Categoriaproductocodigo_Z");
         return  ;
      }

      public bool gxTv_SdtProducto_Categoriaproductocodigo_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "CategoriaProductoNombre_Z" )]
      [  XmlElement( ElementName = "CategoriaProductoNombre_Z"   )]
      public string gxTpr_Categoriaproductonombre_Z
      {
         get {
            return gxTv_SdtProducto_Categoriaproductonombre_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Categoriaproductonombre_Z = value;
            SetDirty("Categoriaproductonombre_Z");
         }

      }

      public void gxTv_SdtProducto_Categoriaproductonombre_Z_SetNull( )
      {
         gxTv_SdtProducto_Categoriaproductonombre_Z = "";
         SetDirty("Categoriaproductonombre_Z");
         return  ;
      }

      public bool gxTv_SdtProducto_Categoriaproductonombre_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ProveedoresCodigo_Z" )]
      [  XmlElement( ElementName = "ProveedoresCodigo_Z"   )]
      public int gxTpr_Proveedorescodigo_Z
      {
         get {
            return gxTv_SdtProducto_Proveedorescodigo_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Proveedorescodigo_Z = value;
            SetDirty("Proveedorescodigo_Z");
         }

      }

      public void gxTv_SdtProducto_Proveedorescodigo_Z_SetNull( )
      {
         gxTv_SdtProducto_Proveedorescodigo_Z = 0;
         SetDirty("Proveedorescodigo_Z");
         return  ;
      }

      public bool gxTv_SdtProducto_Proveedorescodigo_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ProveedoresNombre_Z" )]
      [  XmlElement( ElementName = "ProveedoresNombre_Z"   )]
      public string gxTpr_Proveedoresnombre_Z
      {
         get {
            return gxTv_SdtProducto_Proveedoresnombre_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Proveedoresnombre_Z = value;
            SetDirty("Proveedoresnombre_Z");
         }

      }

      public void gxTv_SdtProducto_Proveedoresnombre_Z_SetNull( )
      {
         gxTv_SdtProducto_Proveedoresnombre_Z = "";
         SetDirty("Proveedoresnombre_Z");
         return  ;
      }

      public bool gxTv_SdtProducto_Proveedoresnombre_Z_IsNull( )
      {
         return false ;
      }

      [  SoapElement( ElementName = "ProductoImagen_GXI_Z" )]
      [  XmlElement( ElementName = "ProductoImagen_GXI_Z"   )]
      public string gxTpr_Productoimagen_gxi_Z
      {
         get {
            return gxTv_SdtProducto_Productoimagen_gxi_Z ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtProducto_Productoimagen_gxi_Z = value;
            SetDirty("Productoimagen_gxi_Z");
         }

      }

      public void gxTv_SdtProducto_Productoimagen_gxi_Z_SetNull( )
      {
         gxTv_SdtProducto_Productoimagen_gxi_Z = "";
         SetDirty("Productoimagen_gxi_Z");
         return  ;
      }

      public bool gxTv_SdtProducto_Productoimagen_gxi_Z_IsNull( )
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
         gxTv_SdtProducto_Productonombre = "";
         gxTv_SdtProducto_Productocodigobarras = "";
         gxTv_SdtProducto_Categoriaproductonombre = "";
         gxTv_SdtProducto_Productoimagen = "";
         gxTv_SdtProducto_Productoimagen_gxi = "";
         gxTv_SdtProducto_Proveedoresnombre = "";
         gxTv_SdtProducto_Mode = "";
         gxTv_SdtProducto_Productonombre_Z = "";
         gxTv_SdtProducto_Productocodigobarras_Z = "";
         gxTv_SdtProducto_Categoriaproductonombre_Z = "";
         gxTv_SdtProducto_Proveedoresnombre_Z = "";
         gxTv_SdtProducto_Productoimagen_gxi_Z = "";
         IGxSilentTrn obj;
         obj = (IGxSilentTrn)ClassLoader.FindInstance( "producto", "GeneXus.Programs.producto_bc", new Object[] {context}, constructorCallingAssembly);;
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
      private short gxTv_SdtProducto_Productocantidad ;
      private short gxTv_SdtProducto_Categoriaproductocodigo ;
      private short gxTv_SdtProducto_Initialized ;
      private short gxTv_SdtProducto_Productocantidad_Z ;
      private short gxTv_SdtProducto_Categoriaproductocodigo_Z ;
      private int gxTv_SdtProducto_Proveedorescodigo ;
      private int gxTv_SdtProducto_Proveedorescodigo_Z ;
      private long gxTv_SdtProducto_Productocodigo ;
      private long gxTv_SdtProducto_Productocodigo_Z ;
      private decimal gxTv_SdtProducto_Productoprecio ;
      private decimal gxTv_SdtProducto_Productoprecio_Z ;
      private string gxTv_SdtProducto_Productonombre ;
      private string gxTv_SdtProducto_Productocodigobarras ;
      private string gxTv_SdtProducto_Categoriaproductonombre ;
      private string gxTv_SdtProducto_Proveedoresnombre ;
      private string gxTv_SdtProducto_Mode ;
      private string gxTv_SdtProducto_Productonombre_Z ;
      private string gxTv_SdtProducto_Productocodigobarras_Z ;
      private string gxTv_SdtProducto_Categoriaproductonombre_Z ;
      private string gxTv_SdtProducto_Proveedoresnombre_Z ;
      private string gxTv_SdtProducto_Productoimagen_gxi ;
      private string gxTv_SdtProducto_Productoimagen_gxi_Z ;
      private string gxTv_SdtProducto_Productoimagen ;
   }

   [DataContract(Name = @"Producto", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtProducto_RESTInterface : GxGenericCollectionItem<SdtProducto>
   {
      public SdtProducto_RESTInterface( ) : base()
      {
      }

      public SdtProducto_RESTInterface( SdtProducto psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "ProductoCodigo" , Order = 0 )]
      [GxSeudo()]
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
      [GxSeudo()]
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
      [GxSeudo()]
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
      [GxSeudo()]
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
      [GxSeudo()]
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
      [GxSeudo()]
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
      [GxSeudo()]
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
      [GxSeudo()]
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
      [GxSeudo()]
      public string gxTpr_Proveedoresnombre
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Proveedoresnombre) ;
         }

         set {
            sdt.gxTpr_Proveedoresnombre = value;
         }

      }

      public SdtProducto sdt
      {
         get {
            return (SdtProducto)Sdt ;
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
            sdt = new SdtProducto() ;
         }
      }

      [DataMember( Name = "gx_md5_hash", Order = 10 )]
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

   [DataContract(Name = @"Producto", Namespace = "Farmacia")]
   [GxJsonSerialization("default")]
   public class SdtProducto_RESTLInterface : GxGenericCollectionItem<SdtProducto>
   {
      public SdtProducto_RESTLInterface( ) : base()
      {
      }

      public SdtProducto_RESTLInterface( SdtProducto psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "productoNombre" , Order = 0 )]
      [GxSeudo()]
      public string gxTpr_Productonombre
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Productonombre) ;
         }

         set {
            sdt.gxTpr_Productonombre = value;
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

      public SdtProducto sdt
      {
         get {
            return (SdtProducto)Sdt ;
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
            sdt = new SdtProducto() ;
         }
      }

   }

}
