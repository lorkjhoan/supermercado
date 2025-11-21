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
   public class workwithcategoriaproducto_categoriaproducto_detail : GXDataGridProcedure
   {
      public workwithcategoriaproducto_categoriaproducto_detail( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithcategoriaproducto_categoriaproducto_detail( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( short aP0_CategoriaProductoCodigo ,
                           string aP1_Gx_mode ,
                           int aP2_gxid ,
                           out SdtWorkWithCategoriaProducto_CategoriaProducto_DetailSdt aP3_GXM2WorkWithCategoriaProducto_CategoriaProducto_DetailSdt )
      {
         this.A5CategoriaProductoCodigo = aP0_CategoriaProductoCodigo;
         this.Gx_mode = aP1_Gx_mode;
         this.AV6gxid = aP2_gxid;
         this.AV11GXM2WorkWithCategoriaProducto_CategoriaProducto_DetailSdt = new SdtWorkWithCategoriaProducto_CategoriaProducto_DetailSdt(context) ;
         initialize();
         ExecuteImpl();
         aP3_GXM2WorkWithCategoriaProducto_CategoriaProducto_DetailSdt=this.AV11GXM2WorkWithCategoriaProducto_CategoriaProducto_DetailSdt;
      }

      public SdtWorkWithCategoriaProducto_CategoriaProducto_DetailSdt executeUdp( short aP0_CategoriaProductoCodigo ,
                                                                                  string aP1_Gx_mode ,
                                                                                  int aP2_gxid )
      {
         execute(aP0_CategoriaProductoCodigo, aP1_Gx_mode, aP2_gxid, out aP3_GXM2WorkWithCategoriaProducto_CategoriaProducto_DetailSdt);
         return AV11GXM2WorkWithCategoriaProducto_CategoriaProducto_DetailSdt ;
      }

      public void executeSubmit( short aP0_CategoriaProductoCodigo ,
                                 string aP1_Gx_mode ,
                                 int aP2_gxid ,
                                 out SdtWorkWithCategoriaProducto_CategoriaProducto_DetailSdt aP3_GXM2WorkWithCategoriaProducto_CategoriaProducto_DetailSdt )
      {
         this.A5CategoriaProductoCodigo = aP0_CategoriaProductoCodigo;
         this.Gx_mode = aP1_Gx_mode;
         this.AV6gxid = aP2_gxid;
         this.AV11GXM2WorkWithCategoriaProducto_CategoriaProducto_DetailSdt = new SdtWorkWithCategoriaProducto_CategoriaProducto_DetailSdt(context) ;
         SubmitImpl();
         aP3_GXM2WorkWithCategoriaProducto_CategoriaProducto_DetailSdt=this.AV11GXM2WorkWithCategoriaProducto_CategoriaProducto_DetailSdt;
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
               pr_default.execute(0, new Object[] {A5CategoriaProductoCodigo});
               while ( (pr_default.getStatus(0) != 101) )
               {
                  A6CategoriaProductoNombre = P00002_A6CategoriaProductoNombre[0];
                  Gxdynprop1 = A6CategoriaProductoNombre;
                  Gxdynprop += ((StringUtil.StrCmp(Gxdynprop, "")==0) ? "" : ", ") + "[\"Form\",\"Caption\",\"" + StringUtil.JSONEncode( Gxdynprop1) + "\"]";
                  /* Exiting from a For First loop. */
                  if (true) break;
               }
               SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
               pr_default.close(0);
            }
            Gxwebsession.Set(Gxids, "true");
         }
         AV11GXM2WorkWithCategoriaProducto_CategoriaProducto_DetailSdt.gxTpr_Gxdynprop = "[ "+Gxdynprop+" ]";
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
         AV11GXM2WorkWithCategoriaProducto_CategoriaProducto_DetailSdt = new SdtWorkWithCategoriaProducto_CategoriaProducto_DetailSdt(context);
         Gxids = "";
         Gxwebsession = context.GetSession();
         P00002_A5CategoriaProductoCodigo = new short[1] ;
         P00002_A6CategoriaProductoNombre = new string[] {""} ;
         A6CategoriaProductoNombre = "";
         Gxdynprop1 = "";
         Gxdynprop = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithcategoriaproducto_categoriaproducto_detail__default(),
            new Object[][] {
                new Object[] {
               P00002_A5CategoriaProductoCodigo, P00002_A6CategoriaProductoNombre
               }
            }
         );
         /* GeneXus formulas. */
      }

      private short A5CategoriaProductoCodigo ;
      private int AV6gxid ;
      private string Gx_mode ;
      private string Gxids ;
      private string A6CategoriaProductoNombre ;
      private string Gxdynprop1 ;
      private string Gxdynprop ;
      private IGxSession Gxwebsession ;
      private IGxDataStore dsDefault ;
      private SdtWorkWithCategoriaProducto_CategoriaProducto_DetailSdt AV11GXM2WorkWithCategoriaProducto_CategoriaProducto_DetailSdt ;
      private IDataStoreProvider pr_default ;
      private short[] P00002_A5CategoriaProductoCodigo ;
      private string[] P00002_A6CategoriaProductoNombre ;
      private SdtWorkWithCategoriaProducto_CategoriaProducto_DetailSdt aP3_GXM2WorkWithCategoriaProducto_CategoriaProducto_DetailSdt ;
   }

   public class workwithcategoriaproducto_categoriaproducto_detail__default : DataStoreHelperBase, IDataStoreHelper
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
          new ParDef("@CategoriaProductoCodigo",GXType.Int16,4,0)
          };
          def= new CursorDef[] {
              new CursorDef("P00002", "SELECT [CategoriaProductoCodigo], [CategoriaProductoNombre] FROM [CategoriaProducto] WHERE [CategoriaProductoCodigo] = @CategoriaProductoCodigo ORDER BY [CategoriaProductoCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00002,1, GxCacheFrequency.OFF ,false,true )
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
                ((string[]) buf[1])[0] = rslt.getString(2, 50);
                return;
       }
    }

 }

}
