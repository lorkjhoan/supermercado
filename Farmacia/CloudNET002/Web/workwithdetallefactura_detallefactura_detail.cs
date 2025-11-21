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
   public class workwithdetallefactura_detallefactura_detail : GXDataGridProcedure
   {
      public workwithdetallefactura_detallefactura_detail( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithdetallefactura_detallefactura_detail( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( int aP0_DetalleFacturaCodigo ,
                           string aP1_Gx_mode ,
                           int aP2_gxid ,
                           out SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt aP3_GXM2WorkWithDetalleFactura_DetalleFactura_DetailSdt )
      {
         this.A32DetalleFacturaCodigo = aP0_DetalleFacturaCodigo;
         this.Gx_mode = aP1_Gx_mode;
         this.AV6gxid = aP2_gxid;
         this.AV11GXM2WorkWithDetalleFactura_DetalleFactura_DetailSdt = new SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt(context) ;
         initialize();
         ExecuteImpl();
         aP3_GXM2WorkWithDetalleFactura_DetalleFactura_DetailSdt=this.AV11GXM2WorkWithDetalleFactura_DetalleFactura_DetailSdt;
      }

      public SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt executeUdp( int aP0_DetalleFacturaCodigo ,
                                                                            string aP1_Gx_mode ,
                                                                            int aP2_gxid )
      {
         execute(aP0_DetalleFacturaCodigo, aP1_Gx_mode, aP2_gxid, out aP3_GXM2WorkWithDetalleFactura_DetalleFactura_DetailSdt);
         return AV11GXM2WorkWithDetalleFactura_DetalleFactura_DetailSdt ;
      }

      public void executeSubmit( int aP0_DetalleFacturaCodigo ,
                                 string aP1_Gx_mode ,
                                 int aP2_gxid ,
                                 out SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt aP3_GXM2WorkWithDetalleFactura_DetalleFactura_DetailSdt )
      {
         this.A32DetalleFacturaCodigo = aP0_DetalleFacturaCodigo;
         this.Gx_mode = aP1_Gx_mode;
         this.AV6gxid = aP2_gxid;
         this.AV11GXM2WorkWithDetalleFactura_DetalleFactura_DetailSdt = new SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt(context) ;
         SubmitImpl();
         aP3_GXM2WorkWithDetalleFactura_DetalleFactura_DetailSdt=this.AV11GXM2WorkWithDetalleFactura_DetalleFactura_DetailSdt;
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
               pr_default.execute(0, new Object[] {A32DetalleFacturaCodigo});
               while ( (pr_default.getStatus(0) != 101) )
               {
                  A35DetalleFacturaCantidad = P00002_A35DetalleFacturaCantidad[0];
                  Gxdynprop1 = StringUtil.Str( (decimal)(A35DetalleFacturaCantidad), 4, 0);
                  Gxdynprop += ((StringUtil.StrCmp(Gxdynprop, "")==0) ? "" : ", ") + "[\"Form\",\"Caption\",\"" + StringUtil.JSONEncode( Gxdynprop1) + "\"]";
                  /* Exiting from a For First loop. */
                  if (true) break;
               }
               SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
               pr_default.close(0);
            }
            Gxwebsession.Set(Gxids, "true");
         }
         AV11GXM2WorkWithDetalleFactura_DetalleFactura_DetailSdt.gxTpr_Gxdynprop = "[ "+Gxdynprop+" ]";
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
         AV11GXM2WorkWithDetalleFactura_DetalleFactura_DetailSdt = new SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt(context);
         Gxids = "";
         Gxwebsession = context.GetSession();
         P00002_A32DetalleFacturaCodigo = new int[1] ;
         P00002_A35DetalleFacturaCantidad = new short[1] ;
         Gxdynprop1 = "";
         Gxdynprop = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithdetallefactura_detallefactura_detail__default(),
            new Object[][] {
                new Object[] {
               P00002_A32DetalleFacturaCodigo, P00002_A35DetalleFacturaCantidad
               }
            }
         );
         /* GeneXus formulas. */
      }

      private short A35DetalleFacturaCantidad ;
      private int A32DetalleFacturaCodigo ;
      private int AV6gxid ;
      private string Gx_mode ;
      private string Gxids ;
      private string Gxdynprop1 ;
      private string Gxdynprop ;
      private IGxSession Gxwebsession ;
      private IGxDataStore dsDefault ;
      private SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt AV11GXM2WorkWithDetalleFactura_DetalleFactura_DetailSdt ;
      private IDataStoreProvider pr_default ;
      private int[] P00002_A32DetalleFacturaCodigo ;
      private short[] P00002_A35DetalleFacturaCantidad ;
      private SdtWorkWithDetalleFactura_DetalleFactura_DetailSdt aP3_GXM2WorkWithDetalleFactura_DetalleFactura_DetailSdt ;
   }

   public class workwithdetallefactura_detallefactura_detail__default : DataStoreHelperBase, IDataStoreHelper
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
          new ParDef("@DetalleFacturaCodigo",GXType.Int32,9,0)
          };
          def= new CursorDef[] {
              new CursorDef("P00002", "SELECT [DetalleFacturaCodigo], [DetalleFacturaCantidad] FROM [DetalleFactura] WHERE [DetalleFacturaCodigo] = @DetalleFacturaCodigo ORDER BY [DetalleFacturaCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00002,1, GxCacheFrequency.OFF ,false,true )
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
                return;
       }
    }

 }

}
