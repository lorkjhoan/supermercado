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
   public class workwithcategoriaproducto_categoriaproducto_section_producto_grid1 : GXDataGridProcedure
   {
      public workwithcategoriaproducto_categoriaproducto_section_producto_grid1( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithcategoriaproducto_categoriaproducto_section_producto_grid1( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( short aP0_CategoriaProductoCodigo ,
                           long aP1_start ,
                           long aP2_count ,
                           int aP3_gxid ,
                           out GXBaseCollection<SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item> aP4_GXM2RootCol )
      {
         this.A5CategoriaProductoCodigo = aP0_CategoriaProductoCodigo;
         this.AV7start = aP1_start;
         this.AV8count = aP2_count;
         this.AV6gxid = aP3_gxid;
         this.AV9GXM2RootCol = new GXBaseCollection<SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item>( context, "WorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt.Item", "") ;
         initialize();
         ExecuteImpl();
         aP4_GXM2RootCol=this.AV9GXM2RootCol;
      }

      public GXBaseCollection<SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item> executeUdp( short aP0_CategoriaProductoCodigo ,
                                                                                                                         long aP1_start ,
                                                                                                                         long aP2_count ,
                                                                                                                         int aP3_gxid )
      {
         execute(aP0_CategoriaProductoCodigo, aP1_start, aP2_count, aP3_gxid, out aP4_GXM2RootCol);
         return AV9GXM2RootCol ;
      }

      public void executeSubmit( short aP0_CategoriaProductoCodigo ,
                                 long aP1_start ,
                                 long aP2_count ,
                                 int aP3_gxid ,
                                 out GXBaseCollection<SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item> aP4_GXM2RootCol )
      {
         this.A5CategoriaProductoCodigo = aP0_CategoriaProductoCodigo;
         this.AV7start = aP1_start;
         this.AV8count = aP2_count;
         this.AV6gxid = aP3_gxid;
         this.AV9GXM2RootCol = new GXBaseCollection<SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item>( context, "WorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt.Item", "") ;
         SubmitImpl();
         aP4_GXM2RootCol=this.AV9GXM2RootCol;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         GXPagingFrom2 = (int)(GetPaginationStart( AV7start, AV8count));
         GXPagingTo2 = (int)(((AV8count==0) ? 0 : AV8count+1));
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {A5CategoriaProductoCodigo, GXPagingFrom2, GXPagingTo2});
         while ( ( (pr_default.getStatus(0) != 101) ) && ( ( GXPagingTo2 == 0 ) || ( GXPagingCount2 < GXPagingTo2 - 1 ) ) )
         {
            A40000ProductoImagen_GXI = P00002_A40000ProductoImagen_GXI[0];
            A1ProductoCodigo = P00002_A1ProductoCodigo[0];
            A2productoNombre = P00002_A2productoNombre[0];
            A34ProductoImagen = P00002_A34ProductoImagen[0];
            GXPagingCount2 = (int)(GXPagingCount2+1);
            AV10GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt = new SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item(context);
            AV9GXM2RootCol.Add(AV10GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt, 0);
            AV10GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt.gxTpr_Productocodigo = A1ProductoCodigo;
            AV10GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt.gxTpr_Productoimagen = A34ProductoImagen;
            AV10GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt.gxTpr_Productoimagen_gxi = A40000ProductoImagen_GXI;
            AV10GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt.gxTpr_Productonombre = A2productoNombre;
            pr_default.readNext(0);
         }
         SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
         pr_default.close(0);
         cleanup();
      }

      protected override long RecordCount( )
      {
         /* Using cursor P00003 */
         pr_default.execute(1, new Object[] {A5CategoriaProductoCodigo});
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
         AV9GXM2RootCol = new GXBaseCollection<SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item>( context, "WorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt.Item", "");
         P00002_A5CategoriaProductoCodigo = new short[1] ;
         P00002_A40000ProductoImagen_GXI = new string[] {""} ;
         P00002_A1ProductoCodigo = new long[1] ;
         P00002_A2productoNombre = new string[] {""} ;
         P00002_A34ProductoImagen = new string[] {""} ;
         A40000ProductoImagen_GXI = "";
         A2productoNombre = "";
         A34ProductoImagen = "";
         AV10GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt = new SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item(context);
         P00003_AGRID1_nRecordCount = new long[1] ;
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithcategoriaproducto_categoriaproducto_section_producto_grid1__default(),
            new Object[][] {
                new Object[] {
               P00002_A5CategoriaProductoCodigo, P00002_A40000ProductoImagen_GXI, P00002_A1ProductoCodigo, P00002_A2productoNombre, P00002_A34ProductoImagen
               }
               , new Object[] {
               P00003_AGRID1_nRecordCount
               }
            }
         );
         /* GeneXus formulas. */
      }

      private short A5CategoriaProductoCodigo ;
      private int AV6gxid ;
      private int GXPagingFrom2 ;
      private int GXPagingTo2 ;
      private int GXPagingCount2 ;
      private long AV7start ;
      private long AV8count ;
      private long A1ProductoCodigo ;
      private long GRID1_nRecordCount ;
      private string A2productoNombre ;
      private string A40000ProductoImagen_GXI ;
      private string A34ProductoImagen ;
      private IGxDataStore dsDefault ;
      private GXBaseCollection<SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item> AV9GXM2RootCol ;
      private IDataStoreProvider pr_default ;
      private short[] P00002_A5CategoriaProductoCodigo ;
      private string[] P00002_A40000ProductoImagen_GXI ;
      private long[] P00002_A1ProductoCodigo ;
      private string[] P00002_A2productoNombre ;
      private string[] P00002_A34ProductoImagen ;
      private SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item AV10GXM1WorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt ;
      private long[] P00003_AGRID1_nRecordCount ;
      private GXBaseCollection<SdtWorkWithCategoriaProducto_CategoriaProducto_Section_Producto_Grid1Sdt_Item> aP4_GXM2RootCol ;
   }

   public class workwithcategoriaproducto_categoriaproducto_section_producto_grid1__default : DataStoreHelperBase, IDataStoreHelper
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
          Object[] prmP00002;
          prmP00002 = new Object[] {
          new ParDef("@CategoriaProductoCodigo",GXType.Int16,4,0) ,
          new ParDef("@GXPagingFrom2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0)
          };
          Object[] prmP00003;
          prmP00003 = new Object[] {
          new ParDef("@CategoriaProductoCodigo",GXType.Int16,4,0)
          };
          def= new CursorDef[] {
              new CursorDef("P00002", "SELECT [CategoriaProductoCodigo], [ProductoImagen_GXI], [ProductoCodigo], [productoNombre], [ProductoImagen] FROM [Producto] WHERE [CategoriaProductoCodigo] = @CategoriaProductoCodigo ORDER BY [CategoriaProductoCodigo]  OFFSET @GXPagingFrom2 ROWS FETCH NEXT CAST((SELECT CASE WHEN @GXPagingTo2 > 0 THEN @GXPagingTo2 ELSE 1e9 END) AS INTEGER) ROWS ONLY",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00002,100, GxCacheFrequency.OFF ,false,false )
             ,new CursorDef("P00003", "SELECT COUNT(*) FROM [Producto] WHERE [CategoriaProductoCodigo] = @CategoriaProductoCodigo ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00003,1, GxCacheFrequency.OFF ,false,false )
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
                ((short[]) buf[0])[0] = rslt.getShort(1);
                ((string[]) buf[1])[0] = rslt.getMultimediaUri(2);
                ((long[]) buf[2])[0] = rslt.getLong(3);
                ((string[]) buf[3])[0] = rslt.getString(4, 50);
                ((string[]) buf[4])[0] = rslt.getMultimediaFile(5, rslt.getVarchar(2));
                return;
             case 1 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
       }
    }

 }

}
