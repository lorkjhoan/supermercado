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
   public class SdtGx0040sd_Level_Detail_Grid1Sdt_Item : GxUserType
   {
      public SdtGx0040sd_Level_Detail_Grid1Sdt_Item( )
      {
         /* Constructor for serialization */
         gxTv_SdtGx0040sd_Level_Detail_Grid1Sdt_Item_Empleadosnombres = "";
      }

      public SdtGx0040sd_Level_Detail_Grid1Sdt_Item( IGxContext context )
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
         AddObjectProperty("EmpleadosCodigo", gxTv_SdtGx0040sd_Level_Detail_Grid1Sdt_Item_Empleadoscodigo, false, false);
         AddObjectProperty("EmpleadosNombres", gxTv_SdtGx0040sd_Level_Detail_Grid1Sdt_Item_Empleadosnombres, false, false);
         AddObjectProperty("CargosCodigo", gxTv_SdtGx0040sd_Level_Detail_Grid1Sdt_Item_Cargoscodigo, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "EmpleadosCodigo" )]
      [  XmlElement( ElementName = "EmpleadosCodigo"   )]
      public int gxTpr_Empleadoscodigo
      {
         get {
            return gxTv_SdtGx0040sd_Level_Detail_Grid1Sdt_Item_Empleadoscodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtGx0040sd_Level_Detail_Grid1Sdt_Item_Empleadoscodigo = value;
            SetDirty("Empleadoscodigo");
         }

      }

      [  SoapElement( ElementName = "EmpleadosNombres" )]
      [  XmlElement( ElementName = "EmpleadosNombres"   )]
      public string gxTpr_Empleadosnombres
      {
         get {
            return gxTv_SdtGx0040sd_Level_Detail_Grid1Sdt_Item_Empleadosnombres ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtGx0040sd_Level_Detail_Grid1Sdt_Item_Empleadosnombres = value;
            SetDirty("Empleadosnombres");
         }

      }

      [  SoapElement( ElementName = "CargosCodigo" )]
      [  XmlElement( ElementName = "CargosCodigo"   )]
      public int gxTpr_Cargoscodigo
      {
         get {
            return gxTv_SdtGx0040sd_Level_Detail_Grid1Sdt_Item_Cargoscodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtGx0040sd_Level_Detail_Grid1Sdt_Item_Cargoscodigo = value;
            SetDirty("Cargoscodigo");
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
         gxTv_SdtGx0040sd_Level_Detail_Grid1Sdt_Item_Empleadosnombres = "";
         sdtIsNull = 1;
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short sdtIsNull ;
      protected int gxTv_SdtGx0040sd_Level_Detail_Grid1Sdt_Item_Empleadoscodigo ;
      protected int gxTv_SdtGx0040sd_Level_Detail_Grid1Sdt_Item_Cargoscodigo ;
      protected string gxTv_SdtGx0040sd_Level_Detail_Grid1Sdt_Item_Empleadosnombres ;
   }

   [DataContract(Name = @"Gx0040sd_Level_Detail_Grid1Sdt.Item", Namespace = "http://tempuri.org/")]
   [GxJsonSerialization("unwrapped")]
   public class SdtGx0040sd_Level_Detail_Grid1Sdt_Item_RESTInterface : GxGenericCollectionItem<SdtGx0040sd_Level_Detail_Grid1Sdt_Item>
   {
      public SdtGx0040sd_Level_Detail_Grid1Sdt_Item_RESTInterface( ) : base()
      {
      }

      public SdtGx0040sd_Level_Detail_Grid1Sdt_Item_RESTInterface( SdtGx0040sd_Level_Detail_Grid1Sdt_Item psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "EmpleadosCodigo" , Order = 0 )]
      public string gxTpr_Empleadoscodigo
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( (decimal)(sdt.gxTpr_Empleadoscodigo), 8, 0)) ;
         }

         set {
            sdt.gxTpr_Empleadoscodigo = (int)(Math.Round(NumberUtil.Val( value, "."), 18, MidpointRounding.ToEven));
         }

      }

      [DataMember( Name = "EmpleadosNombres" , Order = 1 )]
      public string gxTpr_Empleadosnombres
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Empleadosnombres) ;
         }

         set {
            sdt.gxTpr_Empleadosnombres = value;
         }

      }

      [DataMember( Name = "CargosCodigo" , Order = 2 )]
      public string gxTpr_Cargoscodigo
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( (decimal)(sdt.gxTpr_Cargoscodigo), 8, 0)) ;
         }

         set {
            sdt.gxTpr_Cargoscodigo = (int)(Math.Round(NumberUtil.Val( value, "."), 18, MidpointRounding.ToEven));
         }

      }

      public SdtGx0040sd_Level_Detail_Grid1Sdt_Item sdt
      {
         get {
            return (SdtGx0040sd_Level_Detail_Grid1Sdt_Item)Sdt ;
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
            sdt = new SdtGx0040sd_Level_Detail_Grid1Sdt_Item() ;
         }
      }

   }

}
