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
   public class gx0010sd_level_detail_grid1 : GXDataGridProcedure
   {
      public gx0010sd_level_detail_grid1( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public gx0010sd_level_detail_grid1( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( long aP0_pProductoCodigo ,
                           string aP1_SearchText ,
                           long aP2_cProductoCodigo ,
                           decimal aP3_cProductoPrecio ,
                           short aP4_cProductoCantidad ,
                           short aP5_cCategoriaProductoCodigo ,
                           int aP6_cProveedoresCodigo ,
                           long aP7_start ,
                           long aP8_count ,
                           int aP9_gxid ,
                           out GXBaseCollection<SdtGx0010sd_Level_Detail_Grid1Sdt_Item> aP10_GXM2RootCol )
      {
         this.AV5pProductoCodigo = aP0_pProductoCodigo;
         this.AV19SearchText = aP1_SearchText;
         this.AV11cProductoCodigo = aP2_cProductoCodigo;
         this.AV12cProductoPrecio = aP3_cProductoPrecio;
         this.AV13cProductoCantidad = aP4_cProductoCantidad;
         this.AV14cCategoriaProductoCodigo = aP5_cCategoriaProductoCodigo;
         this.AV15cProveedoresCodigo = aP6_cProveedoresCodigo;
         this.AV17start = aP7_start;
         this.AV18count = aP8_count;
         this.AV16gxid = aP9_gxid;
         this.AV20GXM2RootCol = new GXBaseCollection<SdtGx0010sd_Level_Detail_Grid1Sdt_Item>( context, "Gx0010sd_Level_Detail_Grid1Sdt.Item", "") ;
         initialize();
         ExecuteImpl();
         aP10_GXM2RootCol=this.AV20GXM2RootCol;
      }

      public GXBaseCollection<SdtGx0010sd_Level_Detail_Grid1Sdt_Item> executeUdp( long aP0_pProductoCodigo ,
                                                                                  string aP1_SearchText ,
                                                                                  long aP2_cProductoCodigo ,
                                                                                  decimal aP3_cProductoPrecio ,
                                                                                  short aP4_cProductoCantidad ,
                                                                                  short aP5_cCategoriaProductoCodigo ,
                                                                                  int aP6_cProveedoresCodigo ,
                                                                                  long aP7_start ,
                                                                                  long aP8_count ,
                                                                                  int aP9_gxid )
      {
         execute(aP0_pProductoCodigo, aP1_SearchText, aP2_cProductoCodigo, aP3_cProductoPrecio, aP4_cProductoCantidad, aP5_cCategoriaProductoCodigo, aP6_cProveedoresCodigo, aP7_start, aP8_count, aP9_gxid, out aP10_GXM2RootCol);
         return AV20GXM2RootCol ;
      }

      public void executeSubmit( long aP0_pProductoCodigo ,
                                 string aP1_SearchText ,
                                 long aP2_cProductoCodigo ,
                                 decimal aP3_cProductoPrecio ,
                                 short aP4_cProductoCantidad ,
                                 short aP5_cCategoriaProductoCodigo ,
                                 int aP6_cProveedoresCodigo ,
                                 long aP7_start ,
                                 long aP8_count ,
                                 int aP9_gxid ,
                                 out GXBaseCollection<SdtGx0010sd_Level_Detail_Grid1Sdt_Item> aP10_GXM2RootCol )
      {
         this.AV5pProductoCodigo = aP0_pProductoCodigo;
         this.AV19SearchText = aP1_SearchText;
         this.AV11cProductoCodigo = aP2_cProductoCodigo;
         this.AV12cProductoPrecio = aP3_cProductoPrecio;
         this.AV13cProductoCantidad = aP4_cProductoCantidad;
         this.AV14cCategoriaProductoCodigo = aP5_cCategoriaProductoCodigo;
         this.AV15cProveedoresCodigo = aP6_cProveedoresCodigo;
         this.AV17start = aP7_start;
         this.AV18count = aP8_count;
         this.AV16gxid = aP9_gxid;
         this.AV20GXM2RootCol = new GXBaseCollection<SdtGx0010sd_Level_Detail_Grid1Sdt_Item>( context, "Gx0010sd_Level_Detail_Grid1Sdt.Item", "") ;
         SubmitImpl();
         aP10_GXM2RootCol=this.AV20GXM2RootCol;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXPagingFrom2 = (int)(GetPaginationStart( AV17start, AV18count));
         GXPagingTo2 = (int)(((AV18count==0) ? 0 : AV18count+1));
         pr_default.dynParam(0, new Object[]{ new Object[]{
                                              AV19SearchText ,
                                              AV11cProductoCodigo ,
                                              AV12cProductoPrecio ,
                                              AV13cProductoCantidad ,
                                              AV14cCategoriaProductoCodigo ,
                                              AV15cProveedoresCodigo ,
                                              A28ProductoCodigoBarras ,
                                              A1ProductoCodigo ,
                                              A3ProductoPrecio ,
                                              A4ProductoCantidad ,
                                              A5CategoriaProductoCodigo ,
                                              A23ProveedoresCodigo } ,
                                              new int[]{
                                              TypeConstants.LONG, TypeConstants.DECIMAL, TypeConstants.SHORT, TypeConstants.SHORT, TypeConstants.INT, TypeConstants.LONG, TypeConstants.DECIMAL, TypeConstants.SHORT, TypeConstants.SHORT, TypeConstants.INT
                                              }
         });
         lV19SearchText = StringUtil.Concat( StringUtil.RTrim( AV19SearchText), "%", "");
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {lV19SearchText, AV11cProductoCodigo, AV12cProductoPrecio, AV13cProductoCantidad, AV14cCategoriaProductoCodigo, AV15cProveedoresCodigo, GXPagingFrom2, GXPagingTo2, GXPagingTo2});
         while ( ( (pr_default.getStatus(0) != 101) ) && ( ( GXPagingTo2 == 0 ) || ( GXPagingCount2 < GXPagingTo2 - 1 ) ) )
         {
            A23ProveedoresCodigo = P00002_A23ProveedoresCodigo[0];
            A5CategoriaProductoCodigo = P00002_A5CategoriaProductoCodigo[0];
            A4ProductoCantidad = P00002_A4ProductoCantidad[0];
            A3ProductoPrecio = P00002_A3ProductoPrecio[0];
            A1ProductoCodigo = P00002_A1ProductoCodigo[0];
            A28ProductoCodigoBarras = P00002_A28ProductoCodigoBarras[0];
            A2productoNombre = P00002_A2productoNombre[0];
            GXPagingCount2 = (int)(GXPagingCount2+1);
            AV21GXM1Gx0010sd_Level_Detail_Grid1Sdt = new SdtGx0010sd_Level_Detail_Grid1Sdt_Item(context);
            AV20GXM2RootCol.Add(AV21GXM1Gx0010sd_Level_Detail_Grid1Sdt, 0);
            AV21GXM1Gx0010sd_Level_Detail_Grid1Sdt.gxTpr_Productocodigo = A1ProductoCodigo;
            AV21GXM1Gx0010sd_Level_Detail_Grid1Sdt.gxTpr_Productonombre = A2productoNombre;
            pr_default.readNext(0);
         }
         SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
         pr_default.close(0);
         cleanup();
      }

      protected override long RecordCount( )
      {
         pr_default.dynParam(1, new Object[]{ new Object[]{
                                              AV19SearchText ,
                                              AV11cProductoCodigo ,
                                              AV12cProductoPrecio ,
                                              AV13cProductoCantidad ,
                                              AV14cCategoriaProductoCodigo ,
                                              AV15cProveedoresCodigo ,
                                              A28ProductoCodigoBarras ,
                                              A1ProductoCodigo ,
                                              A3ProductoPrecio ,
                                              A4ProductoCantidad ,
                                              A5CategoriaProductoCodigo ,
                                              A23ProveedoresCodigo } ,
                                              new int[]{
                                              TypeConstants.LONG, TypeConstants.DECIMAL, TypeConstants.SHORT, TypeConstants.SHORT, TypeConstants.INT, TypeConstants.LONG, TypeConstants.DECIMAL, TypeConstants.SHORT, TypeConstants.SHORT, TypeConstants.INT
                                              }
         });
         lV19SearchText = StringUtil.Concat( StringUtil.RTrim( AV19SearchText), "%", "");
         /* Using cursor P00003 */
         pr_default.execute(1, new Object[] {lV19SearchText, AV11cProductoCodigo, AV12cProductoPrecio, AV13cProductoCantidad, AV14cCategoriaProductoCodigo, AV15cProveedoresCodigo});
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
         AV20GXM2RootCol = new GXBaseCollection<SdtGx0010sd_Level_Detail_Grid1Sdt_Item>( context, "Gx0010sd_Level_Detail_Grid1Sdt.Item", "");
         lV19SearchText = "";
         A28ProductoCodigoBarras = "";
         P00002_A23ProveedoresCodigo = new int[1] ;
         P00002_A5CategoriaProductoCodigo = new short[1] ;
         P00002_A4ProductoCantidad = new short[1] ;
         P00002_A3ProductoPrecio = new decimal[1] ;
         P00002_A1ProductoCodigo = new long[1] ;
         P00002_A28ProductoCodigoBarras = new string[] {""} ;
         P00002_A2productoNombre = new string[] {""} ;
         A2productoNombre = "";
         AV21GXM1Gx0010sd_Level_Detail_Grid1Sdt = new SdtGx0010sd_Level_Detail_Grid1Sdt_Item(context);
         P00003_AGRID1_nRecordCount = new long[1] ;
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.gx0010sd_level_detail_grid1__default(),
            new Object[][] {
                new Object[] {
               P00002_A23ProveedoresCodigo, P00002_A5CategoriaProductoCodigo, P00002_A4ProductoCantidad, P00002_A3ProductoPrecio, P00002_A1ProductoCodigo, P00002_A28ProductoCodigoBarras, P00002_A2productoNombre
               }
               , new Object[] {
               P00003_AGRID1_nRecordCount
               }
            }
         );
         /* GeneXus formulas. */
      }

      private short AV13cProductoCantidad ;
      private short AV14cCategoriaProductoCodigo ;
      private short A4ProductoCantidad ;
      private short A5CategoriaProductoCodigo ;
      private int AV15cProveedoresCodigo ;
      private int AV16gxid ;
      private int GXPagingFrom2 ;
      private int GXPagingTo2 ;
      private int A23ProveedoresCodigo ;
      private int GXPagingCount2 ;
      private long AV5pProductoCodigo ;
      private long AV11cProductoCodigo ;
      private long AV17start ;
      private long AV18count ;
      private long A1ProductoCodigo ;
      private long GRID1_nRecordCount ;
      private decimal AV12cProductoPrecio ;
      private decimal A3ProductoPrecio ;
      private string A28ProductoCodigoBarras ;
      private string A2productoNombre ;
      private string AV19SearchText ;
      private string lV19SearchText ;
      private IGxDataStore dsDefault ;
      private GXBaseCollection<SdtGx0010sd_Level_Detail_Grid1Sdt_Item> AV20GXM2RootCol ;
      private IDataStoreProvider pr_default ;
      private int[] P00002_A23ProveedoresCodigo ;
      private short[] P00002_A5CategoriaProductoCodigo ;
      private short[] P00002_A4ProductoCantidad ;
      private decimal[] P00002_A3ProductoPrecio ;
      private long[] P00002_A1ProductoCodigo ;
      private string[] P00002_A28ProductoCodigoBarras ;
      private string[] P00002_A2productoNombre ;
      private SdtGx0010sd_Level_Detail_Grid1Sdt_Item AV21GXM1Gx0010sd_Level_Detail_Grid1Sdt ;
      private long[] P00003_AGRID1_nRecordCount ;
      private GXBaseCollection<SdtGx0010sd_Level_Detail_Grid1Sdt_Item> aP10_GXM2RootCol ;
   }

   public class gx0010sd_level_detail_grid1__default : DataStoreHelperBase, IDataStoreHelper
   {
      protected Object[] conditional_P00002( IGxContext context ,
                                             string AV19SearchText ,
                                             long AV11cProductoCodigo ,
                                             decimal AV12cProductoPrecio ,
                                             short AV13cProductoCantidad ,
                                             short AV14cCategoriaProductoCodigo ,
                                             int AV15cProveedoresCodigo ,
                                             string A28ProductoCodigoBarras ,
                                             long A1ProductoCodigo ,
                                             decimal A3ProductoPrecio ,
                                             short A4ProductoCantidad ,
                                             short A5CategoriaProductoCodigo ,
                                             int A23ProveedoresCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int1 = new short[9];
         Object[] GXv_Object2 = new Object[2];
         string sSelectString;
         string sFromString;
         string sOrderString;
         sSelectString = " [ProveedoresCodigo], [CategoriaProductoCodigo], [ProductoCantidad], [ProductoPrecio], [ProductoCodigo], [ProductoCodigoBarras], [productoNombre]";
         sFromString = " FROM [Producto]";
         sOrderString = "";
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV19SearchText)) )
         {
            AddWhere(sWhereString, "(UPPER([ProductoCodigoBarras]) like '%' + UPPER(@lV19SearchText))");
         }
         else
         {
            GXv_int1[0] = 1;
         }
         if ( ! (0==AV11cProductoCodigo) )
         {
            AddWhere(sWhereString, "([ProductoCodigo] = @AV11cProductoCodigo)");
         }
         else
         {
            GXv_int1[1] = 1;
         }
         if ( ! (Convert.ToDecimal(0)==AV12cProductoPrecio) )
         {
            AddWhere(sWhereString, "([ProductoPrecio] >= @AV12cProductoPrecio)");
         }
         else
         {
            GXv_int1[2] = 1;
         }
         if ( ! (0==AV13cProductoCantidad) )
         {
            AddWhere(sWhereString, "([ProductoCantidad] >= @AV13cProductoCantidad)");
         }
         else
         {
            GXv_int1[3] = 1;
         }
         if ( ! (0==AV14cCategoriaProductoCodigo) )
         {
            AddWhere(sWhereString, "([CategoriaProductoCodigo] = @AV14cCategoriaProductoCodigo)");
         }
         else
         {
            GXv_int1[4] = 1;
         }
         if ( ! (0==AV15cProveedoresCodigo) )
         {
            AddWhere(sWhereString, "([ProveedoresCodigo] = @AV15cProveedoresCodigo)");
         }
         else
         {
            GXv_int1[5] = 1;
         }
         sOrderString += " ORDER BY [ProductoCodigo]";
         scmdbuf = "SELECT " + sSelectString + sFromString + sWhereString + sOrderString + "" + " OFFSET " + "@GXPagingFrom2" + " ROWS FETCH NEXT CAST((SELECT CASE WHEN " + "@GXPagingTo2" + " > 0 THEN " + "@GXPagingTo2" + " ELSE 1e9 END) AS INTEGER) ROWS ONLY";
         GXv_Object2[0] = scmdbuf;
         GXv_Object2[1] = GXv_int1;
         return GXv_Object2 ;
      }

      protected Object[] conditional_P00003( IGxContext context ,
                                             string AV19SearchText ,
                                             long AV11cProductoCodigo ,
                                             decimal AV12cProductoPrecio ,
                                             short AV13cProductoCantidad ,
                                             short AV14cCategoriaProductoCodigo ,
                                             int AV15cProveedoresCodigo ,
                                             string A28ProductoCodigoBarras ,
                                             long A1ProductoCodigo ,
                                             decimal A3ProductoPrecio ,
                                             short A4ProductoCantidad ,
                                             short A5CategoriaProductoCodigo ,
                                             int A23ProveedoresCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int3 = new short[6];
         Object[] GXv_Object4 = new Object[2];
         scmdbuf = "SELECT COUNT(*) FROM [Producto]";
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV19SearchText)) )
         {
            AddWhere(sWhereString, "(UPPER([ProductoCodigoBarras]) like '%' + UPPER(@lV19SearchText))");
         }
         else
         {
            GXv_int3[0] = 1;
         }
         if ( ! (0==AV11cProductoCodigo) )
         {
            AddWhere(sWhereString, "([ProductoCodigo] = @AV11cProductoCodigo)");
         }
         else
         {
            GXv_int3[1] = 1;
         }
         if ( ! (Convert.ToDecimal(0)==AV12cProductoPrecio) )
         {
            AddWhere(sWhereString, "([ProductoPrecio] >= @AV12cProductoPrecio)");
         }
         else
         {
            GXv_int3[2] = 1;
         }
         if ( ! (0==AV13cProductoCantidad) )
         {
            AddWhere(sWhereString, "([ProductoCantidad] >= @AV13cProductoCantidad)");
         }
         else
         {
            GXv_int3[3] = 1;
         }
         if ( ! (0==AV14cCategoriaProductoCodigo) )
         {
            AddWhere(sWhereString, "([CategoriaProductoCodigo] = @AV14cCategoriaProductoCodigo)");
         }
         else
         {
            GXv_int3[4] = 1;
         }
         if ( ! (0==AV15cProveedoresCodigo) )
         {
            AddWhere(sWhereString, "([ProveedoresCodigo] = @AV15cProveedoresCodigo)");
         }
         else
         {
            GXv_int3[5] = 1;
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
                     return conditional_P00002(context, (string)dynConstraints[0] , (long)dynConstraints[1] , (decimal)dynConstraints[2] , (short)dynConstraints[3] , (short)dynConstraints[4] , (int)dynConstraints[5] , (string)dynConstraints[6] , (long)dynConstraints[7] , (decimal)dynConstraints[8] , (short)dynConstraints[9] , (short)dynConstraints[10] , (int)dynConstraints[11] );
               case 1 :
                     return conditional_P00003(context, (string)dynConstraints[0] , (long)dynConstraints[1] , (decimal)dynConstraints[2] , (short)dynConstraints[3] , (short)dynConstraints[4] , (int)dynConstraints[5] , (string)dynConstraints[6] , (long)dynConstraints[7] , (decimal)dynConstraints[8] , (short)dynConstraints[9] , (short)dynConstraints[10] , (int)dynConstraints[11] );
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
          new ParDef("@lV19SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@AV11cProductoCodigo",GXType.Decimal,10,0) ,
          new ParDef("@AV12cProductoPrecio",GXType.Decimal,9,2) ,
          new ParDef("@AV13cProductoCantidad",GXType.Int16,4,0) ,
          new ParDef("@AV14cCategoriaProductoCodigo",GXType.Int16,4,0) ,
          new ParDef("@AV15cProveedoresCodigo",GXType.Int32,8,0) ,
          new ParDef("@GXPagingFrom2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0)
          };
          Object[] prmP00003;
          prmP00003 = new Object[] {
          new ParDef("@lV19SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@AV11cProductoCodigo",GXType.Decimal,10,0) ,
          new ParDef("@AV12cProductoPrecio",GXType.Decimal,9,2) ,
          new ParDef("@AV13cProductoCantidad",GXType.Int16,4,0) ,
          new ParDef("@AV14cCategoriaProductoCodigo",GXType.Int16,4,0) ,
          new ParDef("@AV15cProveedoresCodigo",GXType.Int32,8,0)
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
                ((short[]) buf[1])[0] = rslt.getShort(2);
                ((short[]) buf[2])[0] = rslt.getShort(3);
                ((decimal[]) buf[3])[0] = rslt.getDecimal(4);
                ((long[]) buf[4])[0] = rslt.getLong(5);
                ((string[]) buf[5])[0] = rslt.getString(6, 30);
                ((string[]) buf[6])[0] = rslt.getString(7, 50);
                return;
             case 1 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
       }
    }

 }

}
