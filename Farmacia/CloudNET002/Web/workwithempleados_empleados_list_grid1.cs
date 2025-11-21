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
   public class workwithempleados_empleados_list_grid1 : GXDataGridProcedure
   {
      public workwithempleados_empleados_list_grid1( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithempleados_empleados_list_grid1( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( string aP0_SearchText ,
                           int aP1_cCargosCodigo ,
                           long aP2_start ,
                           long aP3_count ,
                           int aP4_gxid ,
                           out GXBaseCollection<SdtWorkWithEmpleados_Empleados_List_Grid1Sdt_Item> aP5_GXM2RootCol )
      {
         this.AV9SearchText = aP0_SearchText;
         this.AV5cCargosCodigo = aP1_cCargosCodigo;
         this.AV7start = aP2_start;
         this.AV8count = aP3_count;
         this.AV6gxid = aP4_gxid;
         this.AV10GXM2RootCol = new GXBaseCollection<SdtWorkWithEmpleados_Empleados_List_Grid1Sdt_Item>( context, "WorkWithEmpleados_Empleados_List_Grid1Sdt.Item", "") ;
         initialize();
         ExecuteImpl();
         aP5_GXM2RootCol=this.AV10GXM2RootCol;
      }

      public GXBaseCollection<SdtWorkWithEmpleados_Empleados_List_Grid1Sdt_Item> executeUdp( string aP0_SearchText ,
                                                                                             int aP1_cCargosCodigo ,
                                                                                             long aP2_start ,
                                                                                             long aP3_count ,
                                                                                             int aP4_gxid )
      {
         execute(aP0_SearchText, aP1_cCargosCodigo, aP2_start, aP3_count, aP4_gxid, out aP5_GXM2RootCol);
         return AV10GXM2RootCol ;
      }

      public void executeSubmit( string aP0_SearchText ,
                                 int aP1_cCargosCodigo ,
                                 long aP2_start ,
                                 long aP3_count ,
                                 int aP4_gxid ,
                                 out GXBaseCollection<SdtWorkWithEmpleados_Empleados_List_Grid1Sdt_Item> aP5_GXM2RootCol )
      {
         this.AV9SearchText = aP0_SearchText;
         this.AV5cCargosCodigo = aP1_cCargosCodigo;
         this.AV7start = aP2_start;
         this.AV8count = aP3_count;
         this.AV6gxid = aP4_gxid;
         this.AV10GXM2RootCol = new GXBaseCollection<SdtWorkWithEmpleados_Empleados_List_Grid1Sdt_Item>( context, "WorkWithEmpleados_Empleados_List_Grid1Sdt.Item", "") ;
         SubmitImpl();
         aP5_GXM2RootCol=this.AV10GXM2RootCol;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXPagingFrom2 = (int)(GetPaginationStart( AV7start, AV8count));
         GXPagingTo2 = (int)(((AV8count==0) ? 0 : AV8count+1));
         pr_default.dynParam(0, new Object[]{ new Object[]{
                                              AV9SearchText ,
                                              AV5cCargosCodigo ,
                                              A13EmpleadosNombres ,
                                              A14EmpleadosApellidos ,
                                              A17CargosCodigo } ,
                                              new int[]{
                                              TypeConstants.INT, TypeConstants.INT
                                              }
         });
         lV9SearchText = StringUtil.Concat( StringUtil.RTrim( AV9SearchText), "%", "");
         lV9SearchText = StringUtil.Concat( StringUtil.RTrim( AV9SearchText), "%", "");
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {lV9SearchText, lV9SearchText, AV5cCargosCodigo, GXPagingFrom2, GXPagingTo2, GXPagingTo2});
         while ( ( (pr_default.getStatus(0) != 101) ) && ( ( GXPagingTo2 == 0 ) || ( GXPagingCount2 < GXPagingTo2 - 1 ) ) )
         {
            A17CargosCodigo = P00002_A17CargosCodigo[0];
            A13EmpleadosNombres = P00002_A13EmpleadosNombres[0];
            A14EmpleadosApellidos = P00002_A14EmpleadosApellidos[0];
            A12EmpleadosCodigo = P00002_A12EmpleadosCodigo[0];
            GXPagingCount2 = (int)(GXPagingCount2+1);
            AV11GXM1WorkWithEmpleados_Empleados_List_Grid1Sdt = new SdtWorkWithEmpleados_Empleados_List_Grid1Sdt_Item(context);
            AV10GXM2RootCol.Add(AV11GXM1WorkWithEmpleados_Empleados_List_Grid1Sdt, 0);
            AV11GXM1WorkWithEmpleados_Empleados_List_Grid1Sdt.gxTpr_Empleadoscodigo = A12EmpleadosCodigo;
            AV11GXM1WorkWithEmpleados_Empleados_List_Grid1Sdt.gxTpr_Empleadosnombres = A13EmpleadosNombres;
            pr_default.readNext(0);
         }
         SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
         pr_default.close(0);
         cleanup();
      }

      protected override long RecordCount( )
      {
         pr_default.dynParam(1, new Object[]{ new Object[]{
                                              AV9SearchText ,
                                              AV5cCargosCodigo ,
                                              A13EmpleadosNombres ,
                                              A14EmpleadosApellidos ,
                                              A17CargosCodigo } ,
                                              new int[]{
                                              TypeConstants.INT, TypeConstants.INT
                                              }
         });
         lV9SearchText = StringUtil.Concat( StringUtil.RTrim( AV9SearchText), "%", "");
         lV9SearchText = StringUtil.Concat( StringUtil.RTrim( AV9SearchText), "%", "");
         /* Using cursor P00003 */
         pr_default.execute(1, new Object[] {lV9SearchText, lV9SearchText, AV5cCargosCodigo});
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
         AV10GXM2RootCol = new GXBaseCollection<SdtWorkWithEmpleados_Empleados_List_Grid1Sdt_Item>( context, "WorkWithEmpleados_Empleados_List_Grid1Sdt.Item", "");
         lV9SearchText = "";
         A13EmpleadosNombres = "";
         A14EmpleadosApellidos = "";
         P00002_A17CargosCodigo = new int[1] ;
         P00002_A13EmpleadosNombres = new string[] {""} ;
         P00002_A14EmpleadosApellidos = new string[] {""} ;
         P00002_A12EmpleadosCodigo = new int[1] ;
         AV11GXM1WorkWithEmpleados_Empleados_List_Grid1Sdt = new SdtWorkWithEmpleados_Empleados_List_Grid1Sdt_Item(context);
         P00003_AGRID1_nRecordCount = new long[1] ;
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithempleados_empleados_list_grid1__default(),
            new Object[][] {
                new Object[] {
               P00002_A17CargosCodigo, P00002_A13EmpleadosNombres, P00002_A14EmpleadosApellidos, P00002_A12EmpleadosCodigo
               }
               , new Object[] {
               P00003_AGRID1_nRecordCount
               }
            }
         );
         /* GeneXus formulas. */
      }

      private int AV5cCargosCodigo ;
      private int AV6gxid ;
      private int GXPagingFrom2 ;
      private int GXPagingTo2 ;
      private int A17CargosCodigo ;
      private int GXPagingCount2 ;
      private int A12EmpleadosCodigo ;
      private long AV7start ;
      private long AV8count ;
      private long GRID1_nRecordCount ;
      private string A13EmpleadosNombres ;
      private string A14EmpleadosApellidos ;
      private string AV9SearchText ;
      private string lV9SearchText ;
      private IGxDataStore dsDefault ;
      private GXBaseCollection<SdtWorkWithEmpleados_Empleados_List_Grid1Sdt_Item> AV10GXM2RootCol ;
      private IDataStoreProvider pr_default ;
      private int[] P00002_A17CargosCodigo ;
      private string[] P00002_A13EmpleadosNombres ;
      private string[] P00002_A14EmpleadosApellidos ;
      private int[] P00002_A12EmpleadosCodigo ;
      private SdtWorkWithEmpleados_Empleados_List_Grid1Sdt_Item AV11GXM1WorkWithEmpleados_Empleados_List_Grid1Sdt ;
      private long[] P00003_AGRID1_nRecordCount ;
      private GXBaseCollection<SdtWorkWithEmpleados_Empleados_List_Grid1Sdt_Item> aP5_GXM2RootCol ;
   }

   public class workwithempleados_empleados_list_grid1__default : DataStoreHelperBase, IDataStoreHelper
   {
      protected Object[] conditional_P00002( IGxContext context ,
                                             string AV9SearchText ,
                                             int AV5cCargosCodigo ,
                                             string A13EmpleadosNombres ,
                                             string A14EmpleadosApellidos ,
                                             int A17CargosCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int1 = new short[6];
         Object[] GXv_Object2 = new Object[2];
         string sSelectString;
         string sFromString;
         string sOrderString;
         sSelectString = " [CargosCodigo], [EmpleadosNombres], [EmpleadosApellidos], [EmpleadosCodigo]";
         sFromString = " FROM [Empleados]";
         sOrderString = "";
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV9SearchText)) )
         {
            AddWhere(sWhereString, "(UPPER([EmpleadosNombres]) like '%' + UPPER(@lV9SearchText) or UPPER([EmpleadosApellidos]) like '%' + UPPER(@lV9SearchText))");
         }
         else
         {
            GXv_int1[0] = 1;
            GXv_int1[1] = 1;
         }
         if ( ! (0==AV5cCargosCodigo) )
         {
            AddWhere(sWhereString, "([CargosCodigo] = @AV5cCargosCodigo)");
         }
         else
         {
            GXv_int1[2] = 1;
         }
         sOrderString += " ORDER BY [EmpleadosNombres]";
         scmdbuf = "SELECT " + sSelectString + sFromString + sWhereString + sOrderString + "" + " OFFSET " + "@GXPagingFrom2" + " ROWS FETCH NEXT CAST((SELECT CASE WHEN " + "@GXPagingTo2" + " > 0 THEN " + "@GXPagingTo2" + " ELSE 1e9 END) AS INTEGER) ROWS ONLY";
         GXv_Object2[0] = scmdbuf;
         GXv_Object2[1] = GXv_int1;
         return GXv_Object2 ;
      }

      protected Object[] conditional_P00003( IGxContext context ,
                                             string AV9SearchText ,
                                             int AV5cCargosCodigo ,
                                             string A13EmpleadosNombres ,
                                             string A14EmpleadosApellidos ,
                                             int A17CargosCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int3 = new short[3];
         Object[] GXv_Object4 = new Object[2];
         scmdbuf = "SELECT COUNT(*) FROM [Empleados]";
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV9SearchText)) )
         {
            AddWhere(sWhereString, "(UPPER([EmpleadosNombres]) like '%' + UPPER(@lV9SearchText) or UPPER([EmpleadosApellidos]) like '%' + UPPER(@lV9SearchText))");
         }
         else
         {
            GXv_int3[0] = 1;
            GXv_int3[1] = 1;
         }
         if ( ! (0==AV5cCargosCodigo) )
         {
            AddWhere(sWhereString, "([CargosCodigo] = @AV5cCargosCodigo)");
         }
         else
         {
            GXv_int3[2] = 1;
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
                     return conditional_P00002(context, (string)dynConstraints[0] , (int)dynConstraints[1] , (string)dynConstraints[2] , (string)dynConstraints[3] , (int)dynConstraints[4] );
               case 1 :
                     return conditional_P00003(context, (string)dynConstraints[0] , (int)dynConstraints[1] , (string)dynConstraints[2] , (string)dynConstraints[3] , (int)dynConstraints[4] );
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
          new ParDef("@lV9SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV9SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@AV5cCargosCodigo",GXType.Int32,8,0) ,
          new ParDef("@GXPagingFrom2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0)
          };
          Object[] prmP00003;
          prmP00003 = new Object[] {
          new ParDef("@lV9SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV9SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@AV5cCargosCodigo",GXType.Int32,8,0)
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
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((int[]) buf[3])[0] = rslt.getInt(4);
                return;
             case 1 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
       }
    }

 }

}
