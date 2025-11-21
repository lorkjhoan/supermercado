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
   public class sdsvc_workwithdetallefactura_detallefactura_list : GXProcedure
   {
      public sdsvc_workwithdetallefactura_detallefactura_list( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public sdsvc_workwithdetallefactura_detallefactura_list( IGxContext context )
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
         /* AfterFilterFacturasCodigo Routine */
         returnInSub = false;
         /* Using cursor SDSVC_WORK2 */
         pr_default.execute(0, new Object[] {AV1Pmpt_facturascodigo});
         while ( (pr_default.getStatus(0) != 101) )
         {
            A29FacturasCodigo = SDSVC_WORK2_A29FacturasCodigo[0];
            A30FacturasFecha = SDSVC_WORK2_A30FacturasFecha[0];
            AV2Pmpt_facturasfecha = A30FacturasFecha;
            /* Exiting from a For First loop. */
            if (true) break;
         }
         pr_default.close(0);
      }

      protected void S121( )
      {
         /* AfterFilterProductoCodigo Routine */
         returnInSub = false;
         /* Using cursor SDSVC_WORK3 */
         pr_default.execute(1, new Object[] {AV3Pmpt_productocodigo});
         while ( (pr_default.getStatus(1) != 101) )
         {
            A1ProductoCodigo = SDSVC_WORK3_A1ProductoCodigo[0];
            A2productoNombre = SDSVC_WORK3_A2productoNombre[0];
            AV4Pmpt_productonombre = A2productoNombre;
            /* Exiting from a For First loop. */
            if (true) break;
         }
         pr_default.close(1);
      }

      public GxUnknownObjectCollection AfterFilterFacturasCodigo( int A29FacturasCodigo )
      {
         initialize();
         AV1Pmpt_facturascodigo = A29FacturasCodigo;
         /* Execute user subroutine: AfterFilterFacturasCodigo */
         S111 ();
         GxUnknownObjectCollection gxjsonarray = new GxUnknownObjectCollection();
         gxjsonarray.Add(DateTimeUtil.DToC2( AV2Pmpt_facturasfecha));
         /* End function AfterFilterFacturasCodigo */
         return gxjsonarray ;
      }

      public GxUnknownObjectCollection AfterFilterProductoCodigo( long A1ProductoCodigo )
      {
         initialize();
         AV3Pmpt_productocodigo = A1ProductoCodigo;
         /* Execute user subroutine: AfterFilterProductoCodigo */
         S121 ();
         GxUnknownObjectCollection gxjsonarray = new GxUnknownObjectCollection();
         gxjsonarray.Add(StringUtil.RTrim( AV4Pmpt_productonombre));
         /* End function AfterFilterProductoCodigo */
         return gxjsonarray ;
      }

      public override void cleanup( )
      {
         CloseCursors();
      }

      public override void initialize( )
      {
         SDSVC_WORK2_A29FacturasCodigo = new int[1] ;
         SDSVC_WORK2_A30FacturasFecha = new DateTime[] {DateTime.MinValue} ;
         A30FacturasFecha = DateTime.MinValue;
         AV2Pmpt_facturasfecha = DateTime.MinValue;
         SDSVC_WORK3_A1ProductoCodigo = new long[1] ;
         SDSVC_WORK3_A2productoNombre = new string[] {""} ;
         A2productoNombre = "";
         AV4Pmpt_productonombre = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.sdsvc_workwithdetallefactura_detallefactura_list__default(),
            new Object[][] {
                new Object[] {
               SDSVC_WORK2_A29FacturasCodigo, SDSVC_WORK2_A30FacturasFecha
               }
               , new Object[] {
               SDSVC_WORK3_A1ProductoCodigo, SDSVC_WORK3_A2productoNombre
               }
            }
         );
         /* GeneXus formulas. */
      }

      protected int AV1Pmpt_facturascodigo ;
      protected int A29FacturasCodigo ;
      protected long AV3Pmpt_productocodigo ;
      protected long A1ProductoCodigo ;
      protected string A2productoNombre ;
      protected string AV4Pmpt_productonombre ;
      protected DateTime A30FacturasFecha ;
      protected DateTime AV2Pmpt_facturasfecha ;
      protected bool returnInSub ;
      protected IGxDataStore dsDefault ;
      protected IDataStoreProvider pr_default ;
      protected int[] SDSVC_WORK2_A29FacturasCodigo ;
      protected DateTime[] SDSVC_WORK2_A30FacturasFecha ;
      protected long[] SDSVC_WORK3_A1ProductoCodigo ;
      protected string[] SDSVC_WORK3_A2productoNombre ;
   }

   public class sdsvc_workwithdetallefactura_detallefactura_list__default : DataStoreHelperBase, IDataStoreHelper
   {
      public ICursor[] getCursors( )
      {
         cursorDefinitions();
         return new Cursor[] {
          new ForEachCursor(def[0])
         ,new ForEachCursor(def[1])
       };
    }

    private static CursorDef[] def;
    private void cursorDefinitions( )
    {
       if ( def == null )
       {
          Object[] prmSDSVC_WORK2;
          prmSDSVC_WORK2 = new Object[] {
          new ParDef("@AV1Pmpt_facturascodigo",GXType.Int32,8,0)
          };
          Object[] prmSDSVC_WORK3;
          prmSDSVC_WORK3 = new Object[] {
          new ParDef("@AV3Pmpt_productocodigo",GXType.Decimal,10,0)
          };
          def= new CursorDef[] {
              new CursorDef("SDSVC_WORK2", "SELECT [FacturasCodigo], [FacturasFecha] FROM [Facturas] WHERE [FacturasCodigo] = @AV1Pmpt_facturascodigo ORDER BY [FacturasCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmSDSVC_WORK2,1, GxCacheFrequency.OFF ,false,true )
             ,new CursorDef("SDSVC_WORK3", "SELECT [ProductoCodigo], [productoNombre] FROM [Producto] WHERE [ProductoCodigo] = @AV3Pmpt_productocodigo ORDER BY [ProductoCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmSDSVC_WORK3,1, GxCacheFrequency.OFF ,false,true )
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
                return;
             case 1 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 50);
                return;
       }
    }

 }

}
