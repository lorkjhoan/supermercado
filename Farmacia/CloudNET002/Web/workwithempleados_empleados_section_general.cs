using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using System.Data;
using GeneXus.Data;
using com.genexus;
using GeneXus.Data.ADO;
using GeneXus.Data.NTier;
using GeneXus.Data.NTier.ADO;
using GeneXus.WebControls;
using GeneXus.Http;
using GeneXus.Procedure;
using GeneXus.XML;
using GeneXus.Search;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Threading;
using System.Xml.Serialization;
using System.Runtime.Serialization;
namespace GeneXus.Programs {
   public class workwithempleados_empleados_section_general : GXDataGridProcedure
   {
      public workwithempleados_empleados_section_general( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithempleados_empleados_section_general( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( int aP0_EmpleadosCodigo ,
                           int aP1_gxid ,
                           out SdtWorkWithEmpleados_Empleados_Section_GeneralSdt aP2_GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt )
      {
         this.A12EmpleadosCodigo = aP0_EmpleadosCodigo;
         this.AV6gxid = aP1_gxid;
         this.AV7GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt = new SdtWorkWithEmpleados_Empleados_Section_GeneralSdt(context) ;
         initialize();
         ExecuteImpl();
         aP2_GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt=this.AV7GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt;
      }

      public SdtWorkWithEmpleados_Empleados_Section_GeneralSdt executeUdp( int aP0_EmpleadosCodigo ,
                                                                           int aP1_gxid )
      {
         execute(aP0_EmpleadosCodigo, aP1_gxid, out aP2_GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt);
         return AV7GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt ;
      }

      public void executeSubmit( int aP0_EmpleadosCodigo ,
                                 int aP1_gxid ,
                                 out SdtWorkWithEmpleados_Empleados_Section_GeneralSdt aP2_GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt )
      {
         this.A12EmpleadosCodigo = aP0_EmpleadosCodigo;
         this.AV6gxid = aP1_gxid;
         this.AV7GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt = new SdtWorkWithEmpleados_Empleados_Section_GeneralSdt(context) ;
         SubmitImpl();
         aP2_GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt=this.AV7GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {A12EmpleadosCodigo});
         while ( (pr_default.getStatus(0) != 101) )
         {
            A13EmpleadosNombres = P00002_A13EmpleadosNombres[0];
            A14EmpleadosApellidos = P00002_A14EmpleadosApellidos[0];
            A17CargosCodigo = P00002_A17CargosCodigo[0];
            A16CargosCargo = P00002_A16CargosCargo[0];
            A16CargosCargo = P00002_A16CargosCargo[0];
            AV7GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt.gxTpr_Empleadoscodigo = A12EmpleadosCodigo;
            AV7GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt.gxTpr_Empleadosnombres = A13EmpleadosNombres;
            AV7GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt.gxTpr_Empleadosapellidos = A14EmpleadosApellidos;
            AV7GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt.gxTpr_Cargoscodigo = A17CargosCodigo;
            AV7GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt.gxTpr_Cargoscargo = A16CargosCargo;
            /* Exit For each command. Update data (if necessary), close cursors & exit. */
            if (true) break;
            /* Exiting from a For First loop. */
            if (true) break;
         }
         SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
         pr_default.close(0);
         cleanup();
      }

      public override void cleanup( )
      {
         CloseCursors();
         if ( IsMain )
         {
            context.CloseConnections();
         }
         ExitApp();
      }

      public override void initialize( )
      {
         AV7GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt = new SdtWorkWithEmpleados_Empleados_Section_GeneralSdt(context);
         P00002_A12EmpleadosCodigo = new int[1] ;
         P00002_A13EmpleadosNombres = new string[] {""} ;
         P00002_A14EmpleadosApellidos = new string[] {""} ;
         P00002_A17CargosCodigo = new int[1] ;
         P00002_A16CargosCargo = new string[] {""} ;
         A13EmpleadosNombres = "";
         A14EmpleadosApellidos = "";
         A16CargosCargo = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithempleados_empleados_section_general__default(),
            new Object[][] {
                new Object[] {
               P00002_A12EmpleadosCodigo, P00002_A13EmpleadosNombres, P00002_A14EmpleadosApellidos, P00002_A17CargosCodigo, P00002_A16CargosCargo
               }
            }
         );
         /* GeneXus formulas. */
      }

      private int A12EmpleadosCodigo ;
      private int AV6gxid ;
      private int A17CargosCodigo ;
      private string A13EmpleadosNombres ;
      private string A14EmpleadosApellidos ;
      private string A16CargosCargo ;
      private IGxDataStore dsDefault ;
      private SdtWorkWithEmpleados_Empleados_Section_GeneralSdt AV7GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt ;
      private IDataStoreProvider pr_default ;
      private int[] P00002_A12EmpleadosCodigo ;
      private string[] P00002_A13EmpleadosNombres ;
      private string[] P00002_A14EmpleadosApellidos ;
      private int[] P00002_A17CargosCodigo ;
      private string[] P00002_A16CargosCargo ;
      private SdtWorkWithEmpleados_Empleados_Section_GeneralSdt aP2_GXM1WorkWithEmpleados_Empleados_Section_GeneralSdt ;
   }

   public class workwithempleados_empleados_section_general__default : DataStoreHelperBase, IDataStoreHelper
   {
      public ICursor[] getCursors( )
      {
         cursorDefinitions();
         return new Cursor[] {
          new ForEachCursor(def[0])
       };
    }

    private static CursorDef[] def;
    private void cursorDefinitions( )
    {
       if ( def == null )
       {
          Object[] prmP00002;
          prmP00002 = new Object[] {
          new ParDef("@EmpleadosCodigo",GXType.Int32,8,0)
          };
          def= new CursorDef[] {
              new CursorDef("P00002", "SELECT TOP 1 T1.[EmpleadosCodigo], T1.[EmpleadosNombres], T1.[EmpleadosApellidos], T1.[CargosCodigo], T2.[CargosCargo] FROM ([Empleados] T1 INNER JOIN [Cargos] T2 ON T2.[CargosCodigo] = T1.[CargosCodigo]) WHERE T1.[EmpleadosCodigo] = @EmpleadosCodigo ORDER BY T1.[EmpleadosCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00002,1, GxCacheFrequency.OFF ,false,true )
          };
       }
    }

    public void getResults( int cursor ,
                            IFieldGetter rslt ,
                            Object[] buf )
    {
       switch ( cursor )
       {
             case 0 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((int[]) buf[3])[0] = rslt.getInt(4);
                ((string[]) buf[4])[0] = rslt.getString(5, 30);
                return;
       }
    }

 }

}
