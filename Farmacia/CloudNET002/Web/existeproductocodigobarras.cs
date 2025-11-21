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
   public class existeproductocodigobarras : GXProcedure
   {
      public existeproductocodigobarras( )
      {
         context = new GxContext(  );
         DataStoreUtil.LoadDataStores( context);
         dsDefault = context.GetDataStore("Default");
         IsMain = true;
         context.SetDefaultTheme("Farmacia", true);
      }

      public existeproductocodigobarras( IGxContext context )
      {
         this.context = context;
         IsMain = false;
         dsDefault = context.GetDataStore("Default");
      }

      public void execute( string aP0_CodigoBarras ,
                           long aP1_Codigo ,
                           out short aP2_Existe )
      {
         this.AV8CodigoBarras = aP0_CodigoBarras;
         this.AV9Codigo = aP1_Codigo;
         this.AV10Existe = 0 ;
         initialize();
         ExecuteImpl();
         aP2_Existe=this.AV10Existe;
      }

      public short executeUdp( string aP0_CodigoBarras ,
                               long aP1_Codigo )
      {
         execute(aP0_CodigoBarras, aP1_Codigo, out aP2_Existe);
         return AV10Existe ;
      }

      public void executeSubmit( string aP0_CodigoBarras ,
                                 long aP1_Codigo ,
                                 out short aP2_Existe )
      {
         this.AV8CodigoBarras = aP0_CodigoBarras;
         this.AV9Codigo = aP1_Codigo;
         this.AV10Existe = 0 ;
         SubmitImpl();
         aP2_Existe=this.AV10Existe;
      }

      protected override void ExecutePrivate( )
      {
         /* GeneXus formulas */
         /* Output device settings */
         AV10Existe = 0;
         /* Optimized group. */
         /* Using cursor P000G2 */
         pr_default.execute(0, new Object[] {AV9Codigo, AV8CodigoBarras});
         cV10Existe = P000G2_AV10Existe[0];
         pr_default.close(0);
         AV10Existe = (short)(AV10Existe+cV10Existe*1);
         /* End optimized group. */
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
         P000G2_AV10Existe = new short[1] ;
         pr_default = new DataStoreProvider(context, new GeneXus.Programs.existeproductocodigobarras__default(),
            new Object[][] {
                new Object[] {
               P000G2_AV10Existe
               }
            }
         );
         /* GeneXus formulas. */
      }

      private short AV10Existe ;
      private short cV10Existe ;
      private long AV9Codigo ;
      private string AV8CodigoBarras ;
      private IGxDataStore dsDefault ;
      private IDataStoreProvider pr_default ;
      private short[] P000G2_AV10Existe ;
      private short aP2_Existe ;
   }

   public class existeproductocodigobarras__default : DataStoreHelperBase, IDataStoreHelper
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
          Object[] prmP000G2;
          prmP000G2 = new Object[] {
          new ParDef("@AV9Codigo",GXType.Decimal,10,0) ,
          new ParDef("@AV8CodigoBarras",GXType.NChar,30,0)
          };
          def= new CursorDef[] {
              new CursorDef("P000G2", "SELECT COUNT(*) FROM [Producto] WHERE ([ProductoCodigo] <> @AV9Codigo) AND ([ProductoCodigoBarras] = @AV8CodigoBarras) ",false, GxErrorMask.GX_NOMASK | GxErrorMask.GX_MASKLOOPLOCK, false, this,prmP000G2,1, GxCacheFrequency.OFF ,true,false )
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
                return;
       }
    }

 }

}
