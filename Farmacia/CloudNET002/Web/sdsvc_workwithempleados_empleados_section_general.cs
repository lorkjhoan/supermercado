using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using System.Data;
using GeneXus.Data;
using GeneXus.Data.ADO;
using GeneXus.Data.NTier;
using GeneXus.Data.NTier.ADO;
using GeneXus.Http;
using GeneXus.Procedure;
using GeneXus.XML;
using GeneXus.Search;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Xml.Serialization;
using System.Runtime.Serialization;
namespace GeneXus.Programs {
   public class sdsvc_workwithempleados_empleados_section_general : GXProcedure
   {
      public sdsvc_workwithempleados_empleados_section_general( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public sdsvc_workwithempleados_empleados_section_general( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( )
      {
         ExecuteImpl();
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         cleanup();
      }

      protected void S111( )
      {
         /* AfterAttCargosCodigo Routine */
         returnInSub = false;
         /* Using cursor SDSVC_WORK2 */
         pr_default.execute(0, new Object[] {AV1Pmpt_cargoscodigo});
         while ( (pr_default.getStatus(0) != 101) )
         {
            A17CargosCodigo = SDSVC_WORK2_A17CargosCodigo[0];
            A16CargosCargo = SDSVC_WORK2_A16CargosCargo[0];
            AV2Pmpt_cargoscargo = A16CargosCargo;
            /* Exiting from a For First loop. */
            if (true) break;
         }
         pr_default.close(0);
      }

      public GxUnknownObjectCollection AfterAttCargosCodigo( int A17CargosCodigo )
      {
         initialize();
         AV1Pmpt_cargoscodigo = A17CargosCodigo;
         /* Execute user subroutine: AfterAttCargosCodigo */
         S111 ();
         GxUnknownObjectCollection gxjsonarray = new GxUnknownObjectCollection();
         gxjsonarray.Add(StringUtil.RTrim( AV2Pmpt_cargoscargo));
         /* End function AfterAttCargosCodigo */
         return gxjsonarray ;
      }

      public override void cleanup( )
      {
         CloseCursors();
      }

      public override void initialize( )
      {
         SDSVC_WORK2_A17CargosCodigo = new int[1] ;
         SDSVC_WORK2_A16CargosCargo = new string[] {""} ;
         A16CargosCargo = "";
         AV2Pmpt_cargoscargo = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.sdsvc_workwithempleados_empleados_section_general__default(),
            new Object[][] {
                new Object[] {
               SDSVC_WORK2_A17CargosCodigo, SDSVC_WORK2_A16CargosCargo
               }
            }
         );
         /* GeneXus formulas. */
      }

      protected int AV1Pmpt_cargoscodigo ;
      protected int A17CargosCodigo ;
      protected string A16CargosCargo ;
      protected string AV2Pmpt_cargoscargo ;
      protected bool returnInSub ;
      protected IGxDataStore dsDefault ;
      protected IDataStoreProvider pr_default ;
      protected int[] SDSVC_WORK2_A17CargosCodigo ;
      protected string[] SDSVC_WORK2_A16CargosCargo ;
   }

   public class sdsvc_workwithempleados_empleados_section_general__default : DataStoreHelperBase, IDataStoreHelper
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
          Object[] prmSDSVC_WORK2;
          prmSDSVC_WORK2 = new Object[] {
          new ParDef("@AV1Pmpt_cargoscodigo",GXType.Int32,8,0)
          };
          def= new CursorDef[] {
              new CursorDef("SDSVC_WORK2", "SELECT [CargosCodigo], [CargosCargo] FROM [Cargos] WHERE [CargosCodigo] = @AV1Pmpt_cargoscodigo ORDER BY [CargosCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmSDSVC_WORK2,1, GxCacheFrequency.OFF ,false,true )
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
