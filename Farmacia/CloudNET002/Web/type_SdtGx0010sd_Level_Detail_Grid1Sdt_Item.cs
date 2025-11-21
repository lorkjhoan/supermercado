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
   public class SdtGx0010sd_Level_Detail_Grid1Sdt_Item : GxUserType
   {
      public SdtGx0010sd_Level_Detail_Grid1Sdt_Item( )
      {
         /* Constructor for serialization */
         gxTv_SdtGx0010sd_Level_Detail_Grid1Sdt_Item_Productonombre = "";
      }

      public SdtGx0010sd_Level_Detail_Grid1Sdt_Item( IGxContext context )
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
         AddObjectProperty("ProductoCodigo", gxTv_SdtGx0010sd_Level_Detail_Grid1Sdt_Item_Productocodigo, false, false);
         AddObjectProperty("productoNombre", gxTv_SdtGx0010sd_Level_Detail_Grid1Sdt_Item_Productonombre, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "ProductoCodigo" )]
      [  XmlElement( ElementName = "ProductoCodigo"   )]
      public long gxTpr_Productocodigo
      {
         get {
            return gxTv_SdtGx0010sd_Level_Detail_Grid1Sdt_Item_Productocodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtGx0010sd_Level_Detail_Grid1Sdt_Item_Productocodigo = value;
            SetDirty("Productocodigo");
         }

      }

      [  SoapElement( ElementName = "productoNombre" )]
      [  XmlElement( ElementName = "productoNombre"   )]
      public string gxTpr_Productonombre
      {
         get {
            return gxTv_SdtGx0010sd_Level_Detail_Grid1Sdt_Item_Productonombre ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtGx0010sd_Level_Detail_Grid1Sdt_Item_Productonombre = value;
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
         gxTv_SdtGx0010sd_Level_Detail_Grid1Sdt_Item_Productonombre = "";
         sdtIsNull = 1;
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short sdtIsNull ;
      protected long gxTv_SdtGx0010sd_Level_Detail_Grid1Sdt_Item_Productocodigo ;
      protected string gxTv_SdtGx0010sd_Level_Detail_Grid1Sdt_Item_Productonombre ;
   }

   [DataContract(Name = @"Gx0010sd_Level_Detail_Grid1Sdt.Item", Namespace = "http://tempuri.org/")]
   [GxJsonSerialization("unwrapped")]
   public class SdtGx0010sd_Level_Detail_Grid1Sdt_Item_RESTInterface : GxGenericCollectionItem<SdtGx0010sd_Level_Detail_Grid1Sdt_Item>
   {
      public SdtGx0010sd_Level_Detail_Grid1Sdt_Item_RESTInterface( ) : base()
      {
      }

      public SdtGx0010sd_Level_Detail_Grid1Sdt_Item_RESTInterface( SdtGx0010sd_Level_Detail_Grid1Sdt_Item psdt ) : base(psdt)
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

      public SdtGx0010sd_Level_Detail_Grid1Sdt_Item sdt
      {
         get {
            return (SdtGx0010sd_Level_Detail_Grid1Sdt_Item)Sdt ;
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
            sdt = new SdtGx0010sd_Level_Detail_Grid1Sdt_Item() ;
         }
      }

   }

}
