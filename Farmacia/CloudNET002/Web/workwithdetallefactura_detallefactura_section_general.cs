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
   public class workwithdetallefactura_detallefactura_section_general : GXDataGridProcedure
   {
      public workwithdetallefactura_detallefactura_section_general( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithdetallefactura_detallefactura_section_general( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( int aP0_DetalleFacturaCodigo ,
                           int aP1_gxid ,
                           out SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt aP2_GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt )
      {
         this.A32DetalleFacturaCodigo = aP0_DetalleFacturaCodigo;
         this.AV6gxid = aP1_gxid;
         this.AV7GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt = new SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt(context) ;
         initialize();
         ExecuteImpl();
         aP2_GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt=this.AV7GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt;
      }

      public SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt executeUdp( int aP0_DetalleFacturaCodigo ,
                                                                                     int aP1_gxid )
      {
         execute(aP0_DetalleFacturaCodigo, aP1_gxid, out aP2_GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt);
         return AV7GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt ;
      }

      public void executeSubmit( int aP0_DetalleFacturaCodigo ,
                                 int aP1_gxid ,
                                 out SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt aP2_GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt )
      {
         this.A32DetalleFacturaCodigo = aP0_DetalleFacturaCodigo;
         this.AV6gxid = aP1_gxid;
         this.AV7GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt = new SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt(context) ;
         SubmitImpl();
         aP2_GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt=this.AV7GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {A32DetalleFacturaCodigo});
         while ( (pr_default.getStatus(0) != 101) )
         {
            A29FacturasCodigo = P00002_A29FacturasCodigo[0];
            A1ProductoCodigo = P00002_A1ProductoCodigo[0];
            A2productoNombre = P00002_A2productoNombre[0];
            A35DetalleFacturaCantidad = P00002_A35DetalleFacturaCantidad[0];
            A4ProductoCantidad = P00002_A4ProductoCantidad[0];
            A2productoNombre = P00002_A2productoNombre[0];
            A4ProductoCantidad = P00002_A4ProductoCantidad[0];
            A37ProductoCantidadDisponible = A4ProductoCantidad;
            AV7GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt.gxTpr_Detallefacturacodigo = A32DetalleFacturaCodigo;
            AV7GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt.gxTpr_Facturascodigo = A29FacturasCodigo;
            AV7GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt.gxTpr_Productocodigo = A1ProductoCodigo;
            AV7GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt.gxTpr_Productonombre = A2productoNombre;
            AV7GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt.gxTpr_Detallefacturacantidad = A35DetalleFacturaCantidad;
            AV7GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt.gxTpr_Productocantidaddisponible = A37ProductoCantidadDisponible;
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
         AV7GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt = new SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt(context);
         P00002_A32DetalleFacturaCodigo = new int[1] ;
         P00002_A29FacturasCodigo = new int[1] ;
         P00002_A1ProductoCodigo = new long[1] ;
         P00002_A2productoNombre = new string[] {""} ;
         P00002_A35DetalleFacturaCantidad = new short[1] ;
         P00002_A4ProductoCantidad = new short[1] ;
         A2productoNombre = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithdetallefactura_detallefactura_section_general__default(),
            new Object[][] {
                new Object[] {
               P00002_A32DetalleFacturaCodigo, P00002_A29FacturasCodigo, P00002_A1ProductoCodigo, P00002_A2productoNombre, P00002_A35DetalleFacturaCantidad, P00002_A4ProductoCantidad
               }
            }
         );
         /* GeneXus formulas. */
      }

      private short A35DetalleFacturaCantidad ;
      private short A4ProductoCantidad ;
      private short A37ProductoCantidadDisponible ;
      private int A32DetalleFacturaCodigo ;
      private int AV6gxid ;
      private int A29FacturasCodigo ;
      private long A1ProductoCodigo ;
      private string A2productoNombre ;
      private IGxDataStore dsDefault ;
      private SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt AV7GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt ;
      private IDataStoreProvider pr_default ;
      private int[] P00002_A32DetalleFacturaCodigo ;
      private int[] P00002_A29FacturasCodigo ;
      private long[] P00002_A1ProductoCodigo ;
      private string[] P00002_A2productoNombre ;
      private short[] P00002_A35DetalleFacturaCantidad ;
      private short[] P00002_A4ProductoCantidad ;
      private SdtWorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt aP2_GXM1WorkWithDetalleFactura_DetalleFactura_Section_GeneralSdt ;
   }

   public class workwithdetallefactura_detallefactura_section_general__default : DataStoreHelperBase, IDataStoreHelper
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
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          def= new CursorDef[] {
              new CursorDef("P00002", "SELECT TOP 1 T1.[DetalleFacturaCodigo], T1.[FacturasCodigo], T1.[ProductoCodigo], T2.[productoNombre], T1.[DetalleFacturaCantidad], T2.[ProductoCantidad] FROM ([DetalleFactura] T1 INNER JOIN [Producto] T2 ON T2.[ProductoCodigo] = T1.[ProductoCodigo]) WHERE T1.[DetalleFacturaCodigo] = @DetalleFacturaCodigo ORDER BY T1.[DetalleFacturaCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00002,1, GxCacheFrequency.OFF ,false,true )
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
                ((int[]) buf[1])[0] = rslt.getInt(2);
                ((long[]) buf[2])[0] = rslt.getLong(3);
                ((string[]) buf[3])[0] = rslt.getString(4, 50);
                ((short[]) buf[4])[0] = rslt.getShort(5);
                ((short[]) buf[5])[0] = rslt.getShort(6);
                return;
       }
    }

 }

}
