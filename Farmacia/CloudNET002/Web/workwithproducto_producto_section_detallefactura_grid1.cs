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
   public class workwithproducto_producto_section_detallefactura_grid1 : GXDataGridProcedure
   {
      public workwithproducto_producto_section_detallefactura_grid1( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithproducto_producto_section_detallefactura_grid1( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( long aP0_ProductoCodigo ,
                           long aP1_start ,
                           long aP2_count ,
                           int aP3_gxid ,
                           out GXBaseCollection<SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item> aP4_GXM2RootCol )
      {
         this.A1ProductoCodigo = aP0_ProductoCodigo;
         this.AV7start = aP1_start;
         this.AV8count = aP2_count;
         this.AV6gxid = aP3_gxid;
         this.AV9GXM2RootCol = new GXBaseCollection<SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item>( context, "WorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt.Item", "") ;
         initialize();
         ExecuteImpl();
         aP4_GXM2RootCol=this.AV9GXM2RootCol;
      }

      public GXBaseCollection<SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item> executeUdp( long aP0_ProductoCodigo ,
                                                                                                             long aP1_start ,
                                                                                                             long aP2_count ,
                                                                                                             int aP3_gxid )
      {
         execute(aP0_ProductoCodigo, aP1_start, aP2_count, aP3_gxid, out aP4_GXM2RootCol);
         return AV9GXM2RootCol ;
      }

      public void executeSubmit( long aP0_ProductoCodigo ,
                                 long aP1_start ,
                                 long aP2_count ,
                                 int aP3_gxid ,
                                 out GXBaseCollection<SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item> aP4_GXM2RootCol )
      {
         this.A1ProductoCodigo = aP0_ProductoCodigo;
         this.AV7start = aP1_start;
         this.AV8count = aP2_count;
         this.AV6gxid = aP3_gxid;
         this.AV9GXM2RootCol = new GXBaseCollection<SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item>( context, "WorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt.Item", "") ;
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
         pr_default.execute(0, new Object[] {A1ProductoCodigo, GXPagingFrom2, GXPagingTo2});
         while ( ( (pr_default.getStatus(0) != 101) ) && ( ( GXPagingTo2 == 0 ) || ( GXPagingCount2 < GXPagingTo2 - 1 ) ) )
         {
            A32DetalleFacturaCodigo = P00002_A32DetalleFacturaCodigo[0];
            A35DetalleFacturaCantidad = P00002_A35DetalleFacturaCantidad[0];
            GXPagingCount2 = (int)(GXPagingCount2+1);
            AV10GXM1WorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt = new SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item(context);
            AV9GXM2RootCol.Add(AV10GXM1WorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt, 0);
            AV10GXM1WorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt.gxTpr_Detallefacturacodigo = A32DetalleFacturaCodigo;
            AV10GXM1WorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt.gxTpr_Detallefacturacantidad = A35DetalleFacturaCantidad;
            pr_default.readNext(0);
         }
         SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
         pr_default.close(0);
         cleanup();
      }

      protected override long RecordCount( )
      {
         /* Using cursor P00003 */
         pr_default.execute(1, new Object[] {A1ProductoCodigo});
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
         AV9GXM2RootCol = new GXBaseCollection<SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item>( context, "WorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt.Item", "");
         P00002_A1ProductoCodigo = new long[1] ;
         P00002_A32DetalleFacturaCodigo = new int[1] ;
         P00002_A35DetalleFacturaCantidad = new short[1] ;
         AV10GXM1WorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt = new SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item(context);
         P00003_AGRID1_nRecordCount = new long[1] ;
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithproducto_producto_section_detallefactura_grid1__default(),
            new Object[][] {
                new Object[] {
               P00002_A1ProductoCodigo, P00002_A32DetalleFacturaCodigo, P00002_A35DetalleFacturaCantidad
               }
               , new Object[] {
               P00003_AGRID1_nRecordCount
               }
            }
         );
         /* GeneXus formulas. */
      }

      private short A35DetalleFacturaCantidad ;
      private int AV6gxid ;
      private int GXPagingFrom2 ;
      private int GXPagingTo2 ;
      private int GXPagingCount2 ;
      private int A32DetalleFacturaCodigo ;
      private long A1ProductoCodigo ;
      private long AV7start ;
      private long AV8count ;
      private long GRID1_nRecordCount ;
      private IGxDataStore dsDefault ;
      private GXBaseCollection<SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item> AV9GXM2RootCol ;
      private IDataStoreProvider pr_default ;
      private long[] P00002_A1ProductoCodigo ;
      private int[] P00002_A32DetalleFacturaCodigo ;
      private short[] P00002_A35DetalleFacturaCantidad ;
      private SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item AV10GXM1WorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt ;
      private long[] P00003_AGRID1_nRecordCount ;
      private GXBaseCollection<SdtWorkWithProducto_Producto_Section_DetalleFactura_Grid1Sdt_Item> aP4_GXM2RootCol ;
   }

   public class workwithproducto_producto_section_detallefactura_grid1__default : DataStoreHelperBase, IDataStoreHelper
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
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0) ,
          new ParDef("@GXPagingFrom2",GXType.Int32,9,0) ,
          new ParDef("@GXPagingTo2",GXType.Int32,9,0)
          };
          Object[] prmP00003;
          prmP00003 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          def= new CursorDef[] {
              new CursorDef("P00002", "SELECT [ProductoCodigo], [DetalleFacturaCodigo], [DetalleFacturaCantidad] FROM [DetalleFactura] WHERE [ProductoCodigo] = @ProductoCodigo ORDER BY [ProductoCodigo]  OFFSET @GXPagingFrom2 ROWS FETCH NEXT CAST((SELECT CASE WHEN @GXPagingTo2 > 0 THEN @GXPagingTo2 ELSE 1e9 END) AS INTEGER) ROWS ONLY",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00002,100, GxCacheFrequency.OFF ,false,false )
             ,new CursorDef("P00003", "SELECT COUNT(*) FROM [DetalleFactura] WHERE [ProductoCodigo] = @ProductoCodigo ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00003,1, GxCacheFrequency.OFF ,false,false )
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
                ((short[]) buf[2])[0] = rslt.getShort(3);
                return;
             case 1 :
                ((long[]) buf[0])[0] = rslt.getLong(1);
                return;
       }
    }

 }

}
