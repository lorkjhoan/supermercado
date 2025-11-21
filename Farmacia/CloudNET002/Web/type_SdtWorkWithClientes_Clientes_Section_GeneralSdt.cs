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
   [XmlRoot(ElementName = "WorkWithClientes_Clientes_Section_GeneralSdt" )]
   [XmlType(TypeName =  "WorkWithClientes_Clientes_Section_GeneralSdt" , Namespace = "http://tempuri.org/" )]
   [Serializable]
   public class SdtWorkWithClientes_Clientes_Section_GeneralSdt : GxUserType
   {
      public SdtWorkWithClientes_Clientes_Section_GeneralSdt( )
      {
         /* Constructor for serialization */
         gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesnombres = "";
         gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesapellidos = "";
         gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientescorreo = "";
         gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientestelefono = "";
      }

      public SdtWorkWithClientes_Clientes_Section_GeneralSdt( IGxContext context )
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
         AddObjectProperty("ClientesDocumento", gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesdocumento, false, false);
         AddObjectProperty("ClientesNombres", gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesnombres, false, false);
         AddObjectProperty("ClientesApellidos", gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesapellidos, false, false);
         AddObjectProperty("ClientesCorreo", gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientescorreo, false, false);
         AddObjectProperty("ClientesTelefono", gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientestelefono, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "ClientesDocumento" )]
      [  XmlElement( ElementName = "ClientesDocumento"   )]
      public int gxTpr_Clientesdocumento
      {
         get {
            return gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesdocumento ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesdocumento = value;
            SetDirty("Clientesdocumento");
         }

      }

      [  SoapElement( ElementName = "ClientesNombres" )]
      [  XmlElement( ElementName = "ClientesNombres"   )]
      public string gxTpr_Clientesnombres
      {
         get {
            return gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesnombres ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesnombres = value;
            SetDirty("Clientesnombres");
         }

      }

      [  SoapElement( ElementName = "ClientesApellidos" )]
      [  XmlElement( ElementName = "ClientesApellidos"   )]
      public string gxTpr_Clientesapellidos
      {
         get {
            return gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesapellidos ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesapellidos = value;
            SetDirty("Clientesapellidos");
         }

      }

      [  SoapElement( ElementName = "ClientesCorreo" )]
      [  XmlElement( ElementName = "ClientesCorreo"   )]
      public string gxTpr_Clientescorreo
      {
         get {
            return gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientescorreo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientescorreo = value;
            SetDirty("Clientescorreo");
         }

      }

      [  SoapElement( ElementName = "ClientesTelefono" )]
      [  XmlElement( ElementName = "ClientesTelefono"   )]
      public string gxTpr_Clientestelefono
      {
         get {
            return gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientestelefono ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientestelefono = value;
            SetDirty("Clientestelefono");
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
         gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesnombres = "";
         gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesapellidos = "";
         gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientescorreo = "";
         gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientestelefono = "";
         sdtIsNull = 1;
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short sdtIsNull ;
      protected int gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesdocumento ;
      protected string gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesnombres ;
      protected string gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientesapellidos ;
      protected string gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientescorreo ;
      protected string gxTv_SdtWorkWithClientes_Clientes_Section_GeneralSdt_Clientestelefono ;
   }

   [DataContract(Name = @"WorkWithClientes_Clientes_Section_GeneralSdt", Namespace = "http://tempuri.org/")]
   public class SdtWorkWithClientes_Clientes_Section_GeneralSdt_RESTInterface : GxGenericCollectionItem<SdtWorkWithClientes_Clientes_Section_GeneralSdt>
   {
      public SdtWorkWithClientes_Clientes_Section_GeneralSdt_RESTInterface( ) : base()
      {
      }

      public SdtWorkWithClientes_Clientes_Section_GeneralSdt_RESTInterface( SdtWorkWithClientes_Clientes_Section_GeneralSdt psdt ) : base(psdt)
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

      [DataMember( Name = "ClientesApellidos" , Order = 2 )]
      public string gxTpr_Clientesapellidos
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Clientesapellidos) ;
         }

         set {
            sdt.gxTpr_Clientesapellidos = value;
         }

      }

      [DataMember( Name = "ClientesCorreo" , Order = 3 )]
      public string gxTpr_Clientescorreo
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Clientescorreo) ;
         }

         set {
            sdt.gxTpr_Clientescorreo = value;
         }

      }

      [DataMember( Name = "ClientesTelefono" , Order = 4 )]
      public string gxTpr_Clientestelefono
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Clientestelefono) ;
         }

         set {
            sdt.gxTpr_Clientestelefono = value;
         }

      }

      public SdtWorkWithClientes_Clientes_Section_GeneralSdt sdt
      {
         get {
            return (SdtWorkWithClientes_Clientes_Section_GeneralSdt)Sdt ;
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
            sdt = new SdtWorkWithClientes_Clientes_Section_GeneralSdt() ;
         }
      }

   }

}
