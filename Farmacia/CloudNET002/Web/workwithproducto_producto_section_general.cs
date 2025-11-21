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
   public class workwithproducto_producto_section_general : GXDataGridProcedure
   {
      public workwithproducto_producto_section_general( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithproducto_producto_section_general( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( long aP0_ProductoCodigo ,
                           int aP1_gxid ,
                           out SdtWorkWithProducto_Producto_Section_GeneralSdt aP2_GXM1WorkWithProducto_Producto_Section_GeneralSdt )
      {
         this.A1ProductoCodigo = aP0_ProductoCodigo;
         this.AV6gxid = aP1_gxid;
         this.AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt = new SdtWorkWithProducto_Producto_Section_GeneralSdt(context) ;
         initialize();
         ExecuteImpl();
         aP2_GXM1WorkWithProducto_Producto_Section_GeneralSdt=this.AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt;
      }

      public SdtWorkWithProducto_Producto_Section_GeneralSdt executeUdp( long aP0_ProductoCodigo ,
                                                                         int aP1_gxid )
      {
         execute(aP0_ProductoCodigo, aP1_gxid, out aP2_GXM1WorkWithProducto_Producto_Section_GeneralSdt);
         return AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt ;
      }

      public void executeSubmit( long aP0_ProductoCodigo ,
                                 int aP1_gxid ,
                                 out SdtWorkWithProducto_Producto_Section_GeneralSdt aP2_GXM1WorkWithProducto_Producto_Section_GeneralSdt )
      {
         this.A1ProductoCodigo = aP0_ProductoCodigo;
         this.AV6gxid = aP1_gxid;
         this.AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt = new SdtWorkWithProducto_Producto_Section_GeneralSdt(context) ;
         SubmitImpl();
         aP2_GXM1WorkWithProducto_Producto_Section_GeneralSdt=this.AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         /* Using cursor P00002 */
         pr_default.execute(0, new Object[] {A1ProductoCodigo});
         while ( (pr_default.getStatus(0) != 101) )
         {
            A40000ProductoImagen_GXI = P00002_A40000ProductoImagen_GXI[0];
            A2productoNombre = P00002_A2productoNombre[0];
            A28ProductoCodigoBarras = P00002_A28ProductoCodigoBarras[0];
            A3ProductoPrecio = P00002_A3ProductoPrecio[0];
            A4ProductoCantidad = P00002_A4ProductoCantidad[0];
            A5CategoriaProductoCodigo = P00002_A5CategoriaProductoCodigo[0];
            A6CategoriaProductoNombre = P00002_A6CategoriaProductoNombre[0];
            A23ProveedoresCodigo = P00002_A23ProveedoresCodigo[0];
            A24ProveedoresNombre = P00002_A24ProveedoresNombre[0];
            A34ProductoImagen = P00002_A34ProductoImagen[0];
            A6CategoriaProductoNombre = P00002_A6CategoriaProductoNombre[0];
            A24ProveedoresNombre = P00002_A24ProveedoresNombre[0];
            AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt.gxTpr_Productocodigo = A1ProductoCodigo;
            AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt.gxTpr_Productonombre = A2productoNombre;
            AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt.gxTpr_Productocodigobarras = A28ProductoCodigoBarras;
            AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt.gxTpr_Productoprecio = A3ProductoPrecio;
            AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt.gxTpr_Productocantidad = A4ProductoCantidad;
            AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt.gxTpr_Categoriaproductocodigo = A5CategoriaProductoCodigo;
            AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt.gxTpr_Categoriaproductonombre = A6CategoriaProductoNombre;
            AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt.gxTpr_Productoimagen = A34ProductoImagen;
            AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt.gxTpr_Productoimagen_gxi = A40000ProductoImagen_GXI;
            AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt.gxTpr_Proveedorescodigo = A23ProveedoresCodigo;
            AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt.gxTpr_Proveedoresnombre = A24ProveedoresNombre;
            /* Exit For each command. Update data (if necessary), close cursors & exit. */
            if (true) break;
            /* Exiting from a For First loop. */
            if (true) break;
         }
         SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
         pr_default.close(0);
         cleanup();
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
         AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt = new SdtWorkWithProducto_Producto_Section_GeneralSdt(context);
         P00002_A1ProductoCodigo = new long[1] ;
         P00002_A40000ProductoImagen_GXI = new string[] {""} ;
         P00002_A2productoNombre = new string[] {""} ;
         P00002_A28ProductoCodigoBarras = new string[] {""} ;
         P00002_A3ProductoPrecio = new decimal[1] ;
         P00002_A4ProductoCantidad = new short[1] ;
         P00002_A5CategoriaProductoCodigo = new short[1] ;
         P00002_A6CategoriaProductoNombre = new string[] {""} ;
         P00002_A23ProveedoresCodigo = new int[1] ;
         P00002_A24ProveedoresNombre = new string[] {""} ;
         P00002_A34ProductoImagen = new string[] {""} ;
         A40000ProductoImagen_GXI = "";
         A2productoNombre = "";
         A28ProductoCodigoBarras = "";
         A6CategoriaProductoNombre = "";
         A24ProveedoresNombre = "";
         A34ProductoImagen = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithproducto_producto_section_general__default(),
            new Object[][] {
                new Object[] {
               P00002_A1ProductoCodigo, P00002_A40000ProductoImagen_GXI, P00002_A2productoNombre, P00002_A28ProductoCodigoBarras, P00002_A3ProductoPrecio, P00002_A4ProductoCantidad, P00002_A5CategoriaProductoCodigo, P00002_A6CategoriaProductoNombre, P00002_A23ProveedoresCodigo, P00002_A24ProveedoresNombre,
               P00002_A34ProductoImagen
               }
            }
         );
         /* GeneXus formulas. */
      }

      private short A4ProductoCantidad ;
      private short A5CategoriaProductoCodigo ;
      private int AV6gxid ;
      private int A23ProveedoresCodigo ;
      private long A1ProductoCodigo ;
      private decimal A3ProductoPrecio ;
      private string A2productoNombre ;
      private string A28ProductoCodigoBarras ;
      private string A6CategoriaProductoNombre ;
      private string A24ProveedoresNombre ;
      private string A40000ProductoImagen_GXI ;
      private string A34ProductoImagen ;
      private IGxDataStore dsDefault ;
      private SdtWorkWithProducto_Producto_Section_GeneralSdt AV7GXM1WorkWithProducto_Producto_Section_GeneralSdt ;
      private IDataStoreProvider pr_default ;
      private long[] P00002_A1ProductoCodigo ;
      private string[] P00002_A40000ProductoImagen_GXI ;
      private string[] P00002_A2productoNombre ;
      private string[] P00002_A28ProductoCodigoBarras ;
      private decimal[] P00002_A3ProductoPrecio ;
      private short[] P00002_A4ProductoCantidad ;
      private short[] P00002_A5CategoriaProductoCodigo ;
      private string[] P00002_A6CategoriaProductoNombre ;
      private int[] P00002_A23ProveedoresCodigo ;
      private string[] P00002_A24ProveedoresNombre ;
      private string[] P00002_A34ProductoImagen ;
      private SdtWorkWithProducto_Producto_Section_GeneralSdt aP2_GXM1WorkWithProducto_Producto_Section_GeneralSdt ;
   }

   public class workwithproducto_producto_section_general__default : DataStoreHelperBase, IDataStoreHelper
   {
      public ICursor[] getCursors( )
      {
         cursorDefinitions();
         return new Cursor[] {
          new ForEachCursor(def[0])
       };
    }

    private static CursorDef[] def;
    private void cursorDefinitions( )
    {
       if ( def == null )
       {
          Object[] prmP00002;
          prmP00002 = new Object[] {
          new ParDef("@ProductoCodigo",GXType.Decimal,10,0)
          };
          def= new CursorDef[] {
              new CursorDef("P00002", "SELECT TOP 1 T1.[ProductoCodigo], T1.[ProductoImagen_GXI], T1.[productoNombre], T1.[ProductoCodigoBarras], T1.[ProductoPrecio], T1.[ProductoCantidad], T1.[CategoriaProductoCodigo], T2.[CategoriaProductoNombre], T1.[ProveedoresCodigo], T3.[ProveedoresNombre], T1.[ProductoImagen] FROM (([Producto] T1 INNER JOIN [CategoriaProducto] T2 ON T2.[CategoriaProductoCodigo] = T1.[CategoriaProductoCodigo]) INNER JOIN [Proveedores] T3 ON T3.[ProveedoresCodigo] = T1.[ProveedoresCodigo]) WHERE T1.[ProductoCodigo] = @ProductoCodigo ORDER BY T1.[ProductoCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00002,1, GxCacheFrequency.OFF ,false,true )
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
                ((string[]) buf[1])[0] = rslt.getMultimediaUri(2);
                ((string[]) buf[2])[0] = rslt.getString(3, 50);
                ((string[]) buf[3])[0] = rslt.getString(4, 30);
                ((decimal[]) buf[4])[0] = rslt.getDecimal(5);
                ((short[]) buf[5])[0] = rslt.getShort(6);
                ((short[]) buf[6])[0] = rslt.getShort(7);
                ((string[]) buf[7])[0] = rslt.getString(8, 50);
                ((int[]) buf[8])[0] = rslt.getInt(9);
                ((string[]) buf[9])[0] = rslt.getString(10, 30);
                ((string[]) buf[10])[0] = rslt.getMultimediaFile(11, rslt.getVarchar(2));
                return;
       }
    }

 }

}
