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
   public class SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item : GxUserType
   {
      public SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item( )
      {
         /* Constructor for serialization */
         gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item_Categoriaproductonombre = "";
      }

      public SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item( IGxContext context )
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
         AddObjectProperty("CategoriaProductoCodigo", gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item_Categoriaproductocodigo, false, false);
         AddObjectProperty("CategoriaProductoNombre", gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item_Categoriaproductonombre, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "CategoriaProductoCodigo" )]
      [  XmlElement( ElementName = "CategoriaProductoCodigo"   )]
      public short gxTpr_Categoriaproductocodigo
      {
         get {
            return gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item_Categoriaproductocodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item_Categoriaproductocodigo = value;
            SetDirty("Categoriaproductocodigo");
         }

      }

      [  SoapElement( ElementName = "CategoriaProductoNombre" )]
      [  XmlElement( ElementName = "CategoriaProductoNombre"   )]
      public string gxTpr_Categoriaproductonombre
      {
         get {
            return gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item_Categoriaproductonombre ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item_Categoriaproductonombre = value;
            SetDirty("Categoriaproductonombre");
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
         gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item_Categoriaproductonombre = "";
         sdtIsNull = 1;
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item_Categoriaproductocodigo ;
      protected short sdtIsNull ;
      protected string gxTv_SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item_Categoriaproductonombre ;
   }

   [DataContract(Name = @"WorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt.Item", Namespace = "http://tempuri.org/")]
   [GxJsonSerialization("unwrapped")]
   public class SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item_RESTInterface : GxGenericCollectionItem<SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item>
   {
      public SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item_RESTInterface( ) : base()
      {
      }

      public SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item_RESTInterface( SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "CategoriaProductoCodigo" , Order = 0 )]
      public Nullable<short> gxTpr_Categoriaproductocodigo
      {
         get {
            return sdt.gxTpr_Categoriaproductocodigo ;
         }

         set {
            sdt.gxTpr_Categoriaproductocodigo = (short)(value.HasValue ? value.Value : 0);
         }

      }

      [DataMember( Name = "CategoriaProductoNombre" , Order = 1 )]
      public string gxTpr_Categoriaproductonombre
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Categoriaproductonombre) ;
         }

         set {
            sdt.gxTpr_Categoriaproductonombre = value;
         }

      }

      public SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item sdt
      {
         get {
            return (SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item)Sdt ;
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
            sdt = new SdtWorkWithCategoriaProducto_CategoriaProducto_List_Grid1Sdt_Item() ;
         }
      }

   }

}
