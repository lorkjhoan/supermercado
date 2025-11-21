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
   public class gx0040sd_level_detail_grid1 : GXDataGridProcedure
   {
      public gx0040sd_level_detail_grid1( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public gx0040sd_level_detail_grid1( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( int aP0_pEmpleadosCodigo ,
                           string aP1_SearchText ,
                           int aP2_cEmpleadosCodigo ,
                           int aP3_cCargosCodigo ,
                           long aP4_start ,
                           long aP5_count ,
                           int aP6_gxid ,
                           out GXBaseCollection<SdtGx0040sd_Level_Detail_Grid1Sdt_Item> aP7_GXM2RootCol )
      {
         this.AV5pEmpleadosCodigo = aP0_pEmpleadosCodigo;
         this.AV16SearchText = aP1_SearchText;
         this.AV11cEmpleadosCodigo = aP2_cEmpleadosCodigo;
         this.AV12cCargosCodigo = aP3_cCargosCodigo;
         this.AV14start = aP4_start;
         this.AV15count = aP5_count;
         this.AV13gxid = aP6_gxid;
         this.AV17GXM2RootCol = new GXBaseCollection<SdtGx0040sd_Level_Detail_Grid1Sdt_Item>( context, "Gx0040sd_Level_Detail_Grid1Sdt.Item", "") ;
         initialize();
         ExecuteImpl();
         aP7_GXM2RootCol=this.AV17GXM2RootCol;
      }

      public GXBaseCollection<SdtGx0040sd_Level_Detail_Grid1Sdt_Item> executeUdp( int aP0_pEmpleadosCodigo ,
                                                                                  string aP1_SearchText ,
                                                                                  int aP2_cEmpleadosCodigo ,
                                                                                  int aP3_cCargosCodigo ,
                                                                                  long aP4_start ,
                                                                                  long aP5_count ,
                                                                                  int aP6_gxid )
      {
         execute(aP0_pEmpleadosCodigo, aP1_SearchText, aP2_cEmpleadosCodigo, aP3_cCargosCodigo, aP4_start, aP5_count, aP6_gxid, out aP7_GXM2RootCol);
         return AV17GXM2RootCol ;
      }

      public void executeSubmit( int aP0_pEmpleadosCodigo ,
                                 string aP1_SearchText ,
                                 int aP2_cEmpleadosCodigo ,
                                 int aP3_cCargosCodigo ,
                                 long aP4_start ,
                                 long aP5_count ,
                                 int aP6_gxid ,
                                 out GXBaseCollection<SdtGx0040sd_Level_Detail_Grid1Sdt_Item> aP7_GXM2RootCol )
      {
         this.AV5pEmpleadosCodigo = aP0_pEmpleadosCodigo;
         this.AV16SearchText = aP1_SearchText;
         this.AV11cEmpleadosCodigo = aP2_cEmpleadosCodigo;
         this.AV12cCargosCodigo = aP3_cCargosCodigo;
         this.AV14start = aP4_start;
         this.AV15count = aP5_count;
         this.AV13gxid = aP6_gxid;
         this.AV17GXM2RootCol = new GXBaseCollection<SdtGx0040sd_Level_Detail_Grid1Sdt_Item>( context, "Gx0040sd_Level_Detail_Grid1Sdt.Item", "") ;
         SubmitImpl();
         aP7_GXM2RootCol=this.AV17GXM2RootCol;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXPagingFrom2 = (int)(GetPaginationStart( AV14start, AV15count));
         GXPagingTo2 = (int)(((AV15count==0) ? 0 : AV15count+1));
         pr_default.dynParam(0, new Object[]{ new Object[]{
                                              AV16SearchText ,
                                              AV11cEmpleadosCodigo ,
                                              AV12cCargosCodigo ,
                                              A13EmpleadosNombres ,
                                              A14EmpleadosApellidos ,
                                              A12EmpleadosCodigo ,
                                              A17CargosCodigo } ,
                                              new int[]{
                                              TypeConstants.INT, TypeConstants.INT, TypeConstants.INT, TypeConstants.INT
                                              }
         });
         lV16SearchText = StringUtil.Concat( StringUtil.RTrim( AV16SearchText), "%", "");
         lV16SearchText = StringUtil.Concat( StringUtil.RTrim( AV16SearchText), "%", "");
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {lV16SearchText, lV16SearchText, AV11cEmpleadosCodigo, AV12cCargosCodigo, GXPagingFrom2, GXPagingTo2, GXPagingTo2});
         while ( ( (pr_default.getStatus(0) != 101) ) && ( ( GXPagingTo2 == 0 ) || ( GXPagingCount2 < GXPagingTo2 - 1 ) ) )
         {
            A17CargosCodigo = P00002_A17CargosCodigo[0];
            A12EmpleadosCodigo = P00002_A12EmpleadosCodigo[0];
            A13EmpleadosNombres = P00002_A13EmpleadosNombres[0];
            A14EmpleadosApellidos = P00002_A14EmpleadosApellidos[0];
            GXPagingCount2 = (int)(GXPagingCount2+1);
            AV18GXM1Gx0040sd_Level_Detail_Grid1Sdt = new SdtGx0040sd_Level_Detail_Grid1Sdt_Item(context);
            AV17GXM2RootCol.Add(AV18GXM1Gx0040sd_Level_Detail_Grid1Sdt, 0);
            AV18GXM1Gx0040sd_Level_Detail_Grid1Sdt.gxTpr_Empleadoscodigo = A12EmpleadosCodigo;
            AV18GXM1Gx0040sd_Level_Detail_Grid1Sdt.gxTpr_Empleadosnombres = A13EmpleadosNombres;
            AV18GXM1Gx0040sd_Level_Detail_Grid1Sdt.gxTpr_Cargoscodigo = A17CargosCodigo;
            pr_default.readNext(0);
         }
         SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
         pr_default.close(0);
         cleanup();
      }

      protected override long RecordCount( )
      {
         pr_default.dynParam(1, new Object[]{ new Object[]{
                                              AV16SearchText ,
                                              AV11cEmpleadosCodigo ,
                                              AV12cCargosCodigo ,
                                              A13EmpleadosNombres ,
                                              A14EmpleadosApellidos ,
                                              A12EmpleadosCodigo ,
                                              A17CargosCodigo } ,
                                              new int[]{
                                              TypeConstants.INT, TypeConstants.INT, TypeConstants.INT, TypeConstants.INT
                                              }
         });
         lV16SearchText = StringUtil.Concat( StringUtil.RTrim( AV16SearchText), "%", "");
         lV16SearchText = StringUtil.Concat( StringUtil.RTrim( AV16SearchText), "%", "");
         /* Using cursor P00003 */
         pr_default.execute(1, new Object[] {lV16SearchText, lV16SearchText, AV11cEmpleadosCodigo, AV12cCargosCodigo});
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
         AV17GXM2RootCol = new GXBaseCollection<SdtGx0040sd_Level_Detail_Grid1Sdt_Item>( context, "Gx0040sd_Level_Detail_Grid1Sdt.Item", "");
         lV16SearchText = "";
         A13EmpleadosNombres = "";
         A14EmpleadosApellidos = "";
         P00002_A17CargosCodigo = new int[1] ;
         P00002_A12EmpleadosCodigo = new int[1] ;
         P00002_A13EmpleadosNombres = new string[] {""} ;
         P00002_A14EmpleadosApellidos = new string[] {""} ;
         AV18GXM1Gx0040sd_Level_Detail_Grid1Sdt = new SdtGx0040sd_Level_Detail_Grid1Sdt_Item(context);
         P00003_AGRID1_nRecordCount = new long[1] ;
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.gx0040sd_level_detail_grid1__default(),
            new Object[][] {
                new Object[] {
               P00002_A17CargosCodigo, P00002_A12EmpleadosCodigo, P00002_A13EmpleadosNombres, P00002_A14EmpleadosApellidos
               }
               , new Object[] {
               P00003_AGRID1_nRecordCount
               }
            }
         );
         /* GeneXus formulas. */
      }

      private int AV5pEmpleadosCodigo ;
      private int AV11cEmpleadosCodigo ;
      private int AV12cCargosCodigo ;
      private int AV13gxid ;
      private int GXPagingFrom2 ;
      private int GXPagingTo2 ;
      private int A12EmpleadosCodigo ;
      private int A17CargosCodigo ;
      private int GXPagingCount2 ;
      private long AV14start ;
      private long AV15count ;
      private long GRID1_nRecordCount ;
      private string A13EmpleadosNombres ;
      private string A14EmpleadosApellidos ;
      private string AV16SearchText ;
      private string lV16SearchText ;
      private IGxDataStore dsDefault ;
      private GXBaseCollection<SdtGx0040sd_Level_Detail_Grid1Sdt_Item> AV17GXM2RootCol ;
      private IDataStoreProvider pr_default ;
      private int[] P00002_A17CargosCodigo ;
      private int[] P00002_A12EmpleadosCodigo ;
      private string[] P00002_A13EmpleadosNombres ;
      private string[] P00002_A14EmpleadosApellidos ;
      private SdtGx0040sd_Level_Detail_Grid1Sdt_Item AV18GXM1Gx0040sd_Level_Detail_Grid1Sdt ;
      private long[] P00003_AGRID1_nRecordCount ;
      private GXBaseCollection<SdtGx0040sd_Level_Detail_Grid1Sdt_Item> aP7_GXM2RootCol ;
   }

   public class gx0040sd_level_detail_grid1__default : DataStoreHelperBase, IDataStoreHelper
   {
      protected Object[] conditional_P00002( IGxContext context ,
                                             string AV16SearchText ,
                                             int AV11cEmpleadosCodigo ,
                                             int AV12cCargosCodigo ,
                                             string A13EmpleadosNombres ,
                                             string A14EmpleadosApellidos ,
                                             int A12EmpleadosCodigo ,
                                             int A17CargosCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int1 = new short[7];
         Object[] GXv_Object2 = new Object[2];
         string sSelectString;
         string sFromString;
         string sOrderString;
         sSelectString = " [CargosCodigo], [EmpleadosCodigo], [EmpleadosNombres], [EmpleadosApellidos]";
         sFromString = " FROM [Empleados]";
         sOrderString = "";
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV16SearchText)) )
         {
            AddWhere(sWhereString, "(UPPER([EmpleadosNombres]) like '%' + UPPER(@lV16SearchText) or UPPER([EmpleadosApellidos]) like '%' + UPPER(@lV16SearchText))");
         }
         else
         {
            GXv_int1[0] = 1;
            GXv_int1[1] = 1;
         }
         if ( ! (0==AV11cEmpleadosCodigo) )
         {
            AddWhere(sWhereString, "([EmpleadosCodigo] = @AV11cEmpleadosCodigo)");
         }
         else
         {
            GXv_int1[2] = 1;
         }
         if ( ! (0==AV12cCargosCodigo) )
         {
            AddWhere(sWhereString, "([CargosCodigo] = @AV12cCargosCodigo)");
         }
         else
         {
            GXv_int1[3] = 1;
         }
         sOrderString += " ORDER BY [EmpleadosCodigo]";
         scmdbuf = "SELECT " + sSelectString + sFromString + sWhereString + sOrderString + "" + " OFFSET " + "@GXPagingFrom2" + " ROWS FETCH NEXT CAST((SELECT CASE WHEN " + "@GXPagingTo2" + " > 0 THEN " + "@GXPagingTo2" + " ELSE 1e9 END) AS INTEGER) ROWS ONLY";
         GXv_Object2[0] = scmdbuf;
         GXv_Object2[1] = GXv_int1;
         return GXv_Object2 ;
      }

      protected Object[] conditional_P00003( IGxContext context ,
                                             string AV16SearchText ,
                                             int AV11cEmpleadosCodigo ,
                                             int AV12cCargosCodigo ,
                                             string A13EmpleadosNombres ,
                                             string A14EmpleadosApellidos ,
                                             int A12EmpleadosCodigo ,
                                             int A17CargosCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int3 = new short[4];
         Object[] GXv_Object4 = new Object[2];
         scmdbuf = "SELECT COUNT(*) FROM [Empleados]";
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV16SearchText)) )
         {
            AddWhere(sWhereString, "(UPPER([EmpleadosNombres]) like '%' + UPPER(@lV16SearchText) or UPPER([EmpleadosApellidos]) like '%' + UPPER(@lV16SearchText))");
         }
         else
         {
            GXv_int3[0] = 1;
            GXv_int3[1] = 1;
         }
         if ( ! (0==AV11cEmpleadosCodigo) )
         {
            AddWhere(sWhereString, "([EmpleadosCodigo] = @AV11cEmpleadosCodigo)");
         }
         else
         {
            GXv_int3[2] = 1;
         }
         if ( ! (0==AV12cCargosCodigo) )
         {
            AddWhere(sWhereString, "([CargosCodigo] = @AV12cCargosCodigo)");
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
                     return conditional_P00002(context, (string)dynConstraints[0] , (int)dynConstraints[1] , (int)dynConstraints[2] , (string)dynConstraints[3] , (string)dynConstraints[4] , (int)dynConstraints[5] , (int)dynConstraints[6] );
               case 1 :
                     return conditional_P00003(context, (string)dynConstraints[0] , (int)dynConstraints[1] , (int)dynConstraints[2] , (string)dynConstraints[3] , (string)dynConstraints[4] , (int)dynConstraints[5] , (int)dynConstraints[6] );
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
          new ParDef("@lV16SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV16SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@AV11cEmpleadosCodigo",GXType.Int32,8,0) ,
          new ParDef("@AV12cCargosCodigo",GXType.Int32,8,0) ,
          new ParDef("@GXPagingFrom2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0)
          };
          Object[] prmP00003;
          prmP00003 = new Object[] {
          new ParDef("@lV16SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV16SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@AV11cEmpleadosCodigo",GXType.Int32,8,0) ,
          new ParDef("@AV12cCargosCodigo",GXType.Int32,8,0)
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
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                return;
             case 1 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
       }
    }

 }

}
