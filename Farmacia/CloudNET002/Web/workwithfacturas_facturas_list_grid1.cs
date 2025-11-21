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
   public class workwithfacturas_facturas_list_grid1 : GXDataGridProcedure
   {
      public workwithfacturas_facturas_list_grid1( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithfacturas_facturas_list_grid1( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( DateTime aP0_cFacturasFechaFrom ,
                           DateTime aP1_cFacturasFechaTo ,
                           int aP2_cClientesDocumento ,
                           int aP3_cEmpleadosCodigo ,
                           long aP4_start ,
                           long aP5_count ,
                           int aP6_gxid ,
                           out GXBaseCollection<SdtWorkWithFacturas_Facturas_List_Grid1Sdt_Item> aP7_GXM2RootCol )
      {
         this.AV5cFacturasFechaFrom = aP0_cFacturasFechaFrom;
         this.AV6cFacturasFechaTo = aP1_cFacturasFechaTo;
         this.AV7cClientesDocumento = aP2_cClientesDocumento;
         this.AV8cEmpleadosCodigo = aP3_cEmpleadosCodigo;
         this.AV10start = aP4_start;
         this.AV11count = aP5_count;
         this.AV9gxid = aP6_gxid;
         this.AV12GXM2RootCol = new GXBaseCollection<SdtWorkWithFacturas_Facturas_List_Grid1Sdt_Item>( context, "WorkWithFacturas_Facturas_List_Grid1Sdt.Item", "") ;
         initialize();
         ExecuteImpl();
         aP7_GXM2RootCol=this.AV12GXM2RootCol;
      }

      public GXBaseCollection<SdtWorkWithFacturas_Facturas_List_Grid1Sdt_Item> executeUdp( DateTime aP0_cFacturasFechaFrom ,
                                                                                           DateTime aP1_cFacturasFechaTo ,
                                                                                           int aP2_cClientesDocumento ,
                                                                                           int aP3_cEmpleadosCodigo ,
                                                                                           long aP4_start ,
                                                                                           long aP5_count ,
                                                                                           int aP6_gxid )
      {
         execute(aP0_cFacturasFechaFrom, aP1_cFacturasFechaTo, aP2_cClientesDocumento, aP3_cEmpleadosCodigo, aP4_start, aP5_count, aP6_gxid, out aP7_GXM2RootCol);
         return AV12GXM2RootCol ;
      }

      public void executeSubmit( DateTime aP0_cFacturasFechaFrom ,
                                 DateTime aP1_cFacturasFechaTo ,
                                 int aP2_cClientesDocumento ,
                                 int aP3_cEmpleadosCodigo ,
                                 long aP4_start ,
                                 long aP5_count ,
                                 int aP6_gxid ,
                                 out GXBaseCollection<SdtWorkWithFacturas_Facturas_List_Grid1Sdt_Item> aP7_GXM2RootCol )
      {
         this.AV5cFacturasFechaFrom = aP0_cFacturasFechaFrom;
         this.AV6cFacturasFechaTo = aP1_cFacturasFechaTo;
         this.AV7cClientesDocumento = aP2_cClientesDocumento;
         this.AV8cEmpleadosCodigo = aP3_cEmpleadosCodigo;
         this.AV10start = aP4_start;
         this.AV11count = aP5_count;
         this.AV9gxid = aP6_gxid;
         this.AV12GXM2RootCol = new GXBaseCollection<SdtWorkWithFacturas_Facturas_List_Grid1Sdt_Item>( context, "WorkWithFacturas_Facturas_List_Grid1Sdt.Item", "") ;
         SubmitImpl();
         aP7_GXM2RootCol=this.AV12GXM2RootCol;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXPagingFrom2 = (int)(GetPaginationStart( AV10start, AV11count));
         GXPagingTo2 = (int)(((AV11count==0) ? 0 : AV11count+1));
         pr_default.dynParam(0, new Object[]{ new Object[]{
                                              AV5cFacturasFechaFrom ,
                                              AV6cFacturasFechaTo ,
                                              AV7cClientesDocumento ,
                                              AV8cEmpleadosCodigo ,
                                              A30FacturasFecha ,
                                              A18ClientesDocumento ,
                                              A12EmpleadosCodigo } ,
                                              new int[]{
                                              TypeConstants.DATE, TypeConstants.DATE, TypeConstants.INT, TypeConstants.INT, TypeConstants.DATE, TypeConstants.INT, TypeConstants.INT
                                              }
         });
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {AV5cFacturasFechaFrom, AV6cFacturasFechaTo, AV7cClientesDocumento, AV8cEmpleadosCodigo, GXPagingFrom2, GXPagingTo2, GXPagingTo2});
         while ( ( (pr_default.getStatus(0) != 101) ) && ( ( GXPagingTo2 == 0 ) || ( GXPagingCount2 < GXPagingTo2 - 1 ) ) )
         {
            A12EmpleadosCodigo = P00002_A12EmpleadosCodigo[0];
            A18ClientesDocumento = P00002_A18ClientesDocumento[0];
            A30FacturasFecha = P00002_A30FacturasFecha[0];
            A29FacturasCodigo = P00002_A29FacturasCodigo[0];
            GXPagingCount2 = (int)(GXPagingCount2+1);
            AV13GXM1WorkWithFacturas_Facturas_List_Grid1Sdt = new SdtWorkWithFacturas_Facturas_List_Grid1Sdt_Item(context);
            AV12GXM2RootCol.Add(AV13GXM1WorkWithFacturas_Facturas_List_Grid1Sdt, 0);
            AV13GXM1WorkWithFacturas_Facturas_List_Grid1Sdt.gxTpr_Facturascodigo = A29FacturasCodigo;
            AV13GXM1WorkWithFacturas_Facturas_List_Grid1Sdt.gxTpr_Facturasfecha = A30FacturasFecha;
            pr_default.readNext(0);
         }
         SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
         pr_default.close(0);
         cleanup();
      }

      protected override long RecordCount( )
      {
         pr_default.dynParam(1, new Object[]{ new Object[]{
                                              AV5cFacturasFechaFrom ,
                                              AV6cFacturasFechaTo ,
                                              AV7cClientesDocumento ,
                                              AV8cEmpleadosCodigo ,
                                              A30FacturasFecha ,
                                              A18ClientesDocumento ,
                                              A12EmpleadosCodigo } ,
                                              new int[]{
                                              TypeConstants.DATE, TypeConstants.DATE, TypeConstants.INT, TypeConstants.INT, TypeConstants.DATE, TypeConstants.INT, TypeConstants.INT
                                              }
         });
         /* Using cursor P00003 */
         pr_default.execute(1, new Object[] {AV5cFacturasFechaFrom, AV6cFacturasFechaTo, AV7cClientesDocumento, AV8cEmpleadosCodigo});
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
         AV12GXM2RootCol = new GXBaseCollection<SdtWorkWithFacturas_Facturas_List_Grid1Sdt_Item>( context, "WorkWithFacturas_Facturas_List_Grid1Sdt.Item", "");
         A30FacturasFecha = DateTime.MinValue;
         P00002_A12EmpleadosCodigo = new int[1] ;
         P00002_A18ClientesDocumento = new int[1] ;
         P00002_A30FacturasFecha = new DateTime[] {DateTime.MinValue} ;
         P00002_A29FacturasCodigo = new int[1] ;
         AV13GXM1WorkWithFacturas_Facturas_List_Grid1Sdt = new SdtWorkWithFacturas_Facturas_List_Grid1Sdt_Item(context);
         P00003_AGRID1_nRecordCount = new long[1] ;
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithfacturas_facturas_list_grid1__default(),
            new Object[][] {
                new Object[] {
               P00002_A12EmpleadosCodigo, P00002_A18ClientesDocumento, P00002_A30FacturasFecha, P00002_A29FacturasCodigo
               }
               , new Object[] {
               P00003_AGRID1_nRecordCount
               }
            }
         );
         /* GeneXus formulas. */
      }

      private int AV7cClientesDocumento ;
      private int AV8cEmpleadosCodigo ;
      private int AV9gxid ;
      private int GXPagingFrom2 ;
      private int GXPagingTo2 ;
      private int A18ClientesDocumento ;
      private int A12EmpleadosCodigo ;
      private int GXPagingCount2 ;
      private int A29FacturasCodigo ;
      private long AV10start ;
      private long AV11count ;
      private long GRID1_nRecordCount ;
      private DateTime AV5cFacturasFechaFrom ;
      private DateTime AV6cFacturasFechaTo ;
      private DateTime A30FacturasFecha ;
      private IGxDataStore dsDefault ;
      private GXBaseCollection<SdtWorkWithFacturas_Facturas_List_Grid1Sdt_Item> AV12GXM2RootCol ;
      private IDataStoreProvider pr_default ;
      private int[] P00002_A12EmpleadosCodigo ;
      private int[] P00002_A18ClientesDocumento ;
      private DateTime[] P00002_A30FacturasFecha ;
      private int[] P00002_A29FacturasCodigo ;
      private SdtWorkWithFacturas_Facturas_List_Grid1Sdt_Item AV13GXM1WorkWithFacturas_Facturas_List_Grid1Sdt ;
      private long[] P00003_AGRID1_nRecordCount ;
      private GXBaseCollection<SdtWorkWithFacturas_Facturas_List_Grid1Sdt_Item> aP7_GXM2RootCol ;
   }

   public class workwithfacturas_facturas_list_grid1__default : DataStoreHelperBase, IDataStoreHelper
   {
      protected Object[] conditional_P00002( IGxContext context ,
                                             DateTime AV5cFacturasFechaFrom ,
                                             DateTime AV6cFacturasFechaTo ,
                                             int AV7cClientesDocumento ,
                                             int AV8cEmpleadosCodigo ,
                                             DateTime A30FacturasFecha ,
                                             int A18ClientesDocumento ,
                                             int A12EmpleadosCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int1 = new short[7];
         Object[] GXv_Object2 = new Object[2];
         string sSelectString;
         string sFromString;
         string sOrderString;
         sSelectString = " [EmpleadosCodigo], [ClientesDocumento], [FacturasFecha], [FacturasCodigo]";
         sFromString = " FROM [Facturas]";
         sOrderString = "";
         if ( ! (DateTime.MinValue==AV5cFacturasFechaFrom) )
         {
            AddWhere(sWhereString, "([FacturasFecha] >= @AV5cFacturasFechaFrom)");
         }
         else
         {
            GXv_int1[0] = 1;
         }
         if ( ! (DateTime.MinValue==AV6cFacturasFechaTo) )
         {
            AddWhere(sWhereString, "([FacturasFecha] <= @AV6cFacturasFechaTo)");
         }
         else
         {
            GXv_int1[1] = 1;
         }
         if ( ! (0==AV7cClientesDocumento) )
         {
            AddWhere(sWhereString, "([ClientesDocumento] = @AV7cClientesDocumento)");
         }
         else
         {
            GXv_int1[2] = 1;
         }
         if ( ! (0==AV8cEmpleadosCodigo) )
         {
            AddWhere(sWhereString, "([EmpleadosCodigo] = @AV8cEmpleadosCodigo)");
         }
         else
         {
            GXv_int1[3] = 1;
         }
         sOrderString += " ORDER BY [FacturasFecha]";
         scmdbuf = "SELECT " + sSelectString + sFromString + sWhereString + sOrderString + "" + " OFFSET " + "@GXPagingFrom2" + " ROWS FETCH NEXT CAST((SELECT CASE WHEN " + "@GXPagingTo2" + " > 0 THEN " + "@GXPagingTo2" + " ELSE 1e9 END) AS INTEGER) ROWS ONLY";
         GXv_Object2[0] = scmdbuf;
         GXv_Object2[1] = GXv_int1;
         return GXv_Object2 ;
      }

      protected Object[] conditional_P00003( IGxContext context ,
                                             DateTime AV5cFacturasFechaFrom ,
                                             DateTime AV6cFacturasFechaTo ,
                                             int AV7cClientesDocumento ,
                                             int AV8cEmpleadosCodigo ,
                                             DateTime A30FacturasFecha ,
                                             int A18ClientesDocumento ,
                                             int A12EmpleadosCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int3 = new short[4];
         Object[] GXv_Object4 = new Object[2];
         scmdbuf = "SELECT COUNT(*) FROM [Facturas]";
         if ( ! (DateTime.MinValue==AV5cFacturasFechaFrom) )
         {
            AddWhere(sWhereString, "([FacturasFecha] >= @AV5cFacturasFechaFrom)");
         }
         else
         {
            GXv_int3[0] = 1;
         }
         if ( ! (DateTime.MinValue==AV6cFacturasFechaTo) )
         {
            AddWhere(sWhereString, "([FacturasFecha] <= @AV6cFacturasFechaTo)");
         }
         else
         {
            GXv_int3[1] = 1;
         }
         if ( ! (0==AV7cClientesDocumento) )
         {
            AddWhere(sWhereString, "([ClientesDocumento] = @AV7cClientesDocumento)");
         }
         else
         {
            GXv_int3[2] = 1;
         }
         if ( ! (0==AV8cEmpleadosCodigo) )
         {
            AddWhere(sWhereString, "([EmpleadosCodigo] = @AV8cEmpleadosCodigo)");
         }
         else
         {
            GXv_int3[3] = 1;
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
                     return conditional_P00002(context, (DateTime)dynConstraints[0] , (DateTime)dynConstraints[1] , (int)dynConstraints[2] , (int)dynConstraints[3] , (DateTime)dynConstraints[4] , (int)dynConstraints[5] , (int)dynConstraints[6] );
               case 1 :
                     return conditional_P00003(context, (DateTime)dynConstraints[0] , (DateTime)dynConstraints[1] , (int)dynConstraints[2] , (int)dynConstraints[3] , (DateTime)dynConstraints[4] , (int)dynConstraints[5] , (int)dynConstraints[6] );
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
          new ParDef("@AV5cFacturasFechaFrom",GXType.Date,8,0) ,
          new ParDef("@AV6cFacturasFechaTo",GXType.Date,8,0) ,
          new ParDef("@AV7cClientesDocumento",GXType.Int32,8,0) ,
          new ParDef("@AV8cEmpleadosCodigo",GXType.Int32,8,0) ,
          new ParDef("@GXPagingFrom2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0)
          };
          Object[] prmP00003;
          prmP00003 = new Object[] {
          new ParDef("@AV5cFacturasFechaFrom",GXType.Date,8,0) ,
          new ParDef("@AV6cFacturasFechaTo",GXType.Date,8,0) ,
          new ParDef("@AV7cClientesDocumento",GXType.Int32,8,0) ,
          new ParDef("@AV8cEmpleadosCodigo",GXType.Int32,8,0)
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
                ((DateTime[]) buf[2])[0] = rslt.getGXDate(3);
                ((int[]) buf[3])[0] = rslt.getInt(4);
                return;
             case 1 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
       }
    }

 }

}
