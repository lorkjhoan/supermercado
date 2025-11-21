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
   public class sdsvc_workwithfacturas_facturas_section_general : GXProcedure
   {
      public sdsvc_workwithfacturas_facturas_section_general( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public sdsvc_workwithfacturas_facturas_section_general( IGxContext context )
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
         /* AfterAttClientesDocumento Routine */
         returnInSub = false;
         /* Using cursor SDSVC_WORK2 */
         pr_default.execute(0, new Object[] {AV1Pmpt_clientesdocumento});
         while ( (pr_default.getStatus(0) != 101) )
         {
            A18ClientesDocumento = SDSVC_WORK2_A18ClientesDocumento[0];
            A19ClientesNombres = SDSVC_WORK2_A19ClientesNombres[0];
            AV2Pmpt_clientesnombres = A19ClientesNombres;
            /* Exiting from a For First loop. */
            if (true) break;
         }
         pr_default.close(0);
      }

      protected void S121( )
      {
         /* AfterAttEmpleadosCodigo Routine */
         returnInSub = false;
         /* Using cursor SDSVC_WORK3 */
         pr_default.execute(1, new Object[] {AV3Pmpt_empleadoscodigo});
         while ( (pr_default.getStatus(1) != 101) )
         {
            A12EmpleadosCodigo = SDSVC_WORK3_A12EmpleadosCodigo[0];
            A13EmpleadosNombres = SDSVC_WORK3_A13EmpleadosNombres[0];
            AV4Pmpt_empleadosnombres = A13EmpleadosNombres;
            /* Exiting from a For First loop. */
            if (true) break;
         }
         pr_default.close(1);
      }

      public GxUnknownObjectCollection AfterAttClientesDocumento( int A18ClientesDocumento )
      {
         initialize();
         AV1Pmpt_clientesdocumento = A18ClientesDocumento;
         /* Execute user subroutine: AfterAttClientesDocumento */
         S111 ();
         GxUnknownObjectCollection gxjsonarray = new GxUnknownObjectCollection();
         gxjsonarray.Add(StringUtil.RTrim( AV2Pmpt_clientesnombres));
         /* End function AfterAttClientesDocumento */
         return gxjsonarray ;
      }

      public GxUnknownObjectCollection AfterAttEmpleadosCodigo( int A12EmpleadosCodigo )
      {
         initialize();
         AV3Pmpt_empleadoscodigo = A12EmpleadosCodigo;
         /* Execute user subroutine: AfterAttEmpleadosCodigo */
         S121 ();
         GxUnknownObjectCollection gxjsonarray = new GxUnknownObjectCollection();
         gxjsonarray.Add(StringUtil.RTrim( AV4Pmpt_empleadosnombres));
         /* End function AfterAttEmpleadosCodigo */
         return gxjsonarray ;
      }

      public override void cleanup( )
      {
         CloseCursors();
      }

      public override void initialize( )
      {
         SDSVC_WORK2_A18ClientesDocumento = new int[1] ;
         SDSVC_WORK2_A19ClientesNombres = new string[] {""} ;
         A19ClientesNombres = "";
         AV2Pmpt_clientesnombres = "";
         SDSVC_WORK3_A12EmpleadosCodigo = new int[1] ;
         SDSVC_WORK3_A13EmpleadosNombres = new string[] {""} ;
         A13EmpleadosNombres = "";
         AV4Pmpt_empleadosnombres = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.sdsvc_workwithfacturas_facturas_section_general__default(),
            new Object[][] {
                new Object[] {
               SDSVC_WORK2_A18ClientesDocumento, SDSVC_WORK2_A19ClientesNombres
               }
               , new Object[] {
               SDSVC_WORK3_A12EmpleadosCodigo, SDSVC_WORK3_A13EmpleadosNombres
               }
            }
         );
         /* GeneXus formulas. */
      }

      protected int AV1Pmpt_clientesdocumento ;
      protected int A18ClientesDocumento ;
      protected int AV3Pmpt_empleadoscodigo ;
      protected int A12EmpleadosCodigo ;
      protected string A19ClientesNombres ;
      protected string AV2Pmpt_clientesnombres ;
      protected string A13EmpleadosNombres ;
      protected string AV4Pmpt_empleadosnombres ;
      protected bool returnInSub ;
      protected IGxDataStore dsDefault ;
      protected IDataStoreProvider pr_default ;
      protected int[] SDSVC_WORK2_A18ClientesDocumento ;
      protected string[] SDSVC_WORK2_A19ClientesNombres ;
      protected int[] SDSVC_WORK3_A12EmpleadosCodigo ;
      protected string[] SDSVC_WORK3_A13EmpleadosNombres ;
   }

   public class sdsvc_workwithfacturas_facturas_section_general__default : DataStoreHelperBase, IDataStoreHelper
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
          Object[] prmSDSVC_WORK2;
          prmSDSVC_WORK2 = new Object[] {
          new ParDef("@AV1Pmpt_clientesdocumento",GXType.Int32,8,0)
          };
          Object[] prmSDSVC_WORK3;
          prmSDSVC_WORK3 = new Object[] {
          new ParDef("@AV3Pmpt_empleadoscodigo",GXType.Int32,8,0)
          };
          def= new CursorDef[] {
              new CursorDef("SDSVC_WORK2", "SELECT [ClientesDocumento], [ClientesNombres] FROM [Clientes] WHERE [ClientesDocumento] = @AV1Pmpt_clientesdocumento ORDER BY [ClientesDocumento] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmSDSVC_WORK2,1, GxCacheFrequency.OFF ,false,true )
             ,new CursorDef("SDSVC_WORK3", "SELECT [EmpleadosCodigo], [EmpleadosNombres] FROM [Empleados] WHERE [EmpleadosCodigo] = @AV3Pmpt_empleadoscodigo ORDER BY [EmpleadosCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmSDSVC_WORK3,1, GxCacheFrequency.OFF ,false,true )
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
             case 1 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                return;
       }
    }

 }

}
