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
   public class workwithproducto_producto_detail : GXDataGridProcedure
   {
      public workwithproducto_producto_detail( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithproducto_producto_detail( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( long aP0_ProductoCodigo ,
                           string aP1_Gx_mode ,
                           int aP2_gxid ,
                           out SdtWorkWithProducto_Producto_DetailSdt aP3_GXM2WorkWithProducto_Producto_DetailSdt )
      {
         this.A1ProductoCodigo = aP0_ProductoCodigo;
         this.Gx_mode = aP1_Gx_mode;
         this.AV6gxid = aP2_gxid;
         this.AV11GXM2WorkWithProducto_Producto_DetailSdt = new SdtWorkWithProducto_Producto_DetailSdt(context) ;
         initialize();
         ExecuteImpl();
         aP3_GXM2WorkWithProducto_Producto_DetailSdt=this.AV11GXM2WorkWithProducto_Producto_DetailSdt;
      }

      public SdtWorkWithProducto_Producto_DetailSdt executeUdp( long aP0_ProductoCodigo ,
                                                                string aP1_Gx_mode ,
                                                                int aP2_gxid )
      {
         execute(aP0_ProductoCodigo, aP1_Gx_mode, aP2_gxid, out aP3_GXM2WorkWithProducto_Producto_DetailSdt);
         return AV11GXM2WorkWithProducto_Producto_DetailSdt ;
      }

      public void executeSubmit( long aP0_ProductoCodigo ,
                                 string aP1_Gx_mode ,
                                 int aP2_gxid ,
                                 out SdtWorkWithProducto_Producto_DetailSdt aP3_GXM2WorkWithProducto_Producto_DetailSdt )
      {
         this.A1ProductoCodigo = aP0_ProductoCodigo;
         this.Gx_mode = aP1_Gx_mode;
         this.AV6gxid = aP2_gxid;
         this.AV11GXM2WorkWithProducto_Producto_DetailSdt = new SdtWorkWithProducto_Producto_DetailSdt(context) ;
         SubmitImpl();
         aP3_GXM2WorkWithProducto_Producto_DetailSdt=this.AV11GXM2WorkWithProducto_Producto_DetailSdt;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         Gxids = "gxid_" + StringUtil.Str( (decimal)(AV6gxid), 8, 0);
         if ( StringUtil.StrCmp(Gxwebsession.Get(Gxids), "") == 0 )
         {
            if ( StringUtil.StrCmp(Gx_mode, "INS") != 0 )
            {
               /* Using cursor P00002 */
               pr_default.execute(0, new Object[] {A1ProductoCodigo});
               while ( (pr_default.getStatus(0) != 101) )
               {
                  A2productoNombre = P00002_A2productoNombre[0];
                  Gxdynprop1 = A2productoNombre;
                  Gxdynprop += ((StringUtil.StrCmp(Gxdynprop, "")==0) ? "" : ", ") + "[\"Form\",\"Caption\",\"" + StringUtil.JSONEncode( Gxdynprop1) + "\"]";
                  /* Exiting from a For First loop. */
                  if (true) break;
               }
               SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
               pr_default.close(0);
            }
            Gxwebsession.Set(Gxids, "true");
         }
         AV11GXM2WorkWithProducto_Producto_DetailSdt.gxTpr_Gxdynprop = "[ "+Gxdynprop+" ]";
         Gxdynprop = "";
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

      public override void initialize( )
      {
         AV11GXM2WorkWithProducto_Producto_DetailSdt = new SdtWorkWithProducto_Producto_DetailSdt(context);
         Gxids = "";
         Gxwebsession = context.GetSession();
         P00002_A1ProductoCodigo = new long[1] ;
         P00002_A2productoNombre = new string[] {""} ;
         A2productoNombre = "";
         Gxdynprop1 = "";
         Gxdynprop = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithproducto_producto_detail__default(),
            new Object[][] {
                new Object[] {
               P00002_A1ProductoCodigo, P00002_A2productoNombre
               }
            }
         );
         /* GeneXus formulas. */
      }

      private int AV6gxid ;
      private long A1ProductoCodigo ;
      private string Gx_mode ;
      private string Gxids ;
      private string A2productoNombre ;
      private string Gxdynprop1 ;
      private string Gxdynprop ;
      private IGxSession Gxwebsession ;
      private IGxDataStore dsDefault ;
      private SdtWorkWithProducto_Producto_DetailSdt AV11GXM2WorkWithProducto_Producto_DetailSdt ;
      private IDataStoreProvider pr_default ;
      private long[] P00002_A1ProductoCodigo ;
      private string[] P00002_A2productoNombre ;
      private SdtWorkWithProducto_Producto_DetailSdt aP3_GXM2WorkWithProducto_Producto_DetailSdt ;
   }

   public class workwithproducto_producto_detail__default : DataStoreHelperBase, IDataStoreHelper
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
              new CursorDef("P00002", "SELECT [ProductoCodigo], [productoNombre] FROM [Producto] WHERE [ProductoCodigo] = @ProductoCodigo ORDER BY [ProductoCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00002,1, GxCacheFrequency.OFF ,false,true )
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
                ((string[]) buf[1])[0] = rslt.getString(2, 50);
                return;
       }
    }

 }

}
