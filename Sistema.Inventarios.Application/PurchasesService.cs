using Sistema.Inventarios.Data;
using Sistema.Inventarios.Data.Interfaces;
using Sistema.Inventarios.Common.Utilities;

namespace Sistema.Inventarios.Applications
{
    

    internal class PurchasesService
    {
        private readonly IPurchases purchases;


        public PurchasesService()
        {
            purchases = new PurchasesRepository("Inventory".ConnectionString());
        }

        public async Task PurchaseRegistrationAsync(int productId, int quantity, string measurementUnit, int unitPrice, int totalBuy)
        {
            await Task.Run(() =>
            {
                purchases.SetPurchases(productId, quantity, measurementUnit, unitPrice, totalBuy);
            });
        }
    }
}
