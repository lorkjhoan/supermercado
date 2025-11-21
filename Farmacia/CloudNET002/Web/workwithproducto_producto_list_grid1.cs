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
   public class workwithproducto_producto_list_grid1 : GXDataGridProcedure
   {
      public workwithproducto_producto_list_grid1( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithproducto_producto_list_grid1( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( string aP0_SearchText ,
                           short aP1_cCategoriaProductoCodigo ,
                           int aP2_cProveedoresCodigo ,
                           long aP3_start ,
                           long aP4_count ,
                           int aP5_gxid ,
                           out GXBaseCollection<SdtWorkWithProducto_Producto_List_Grid1Sdt_Item> aP6_GXM2RootCol )
      {
         this.AV10SearchText = aP0_SearchText;
         this.AV5cCategoriaProductoCodigo = aP1_cCategoriaProductoCodigo;
         this.AV6cProveedoresCodigo = aP2_cProveedoresCodigo;
         this.AV8start = aP3_start;
         this.AV9count = aP4_count;
         this.AV7gxid = aP5_gxid;
         this.AV11GXM2RootCol = new GXBaseCollection<SdtWorkWithProducto_Producto_List_Grid1Sdt_Item>( context, "WorkWithProducto_Producto_List_Grid1Sdt.Item", "") ;
         initialize();
         ExecuteImpl();
         aP6_GXM2RootCol=this.AV11GXM2RootCol;
      }

      public GXBaseCollection<SdtWorkWithProducto_Producto_List_Grid1Sdt_Item> executeUdp( string aP0_SearchText ,
                                                                                           short aP1_cCategoriaProductoCodigo ,
                                                                                           int aP2_cProveedoresCodigo ,
                                                                                           long aP3_start ,
                                                                                           long aP4_count ,
                                                                                           int aP5_gxid )
      {
         execute(aP0_SearchText, aP1_cCategoriaProductoCodigo, aP2_cProveedoresCodigo, aP3_start, aP4_count, aP5_gxid, out aP6_GXM2RootCol);
         return AV11GXM2RootCol ;
      }

      public void executeSubmit( string aP0_SearchText ,
                                 short aP1_cCategoriaProductoCodigo ,
                                 int aP2_cProveedoresCodigo ,
                                 long aP3_start ,
                                 long aP4_count ,
                                 int aP5_gxid ,
                                 out GXBaseCollection<SdtWorkWithProducto_Producto_List_Grid1Sdt_Item> aP6_GXM2RootCol )
      {
         this.AV10SearchText = aP0_SearchText;
         this.AV5cCategoriaProductoCodigo = aP1_cCategoriaProductoCodigo;
         this.AV6cProveedoresCodigo = aP2_cProveedoresCodigo;
         this.AV8start = aP3_start;
         this.AV9count = aP4_count;
         this.AV7gxid = aP5_gxid;
         this.AV11GXM2RootCol = new GXBaseCollection<SdtWorkWithProducto_Producto_List_Grid1Sdt_Item>( context, "WorkWithProducto_Producto_List_Grid1Sdt.Item", "") ;
         SubmitImpl();
         aP6_GXM2RootCol=this.AV11GXM2RootCol;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXPagingFrom2 = (int)(GetPaginationStart( AV8start, AV9count));
         GXPagingTo2 = (int)(((AV9count==0) ? 0 : AV9count+1));
         pr_default.dynParam(0, new Object[]{ new Object[]{
                                              AV10SearchText ,
                                              AV5cCategoriaProductoCodigo ,
                                              AV6cProveedoresCodigo ,
                                              A2productoNombre ,
                                              A28ProductoCodigoBarras ,
                                              A5CategoriaProductoCodigo ,
                                              A23ProveedoresCodigo } ,
                                              new int[]{
                                              TypeConstants.SHORT, TypeConstants.INT, TypeConstants.SHORT, TypeConstants.INT
                                              }
         });
         lV10SearchText = StringUtil.Concat( StringUtil.RTrim( AV10SearchText), "%", "");
         lV10SearchText = StringUtil.Concat( StringUtil.RTrim( AV10SearchText), "%", "");
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {lV10SearchText, lV10SearchText, AV5cCategoriaProductoCodigo, AV6cProveedoresCodigo, GXPagingFrom2, GXPagingTo2, GXPagingTo2});
         while ( ( (pr_default.getStatus(0) != 101) ) && ( ( GXPagingTo2 == 0 ) || ( GXPagingCount2 < GXPagingTo2 - 1 ) ) )
         {
            A23ProveedoresCodigo = P00002_A23ProveedoresCodigo[0];
            A5CategoriaProductoCodigo = P00002_A5CategoriaProductoCodigo[0];
            A2productoNombre = P00002_A2productoNombre[0];
            A28ProductoCodigoBarras = P00002_A28ProductoCodigoBarras[0];
            A40000ProductoImagen_GXI = P00002_A40000ProductoImagen_GXI[0];
            A1ProductoCodigo = P00002_A1ProductoCodigo[0];
            A34ProductoImagen = P00002_A34ProductoImagen[0];
            GXPagingCount2 = (int)(GXPagingCount2+1);
            AV12GXM1WorkWithProducto_Producto_List_Grid1Sdt = new SdtWorkWithProducto_Producto_List_Grid1Sdt_Item(context);
            AV11GXM2RootCol.Add(AV12GXM1WorkWithProducto_Producto_List_Grid1Sdt, 0);
            AV12GXM1WorkWithProducto_Producto_List_Grid1Sdt.gxTpr_Productocodigo = A1ProductoCodigo;
            AV12GXM1WorkWithProducto_Producto_List_Grid1Sdt.gxTpr_Productoimagen = A34ProductoImagen;
            AV12GXM1WorkWithProducto_Producto_List_Grid1Sdt.gxTpr_Productoimagen_gxi = A40000ProductoImagen_GXI;
            AV12GXM1WorkWithProducto_Producto_List_Grid1Sdt.gxTpr_Productonombre = A2productoNombre;
            pr_default.readNext(0);
         }
         SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
         pr_default.close(0);
         cleanup();
      }

      protected override long RecordCount( )
      {
         pr_default.dynParam(1, new Object[]{ new Object[]{
                                              AV10SearchText ,
                                              AV5cCategoriaProductoCodigo ,
                                              AV6cProveedoresCodigo ,
                                              A2productoNombre ,
                                              A28ProductoCodigoBarras ,
                                              A5CategoriaProductoCodigo ,
                                              A23ProveedoresCodigo } ,
                                              new int[]{
                                              TypeConstants.SHORT, TypeConstants.INT, TypeConstants.SHORT, TypeConstants.INT
                                              }
         });
         lV10SearchText = StringUtil.Concat( StringUtil.RTrim( AV10SearchText), "%", "");
         lV10SearchText = StringUtil.Concat( StringUtil.RTrim( AV10SearchText), "%", "");
         /* Using cursor P00003 */
         pr_default.execute(1, new Object[] {lV10SearchText, lV10SearchText, AV5cCategoriaProductoCodigo, AV6cProveedoresCodigo});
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

      public override bool UploadEnabled( )
      {
         return true ;
      }

      public override void initialize( )
      {
         AV11GXM2RootCol = new GXBaseCollection<SdtWorkWithProducto_Producto_List_Grid1Sdt_Item>( context, "WorkWithProducto_Producto_List_Grid1Sdt.Item", "");
         lV10SearchText = "";
         A2productoNombre = "";
         A28ProductoCodigoBarras = "";
         P00002_A23ProveedoresCodigo = new int[1] ;
         P00002_A5CategoriaProductoCodigo = new short[1] ;
         P00002_A2productoNombre = new string[] {""} ;
         P00002_A28ProductoCodigoBarras = new string[] {""} ;
         P00002_A40000ProductoImagen_GXI = new string[] {""} ;
         P00002_A1ProductoCodigo = new long[1] ;
         P00002_A34ProductoImagen = new string[] {""} ;
         A40000ProductoImagen_GXI = "";
         A34ProductoImagen = "";
         AV12GXM1WorkWithProducto_Producto_List_Grid1Sdt = new SdtWorkWithProducto_Producto_List_Grid1Sdt_Item(context);
         P00003_AGRID1_nRecordCount = new long[1] ;
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithproducto_producto_list_grid1__default(),
            new Object[][] {
                new Object[] {
               P00002_A23ProveedoresCodigo, P00002_A5CategoriaProductoCodigo, P00002_A2productoNombre, P00002_A28ProductoCodigoBarras, P00002_A40000ProductoImagen_GXI, P00002_A1ProductoCodigo, P00002_A34ProductoImagen
               }
               , new Object[] {
               P00003_AGRID1_nRecordCount
               }
            }
         );
         /* GeneXus formulas. */
      }

      private short AV5cCategoriaProductoCodigo ;
      private short A5CategoriaProductoCodigo ;
      private int AV6cProveedoresCodigo ;
      private int AV7gxid ;
      private int GXPagingFrom2 ;
      private int GXPagingTo2 ;
      private int A23ProveedoresCodigo ;
      private int GXPagingCount2 ;
      private long AV8start ;
      private long AV9count ;
      private long A1ProductoCodigo ;
      private long GRID1_nRecordCount ;
      private string A2productoNombre ;
      private string A28ProductoCodigoBarras ;
      private string AV10SearchText ;
      private string lV10SearchText ;
      private string A40000ProductoImagen_GXI ;
      private string A34ProductoImagen ;
      private IGxDataStore dsDefault ;
      private GXBaseCollection<SdtWorkWithProducto_Producto_List_Grid1Sdt_Item> AV11GXM2RootCol ;
      private IDataStoreProvider pr_default ;
      private int[] P00002_A23ProveedoresCodigo ;
      private short[] P00002_A5CategoriaProductoCodigo ;
      private string[] P00002_A2productoNombre ;
      private string[] P00002_A28ProductoCodigoBarras ;
      private string[] P00002_A40000ProductoImagen_GXI ;
      private long[] P00002_A1ProductoCodigo ;
      private string[] P00002_A34ProductoImagen ;
      private SdtWorkWithProducto_Producto_List_Grid1Sdt_Item AV12GXM1WorkWithProducto_Producto_List_Grid1Sdt ;
      private long[] P00003_AGRID1_nRecordCount ;
      private GXBaseCollection<SdtWorkWithProducto_Producto_List_Grid1Sdt_Item> aP6_GXM2RootCol ;
   }

   public class workwithproducto_producto_list_grid1__default : DataStoreHelperBase, IDataStoreHelper
   {
      protected Object[] conditional_P00002( IGxContext context ,
                                             string AV10SearchText ,
                                             short AV5cCategoriaProductoCodigo ,
                                             int AV6cProveedoresCodigo ,
                                             string A2productoNombre ,
                                             string A28ProductoCodigoBarras ,
                                             short A5CategoriaProductoCodigo ,
                                             int A23ProveedoresCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int1 = new short[7];
         Object[] GXv_Object2 = new Object[2];
         string sSelectString;
         string sFromString;
         string sOrderString;
         sSelectString = " [ProveedoresCodigo], [CategoriaProductoCodigo], [productoNombre], [ProductoCodigoBarras], [ProductoImagen_GXI], [ProductoCodigo], [ProductoImagen]";
         sFromString = " FROM [Producto]";
         sOrderString = "";
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV10SearchText)) )
         {
            AddWhere(sWhereString, "(UPPER([productoNombre]) like '%' + UPPER(@lV10SearchText) or UPPER([ProductoCodigoBarras]) like '%' + UPPER(@lV10SearchText))");
         }
         else
         {
            GXv_int1[0] = 1;
            GXv_int1[1] = 1;
         }
         if ( ! (0==AV5cCategoriaProductoCodigo) )
         {
            AddWhere(sWhereString, "([CategoriaProductoCodigo] = @AV5cCategoriaProductoCodigo)");
         }
         else
         {
            GXv_int1[2] = 1;
         }
         if ( ! (0==AV6cProveedoresCodigo) )
         {
            AddWhere(sWhereString, "([ProveedoresCodigo] = @AV6cProveedoresCodigo)");
         }
         else
         {
            GXv_int1[3] = 1;
         }
         sOrderString += " ORDER BY [productoNombre]";
         scmdbuf = "SELECT " + sSelectString + sFromString + sWhereString + sOrderString + "" + " OFFSET " + "@GXPagingFrom2" + " ROWS FETCH NEXT CAST((SELECT CASE WHEN " + "@GXPagingTo2" + " > 0 THEN " + "@GXPagingTo2" + " ELSE 1e9 END) AS INTEGER) ROWS ONLY";
         GXv_Object2[0] = scmdbuf;
         GXv_Object2[1] = GXv_int1;
         return GXv_Object2 ;
      }

      protected Object[] conditional_P00003( IGxContext context ,
                                             string AV10SearchText ,
                                             short AV5cCategoriaProductoCodigo ,
                                             int AV6cProveedoresCodigo ,
                                             string A2productoNombre ,
                                             string A28ProductoCodigoBarras ,
                                             short A5CategoriaProductoCodigo ,
                                             int A23ProveedoresCodigo )
      {
         System.Text.StringBuilder sWhereString = new System.Text.StringBuilder();
         string scmdbuf;
         short[] GXv_int3 = new short[4];
         Object[] GXv_Object4 = new Object[2];
         scmdbuf = "SELECT COUNT(*) FROM [Producto]";
         if ( ! String.IsNullOrEmpty(StringUtil.RTrim( AV10SearchText)) )
         {
            AddWhere(sWhereString, "(UPPER([productoNombre]) like '%' + UPPER(@lV10SearchText) or UPPER([ProductoCodigoBarras]) like '%' + UPPER(@lV10SearchText))");
         }
         else
         {
            GXv_int3[0] = 1;
            GXv_int3[1] = 1;
         }
         if ( ! (0==AV5cCategoriaProductoCodigo) )
         {
            AddWhere(sWhereString, "([CategoriaProductoCodigo] = @AV5cCategoriaProductoCodigo)");
         }
         else
         {
            GXv_int3[2] = 1;
         }
         if ( ! (0==AV6cProveedoresCodigo) )
         {
            AddWhere(sWhereString, "([ProveedoresCodigo] = @AV6cProveedoresCodigo)");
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
                     return conditional_P00002(context, (string)dynConstraints[0] , (short)dynConstraints[1] , (int)dynConstraints[2] , (string)dynConstraints[3] , (string)dynConstraints[4] , (short)dynConstraints[5] , (int)dynConstraints[6] );
               case 1 :
                     return conditional_P00003(context, (string)dynConstraints[0] , (short)dynConstraints[1] , (int)dynConstraints[2] , (string)dynConstraints[3] , (string)dynConstraints[4] , (short)dynConstraints[5] , (int)dynConstraints[6] );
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
          new ParDef("@lV10SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV10SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@AV5cCategoriaProductoCodigo",GXType.Int16,4,0) ,
          new ParDef("@AV6cProveedoresCodigo",GXType.Int32,8,0) ,
          new ParDef("@GXPagingFrom2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0)
          };
          Object[] prmP00003;
          prmP00003 = new Object[] {
          new ParDef("@lV10SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@lV10SearchText",GXType.VarChar,1000,0) ,
          new ParDef("@AV5cCategoriaProductoCodigo",GXType.Int16,4,0) ,
          new ParDef("@AV6cProveedoresCodigo",GXType.Int32,8,0)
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
                ((string[]) buf[2])[0] = rslt.getString(3, 50);
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((string[]) buf[4])[0] = rslt.getMultimediaUri(5);
                ((long[]) buf[5])[0] = rslt.getLong(6);
                ((string[]) buf[6])[0] = rslt.getMultimediaFile(7, rslt.getVarchar(5));
                return;
             case 1 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
       }
    }

 }

}
