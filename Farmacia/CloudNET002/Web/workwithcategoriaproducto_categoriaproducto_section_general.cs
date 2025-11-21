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
   public class workwithcategoriaproducto_categoriaproducto_section_general : GXDataGridProcedure
   {
      public workwithcategoriaproducto_categoriaproducto_section_general( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithcategoriaproducto_categoriaproducto_section_general( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( short aP0_CategoriaProductoCodigo ,
                           int aP1_gxid ,
                           out SdtWorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt aP2_GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt )
      {
         this.A5CategoriaProductoCodigo = aP0_CategoriaProductoCodigo;
         this.AV6gxid = aP1_gxid;
         this.AV7GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt = new SdtWorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt(context) ;
         initialize();
         ExecuteImpl();
         aP2_GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt=this.AV7GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt;
      }

      public SdtWorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt executeUdp( short aP0_CategoriaProductoCodigo ,
                                                                                           int aP1_gxid )
      {
         execute(aP0_CategoriaProductoCodigo, aP1_gxid, out aP2_GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt);
         return AV7GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt ;
      }

      public void executeSubmit( short aP0_CategoriaProductoCodigo ,
                                 int aP1_gxid ,
                                 out SdtWorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt aP2_GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt )
      {
         this.A5CategoriaProductoCodigo = aP0_CategoriaProductoCodigo;
         this.AV6gxid = aP1_gxid;
         this.AV7GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt = new SdtWorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt(context) ;
         SubmitImpl();
         aP2_GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt=this.AV7GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {A5CategoriaProductoCodigo});
         while ( (pr_default.getStatus(0) != 101) )
         {
            A6CategoriaProductoNombre = P00002_A6CategoriaProductoNombre[0];
            AV7GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt.gxTpr_Categoriaproductocodigo = A5CategoriaProductoCodigo;
            AV7GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt.gxTpr_Categoriaproductonombre = A6CategoriaProductoNombre;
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
         AV7GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt = new SdtWorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt(context);
         P00002_A5CategoriaProductoCodigo = new short[1] ;
         P00002_A6CategoriaProductoNombre = new string[] {""} ;
         A6CategoriaProductoNombre = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithcategoriaproducto_categoriaproducto_section_general__default(),
            new Object[][] {
                new Object[] {
               P00002_A5CategoriaProductoCodigo, P00002_A6CategoriaProductoNombre
               }
            }
         );
         /* GeneXus formulas. */
      }

      private short A5CategoriaProductoCodigo ;
      private int AV6gxid ;
      private string A6CategoriaProductoNombre ;
      private IGxDataStore dsDefault ;
      private SdtWorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt AV7GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt ;
      private IDataStoreProvider pr_default ;
      private short[] P00002_A5CategoriaProductoCodigo ;
      private string[] P00002_A6CategoriaProductoNombre ;
      private SdtWorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt aP2_GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_GeneralSdt ;
   }

   public class workwithcategoriaproducto_categoriaproducto_section_general__default : DataStoreHelperBase, IDataStoreHelper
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
          new ParDef("@CategoriaProductoCodigo",GXType.Int16,4,0)
          };
          def= new CursorDef[] {
              new CursorDef("P00002", "SELECT TOP 1 [CategoriaProductoCodigo], [CategoriaProductoNombre] FROM [CategoriaProducto] WHERE [CategoriaProductoCodigo] = @CategoriaProductoCodigo ORDER BY [CategoriaProductoCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00002,1, GxCacheFrequency.OFF ,false,true )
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
                ((short[]) buf[0])[0] = rslt.getShort(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 50);
                return;
       }
    }

 }

}
