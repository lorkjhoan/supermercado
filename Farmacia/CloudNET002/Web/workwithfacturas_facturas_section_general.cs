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
   public class workwithfacturas_facturas_section_general : GXDataGridProcedure
   {
      public workwithfacturas_facturas_section_general( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithfacturas_facturas_section_general( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( int aP0_FacturasCodigo ,
                           int aP1_gxid ,
                           out SdtWorkWithFacturas_Facturas_Section_GeneralSdt aP2_GXM1WorkWithFacturas_Facturas_Section_GeneralSdt )
      {
         this.A29FacturasCodigo = aP0_FacturasCodigo;
         this.AV6gxid = aP1_gxid;
         this.AV7GXM1WorkWithFacturas_Facturas_Section_GeneralSdt = new SdtWorkWithFacturas_Facturas_Section_GeneralSdt(context) ;
         initialize();
         ExecuteImpl();
         aP2_GXM1WorkWithFacturas_Facturas_Section_GeneralSdt=this.AV7GXM1WorkWithFacturas_Facturas_Section_GeneralSdt;
      }

      public SdtWorkWithFacturas_Facturas_Section_GeneralSdt executeUdp( int aP0_FacturasCodigo ,
                                                                         int aP1_gxid )
      {
         execute(aP0_FacturasCodigo, aP1_gxid, out aP2_GXM1WorkWithFacturas_Facturas_Section_GeneralSdt);
         return AV7GXM1WorkWithFacturas_Facturas_Section_GeneralSdt ;
      }

      public void executeSubmit( int aP0_FacturasCodigo ,
                                 int aP1_gxid ,
                                 out SdtWorkWithFacturas_Facturas_Section_GeneralSdt aP2_GXM1WorkWithFacturas_Facturas_Section_GeneralSdt )
      {
         this.A29FacturasCodigo = aP0_FacturasCodigo;
         this.AV6gxid = aP1_gxid;
         this.AV7GXM1WorkWithFacturas_Facturas_Section_GeneralSdt = new SdtWorkWithFacturas_Facturas_Section_GeneralSdt(context) ;
         SubmitImpl();
         aP2_GXM1WorkWithFacturas_Facturas_Section_GeneralSdt=this.AV7GXM1WorkWithFacturas_Facturas_Section_GeneralSdt;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {A29FacturasCodigo});
         while ( (pr_default.getStatus(0) != 101) )
         {
            A30FacturasFecha = P00002_A30FacturasFecha[0];
            A31FacturasTotal = P00002_A31FacturasTotal[0];
            A18ClientesDocumento = P00002_A18ClientesDocumento[0];
            A19ClientesNombres = P00002_A19ClientesNombres[0];
            A13EmpleadosNombres = P00002_A13EmpleadosNombres[0];
            A12EmpleadosCodigo = P00002_A12EmpleadosCodigo[0];
            A19ClientesNombres = P00002_A19ClientesNombres[0];
            A13EmpleadosNombres = P00002_A13EmpleadosNombres[0];
            AV7GXM1WorkWithFacturas_Facturas_Section_GeneralSdt.gxTpr_Facturascodigo = A29FacturasCodigo;
            AV7GXM1WorkWithFacturas_Facturas_Section_GeneralSdt.gxTpr_Facturasfecha = A30FacturasFecha;
            AV7GXM1WorkWithFacturas_Facturas_Section_GeneralSdt.gxTpr_Facturastotal = A31FacturasTotal;
            AV7GXM1WorkWithFacturas_Facturas_Section_GeneralSdt.gxTpr_Clientesdocumento = A18ClientesDocumento;
            AV7GXM1WorkWithFacturas_Facturas_Section_GeneralSdt.gxTpr_Clientesnombres = A19ClientesNombres;
            AV7GXM1WorkWithFacturas_Facturas_Section_GeneralSdt.gxTpr_Empleadosnombres = A13EmpleadosNombres;
            AV7GXM1WorkWithFacturas_Facturas_Section_GeneralSdt.gxTpr_Empleadoscodigo = A12EmpleadosCodigo;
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
         AV7GXM1WorkWithFacturas_Facturas_Section_GeneralSdt = new SdtWorkWithFacturas_Facturas_Section_GeneralSdt(context);
         P00002_A29FacturasCodigo = new int[1] ;
         P00002_A30FacturasFecha = new DateTime[] {DateTime.MinValue} ;
         P00002_A31FacturasTotal = new decimal[1] ;
         P00002_A18ClientesDocumento = new int[1] ;
         P00002_A19ClientesNombres = new string[] {""} ;
         P00002_A13EmpleadosNombres = new string[] {""} ;
         P00002_A12EmpleadosCodigo = new int[1] ;
         A30FacturasFecha = DateTime.MinValue;
         A19ClientesNombres = "";
         A13EmpleadosNombres = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithfacturas_facturas_section_general__default(),
            new Object[][] {
                new Object[] {
               P00002_A29FacturasCodigo, P00002_A30FacturasFecha, P00002_A31FacturasTotal, P00002_A18ClientesDocumento, P00002_A19ClientesNombres, P00002_A13EmpleadosNombres, P00002_A12EmpleadosCodigo
               }
            }
         );
         /* GeneXus formulas. */
      }

      private int A29FacturasCodigo ;
      private int AV6gxid ;
      private int A18ClientesDocumento ;
      private int A12EmpleadosCodigo ;
      private decimal A31FacturasTotal ;
      private string A19ClientesNombres ;
      private string A13EmpleadosNombres ;
      private DateTime A30FacturasFecha ;
      private IGxDataStore dsDefault ;
      private SdtWorkWithFacturas_Facturas_Section_GeneralSdt AV7GXM1WorkWithFacturas_Facturas_Section_GeneralSdt ;
      private IDataStoreProvider pr_default ;
      private int[] P00002_A29FacturasCodigo ;
      private DateTime[] P00002_A30FacturasFecha ;
      private decimal[] P00002_A31FacturasTotal ;
      private int[] P00002_A18ClientesDocumento ;
      private string[] P00002_A19ClientesNombres ;
      private string[] P00002_A13EmpleadosNombres ;
      private int[] P00002_A12EmpleadosCodigo ;
      private SdtWorkWithFacturas_Facturas_Section_GeneralSdt aP2_GXM1WorkWithFacturas_Facturas_Section_GeneralSdt ;
   }

   public class workwithfacturas_facturas_section_general__default : DataStoreHelperBase, IDataStoreHelper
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
          new ParDef("@FacturasCodigo",GXType.Int32,8,0)
          };
          def= new CursorDef[] {
              new CursorDef("P00002", "SELECT TOP 1 T1.[FacturasCodigo], T1.[FacturasFecha], T1.[FacturasTotal], T1.[ClientesDocumento], T2.[ClientesNombres], T3.[EmpleadosNombres], T1.[EmpleadosCodigo] FROM (([Facturas] T1 INNER JOIN [Clientes] T2 ON T2.[ClientesDocumento] = T1.[ClientesDocumento]) INNER JOIN [Empleados] T3 ON T3.[EmpleadosCodigo] = T1.[EmpleadosCodigo]) WHERE T1.[FacturasCodigo] = @FacturasCodigo ORDER BY T1.[FacturasCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00002,1, GxCacheFrequency.OFF ,false,true )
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
                ((DateTime[]) buf[1])[0] = rslt.getGXDate(2);
                ((decimal[]) buf[2])[0] = rslt.getDecimal(3);
                ((int[]) buf[3])[0] = rslt.getInt(4);
                ((string[]) buf[4])[0] = rslt.getString(5, 30);
                ((string[]) buf[5])[0] = rslt.getString(6, 30);
                ((int[]) buf[6])[0] = rslt.getInt(7);
                return;
       }
    }

 }

}
