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
   public class SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item : GxUserType
   {
      public SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item( )
      {
         /* Constructor for serialization */
         gxTv_SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item_Clientesnombres = "";
      }

      public SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item( IGxContext context )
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
         AddObjectProperty("ClientesDocumento", gxTv_SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item_Clientesdocumento, false, false);
         AddObjectProperty("ClientesNombres", gxTv_SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item_Clientesnombres, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "ClientesDocumento" )]
      [  XmlElement( ElementName = "ClientesDocumento"   )]
      public int gxTpr_Clientesdocumento
      {
         get {
            return gxTv_SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item_Clientesdocumento ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item_Clientesdocumento = value;
            SetDirty("Clientesdocumento");
         }

      }

      [  SoapElement( ElementName = "ClientesNombres" )]
      [  XmlElement( ElementName = "ClientesNombres"   )]
      public string gxTpr_Clientesnombres
      {
         get {
            return gxTv_SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item_Clientesnombres ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item_Clientesnombres = value;
            SetDirty("Clientesnombres");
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
         gxTv_SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item_Clientesnombres = "";
         sdtIsNull = 1;
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short sdtIsNull ;
      protected int gxTv_SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item_Clientesdocumento ;
      protected string gxTv_SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item_Clientesnombres ;
   }

   [DataContract(Name = @"WorkWithClientes_Clientes_List_Grid1Sdt.Item", Namespace = "http://tempuri.org/")]
   [GxJsonSerialization("unwrapped")]
   public class SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item_RESTInterface : GxGenericCollectionItem<SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item>
   {
      public SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item_RESTInterface( ) : base()
      {
      }

      public SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item_RESTInterface( SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item psdt ) : base(psdt)
      {
      }

      [DataMember( Name = "ClientesDocumento" , Order = 0 )]
      public string gxTpr_Clientesdocumento
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( (decimal)(sdt.gxTpr_Clientesdocumento), 8, 0)) ;
         }

         set {
            sdt.gxTpr_Clientesdocumento = (int)(Math.Round(NumberUtil.Val( value, "."), 18, MidpointRounding.ToEven));
         }

      }

      [DataMember( Name = "ClientesNombres" , Order = 1 )]
      public string gxTpr_Clientesnombres
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Clientesnombres) ;
         }

         set {
            sdt.gxTpr_Clientesnombres = value;
         }

      }

      public SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item sdt
      {
         get {
            return (SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item)Sdt ;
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
            sdt = new SdtWorkWithClientes_Clientes_List_Grid1Sdt_Item() ;
         }
      }

   }

}
