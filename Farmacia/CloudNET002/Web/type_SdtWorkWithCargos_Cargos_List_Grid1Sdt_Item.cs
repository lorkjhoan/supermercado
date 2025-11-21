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
   public class SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item : GxUserType
   {
      public SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item( )
      {
         /* Constructor for serialization */
         gxTv_SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item_Cargoscargo = "";
      }

      public SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item( IGxContext context )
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
         AddObjectProperty("CargosCodigo", gxTv_SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item_Cargoscodigo, false, false);
         AddObjectProperty("CargosCargo", gxTv_SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item_Cargoscargo, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "CargosCodigo" )]
      [  XmlElement( ElementName = "CargosCodigo"   )]
      public int gxTpr_Cargoscodigo
      {
         get {
            return gxTv_SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item_Cargoscodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item_Cargoscodigo = value;
            SetDirty("Cargoscodigo");
         }

      }

      [  SoapElement( ElementName = "CargosCargo" )]
      [  XmlElement( ElementName = "CargosCargo"   )]
      public string gxTpr_Cargoscargo
      {
         get {
            return gxTv_SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item_Cargoscargo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item_Cargoscargo = value;
            SetDirty("Cargoscargo");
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
         gxTv_SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item_Cargoscargo = "";
         sdtIsNull = 1;
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short sdtIsNull ;
      protected int gxTv_SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item_Cargoscodigo ;
      protected string gxTv_SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item_Cargoscargo ;
   }

   [DataContract(Name = @"WorkWithCargos_Cargos_List_Grid1Sdt.Item", Namespace = "http://tempuri.org/")]
   [GxJsonSerialization("unwrapped")]
   public class SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item_RESTInterface : GxGenericCollectionItem<SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item>
   {
      public SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item_RESTInterface( ) : base()
      {
      }

      public SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item_RESTInterface( SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "CargosCodigo" , Order = 0 )]
      public string gxTpr_Cargoscodigo
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( (decimal)(sdt.gxTpr_Cargoscodigo), 8, 0)) ;
         }

         set {
            sdt.gxTpr_Cargoscodigo = (int)(Math.Round(NumberUtil.Val( value, "."), 18, MidpointRounding.ToEven));
         }

      }

      [DataMember( Name = "CargosCargo" , Order = 1 )]
      public string gxTpr_Cargoscargo
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Cargoscargo) ;
         }

         set {
            sdt.gxTpr_Cargoscargo = value;
         }

      }

      public SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item sdt
      {
         get {
            return (SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item)Sdt ;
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
            sdt = new SdtWorkWithCargos_Cargos_List_Grid1Sdt_Item() ;
         }
      }

   }

}
