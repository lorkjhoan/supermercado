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
   public class workwithproveedores_proveedores_section_general : GXDataGridProcedure
   {
      public workwithproveedores_proveedores_section_general( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithproveedores_proveedores_section_general( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( int aP0_ProveedoresCodigo ,
                           int aP1_gxid ,
                           out SdtWorkWithProveedores_Proveedores_Section_GeneralSdt aP2_GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt )
      {
         this.A23ProveedoresCodigo = aP0_ProveedoresCodigo;
         this.AV6gxid = aP1_gxid;
         this.AV7GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt = new SdtWorkWithProveedores_Proveedores_Section_GeneralSdt(context) ;
         initialize();
         ExecuteImpl();
         aP2_GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt=this.AV7GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt;
      }

      public SdtWorkWithProveedores_Proveedores_Section_GeneralSdt executeUdp( int aP0_ProveedoresCodigo ,
                                                                               int aP1_gxid )
      {
         execute(aP0_ProveedoresCodigo, aP1_gxid, out aP2_GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt);
         return AV7GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt ;
      }

      public void executeSubmit( int aP0_ProveedoresCodigo ,
                                 int aP1_gxid ,
                                 out SdtWorkWithProveedores_Proveedores_Section_GeneralSdt aP2_GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt )
      {
         this.A23ProveedoresCodigo = aP0_ProveedoresCodigo;
         this.AV6gxid = aP1_gxid;
         this.AV7GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt = new SdtWorkWithProveedores_Proveedores_Section_GeneralSdt(context) ;
         SubmitImpl();
         aP2_GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt=this.AV7GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {A23ProveedoresCodigo});
         while ( (pr_default.getStatus(0) != 101) )
         {
            A24ProveedoresNombre = P00002_A24ProveedoresNombre[0];
            A25ProveedoresTelefono = P00002_A25ProveedoresTelefono[0];
            A26ProveedoresCorreo = P00002_A26ProveedoresCorreo[0];
            A27ProveedoresDireccion = P00002_A27ProveedoresDireccion[0];
            AV7GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt.gxTpr_Proveedorescodigo = A23ProveedoresCodigo;
            AV7GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt.gxTpr_Proveedoresnombre = A24ProveedoresNombre;
            AV7GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt.gxTpr_Proveedorestelefono = A25ProveedoresTelefono;
            AV7GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt.gxTpr_Proveedorescorreo = A26ProveedoresCorreo;
            AV7GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt.gxTpr_Proveedoresdireccion = A27ProveedoresDireccion;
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
         AV7GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt = new SdtWorkWithProveedores_Proveedores_Section_GeneralSdt(context);
         P00002_A23ProveedoresCodigo = new int[1] ;
         P00002_A24ProveedoresNombre = new string[] {""} ;
         P00002_A25ProveedoresTelefono = new string[] {""} ;
         P00002_A26ProveedoresCorreo = new string[] {""} ;
         P00002_A27ProveedoresDireccion = new string[] {""} ;
         A24ProveedoresNombre = "";
         A25ProveedoresTelefono = "";
         A26ProveedoresCorreo = "";
         A27ProveedoresDireccion = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithproveedores_proveedores_section_general__default(),
            new Object[][] {
                new Object[] {
               P00002_A23ProveedoresCodigo, P00002_A24ProveedoresNombre, P00002_A25ProveedoresTelefono, P00002_A26ProveedoresCorreo, P00002_A27ProveedoresDireccion
               }
            }
         );
         /* GeneXus formulas. */
      }

      private int A23ProveedoresCodigo ;
      private int AV6gxid ;
      private string A24ProveedoresNombre ;
      private string A25ProveedoresTelefono ;
      private string A26ProveedoresCorreo ;
      private string A27ProveedoresDireccion ;
      private IGxDataStore dsDefault ;
      private SdtWorkWithProveedores_Proveedores_Section_GeneralSdt AV7GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt ;
      private IDataStoreProvider pr_default ;
      private int[] P00002_A23ProveedoresCodigo ;
      private string[] P00002_A24ProveedoresNombre ;
      private string[] P00002_A25ProveedoresTelefono ;
      private string[] P00002_A26ProveedoresCorreo ;
      private string[] P00002_A27ProveedoresDireccion ;
      private SdtWorkWithProveedores_Proveedores_Section_GeneralSdt aP2_GXM1WorkWithProveedores_Proveedores_Section_GeneralSdt ;
   }

   public class workwithproveedores_proveedores_section_general__default : DataStoreHelperBase, IDataStoreHelper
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
          new ParDef("@ProveedoresCodigo",GXType.Int32,8,0)
          };
          def= new CursorDef[] {
              new CursorDef("P00002", "SELECT TOP 1 [ProveedoresCodigo], [ProveedoresNombre], [ProveedoresTelefono], [ProveedoresCorreo], [ProveedoresDireccion] FROM [Proveedores] WHERE [ProveedoresCodigo] = @ProveedoresCodigo ORDER BY [ProveedoresCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00002,1, GxCacheFrequency.OFF ,false,true )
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
