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
   public class workwithclientes_clientes_section_general : GXDataGridProcedure
   {
      public workwithclientes_clientes_section_general( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithclientes_clientes_section_general( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( int aP0_ClientesDocumento ,
                           int aP1_gxid ,
                           out SdtWorkWithClientes_Clientes_Section_GeneralSdt aP2_GXM1WorkWithClientes_Clientes_Section_GeneralSdt )
      {
         this.A18ClientesDocumento = aP0_ClientesDocumento;
         this.AV6gxid = aP1_gxid;
         this.AV7GXM1WorkWithClientes_Clientes_Section_GeneralSdt = new SdtWorkWithClientes_Clientes_Section_GeneralSdt(context) ;
         initialize();
         ExecuteImpl();
         aP2_GXM1WorkWithClientes_Clientes_Section_GeneralSdt=this.AV7GXM1WorkWithClientes_Clientes_Section_GeneralSdt;
      }

      public SdtWorkWithClientes_Clientes_Section_GeneralSdt executeUdp( int aP0_ClientesDocumento ,
                                                                         int aP1_gxid )
      {
         execute(aP0_ClientesDocumento, aP1_gxid, out aP2_GXM1WorkWithClientes_Clientes_Section_GeneralSdt);
         return AV7GXM1WorkWithClientes_Clientes_Section_GeneralSdt ;
      }

      public void executeSubmit( int aP0_ClientesDocumento ,
                                 int aP1_gxid ,
                                 out SdtWorkWithClientes_Clientes_Section_GeneralSdt aP2_GXM1WorkWithClientes_Clientes_Section_GeneralSdt )
      {
         this.A18ClientesDocumento = aP0_ClientesDocumento;
         this.AV6gxid = aP1_gxid;
         this.AV7GXM1WorkWithClientes_Clientes_Section_GeneralSdt = new SdtWorkWithClientes_Clientes_Section_GeneralSdt(context) ;
         SubmitImpl();
         aP2_GXM1WorkWithClientes_Clientes_Section_GeneralSdt=this.AV7GXM1WorkWithClientes_Clientes_Section_GeneralSdt;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {A18ClientesDocumento});
         while ( (pr_default.getStatus(0) != 101) )
         {
            A19ClientesNombres = P00002_A19ClientesNombres[0];
            A20ClientesApellidos = P00002_A20ClientesApellidos[0];
            A21ClientesCorreo = P00002_A21ClientesCorreo[0];
            A22ClientesTelefono = P00002_A22ClientesTelefono[0];
            AV7GXM1WorkWithClientes_Clientes_Section_GeneralSdt.gxTpr_Clientesdocumento = A18ClientesDocumento;
            AV7GXM1WorkWithClientes_Clientes_Section_GeneralSdt.gxTpr_Clientesnombres = A19ClientesNombres;
            AV7GXM1WorkWithClientes_Clientes_Section_GeneralSdt.gxTpr_Clientesapellidos = A20ClientesApellidos;
            AV7GXM1WorkWithClientes_Clientes_Section_GeneralSdt.gxTpr_Clientescorreo = A21ClientesCorreo;
            AV7GXM1WorkWithClientes_Clientes_Section_GeneralSdt.gxTpr_Clientestelefono = A22ClientesTelefono;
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
         AV7GXM1WorkWithClientes_Clientes_Section_GeneralSdt = new SdtWorkWithClientes_Clientes_Section_GeneralSdt(context);
         P00002_A18ClientesDocumento = new int[1] ;
         P00002_A19ClientesNombres = new string[] {""} ;
         P00002_A20ClientesApellidos = new string[] {""} ;
         P00002_A21ClientesCorreo = new string[] {""} ;
         P00002_A22ClientesTelefono = new string[] {""} ;
         A19ClientesNombres = "";
         A20ClientesApellidos = "";
         A21ClientesCorreo = "";
         A22ClientesTelefono = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithclientes_clientes_section_general__default(),
            new Object[][] {
                new Object[] {
               P00002_A18ClientesDocumento, P00002_A19ClientesNombres, P00002_A20ClientesApellidos, P00002_A21ClientesCorreo, P00002_A22ClientesTelefono
               }
            }
         );
         /* GeneXus formulas. */
      }

      private int A18ClientesDocumento ;
      private int AV6gxid ;
      private string A19ClientesNombres ;
      private string A20ClientesApellidos ;
      private string A21ClientesCorreo ;
      private string A22ClientesTelefono ;
      private IGxDataStore dsDefault ;
      private SdtWorkWithClientes_Clientes_Section_GeneralSdt AV7GXM1WorkWithClientes_Clientes_Section_GeneralSdt ;
      private IDataStoreProvider pr_default ;
      private int[] P00002_A18ClientesDocumento ;
      private string[] P00002_A19ClientesNombres ;
      private string[] P00002_A20ClientesApellidos ;
      private string[] P00002_A21ClientesCorreo ;
      private string[] P00002_A22ClientesTelefono ;
      private SdtWorkWithClientes_Clientes_Section_GeneralSdt aP2_GXM1WorkWithClientes_Clientes_Section_GeneralSdt ;
   }

   public class workwithclientes_clientes_section_general__default : DataStoreHelperBase, IDataStoreHelper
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
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          def= new CursorDef[] {
              new CursorDef("P00002", "SELECT TOP 1 [ClientesDocumento], [ClientesNombres], [ClientesApellidos], [ClientesCorreo], [ClientesTelefono] FROM [Clientes] WHERE [ClientesDocumento] = @ClientesDocumento ORDER BY [ClientesDocumento] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00002,1, GxCacheFrequency.OFF ,false,true )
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
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((string[]) buf[4])[0] = rslt.getString(5, 30);
                return;
       }
    }

 }

}
