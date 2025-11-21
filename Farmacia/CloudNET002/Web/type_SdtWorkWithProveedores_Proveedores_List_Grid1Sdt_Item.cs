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
   public class SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item : GxUserType
   {
      public SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item( )
      {
         /* Constructor for serialization */
         gxTv_SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item_Proveedoresnombre = "";
      }

      public SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item( IGxContext context )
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
         AddObjectProperty("ProveedoresCodigo", gxTv_SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item_Proveedorescodigo, false, false);
         AddObjectProperty("ProveedoresNombre", gxTv_SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item_Proveedoresnombre, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "ProveedoresCodigo" )]
      [  XmlElement( ElementName = "ProveedoresCodigo"   )]
      public int gxTpr_Proveedorescodigo
      {
         get {
            return gxTv_SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item_Proveedorescodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item_Proveedorescodigo = value;
            SetDirty("Proveedorescodigo");
         }

      }

      [  SoapElement( ElementName = "ProveedoresNombre" )]
      [  XmlElement( ElementName = "ProveedoresNombre"   )]
      public string gxTpr_Proveedoresnombre
      {
         get {
            return gxTv_SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item_Proveedoresnombre ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item_Proveedoresnombre = value;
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
         gxTv_SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item_Proveedoresnombre = "";
         sdtIsNull = 1;
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short sdtIsNull ;
      protected int gxTv_SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item_Proveedorescodigo ;
      protected string gxTv_SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item_Proveedoresnombre ;
   }

   [DataContract(Name = @"WorkWithProveedores_Proveedores_List_Grid1Sdt.Item", Namespace = "http://tempuri.org/")]
   [GxJsonSerialization("unwrapped")]
   public class SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item_RESTInterface : GxGenericCollectionItem<SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item>
   {
      public SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item_RESTInterface( ) : base()
      {
      }

      public SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item_RESTInterface( SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item psdt ) : base(psdt)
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

      public SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item sdt
      {
         get {
            return (SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item)Sdt ;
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
            sdt = new SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item() ;
         }
      }

   }

}
