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
   public class gx0080sd_level_detail_grid1 : GXDataGridProcedure
   {
      public gx0080sd_level_detail_grid1( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public gx0080sd_level_detail_grid1( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( int aP0_pFacturasCodigo ,
                           int aP1_cFacturasCodigo ,
                           DateTime aP2_cFacturasFecha ,
                           decimal aP3_cFacturasTotal ,
                           int aP4_cClientesDocumento ,
                           int aP5_cEmpleadosCodigo ,
                           long aP6_start ,
                           long aP7_count ,
                           int aP8_gxid ,
                           out GXBaseCollection<SdtGx0080sd_Level_Detail_Grid1Sdt_Item> aP9_GXM2RootCol )
      {
         this.AV5pFacturasCodigo = aP0_pFacturasCodigo;
         this.AV11cFacturasCodigo = aP1_cFacturasCodigo;
         this.AV12cFacturasFecha = aP2_cFacturasFecha;
         this.AV13cFacturasTotal = aP3_cFacturasTotal;
         this.AV14cClientesDocumento = aP4_cClientesDocumento;
         this.AV15cEmpleadosCodigo = aP5_cEmpleadosCodigo;
         this.AV17start = aP6_start;
         this.AV18count = aP7_count;
         this.AV16gxid = aP8_gxid;
         this.AV19GXM2RootCol = new GXBaseCollection<SdtGx0080sd_Level_Detail_Grid1Sdt_Item>( context, "Gx0080sd_Level_Detail_Grid1Sdt.Item", "") ;
         initialize();
         ExecuteImpl();
         aP9_GXM2RootCol=this.AV19GXM2RootCol;
      }

      public GXBaseCollection<SdtGx0080sd_Level_Detail_Grid1Sdt_Item> executeUdp( int aP0_pFacturasCodigo ,
                                                                                  int aP1_cFacturasCodigo ,
                                                                                  DateTime aP2_cFacturasFecha ,
                                                                                  decimal aP3_cFacturasTotal ,
                                                                                  int aP4_cClientesDocumento ,
                                                                                  int aP5_cEmpleadosCodigo ,
                                                                                  long aP6_start ,
                                                                                  long aP7_count ,
                                                                                  int aP8_gxid )
      {
         execute(aP0_pFacturasCodigo, aP1_cFacturasCodigo, aP2_cFacturasFecha, aP3_cFacturasTotal, aP4_cClientesDocumento, aP5_cEmpleadosCodigo, aP6_start, aP7_count, aP8_gxid, out aP9_GXM2RootCol);
         return AV19GXM2RootCol ;
      }

      public void executeSubmit( int aP0_pFacturasCodigo ,
                                 int aP1_cFacturasCodigo ,
                                 DateTime aP2_cFacturasFecha ,
                                 decimal aP3_cFacturasTotal ,
                                 int aP4_cClientesDocumento ,
                                 int aP5_cEmpleadosCodigo ,
                                 long aP6_start ,
                                 long aP7_count ,
                                 int aP8_gxid ,
                                 out GXBaseCollection<SdtGx0080sd_Level_Detail_Grid1Sdt_Item> aP9_GXM2RootCol )
      {
         this.AV5pFacturasCodigo = aP0_pFacturasCodigo;
         this.AV11cFacturasCodigo = aP1_cFacturasCodigo;
         this.AV12cFacturasFecha = aP2_cFacturasFecha;
         this.AV13cFacturasTotal = aP3_cFacturasTotal;
         this.AV14cClientesDocumento = aP4_cClientesDocumento;
         this.AV15cEmpleadosCodigo = aP5_cEmpleadosCodigo;
         this.AV17start = aP6_start;
         this.AV18count = aP7_count;
         this.AV16gxid = aP8_gxid;
         this.AV19GXM2RootCol = new GXBaseCollection<SdtGx0080sd_Level_Detail_Grid1Sdt_Item>( context, "Gx0080sd_Level_Detail_Grid1Sdt.Item", "") ;
         SubmitImpl();
         aP9_GXM2RootCol=this.AV19GXM2RootCol;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXPagingFrom2 = (int)(GetPaginationStart( AV17start, AV18count));
         GXPagingTo2 = (int)(((AV18count==0) ? 0 : AV18count+1));
         pr_default.dynParam(0, new Object[]{ new Object[]{
                                              AV11cFacturasCodigo ,
                                              AV12cFacturasFecha ,
                                              AV13cFacturasTotal ,
                                              AV14cClientesDocumento ,
                                              AV15cEmpleadosCodigo ,
                                              A29FacturasCodigo ,
                                              A30FacturasFecha ,
                                              A31FacturasTotal ,
                                              A18ClientesDocumento ,
                                              A12EmpleadosCodigo } ,
                                              new int[]{
                                              TypeConstants.INT, TypeConstants.DATE, TypeConstants.DECIMAL, TypeConstants.INT, TypeConstants.INT, TypeConstants.INT, TypeConstants.DATE, TypeConstants.DECIMAL, TypeConstants.INT, TypeConstants.INT
                                              }
         });
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {AV11cFacturasCodigo, AV12cFacturasFecha, AV13cFacturasTotal, AV14cClientesDocumento, AV15cEmpleadosCodigo, GXPagingFrom2, GXPagingTo2, GXPagingTo2});
         while ( ( (pr_default.getStatus(0) != 101) ) && ( ( GXPagingTo2 == 0 ) || ( GXPagingCount2 < GXPagingTo2 - 1 ) ) )
         {
            A12EmpleadosCodigo = P00002_A12EmpleadosCodigo[0];
            A18ClientesDocumento = P00002_A18ClientesDocumento[0];
            A31FacturasTotal = P00002_A31FacturasTotal[0];
            A30FacturasFecha = P00002_A30FacturasFecha[0];
            A29FacturasCodigo = P00002_A29FacturasCodigo[0];
            GXPagingCount2 = (int)(GXPagingCount2+1);
            AV20GXM1Gx0080sd_Level_Detail_Grid1Sdt = new SdtGx0080sd_Level_Detail_Grid1Sdt_Item(context);
            AV19GXM2RootCol.Add(AV20GXM1Gx0080sd_Level_Detail_Grid1Sdt, 0);
            AV20GXM1Gx0080sd_Level_Detail_Grid1Sdt.gxTpr_Facturascodigo = A29FacturasCodigo;
            AV20GXM1Gx0080sd_Level_Detail_Grid1Sdt.gxTpr_Facturasfecha = A30FacturasFecha;
            AV20GXM1Gx0080sd_Level_Detail_Grid1Sdt.gxTpr_Facturastotal = A31FacturasTotal;
            AV20GXM1Gx0080sd_Level_Detail_Grid1Sdt.gxTpr_Clientesdocumento = A18ClientesDocumento;
            pr_default.readNext(0);
         }
         SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
         pr_default.close(0);
         cleanup();
      }

      protected override long RecordCount( )
      {
         pr_default.dynParam(1, new Object[]{ new Object[]{
                                              AV11cFacturasCodigo ,
                                              AV12cFacturasFecha ,
                                              AV13cFacturasTotal ,
                                              AV14cClientesDocumento ,
                                              AV15cEmpleadosCodigo ,
                                              A29FacturasCodigo ,
                                              A30FacturasFecha ,
                                              A31FacturasTotal ,
                                              A18ClientesDocumento ,
                                              A12EmpleadosCodigo } ,
                                              new int[]{
                                              TypeConstants.INT, TypeConstants.DATE, TypeConstants.DECIMAL, TypeConstants.INT, TypeConstants.INT, TypeConstants.INT, TypeConstants.DATE, TypeConstants.DECIMAL, TypeConstants.INT, TypeConstants.INT
                                              }
         });
         /* Using cursor P00003 */
         pr_default.execute(1, new Object[] {AV11cFacturasCodigo, AV12cFacturasFecha, AV13cFacturasTotal, AV14cClientesDocumento, AV15cEmpleadosCodigo});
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
         AV19GXM2RootCol = new GXBaseCollection<SdtGx0080sd_Level_Detail_Grid1Sdt_Item>( context, "Gx0080sd_Level_Detail_Grid1Sdt.Item", "");
         A30FacturasFecha = DateTime.MinValue;
         P00002_A12EmpleadosCodigo = new int[1] ;
         P00002_A18ClientesDocumento = new int[1] ;
         P00002_A31FacturasTotal = new decimal[1] ;
         P00002_A30FacturasFecha = new DateTime[] {DateTime.MinValue} ;
         P00002_A29FacturasCodigo = new int[1] ;
         AV20GXM1Gx0080sd_Level_Detail_Grid1Sdt = new SdtGx0080sd_Level_Detail_Grid1Sdt_Item(context);
         P00003_AGRID1_nRecordCount = new long[1] ;
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.gx0080sd_level_detail_grid1__default(),
            new Object[][] {
                new Object[] {
               P00002_A12EmpleadosCodigo, P00002_A18ClientesDocumento, P00002_A31FacturasTotal, P00002_A30FacturasFecha, P00002_A29FacturasCodigo
               }
               , new Object[] {
               P00003_AGRID1_nRecordCount
               }
            }
         );
         /* GeneXus formulas. */
      }

      private int AV5pFacturasCodigo ;
      private int AV11cFacturasCodigo ;
      private int AV14cClientesDocumento ;
      private int AV15cEmpleadosCodigo ;
      private int AV16gxid ;
      private int GXPagingFrom2 ;
      private int GXPagingTo2 ;
      private int A29FacturasCodigo ;
      private int A18ClientesDocumento ;
      private int A12EmpleadosCodigo ;
      private int GXPagingCount2 ;
      private long AV17start ;
      private long AV18count ;
      private long GRID1_nRecordCount ;
      private decimal AV13cFacturasTotal ;
      private decimal A31FacturasTotal ;
      private DateTime AV12cFacturasFecha ;
      private DateTime A30FacturasFecha ;
      private IGxDataStore dsDefault ;
      private GXBaseCollection<SdtGx0080sd_Level_Detail_Grid1Sdt_Item> AV19GXM2RootCol ;
      private IDataStoreProvider pr_default ;
      private int[] P00002_A12EmpleadosCodigo ;
      private int[] P00002_A18ClientesDocumento ;
      private decimal[] P00002_A31FacturasTotal ;
      private DateTime[] P00002_A30FacturasFecha ;
      private int[] P00002_A29FacturasCodigo ;
      private SdtGx0080sd_Level_Detail_Grid1Sdt_Item AV20GXM1Gx0080sd_Level_Detail_Grid1Sdt ;
      private long[] P00003_AGRID1_nRecordCount ;
      private GXBaseCollection<SdtGx0080sd_Level_Detail_Grid1Sdt_Item> aP9_GXM2RootCol ;
   }

   public class gx0080sd_level_detail_grid1__default : DataStoreHelperBase, IDataStoreHelper
   {
      protected Object[] conditional_P00002( IGxContext context ,
                                             int AV11cFacturasCodigo ,
                                             DateTime AV12cFacturasFecha ,
                                             decimal AV13cFacturasTotal ,
                                             int AV14cClientesDocumento ,
                                             int AV15cEmpleadosCodigo ,
                                             int A29FacturasCodigo ,
                                             DateTime A30FacturasFecha ,
                                             decimal A31FacturasTotal ,
                                             int A18ClientesDocumento ,
                                             int A12EmpleadosCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int1 = new short[8];
         Object[] GXv_Object2 = new Object[2];
         string sSelectString;
         string sFromString;
         string sOrderString;
         sSelectString = " [EmpleadosCodigo], [ClientesDocumento], [FacturasTotal], [FacturasFecha], [FacturasCodigo]";
         sFromString = " FROM [Facturas]";
         sOrderString = "";
         if ( ! (0==AV11cFacturasCodigo) )
         {
            AddWhere(sWhereString, "([FacturasCodigo] = @AV11cFacturasCodigo)");
         }
         else
         {
            GXv_int1[0] = 1;
         }
         if ( ! (DateTime.MinValue==AV12cFacturasFecha) )
         {
            AddWhere(sWhereString, "([FacturasFecha] >= @AV12cFacturasFecha)");
         }
         else
         {
            GXv_int1[1] = 1;
         }
         if ( ! (Convert.ToDecimal(0)==AV13cFacturasTotal) )
         {
            AddWhere(sWhereString, "([FacturasTotal] >= @AV13cFacturasTotal)");
         }
         else
         {
            GXv_int1[2] = 1;
         }
         if ( ! (0==AV14cClientesDocumento) )
         {
            AddWhere(sWhereString, "([ClientesDocumento] = @AV14cClientesDocumento)");
         }
         else
         {
            GXv_int1[3] = 1;
         }
         if ( ! (0==AV15cEmpleadosCodigo) )
         {
            AddWhere(sWhereString, "([EmpleadosCodigo] = @AV15cEmpleadosCodigo)");
         }
         else
         {
            GXv_int1[4] = 1;
         }
         sOrderString += " ORDER BY [FacturasCodigo]";
         scmdbuf = "SELECT " + sSelectString + sFromString + sWhereString + sOrderString + "" + " OFFSET " + "@GXPagingFrom2" + " ROWS FETCH NEXT CAST((SELECT CASE WHEN " + "@GXPagingTo2" + " > 0 THEN " + "@GXPagingTo2" + " ELSE 1e9 END) AS INTEGER) ROWS ONLY";
         GXv_Object2[0] = scmdbuf;
         GXv_Object2[1] = GXv_int1;
         return GXv_Object2 ;
      }

      protected Object[] conditional_P00003( IGxContext context ,
                                             int AV11cFacturasCodigo ,
                                             DateTime AV12cFacturasFecha ,
                                             decimal AV13cFacturasTotal ,
                                             int AV14cClientesDocumento ,
                                             int AV15cEmpleadosCodigo ,
                                             int A29FacturasCodigo ,
                                             DateTime A30FacturasFecha ,
                                             decimal A31FacturasTotal ,
                                             int A18ClientesDocumento ,
                                             int A12EmpleadosCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int3 = new short[5];
         Object[] GXv_Object4 = new Object[2];
         scmdbuf = "SELECT COUNT(*) FROM [Facturas]";
         if ( ! (0==AV11cFacturasCodigo) )
         {
            AddWhere(sWhereString, "([FacturasCodigo] = @AV11cFacturasCodigo)");
         }
         else
         {
            GXv_int3[0] = 1;
         }
         if ( ! (DateTime.MinValue==AV12cFacturasFecha) )
         {
            AddWhere(sWhereString, "([FacturasFecha] >= @AV12cFacturasFecha)");
         }
         else
         {
            GXv_int3[1] = 1;
         }
         if ( ! (Convert.ToDecimal(0)==AV13cFacturasTotal) )
         {
            AddWhere(sWhereString, "([FacturasTotal] >= @AV13cFacturasTotal)");
         }
         else
         {
            GXv_int3[2] = 1;
         }
         if ( ! (0==AV14cClientesDocumento) )
         {
            AddWhere(sWhereString, "([ClientesDocumento] = @AV14cClientesDocumento)");
         }
         else
         {
            GXv_int3[3] = 1;
         }
         if ( ! (0==AV15cEmpleadosCodigo) )
         {
            AddWhere(sWhereString, "([EmpleadosCodigo] = @AV15cEmpleadosCodigo)");
         }
         else
         {
            GXv_int3[4] = 1;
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
                     return conditional_P00002(context, (int)dynConstraints[0] , (DateTime)dynConstraints[1] , (decimal)dynConstraints[2] , (int)dynConstraints[3] , (int)dynConstraints[4] , (int)dynConstraints[5] , (DateTime)dynConstraints[6] , (decimal)dynConstraints[7] , (int)dynConstraints[8] , (int)dynConstraints[9] );
               case 1 :
                     return conditional_P00003(context, (int)dynConstraints[0] , (DateTime)dynConstraints[1] , (decimal)dynConstraints[2] , (int)dynConstraints[3] , (int)dynConstraints[4] , (int)dynConstraints[5] , (DateTime)dynConstraints[6] , (decimal)dynConstraints[7] , (int)dynConstraints[8] , (int)dynConstraints[9] );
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
          new ParDef("@AV11cFacturasCodigo",GXType.Int32,8,0) ,
          new ParDef("@AV12cFacturasFecha",GXType.Date,8,0) ,
          new ParDef("@AV13cFacturasTotal",GXType.Decimal,9,2) ,
          new ParDef("@AV14cClientesDocumento",GXType.Int32,8,0) ,
          new ParDef("@AV15cEmpleadosCodigo",GXType.Int32,8,0) ,
          new ParDef("@GXPagingFrom2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0)
          };
          Object[] prmP00003;
          prmP00003 = new Object[] {
          new ParDef("@AV11cFacturasCodigo",GXType.Int32,8,0) ,
          new ParDef("@AV12cFacturasFecha",GXType.Date,8,0) ,
          new ParDef("@AV13cFacturasTotal",GXType.Decimal,9,2) ,
          new ParDef("@AV14cClientesDocumento",GXType.Int32,8,0) ,
          new ParDef("@AV15cEmpleadosCodigo",GXType.Int32,8,0)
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
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((int[]) buf[1])[0] = rslt.getInt(2);
                ((decimal[]) buf[2])[0] = rslt.getDecimal(3);
                ((DateTime[]) buf[3])[0] = rslt.getGXDate(4);
                ((int[]) buf[4])[0] = rslt.getInt(5);
                return;
             case 1 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
       }
    }

 }

}
