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
   [XmlRoot(ElementName = "WorkWithDetalleFactura_DetalleFactura_DetailSdt" )]
   [XmlType(TypeName =  "WorkWithDetalleFactura_DetalleFactura_DetailSdt" , Namespace = "http://tempuri.org/" )]
   [Serializable]
   public class SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt : GxUserType
   {
      public SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt( )
      {
         /* Constructor for serialization */
         gxTv_SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt_Gxdynprop = "";
      }

      public SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt( IGxContext context )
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
         AddObjectProperty("Gxdynprop", gxTv_SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt_Gxdynprop, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "Gxdynprop" )]
      [  XmlElement( ElementName = "Gxdynprop"   )]
      public string gxTpr_Gxdynprop
      {
         get {
            return gxTv_SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt_Gxdynprop ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt_Gxdynprop = value;
            SetDirty("Gxdynprop");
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
         gxTv_SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt_Gxdynprop = "";
         sdtIsNull = 1;
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short sdtIsNull ;
      protected string gxTv_SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt_Gxdynprop ;
   }

   [DataContract(Name = @"WorkWithDetalleFactura_DetalleFactura_DetailSdt", Namespace = "http://tempuri.org/")]
   public class SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt_RESTInterface : GxGenericCollectionItem<SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt>
   {
      public SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt_RESTInterface( ) : base()
      {
      }

      public SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt_RESTInterface( SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "Gxdynprop" , Order = 0 )]
      public string gxTpr_Gxdynprop
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Gxdynprop) ;
         }

         set {
            sdt.gxTpr_Gxdynprop = value;
         }

      }

      public SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt sdt
      {
         get {
            return (SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt)Sdt ;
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
            sdt = new SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt() ;
         }
      }

   }

}
