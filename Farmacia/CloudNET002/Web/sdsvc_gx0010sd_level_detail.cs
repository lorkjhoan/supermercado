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
   public class sdsvc_gx0010sd_level_detail : GXProcedure
   {
      public sdsvc_gx0010sd_level_detail( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
      }

      public sdsvc_gx0010sd_level_detail( IGxContext context )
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
         /* AfterFilterCategoriaProductoCodigo Routine */
         returnInSub = false;
         /* Using cursor SDSVC_GX002 */
         pr_default.execute(0, new Object[] {AV1Pmpt_categoriaproductocodigo});
         while ( (pr_default.getStatus(0) != 101) )
         {
            A5CategoriaProductoCodigo = SDSVC_GX002_A5CategoriaProductoCodigo[0];
            A6CategoriaProductoNombre = SDSVC_GX002_A6CategoriaProductoNombre[0];
            AV2Pmpt_categoriaproductonombre = A6CategoriaProductoNombre;
            /* Exiting from a For First loop. */
            if (true) break;
         }
         pr_default.close(0);
      }

      protected void S121( )
      {
         /* AfterFilterProveedoresCodigo Routine */
         returnInSub = false;
         /* Using cursor SDSVC_GX003 */
         pr_default.execute(1, new Object[] {AV3Pmpt_proveedorescodigo});
         while ( (pr_default.getStatus(1) != 101) )
         {
            A23ProveedoresCodigo = SDSVC_GX003_A23ProveedoresCodigo[0];
            A24ProveedoresNombre = SDSVC_GX003_A24ProveedoresNombre[0];
            AV4Pmpt_proveedoresnombre = A24ProveedoresNombre;
            /* Exiting from a For First loop. */
            if (true) break;
         }
         pr_default.close(1);
      }

      public GxUnknownObjectCollection AfterFilterCategoriaProductoCodigo( short A5CategoriaProductoCodigo )
      {
         initialize();
         AV1Pmpt_categoriaproductocodigo = A5CategoriaProductoCodigo;
         /* Execute user subroutine: AfterFilterCategoriaProductoCodigo */
         S111 ();
         GxUnknownObjectCollection gxjsonarray = new GxUnknownObjectCollection();
         gxjsonarray.Add(StringUtil.RTrim( AV2Pmpt_categoriaproductonombre));
         /* End function AfterFilterCategoriaProductoCodigo */
         return gxjsonarray ;
      }

      public GxUnknownObjectCollection AfterFilterProveedoresCodigo( int A23ProveedoresCodigo )
      {
         initialize();
         AV3Pmpt_proveedorescodigo = A23ProveedoresCodigo;
         /* Execute user subroutine: AfterFilterProveedoresCodigo */
         S121 ();
         GxUnknownObjectCollection gxjsonarray = new GxUnknownObjectCollection();
         gxjsonarray.Add(StringUtil.RTrim( AV4Pmpt_proveedoresnombre));
         /* End function AfterFilterProveedoresCodigo */
         return gxjsonarray ;
      }

      public override void cleanup( )
      {
         CloseCursors();
      }

      public override void initialize( )
      {
         SDSVC_GX002_A5CategoriaProductoCodigo = new short[1] ;
         SDSVC_GX002_A6CategoriaProductoNombre = new string[] {""} ;
         A6CategoriaProductoNombre = "";
         AV2Pmpt_categoriaproductonombre = "";
         SDSVC_GX003_A23ProveedoresCodigo = new int[1] ;
         SDSVC_GX003_A24ProveedoresNombre = new string[] {""} ;
         A24ProveedoresNombre = "";
         AV4Pmpt_proveedoresnombre = "";
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.sdsvc_gx0010sd_level_detail__default(),
            new Object[][] {
                new Object[] {
               SDSVC_GX002_A5CategoriaProductoCodigo, SDSVC_GX002_A6CategoriaProductoNombre
               }
               , new Object[] {
               SDSVC_GX003_A23ProveedoresCodigo, SDSVC_GX003_A24ProveedoresNombre
               }
            }
         );
         /* GeneXus formulas. */
      }

      protected short AV1Pmpt_categoriaproductocodigo ;
      protected short A5CategoriaProductoCodigo ;
      protected int AV3Pmpt_proveedorescodigo ;
      protected int A23ProveedoresCodigo ;
      protected string A6CategoriaProductoNombre ;
      protected string AV2Pmpt_categoriaproductonombre ;
      protected string A24ProveedoresNombre ;
      protected string AV4Pmpt_proveedoresnombre ;
      protected bool returnInSub ;
      protected IGxDataStore dsDefault ;
      protected IDataStoreProvider pr_default ;
      protected short[] SDSVC_GX002_A5CategoriaProductoCodigo ;
      protected string[] SDSVC_GX002_A6CategoriaProductoNombre ;
      protected int[] SDSVC_GX003_A23ProveedoresCodigo ;
      protected string[] SDSVC_GX003_A24ProveedoresNombre ;
   }

   public class sdsvc_gx0010sd_level_detail__default : DataStoreHelperBase, IDataStoreHelper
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
          Object[] prmSDSVC_GX002;
          prmSDSVC_GX002 = new Object[] {
          new ParDef("@AV1Pmpt_categoriaproductocodigo",GXType.Int16,4,0)
          };
          Object[] prmSDSVC_GX003;
          prmSDSVC_GX003 = new Object[] {
          new ParDef("@AV3Pmpt_proveedorescodigo",GXType.Int32,8,0)
          };
          def= new CursorDef[] {
              new CursorDef("SDSVC_GX002", "SELECT [CategoriaProductoCodigo], [CategoriaProductoNombre] FROM [CategoriaProducto] WHERE [CategoriaProductoCodigo] = @AV1Pmpt_categoriaproductocodigo ORDER BY [CategoriaProductoCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmSDSVC_GX002,1, GxCacheFrequency.OFF ,false,true )
             ,new CursorDef("SDSVC_GX003", "SELECT [ProveedoresCodigo], [ProveedoresNombre] FROM [Proveedores] WHERE [ProveedoresCodigo] = @AV3Pmpt_proveedorescodigo ORDER BY [ProveedoresCodigo] ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmSDSVC_GX003,1, GxCacheFrequency.OFF ,false,true )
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
             case 1 :
                ((int[]) buf[0])[0] = rslt.getInt(1);
                ((string[]) buf[1])[0] = rslt.getString(2, 30);
                return;
       }
    }

 }

}
