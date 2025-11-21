using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using System.Data;
using GeneXus.Data;
using GeneXus.Data.ADO;
using GeneXus.Data.NTier;
using GeneXus.Data.NTier.ADO;
using GeneXus.Http;
using GeneXus.Procedure;
using GeneXus.XML;
using GeneXus.Search;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Xml.Serialization;
using System.Runtime.Serialization;
namespace GeneXus.Programs {
   public class sdsvc_workwithdetallefactura_detallefactura_section_general : GXProcedure
   {
      public sdsvc_workwithdetallefactura_detallefactura_section_general( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public sdsvc_workwithdetallefactura_detallefactura_section_general( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( )
      {
         ExecuteImpl();
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         cleanup();
      }

      protected void S111( )
      {
         /* AfterAttProductoCodigo Routine */
         returnInSub = false;
         /* Using cursor SDSVC_WORK2 */
         pr_default.execute(0, new Object[] {AV1Pmpt_productocodigo});
         while ( (pr_default.getStatus(0) != 101) )
         {
            A1ProductoCodigo = SDSVC_WORK2_A1ProductoCodigo[0];
            A2productoNombre = SDSVC_WORK2_A2productoNombre[0];
            AV2Pmpt_productonombre = A2productoNombre;
            /* Exiting from a For First loop. */
            if (true) break;
         }
         pr_default.close(0);
      }

      public GxUnknownObjectCollection AfterAttProductoCodigo( long A1ProductoCodigo )
      {
         initialize();
         AV1Pmpt_productocodigo = A1ProductoCodigo;
         /* Execute user subroutine: AfterAttProductoCodigo */
         S111 ();
         GxUnknownObjectCollection gxjsonarray = new GxUnknownObjectCollection();
         gxjsonarray.Add(StringUtil.RTrim( AV2Pmpt_productonombre));
         /* End function AfterAttProductoCodigo */
         return gxjsonarray ;
      }

      public override void cleanup( )
      {
         CloseCursors();
      }

      public override void initialize( )
      {
         SDSVC_WORK2_A1ProductoCodigo = new long[1] ;
         SDSVC_WORK2_A2productoNombre = new string[] {""} ;
         A2productoNombre = "";
         AV2Pmpt_productonombre = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.sdsvc_workwithdetallefactura_detallefactura_section_general__default(),
            new Object[][] {
                new Object[] {
               SDSVC_WORK2_A1ProductoCodigo, SDSVC_WORK2_A2productoNombre
               }
            }
         );
         /* GeneXus formulas. */
      }

      protected long AV1Pmpt_productocodigo ;
      protected long A1ProductoCodigo ;
      protected string A2productoNombre ;
      protected string AV2Pmpt_productonombre ;
      protected bool returnInSub ;
      protected IGxDataStore dsDefault ;
      protected IDataStoreProvider pr_default ;
      protected long[] SDSVC_WORK2_A1ProductoCodigo ;
      protected string[] SDSVC_WORK2_A2productoNombre ;
   }

   public class sdsvc_workwithdetallefactura_detallefactura_section_general__default : DataStoreHelperBase, IDataStoreHelper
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
          Object[] prmSDSVC_WORK2;
          prmSDSVC_WORK2 = new Object[] {
          new ParDef("@AV1Pmpt_productocodigo",GXType.Decimal,10,0)
          };
          def= new CursorDef[] {
              new CursorDef("SDSVC_WORK2", "SELECT [ProductoCodigo], [productoNombre] FROM [Producto] WHERE [ProductoCodigo] = @AV1Pmpt_productocodigo ORDER BY [ProductoCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmSDSVC_WORK2,1, GxCacheFrequency.OFF ,false,true )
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
                ((long[]) buf[0])[0] = rslt.getLong(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 50);
                return;
       }
    }

 }

}
