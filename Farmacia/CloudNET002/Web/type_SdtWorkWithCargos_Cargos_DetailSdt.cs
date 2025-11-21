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
   [XmlRoot(ElementName = "WorkWithCargos_Cargos_DetailSdt" )]
   [XmlType(TypeName =  "WorkWithCargos_Cargos_DetailSdt" , Namespace = "http://tempuri.org/" )]
   [Serializable]
   public class SdtWorkWithCargos_Cargos_DetailSdt : GxUserType
   {
      public SdtWorkWithCargos_Cargos_DetailSdt( )
      {
         /* Constructor for serialization */
         gxTv_SdtWorkWithCargos_Cargos_DetailSdt_Gxdynprop = "";
      }

      public SdtWorkWithCargos_Cargos_DetailSdt( IGxContext context )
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
         AddObjectProperty("Gxdynprop", gxTv_SdtWorkWithCargos_Cargos_DetailSdt_Gxdynprop, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "Gxdynprop" )]
      [  XmlElement( ElementName = "Gxdynprop"   )]
      public string gxTpr_Gxdynprop
      {
         get {
            return gxTv_SdtWorkWithCargos_Cargos_DetailSdt_Gxdynprop ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithCargos_Cargos_DetailSdt_Gxdynprop = value;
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
         gxTv_SdtWorkWithCargos_Cargos_DetailSdt_Gxdynprop = "";
         sdtIsNull = 1;
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short sdtIsNull ;
      protected string gxTv_SdtWorkWithCargos_Cargos_DetailSdt_Gxdynprop ;
   }

   [DataContract(Name = @"WorkWithCargos_Cargos_DetailSdt", Namespace = "http://tempuri.org/")]
   public class SdtWorkWithCargos_Cargos_DetailSdt_RESTInterface : GxGenericCollectionItem<SdtWorkWithCargos_Cargos_DetailSdt>
   {
      public SdtWorkWithCargos_Cargos_DetailSdt_RESTInterface( ) : base()
      {
      }

      public SdtWorkWithCargos_Cargos_DetailSdt_RESTInterface( SdtWorkWithCargos_Cargos_DetailSdt psdt ) : base(psdt)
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

      public SdtWorkWithCargos_Cargos_DetailSdt sdt
      {
         get {
            return (SdtWorkWithCargos_Cargos_DetailSdt)Sdt ;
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
            sdt = new SdtWorkWithCargos_Cargos_DetailSdt() ;
         }
      }

   }

}
