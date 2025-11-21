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
   public class workwithdetallefactura_detallefactura_list_grid1 : GXDataGridProcedure
   {
      public workwithdetallefactura_detallefactura_list_grid1( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithdetallefactura_detallefactura_list_grid1( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( int aP0_cFacturasCodigo ,
                           long aP1_cProductoCodigo ,
                           long aP2_start ,
                           long aP3_count ,
                           int aP4_gxid ,
                           out GXBaseCollection<SdtWorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt_Item> aP5_GXM2RootCol )
      {
         this.AV5cFacturasCodigo = aP0_cFacturasCodigo;
         this.AV6cProductoCodigo = aP1_cProductoCodigo;
         this.AV8start = aP2_start;
         this.AV9count = aP3_count;
         this.AV7gxid = aP4_gxid;
         this.AV10GXM2RootCol = new GXBaseCollection<SdtWorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt_Item>( context, "WorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt.Item", "") ;
         initialize();
         ExecuteImpl();
         aP5_GXM2RootCol=this.AV10GXM2RootCol;
      }

      public GXBaseCollection<SdtWorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt_Item> executeUdp( int aP0_cFacturasCodigo ,
                                                                                                       long aP1_cProductoCodigo ,
                                                                                                       long aP2_start ,
                                                                                                       long aP3_count ,
                                                                                                       int aP4_gxid )
      {
         execute(aP0_cFacturasCodigo, aP1_cProductoCodigo, aP2_start, aP3_count, aP4_gxid, out aP5_GXM2RootCol);
         return AV10GXM2RootCol ;
      }

      public void executeSubmit( int aP0_cFacturasCodigo ,
                                 long aP1_cProductoCodigo ,
                                 long aP2_start ,
                                 long aP3_count ,
                                 int aP4_gxid ,
                                 out GXBaseCollection<SdtWorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt_Item> aP5_GXM2RootCol )
      {
         this.AV5cFacturasCodigo = aP0_cFacturasCodigo;
         this.AV6cProductoCodigo = aP1_cProductoCodigo;
         this.AV8start = aP2_start;
         this.AV9count = aP3_count;
         this.AV7gxid = aP4_gxid;
         this.AV10GXM2RootCol = new GXBaseCollection<SdtWorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt_Item>( context, "WorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt.Item", "") ;
         SubmitImpl();
         aP5_GXM2RootCol=this.AV10GXM2RootCol;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXPagingFrom2 = (int)(GetPaginationStart( AV8start, AV9count));
         GXPagingTo2 = (int)(((AV9count==0) ? 0 : AV9count+1));
         pr_default.dynParam(0, new Object[]{ new Object[]{
                                              AV5cFacturasCodigo ,
                                              AV6cProductoCodigo ,
                                              A29FacturasCodigo ,
                                              A1ProductoCodigo } ,
                                              new int[]{
                                              TypeConstants.INT, TypeConstants.LONG, TypeConstants.INT, TypeConstants.LONG
                                              }
         });
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {AV5cFacturasCodigo, AV6cProductoCodigo, GXPagingFrom2, GXPagingTo2, GXPagingTo2});
         while ( ( (pr_default.getStatus(0) != 101) ) && ( ( GXPagingTo2 == 0 ) || ( GXPagingCount2 < GXPagingTo2 - 1 ) ) )
         {
            A1ProductoCodigo = P00002_A1ProductoCodigo[0];
            A29FacturasCodigo = P00002_A29FacturasCodigo[0];
            A32DetalleFacturaCodigo = P00002_A32DetalleFacturaCodigo[0];
            A35DetalleFacturaCantidad = P00002_A35DetalleFacturaCantidad[0];
            GXPagingCount2 = (int)(GXPagingCount2+1);
            AV11GXM1WorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt = new SdtWorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt_Item(context);
            AV10GXM2RootCol.Add(AV11GXM1WorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt, 0);
            AV11GXM1WorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt.gxTpr_Detallefacturacodigo = A32DetalleFacturaCodigo;
            AV11GXM1WorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt.gxTpr_Detallefacturacantidad = A35DetalleFacturaCantidad;
            pr_default.readNext(0);
         }
         SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
         pr_default.close(0);
         cleanup();
      }

      protected override long RecordCount( )
      {
         pr_default.dynParam(1, new Object[]{ new Object[]{
                                              AV5cFacturasCodigo ,
                                              AV6cProductoCodigo ,
                                              A29FacturasCodigo ,
                                              A1ProductoCodigo } ,
                                              new int[]{
                                              TypeConstants.INT, TypeConstants.LONG, TypeConstants.INT, TypeConstants.LONG
                                              }
         });
         /* Using cursor P00003 */
         pr_default.execute(1, new Object[] {AV5cFacturasCodigo, AV6cProductoCodigo});
         GRID1_nRecordCount = P00003_AGRID1_nRecordCount[0];
         pr_default.close(1);
         return GRID1_nRecordCount ;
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
         AV10GXM2RootCol = new GXBaseCollection<SdtWorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt_Item>( context, "WorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt.Item", "");
         P00002_A1ProductoCodigo = new long[1] ;
         P00002_A29FacturasCodigo = new int[1] ;
         P00002_A32DetalleFacturaCodigo = new int[1] ;
         P00002_A35DetalleFacturaCantidad = new short[1] ;
         AV11GXM1WorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt = new SdtWorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt_Item(context);
         P00003_AGRID1_nRecordCount = new long[1] ;
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithdetallefactura_detallefactura_list_grid1__default(),
            new Object[][] {
                new Object[] {
               P00002_A1ProductoCodigo, P00002_A29FacturasCodigo, P00002_A32DetalleFacturaCodigo, P00002_A35DetalleFacturaCantidad
               }
               , new Object[] {
               P00003_AGRID1_nRecordCount
               }
            }
         );
         /* GeneXus formulas. */
      }

      private short A35DetalleFacturaCantidad ;
      private int AV5cFacturasCodigo ;
      private int AV7gxid ;
      private int GXPagingFrom2 ;
      private int GXPagingTo2 ;
      private int A29FacturasCodigo ;
      private int GXPagingCount2 ;
      private int A32DetalleFacturaCodigo ;
      private long AV6cProductoCodigo ;
      private long AV8start ;
      private long AV9count ;
      private long A1ProductoCodigo ;
      private long GRID1_nRecordCount ;
      private IGxDataStore dsDefault ;
      private GXBaseCollection<SdtWorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt_Item> AV10GXM2RootCol ;
      private IDataStoreProvider pr_default ;
      private long[] P00002_A1ProductoCodigo ;
      private int[] P00002_A29FacturasCodigo ;
      private int[] P00002_A32DetalleFacturaCodigo ;
      private short[] P00002_A35DetalleFacturaCantidad ;
      private SdtWorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt_Item AV11GXM1WorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt ;
      private long[] P00003_AGRID1_nRecordCount ;
      private GXBaseCollection<SdtWorkWithDetalleFactura_DetalleFactura_List_Grid1Sdt_Item> aP5_GXM2RootCol ;
   }

   public class workwithdetallefactura_detallefactura_list_grid1__default : DataStoreHelperBase, IDataStoreHelper
   {
      protected Object[] conditional_P00002( IGxContext context ,
                                             int AV5cFacturasCodigo ,
                                             long AV6cProductoCodigo ,
                                             int A29FacturasCodigo ,
                                             long A1ProductoCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int1 = new short[5];
         Object[] GXv_Object2 = new Object[2];
         string sSelectString;
         string sFromString;
         string sOrderString;
         sSelectString = " [ProductoCodigo], [FacturasCodigo], [DetalleFacturaCodigo], [DetalleFacturaCantidad]";
         sFromString = " FROM [DetalleFactura]";
         sOrderString = "";
         if ( ! (0==AV5cFacturasCodigo) )
         {
            AddWhere(sWhereString, "([FacturasCodigo] = @AV5cFacturasCodigo)");
         }
         else
         {
            GXv_int1[0] = 1;
         }
         if ( ! (0==AV6cProductoCodigo) )
         {
            AddWhere(sWhereString, "([ProductoCodigo] = @AV6cProductoCodigo)");
         }
         else
         {
            GXv_int1[1] = 1;
         }
         sOrderString += " ORDER BY [DetalleFacturaCantidad]";
         scmdbuf = "SELECT " + sSelectString + sFromString + sWhereString + sOrderString + "" + " OFFSET " + "@GXPagingFrom2" + " ROWS FETCH NEXT CAST((SELECT CASE WHEN " + "@GXPagingTo2" + " > 0 THEN " + "@GXPagingTo2" + " ELSE 1e9 END) AS INTEGER) ROWS ONLY";
         GXv_Object2[0] = scmdbuf;
         GXv_Object2[1] = GXv_int1;
         return GXv_Object2 ;
      }

      protected Object[] conditional_P00003( IGxContext context ,
                                             int AV5cFacturasCodigo ,
                                             long AV6cProductoCodigo ,
                                             int A29FacturasCodigo ,
                                             long A1ProductoCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int3 = new short[2];
         Object[] GXv_Object4 = new Object[2];
         scmdbuf = "SELECT COUNT(*) FROM [DetalleFactura]";
         if ( ! (0==AV5cFacturasCodigo) )
         {
            AddWhere(sWhereString, "([FacturasCodigo] = @AV5cFacturasCodigo)");
         }
         else
         {
            GXv_int3[0] = 1;
         }
         if ( ! (0==AV6cProductoCodigo) )
         {
            AddWhere(sWhereString, "([ProductoCodigo] = @AV6cProductoCodigo)");
         }
         else
         {
            GXv_int3[1] = 1;
         }
         scmdbuf += sWhereString;
         GXv_Object4[0] = scmdbuf;
         GXv_Object4[1] = GXv_int3;
         return GXv_Object4 ;
      }

      public override Object [] getDynamicStatement( int cursor ,
                                                     IGxContext context ,
                                                     Object [] dynConstraints )
      {
         switch ( cursor )
         {
               case 0 :
                     return conditional_P00002(context, (int)dynConstraints[0] , (long)dynConstraints[1] , (int)dynConstraints[2] , (long)dynConstraints[3] );
               case 1 :
                     return conditional_P00003(context, (int)dynConstraints[0] , (long)dynConstraints[1] , (int)dynConstraints[2] , (long)dynConstraints[3] );
         }
         return base.getDynamicStatement(cursor, context, dynConstraints);
      }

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
          Object[] prmP00002;
          prmP00002 = new Object[] {
          new ParDef("@AV5cFacturasCodigo",GXType.Int32,8,0) ,
          new ParDef("@AV6cProductoCodigo",GXType.Decimal,10,0) ,
          new ParDef("@GXPagingFrom2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0)
          };
          Object[] prmP00003;
          prmP00003 = new Object[] {
          new ParDef("@AV5cFacturasCodigo",GXType.Int32,8,0) ,
          new ParDef("@AV6cProductoCodigo",GXType.Decimal,10,0)
          };
          def= new CursorDef[] {
              new CursorDef("P00002", "scmdbuf",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00002,100, GxCacheFrequency.OFF ,false,false )
             ,new CursorDef("P00003", "scmdbuf",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00003,1, GxCacheFrequency.OFF ,false,false )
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
                ((int[]) buf[1])[0] = rslt.getInt(2);
                ((int[]) buf[2])[0] = rslt.getInt(3);
                ((short[]) buf[3])[0] = rslt.getShort(4);
                return;
             case 1 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
       }
    }

 }

}
