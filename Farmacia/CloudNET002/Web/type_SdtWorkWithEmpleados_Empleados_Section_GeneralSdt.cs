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
   [XmlRoot(ElementName = "WorkWithEmpleados_Empleados_Section_GeneralSdt" )]
   [XmlType(TypeName =  "WorkWithEmpleados_Empleados_Section_GeneralSdt" , Namespace = "http://tempuri.org/" )]
   [Serializable]
   public class SdtWorkWithEmpleados_Empleados_Section_GeneralSdt : GxUserType
   {
      public SdtWorkWithEmpleados_Empleados_Section_GeneralSdt( )
      {
         /* Constructor for serialization */
         gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadosnombres = "";
         gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadosapellidos = "";
         gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Cargoscargo = "";
      }

      public SdtWorkWithEmpleados_Empleados_Section_GeneralSdt( IGxContext context )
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
         AddObjectProperty("EmpleadosCodigo", gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadoscodigo, false, false);
         AddObjectProperty("EmpleadosNombres", gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadosnombres, false, false);
         AddObjectProperty("EmpleadosApellidos", gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadosapellidos, false, false);
         AddObjectProperty("CargosCodigo", gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Cargoscodigo, false, false);
         AddObjectProperty("CargosCargo", gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Cargoscargo, false, false);
         return  ;
      }

      [  SoapElement( ElementName = "EmpleadosCodigo" )]
      [  XmlElement( ElementName = "EmpleadosCodigo"   )]
      public int gxTpr_Empleadoscodigo
      {
         get {
            return gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadoscodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadoscodigo = value;
            SetDirty("Empleadoscodigo");
         }

      }

      [  SoapElement( ElementName = "EmpleadosNombres" )]
      [  XmlElement( ElementName = "EmpleadosNombres"   )]
      public string gxTpr_Empleadosnombres
      {
         get {
            return gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadosnombres ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadosnombres = value;
            SetDirty("Empleadosnombres");
         }

      }

      [  SoapElement( ElementName = "EmpleadosApellidos" )]
      [  XmlElement( ElementName = "EmpleadosApellidos"   )]
      public string gxTpr_Empleadosapellidos
      {
         get {
            return gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadosapellidos ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadosapellidos = value;
            SetDirty("Empleadosapellidos");
         }

      }

      [  SoapElement( ElementName = "CargosCodigo" )]
      [  XmlElement( ElementName = "CargosCodigo"   )]
      public int gxTpr_Cargoscodigo
      {
         get {
            return gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Cargoscodigo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Cargoscodigo = value;
            SetDirty("Cargoscodigo");
         }

      }

      [  SoapElement( ElementName = "CargosCargo" )]
      [  XmlElement( ElementName = "CargosCargo"   )]
      public string gxTpr_Cargoscargo
      {
         get {
            return gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Cargoscargo ;
         }

         set {
            sdtIsNull = 0;
            gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Cargoscargo = value;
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
         gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadosnombres = "";
         gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadosapellidos = "";
         gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Cargoscargo = "";
         sdtIsNull = 1;
         return  ;
      }

      public short isNull( )
      {
         return sdtIsNull ;
      }

      protected short sdtIsNull ;
      protected int gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadoscodigo ;
      protected int gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Cargoscodigo ;
      protected string gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadosnombres ;
      protected string gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Empleadosapellidos ;
      protected string gxTv_SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_Cargoscargo ;
   }

   [DataContract(Name = @"WorkWithEmpleados_Empleados_Section_GeneralSdt", Namespace = "http://tempuri.org/")]
   public class SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_RESTInterface : GxGenericCollectionItem<SdtWorkWithEmpleados_Empleados_Section_GeneralSdt>
   {
      public SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_RESTInterface( ) : base()
      {
      }

      public SdtWorkWithEmpleados_Empleados_Section_GeneralSdt_RESTInterface( SdtWorkWithEmpleados_Empleados_Section_GeneralSdt psdt ) : base(psdt)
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

      [DataMember( Name = "EmpleadosApellidos" , Order = 2 )]
      public string gxTpr_Empleadosapellidos
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Empleadosapellidos) ;
         }

         set {
            sdt.gxTpr_Empleadosapellidos = value;
         }

      }

      [DataMember( Name = "CargosCodigo" , Order = 3 )]
      public string gxTpr_Cargoscodigo
      {
         get {
            return StringUtil.LTrim( StringUtil.Str( (decimal)(sdt.gxTpr_Cargoscodigo), 8, 0)) ;
         }

         set {
            sdt.gxTpr_Cargoscodigo = (int)(Math.Round(NumberUtil.Val( value, "."), 18, MidpointRounding.ToEven));
         }

      }

      [DataMember( Name = "CargosCargo" , Order = 4 )]
      public string gxTpr_Cargoscargo
      {
         get {
            return StringUtil.RTrim( sdt.gxTpr_Cargoscargo) ;
         }

         set {
            sdt.gxTpr_Cargoscargo = value;
         }

      }

      public SdtWorkWithEmpleados_Empleados_Section_GeneralSdt sdt
      {
         get {
            return (SdtWorkWithEmpleados_Empleados_Section_GeneralSdt)Sdt ;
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
            sdt = new SdtWorkWithEmpleados_Empleados_Section_GeneralSdt() ;
         }
      }

   }

}
