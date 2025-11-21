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
   public class workwithclientes_clientes_detail : GXDataGridProcedure
   {
      public workwithclientes_clientes_detail( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public workwithclientes_clientes_detail( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( int aP0_ClientesDocumento ,
                           string aP1_Gx_mode ,
                           int aP2_gxid ,
                           out SdtWorkWithClientes_Clientes_DetailSdt aP3_GXM2WorkWithClientes_Clientes_DetailSdt )
      {
         this.A18ClientesDocumento = aP0_ClientesDocumento;
         this.Gx_mode = aP1_Gx_mode;
         this.AV6gxid = aP2_gxid;
         this.AV11GXM2WorkWithClientes_Clientes_DetailSdt = new SdtWorkWithClientes_Clientes_DetailSdt(context) ;
         initialize();
         ExecuteImpl();
         aP3_GXM2WorkWithClientes_Clientes_DetailSdt=this.AV11GXM2WorkWithClientes_Clientes_DetailSdt;
      }

      public SdtWorkWithClientes_Clientes_DetailSdt executeUdp( int aP0_ClientesDocumento ,
                                                                string aP1_Gx_mode ,
                                                                int aP2_gxid )
      {
         execute(aP0_ClientesDocumento, aP1_Gx_mode, aP2_gxid, out aP3_GXM2WorkWithClientes_Clientes_DetailSdt);
         return AV11GXM2WorkWithClientes_Clientes_DetailSdt ;
      }

      public void executeSubmit( int aP0_ClientesDocumento ,
                                 string aP1_Gx_mode ,
                                 int aP2_gxid ,
                                 out SdtWorkWithClientes_Clientes_DetailSdt aP3_GXM2WorkWithClientes_Clientes_DetailSdt )
      {
         this.A18ClientesDocumento = aP0_ClientesDocumento;
         this.Gx_mode = aP1_Gx_mode;
         this.AV6gxid = aP2_gxid;
         this.AV11GXM2WorkWithClientes_Clientes_DetailSdt = new SdtWorkWithClientes_Clientes_DetailSdt(context) ;
         SubmitImpl();
         aP3_GXM2WorkWithClientes_Clientes_DetailSdt=this.AV11GXM2WorkWithClientes_Clientes_DetailSdt;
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
               pr_default.execute(0, new Object[] {A18ClientesDocumento});
               while ( (pr_default.getStatus(0) != 101) )
               {
                  A19ClientesNombres = P00002_A19ClientesNombres[0];
                  Gxdynprop1 = A19ClientesNombres;
                  Gxdynprop += ((StringUtil.StrCmp(Gxdynprop, "")==0) ? "" : ", ") + "[\"Form\",\"Caption\",\"" + StringUtil.JSONEncode( Gxdynprop1) + "\"]";
                  /* Exiting from a For First loop. */
                  if (true) break;
               }
               SetPaginationHeaders(((pr_default.getStatus(0) == 101) ? false : true));
               pr_default.close(0);
            }
            Gxwebsession.Set(Gxids, "true");
         }
         AV11GXM2WorkWithClientes_Clientes_DetailSdt.gxTpr_Gxdynprop = "[ "+Gxdynprop+" ]";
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
         AV11GXM2WorkWithClientes_Clientes_DetailSdt = new SdtWorkWithClientes_Clientes_DetailSdt(context);
         Gxids = "";
         Gxwebsession = context.GetSession();
         P00002_A18ClientesDocumento = new int[1] ;
         P00002_A19ClientesNombres = new string[] {""} ;
         A19ClientesNombres = "";
         Gxdynprop1 = "";
         Gxdynprop = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.workwithclientes_clientes_detail__default(),
            new Object[][] {
                new Object[] {
               P00002_A18ClientesDocumento, P00002_A19ClientesNombres
               }
            }
         );
         /* GeneXus formulas. */
      }

      private int A18ClientesDocumento ;
      private int AV6gxid ;
      private string Gx_mode ;
      private string Gxids ;
      private string A19ClientesNombres ;
      private string Gxdynprop1 ;
      private string Gxdynprop ;
      private IGxSession Gxwebsession ;
      private IGxDataStore dsDefault ;
      private SdtWorkWithClientes_Clientes_DetailSdt AV11GXM2WorkWithClientes_Clientes_DetailSdt ;
      private IDataStoreProvider pr_default ;
      private int[] P00002_A18ClientesDocumento ;
      private string[] P00002_A19ClientesNombres ;
      private SdtWorkWithClientes_Clientes_DetailSdt aP3_GXM2WorkWithClientes_Clientes_DetailSdt ;
   }

   public class workwithclientes_clientes_detail__default : DataStoreHelperBase, IDataStoreHelper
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
          new ParDef("@ClientesDocumento",GXType.Int32,8,0)
          };
          def= new CursorDef[] {
              new CursorDef("P00002", "SELECT [ClientesDocumento], [ClientesNombres] FROM [Clientes] WHERE [ClientesDocumento] = @ClientesDocumento ORDER BY [ClientesDocumento] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP00002,1, GxCacheFrequency.OFF ,false,true )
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
                return;
       }
    }

 }

}
