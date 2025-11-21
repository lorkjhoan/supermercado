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
   public class workwithproveedores_proveedores_list_grid1 : GXDataGridProcedure
   {
      public workwithproveedores_proveedores_list_grid1( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithproveedores_proveedores_list_grid1( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( string aP0_SearchText ,
                           long aP1_start ,
                           long aP2_count ,
                           int aP3_gxid ,
                           out GXBaseCollection<SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item> aP4_GXM2RootCol )
      {
         this.AV8SearchText = aP0_SearchText;
         this.AV6start = aP1_start;
         this.AV7count = aP2_count;
         this.AV5gxid = aP3_gxid;
         this.AV9GXM2RootCol = new GXBaseCollection<SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item>( context, "WorkWithProveedores_Proveedores_List_Grid1Sdt.Item", "") ;
         initialize();
         ExecuteImpl();
         aP4_GXM2RootCol=this.AV9GXM2RootCol;
      }

      public GXBaseCollection<SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item> executeUdp( string aP0_SearchText ,
                                                                                                 long aP1_start ,
                                                                                                 long aP2_count ,
                                                                                                 int aP3_gxid )
      {
         execute(aP0_SearchText, aP1_start, aP2_count, aP3_gxid, out aP4_GXM2RootCol);
         return AV9GXM2RootCol ;
      }

      public void executeSubmit( string aP0_SearchText ,
                                 long aP1_start ,
                                 long aP2_count ,
                                 int aP3_gxid ,
                                 out GXBaseCollection<SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item> aP4_GXM2RootCol )
      {
         this.AV8SearchText = aP0_SearchText;
         this.AV6start = aP1_start;
         this.AV7count = aP2_count;
         this.AV5gxid = aP3_gxid;
         this.AV9GXM2RootCol = new GXBaseCollection<SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item>( context, "WorkWithProveedores_Proveedores_List_Grid1Sdt.Item", "") ;
         SubmitImpl();
         aP4_GXM2RootCol=this.AV9GXM2RootCol;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXPagingFrom2 = (int)(GetPaginationStart( AV6start, AV7count));
         GXPagingTo2 = (int)(((AV7count==0) ? 0 : AV7count+1));
         pr_default.dynParam(0, new Object[]{ new Object[]{
                                              AV8SearchText ,
                                              A24ProveedoresNombre ,
                                              A25ProveedoresTelefono ,
                                              A26ProveedoresCorreo ,
                                              A27ProveedoresDireccion } ,
                                              new int[]{
                                              }
         });
         lV8SearchText = StringUtil.Concat( StringUtil.RTrim( AV8SearchText), "%", "");
         lV8SearchText = StringUtil.Concat( StringUtil.RTrim( AV8SearchText), "%", "");
         lV8SearchText = StringUtil.Concat( StringUtil.RTrim( AV8SearchText), "%", "");
         lV8SearchText = StringUtil.Concat( StringUtil.RTrim( AV8SearchText), "%", "");
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {lV8SearchText, lV8SearchText, lV8SearchText, lV8SearchText, GXPagingFrom2, GXPagingTo2, GXPagingTo2});
         while ( ( (pr_default.getStatus(0) != 101) ) && ( ( GXPagingTo2 == 0 ) || ( GXPagingCount2 < GXPagingTo2 - 1 ) ) )
         {
            A24ProveedoresNombre = P00002_A24ProveedoresNombre[0];
            A25ProveedoresTelefono = P00002_A25ProveedoresTelefono[0];
            A26ProveedoresCorreo = P00002_A26ProveedoresCorreo[0];
            A27ProveedoresDireccion = P00002_A27ProveedoresDireccion[0];
            A23ProveedoresCodigo = P00002_A23ProveedoresCodigo[0];
            GXPagingCount2 = (int)(GXPagingCount2+1);
            AV10GXM1WorkWithProveedores_Proveedores_List_Grid1Sdt = new SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item(context);
            AV9GXM2RootCol.Add(AV10GXM1WorkWithProveedores_Proveedores_List_Grid1Sdt, 0);
            AV10GXM1WorkWithProveedores_Proveedores_List_Grid1Sdt.gxTpr_Proveedorescodigo = A23ProveedoresCodigo;
            AV10GXM1WorkWithProveedores_Proveedores_List_Grid1Sdt.gxTpr_Proveedoresnombre = A24ProveedoresNombre;
            pr_default.readNext(0);
         }
         SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
         pr_default.close(0);
         cleanup();
      }

      protected override long RecordCount( )
      {
         pr_default.dynParam(1, new Object[]{ new Object[]{
                                              AV8SearchText ,
                                              A24ProveedoresNombre ,
                                              A25ProveedoresTelefono ,
                                              A26ProveedoresCorreo ,
                                              A27ProveedoresDireccion } ,
                                              new int[]{
                                              }
         });
         lV8SearchText = StringUtil.Concat( StringUtil.RTrim( AV8SearchText), "%", "");
         lV8SearchText = StringUtil.Concat( StringUtil.RTrim( AV8SearchText), "%", "");
         lV8SearchText = StringUtil.Concat( StringUtil.RTrim( AV8SearchText), "%", "");
         lV8SearchText = StringUtil.Concat( StringUtil.RTrim( AV8SearchText), "%", "");
         /* Using cursor P00003 */
         pr_default.execute(1, new Object[] {lV8SearchText, lV8SearchText, lV8SearchText, lV8SearchText});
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
         AV9GXM2RootCol = new GXBaseCollection<SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item>( context, "WorkWithProveedores_Proveedores_List_Grid1Sdt.Item", "");
         lV8SearchText = "";
         A24ProveedoresNombre = "";
         A25ProveedoresTelefono = "";
         A26ProveedoresCorreo = "";
         A27ProveedoresDireccion = "";
         P00002_A24ProveedoresNombre = new string[] {""} ;
         P00002_A25ProveedoresTelefono = new string[] {""} ;
         P00002_A26ProveedoresCorreo = new string[] {""} ;
         P00002_A27ProveedoresDireccion = new string[] {""} ;
         P00002_A23ProveedoresCodigo = new int[1] ;
         AV10GXM1WorkWithProveedores_Proveedores_List_Grid1Sdt = new SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item(context);
         P00003_AGRID1_nRecordCount = new long[1] ;
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithproveedores_proveedores_list_grid1__default(),
            new Object[][] {
                new Object[] {
               P00002_A24ProveedoresNombre, P00002_A25ProveedoresTelefono, P00002_A26ProveedoresCorreo, P00002_A27ProveedoresDireccion, P00002_A23ProveedoresCodigo
               }
               , new Object[] {
               P00003_AGRID1_nRecordCount
               }
            }
         );
         /* GeneXus formulas. */
      }

      private int AV5gxid ;
      private int GXPagingFrom2 ;
      private int GXPagingTo2 ;
      private int GXPagingCount2 ;
      private int A23ProveedoresCodigo ;
      private long AV6start ;
      private long AV7count ;
      private long GRID1_nRecordCount ;
      private string A24ProveedoresNombre ;
      private string A25ProveedoresTelefono ;
      private string A26ProveedoresCorreo ;
      private string A27ProveedoresDireccion ;
      private string AV8SearchText ;
      private string lV8SearchText ;
      private IGxDataStore dsDefault ;
      private GXBaseCollection<SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item> AV9GXM2RootCol ;
      private IDataStoreProvider pr_default ;
      private string[] P00002_A24ProveedoresNombre ;
      private string[] P00002_A25ProveedoresTelefono ;
      private string[] P00002_A26ProveedoresCorreo ;
      private string[] P00002_A27ProveedoresDireccion ;
      private int[] P00002_A23ProveedoresCodigo ;
      private SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item AV10GXM1WorkWithProveedores_Proveedores_List_Grid1Sdt ;
      private long[] P00003_AGRID1_nRecordCount ;
      private GXBaseCollection<SdtWorkWithProveedores_Proveedores_List_Grid1Sdt_Item> aP4_GXM2RootCol ;
   }

   public class workwithproveedores_proveedores_list_grid1__default : DataStoreHelperBase, IDataStoreHelper
   {
      protected Object[] conditional_P00002( IGxContext context ,
                                             string AV8SearchText ,
                                             string A24ProveedoresNombre ,
                                             string A25ProveedoresTelefono ,
                                             string A26ProveedoresCorreo ,
                                             string A27ProveedoresDireccion )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int1 = new short[7];
         Object[] GXv_Object2 = new Object[2];
         string sSelectString;
         string sFromString;
         string sOrderString;
         sSelectString = " [ProveedoresNombre], [ProveedoresTelefono], [ProveedoresCorreo], [ProveedoresDireccion], [ProveedoresCodigo]";
         sFromString = " FROM [Proveedores]";
         sOrderString = "";
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV8SearchText)) )
         {
            AddWhere(sWhereString, "(UPPER([ProveedoresNombre]) like '%' + UPPER(@lV8SearchText) or UPPER([ProveedoresTelefono]) like '%' + UPPER(@lV8SearchText) or UPPER([ProveedoresCorreo]) like '%' + UPPER(@lV8SearchText) or UPPER([ProveedoresDireccion]) like '%' + UPPER(@lV8SearchText))");
         }
         else
         {
            GXv_int1[0] = 1;
            GXv_int1[1] = 1;
            GXv_int1[2] = 1;
            GXv_int1[3] = 1;
         }
         sOrderString += " ORDER BY [ProveedoresNombre]";
         scmdbuf = "SELECT " + sSelectString + sFromString + sWhereString + sOrderString + "" + " OFFSET " + "@GXPagingFrom2" + " ROWS FETCH NEXT CAST((SELECT CASE WHEN " + "@GXPagingTo2" + " > 0 THEN " + "@GXPagingTo2" + " ELSE 1e9 END) AS INTEGER) ROWS ONLY";
         GXv_Object2[0] = scmdbuf;
         GXv_Object2[1] = GXv_int1;
         return GXv_Object2 ;
      }

      protected Object[] conditional_P00003( IGxContext context ,
                                             string AV8SearchText ,
                                             string A24ProveedoresNombre ,
                                             string A25ProveedoresTelefono ,
                                             string A26ProveedoresCorreo ,
                                             string A27ProveedoresDireccion )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int3 = new short[4];
         Object[] GXv_Object4 = new Object[2];
         scmdbuf = "SELECT COUNT(*) FROM [Proveedores]";
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV8SearchText)) )
         {
            AddWhere(sWhereString, "(UPPER([ProveedoresNombre]) like '%' + UPPER(@lV8SearchText) or UPPER([ProveedoresTelefono]) like '%' + UPPER(@lV8SearchText) or UPPER([ProveedoresCorreo]) like '%' + UPPER(@lV8SearchText) or UPPER([ProveedoresDireccion]) like '%' + UPPER(@lV8SearchText))");
         }
         else
         {
            GXv_int3[0] = 1;
            GXv_int3[1] = 1;
            GXv_int3[2] = 1;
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
                     return conditional_P00002(context, (string)dynConstraints[0] , (string)dynConstraints[1] , (string)dynConstraints[2] , (string)dynConstraints[3] , (string)dynConstraints[4] );
               case 1 :
                     return conditional_P00003(context, (string)dynConstraints[0] , (string)dynConstraints[1] , (string)dynConstraints[2] , (string)dynConstraints[3] , (string)dynConstraints[4] );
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
          new ParDef("@lV8SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV8SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV8SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV8SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@GXPagingFrom2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0)
          };
          Object[] prmP00003;
          prmP00003 = new Object[] {
          new ParDef("@lV8SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV8SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV8SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV8SearchText",GXType.VarChar,1000,0)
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
                ((string[]) buf[0])[0] = rslt.getString(1, 30);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                ((string[]) buf[2])[0] = rslt.getString(3, 30);
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((int[]) buf[4])[0] = rslt.getInt(5);
                return;
             case 1 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
       }
    }

 }

}
