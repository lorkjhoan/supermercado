using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using GeneXus.Data.ADO;
using GeneXus.Data.NTier;
using GeneXus.Data.NTier.ADO;
using GeneXus.XML;
using GeneXus.Search;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Xml.Serialization;
namespace GeneXus.Programs {
   public class GxFullTextSearchReindexer
   {
      public static int Reindex( IGxContext context )
      {
         GxSilentTrnSdt obj;
         IGxSilentTrn trn;
         bool result;
         obj = new SdtCargos(context);
         trn = obj.getTransaction();
         result = trn.Reindex();
         obj = new SdtCategoriaProducto(context);
         trn = obj.getTransaction();
         result = trn.Reindex();
         obj = new SdtProveedores(context);
         trn = obj.getTransaction();
         result = trn.Reindex();
         obj = new SdtEmpleados(context);
         trn = obj.getTransaction();
         result = trn.Reindex();
         obj = new SdtClientes(context);
         trn = obj.getTransaction();
         result = trn.Reindex();
         obj = new SdtProducto(context);
         trn = obj.getTransaction();
         result = trn.Reindex();
         obj = new SdtFacturas(context);
         trn = obj.getTransaction();
         result = trn.Reindex();
         obj = new SdtDetalleFactura(context);
         trn = obj.getTransaction();
         result = trn.Reindex();
         return 1 ;
      }

   }

}
