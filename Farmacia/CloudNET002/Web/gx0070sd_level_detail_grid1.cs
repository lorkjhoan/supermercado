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
   public class gx0070sd_level_detail_grid1 : GXDataGridProcedure
   {
      public gx0070sd_level_detail_grid1( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public gx0070sd_level_detail_grid1( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( int aP0_pProveedoresCodigo ,
                           string aP1_SearchText ,
                           int aP2_cProveedoresCodigo ,
                           long aP3_start ,
                           long aP4_count ,
                           int aP5_gxid ,
                           out GXBaseCollection<SdtGx0070sd_Level_Detail_Grid1Sdt_Item> aP6_GXM2RootCol )
      {
         this.AV5pProveedoresCodigo = aP0_pProveedoresCodigo;
         this.AV15SearchText = aP1_SearchText;
         this.AV11cProveedoresCodigo = aP2_cProveedoresCodigo;
         this.AV13start = aP3_start;
         this.AV14count = aP4_count;
         this.AV12gxid = aP5_gxid;
         this.AV16GXM2RootCol = new GXBaseCollection<SdtGx0070sd_Level_Detail_Grid1Sdt_Item>( context, "Gx0070sd_Level_Detail_Grid1Sdt.Item", "") ;
         initialize();
         ExecuteImpl();
         aP6_GXM2RootCol=this.AV16GXM2RootCol;
      }

      public GXBaseCollection<SdtGx0070sd_Level_Detail_Grid1Sdt_Item> executeUdp( int aP0_pProveedoresCodigo ,
                                                                                  string aP1_SearchText ,
                                                                                  int aP2_cProveedoresCodigo ,
                                                                                  long aP3_start ,
                                                                                  long aP4_count ,
                                                                                  int aP5_gxid )
      {
         execute(aP0_pProveedoresCodigo, aP1_SearchText, aP2_cProveedoresCodigo, aP3_start, aP4_count, aP5_gxid, out aP6_GXM2RootCol);
         return AV16GXM2RootCol ;
      }

      public void executeSubmit( int aP0_pProveedoresCodigo ,
                                 string aP1_SearchText ,
                                 int aP2_cProveedoresCodigo ,
                                 long aP3_start ,
                                 long aP4_count ,
                                 int aP5_gxid ,
                                 out GXBaseCollection<SdtGx0070sd_Level_Detail_Grid1Sdt_Item> aP6_GXM2RootCol )
      {
         this.AV5pProveedoresCodigo = aP0_pProveedoresCodigo;
         this.AV15SearchText = aP1_SearchText;
         this.AV11cProveedoresCodigo = aP2_cProveedoresCodigo;
         this.AV13start = aP3_start;
         this.AV14count = aP4_count;
         this.AV12gxid = aP5_gxid;
         this.AV16GXM2RootCol = new GXBaseCollection<SdtGx0070sd_Level_Detail_Grid1Sdt_Item>( context, "Gx0070sd_Level_Detail_Grid1Sdt.Item", "") ;
         SubmitImpl();
         aP6_GXM2RootCol=this.AV16GXM2RootCol;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXPagingFrom2 = (int)(GetPaginationStart( AV13start, AV14count));
         GXPagingTo2 = (int)(((AV14count==0) ? 0 : AV14count+1));
         pr_default.dynParam(0, new Object[]{ new Object[]{
                                              AV15SearchText ,
                                              AV11cProveedoresCodigo ,
                                              A24ProveedoresNombre ,
                                              A25ProveedoresTelefono ,
                                              A26ProveedoresCorreo ,
                                              A27ProveedoresDireccion ,
                                              A23ProveedoresCodigo } ,
                                              new int[]{
                                              TypeConstants.INT, TypeConstants.INT
                                              }
         });
         lV15SearchText = StringUtil.Concat( StringUtil.RTrim( AV15SearchText), "%", "");
         lV15SearchText = StringUtil.Concat( StringUtil.RTrim( AV15SearchText), "%", "");
         lV15SearchText = StringUtil.Concat( StringUtil.RTrim( AV15SearchText), "%", "");
         lV15SearchText = StringUtil.Concat( StringUtil.RTrim( AV15SearchText), "%", "");
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {lV15SearchText, lV15SearchText, lV15SearchText, lV15SearchText, AV11cProveedoresCodigo, GXPagingFrom2, GXPagingTo2, GXPagingTo2});
         while ( ( (pr_default.getStatus(0) != 101) ) && ( ( GXPagingTo2 == 0 ) || ( GXPagingCount2 < GXPagingTo2 - 1 ) ) )
         {
            A23ProveedoresCodigo = P00002_A23ProveedoresCodigo[0];
            A24ProveedoresNombre = P00002_A24ProveedoresNombre[0];
            A25ProveedoresTelefono = P00002_A25ProveedoresTelefono[0];
            A26ProveedoresCorreo = P00002_A26ProveedoresCorreo[0];
            A27ProveedoresDireccion = P00002_A27ProveedoresDireccion[0];
            GXPagingCount2 = (int)(GXPagingCount2+1);
            AV17GXM1Gx0070sd_Level_Detail_Grid1Sdt = new SdtGx0070sd_Level_Detail_Grid1Sdt_Item(context);
            AV16GXM2RootCol.Add(AV17GXM1Gx0070sd_Level_Detail_Grid1Sdt, 0);
            AV17GXM1Gx0070sd_Level_Detail_Grid1Sdt.gxTpr_Proveedorescodigo = A23ProveedoresCodigo;
            AV17GXM1Gx0070sd_Level_Detail_Grid1Sdt.gxTpr_Proveedoresnombre = A24ProveedoresNombre;
            pr_default.readNext(0);
         }
         SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
         pr_default.close(0);
         cleanup();
      }

      protected override long RecordCount( )
      {
         pr_default.dynParam(1, new Object[]{ new Object[]{
                                              AV15SearchText ,
                                              AV11cProveedoresCodigo ,
                                              A24ProveedoresNombre ,
                                              A25ProveedoresTelefono ,
                                              A26ProveedoresCorreo ,
                                              A27ProveedoresDireccion ,
                                              A23ProveedoresCodigo } ,
                                              new int[]{
                                              TypeConstants.INT, TypeConstants.INT
                                              }
         });
         lV15SearchText = StringUtil.Concat( StringUtil.RTrim( AV15SearchText), "%", "");
         lV15SearchText = StringUtil.Concat( StringUtil.RTrim( AV15SearchText), "%", "");
         lV15SearchText = StringUtil.Concat( StringUtil.RTrim( AV15SearchText), "%", "");
         lV15SearchText = StringUtil.Concat( StringUtil.RTrim( AV15SearchText), "%", "");
         /* Using cursor P00003 */
         pr_default.execute(1, new Object[] {lV15SearchText, lV15SearchText, lV15SearchText, lV15SearchText, AV11cProveedoresCodigo});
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
         AV16GXM2RootCol = new GXBaseCollection<SdtGx0070sd_Level_Detail_Grid1Sdt_Item>( context, "Gx0070sd_Level_Detail_Grid1Sdt.Item", "");
         lV15SearchText = "";
         A24ProveedoresNombre = "";
         A25ProveedoresTelefono = "";
         A26ProveedoresCorreo = "";
         A27ProveedoresDireccion = "";
         P00002_A23ProveedoresCodigo = new int[1] ;
         P00002_A24ProveedoresNombre = new string[] {""} ;
         P00002_A25ProveedoresTelefono = new string[] {""} ;
         P00002_A26ProveedoresCorreo = new string[] {""} ;
         P00002_A27ProveedoresDireccion = new string[] {""} ;
         AV17GXM1Gx0070sd_Level_Detail_Grid1Sdt = new SdtGx0070sd_Level_Detail_Grid1Sdt_Item(context);
         P00003_AGRID1_nRecordCount = new long[1] ;
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.gx0070sd_level_detail_grid1__default(),
            new Object[][] {
                new Object[] {
               P00002_A23ProveedoresCodigo, P00002_A24ProveedoresNombre, P00002_A25ProveedoresTelefono, P00002_A26ProveedoresCorreo, P00002_A27ProveedoresDireccion
               }
               , new Object[] {
               P00003_AGRID1_nRecordCount
               }
            }
         );
         /* GeneXus formulas. */
      }

      private int AV5pProveedoresCodigo ;
      private int AV11cProveedoresCodigo ;
      private int AV12gxid ;
      private int GXPagingFrom2 ;
      private int GXPagingTo2 ;
      private int A23ProveedoresCodigo ;
      private int GXPagingCount2 ;
      private long AV13start ;
      private long AV14count ;
      private long GRID1_nRecordCount ;
      private string A24ProveedoresNombre ;
      private string A25ProveedoresTelefono ;
      private string A26ProveedoresCorreo ;
      private string A27ProveedoresDireccion ;
      private string AV15SearchText ;
      private string lV15SearchText ;
      private IGxDataStore dsDefault ;
      private GXBaseCollection<SdtGx0070sd_Level_Detail_Grid1Sdt_Item> AV16GXM2RootCol ;
      private IDataStoreProvider pr_default ;
      private int[] P00002_A23ProveedoresCodigo ;
      private string[] P00002_A24ProveedoresNombre ;
      private string[] P00002_A25ProveedoresTelefono ;
      private string[] P00002_A26ProveedoresCorreo ;
      private string[] P00002_A27ProveedoresDireccion ;
      private SdtGx0070sd_Level_Detail_Grid1Sdt_Item AV17GXM1Gx0070sd_Level_Detail_Grid1Sdt ;
      private long[] P00003_AGRID1_nRecordCount ;
      private GXBaseCollection<SdtGx0070sd_Level_Detail_Grid1Sdt_Item> aP6_GXM2RootCol ;
   }

   public class gx0070sd_level_detail_grid1__default : DataStoreHelperBase, IDataStoreHelper
   {
      protected Object[] conditional_P00002( IGxContext context ,
                                             string AV15SearchText ,
                                             int AV11cProveedoresCodigo ,
                                             string A24ProveedoresNombre ,
                                             string A25ProveedoresTelefono ,
                                             string A26ProveedoresCorreo ,
                                             string A27ProveedoresDireccion ,
                                             int A23ProveedoresCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int1 = new short[8];
         Object[] GXv_Object2 = new Object[2];
         string sSelectString;
         string sFromString;
         string sOrderString;
         sSelectString = " [ProveedoresCodigo], [ProveedoresNombre], [ProveedoresTelefono], [ProveedoresCorreo], [ProveedoresDireccion]";
         sFromString = " FROM [Proveedores]";
         sOrderString = "";
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV15SearchText)) )
         {
            AddWhere(sWhereString, "(UPPER([ProveedoresNombre]) like '%' + UPPER(@lV15SearchText) or UPPER([ProveedoresTelefono]) like '%' + UPPER(@lV15SearchText) or UPPER([ProveedoresCorreo]) like '%' + UPPER(@lV15SearchText) or UPPER([ProveedoresDireccion]) like '%' + UPPER(@lV15SearchText))");
         }
         else
         {
            GXv_int1[0] = 1;
            GXv_int1[1] = 1;
            GXv_int1[2] = 1;
            GXv_int1[3] = 1;
         }
         if ( ! (0==AV11cProveedoresCodigo) )
         {
            AddWhere(sWhereString, "([ProveedoresCodigo] = @AV11cProveedoresCodigo)");
         }
         else
         {
            GXv_int1[4] = 1;
         }
         sOrderString += " ORDER BY [ProveedoresCodigo]";
         scmdbuf = "SELECT " + sSelectString + sFromString + sWhereString + sOrderString + "" + " OFFSET " + "@GXPagingFrom2" + " ROWS FETCH NEXT CAST((SELECT CASE WHEN " + "@GXPagingTo2" + " > 0 THEN " + "@GXPagingTo2" + " ELSE 1e9 END) AS INTEGER) ROWS ONLY";
         GXv_Object2[0] = scmdbuf;
         GXv_Object2[1] = GXv_int1;
         return GXv_Object2 ;
      }

      protected Object[] conditional_P00003( IGxContext context ,
                                             string AV15SearchText ,
                                             int AV11cProveedoresCodigo ,
                                             string A24ProveedoresNombre ,
                                             string A25ProveedoresTelefono ,
                                             string A26ProveedoresCorreo ,
                                             string A27ProveedoresDireccion ,
                                             int A23ProveedoresCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int3 = new short[5];
         Object[] GXv_Object4 = new Object[2];
         scmdbuf = "SELECT COUNT(*) FROM [Proveedores]";
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV15SearchText)) )
         {
            AddWhere(sWhereString, "(UPPER([ProveedoresNombre]) like '%' + UPPER(@lV15SearchText) or UPPER([ProveedoresTelefono]) like '%' + UPPER(@lV15SearchText) or UPPER([ProveedoresCorreo]) like '%' + UPPER(@lV15SearchText) or UPPER([ProveedoresDireccion]) like '%' + UPPER(@lV15SearchText))");
         }
         else
         {
            GXv_int3[0] = 1;
            GXv_int3[1] = 1;
            GXv_int3[2] = 1;
            GXv_int3[3] = 1;
         }
         if ( ! (0==AV11cProveedoresCodigo) )
         {
            AddWhere(sWhereString, "([ProveedoresCodigo] = @AV11cProveedoresCodigo)");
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
                     return conditional_P00002(context, (string)dynConstraints[0] , (int)dynConstraints[1] , (string)dynConstraints[2] , (string)dynConstraints[3] , (string)dynConstraints[4] , (string)dynConstraints[5] , (int)dynConstraints[6] );
               case 1 :
                     return conditional_P00003(context, (string)dynConstraints[0] , (int)dynConstraints[1] , (string)dynConstraints[2] , (string)dynConstraints[3] , (string)dynConstraints[4] , (string)dynConstraints[5] , (int)dynConstraints[6] );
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
          new ParDef("@lV15SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV15SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV15SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV15SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@AV11cProveedoresCodigo",GXType.Int32,8,0) ,
          new ParDef("@GXPagingFrom2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0)
          };
          Object[] prmP00003;
          prmP00003 = new Object[] {
          new ParDef("@lV15SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV15SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV15SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV15SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@AV11cProveedoresCodigo",GXType.Int32,8,0)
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
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((string[]) buf[4])[0] = rslt.getString(5, 30);
                return;
             case 1 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
       }
    }

 }

}
