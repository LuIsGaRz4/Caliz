using Sistema.Inventarios.Domain;
using Sistema.Inventarios.Data.Interfaces;


namespace Sistema.Inventarios.Data
{
    public class PurchasesRepository : IPurchases
    {
        readonly SqlHelper cmd;

        public PurchasesRepository(string connectionString, int commandTimeout = 180) 
        {
            cmd = new(connectionString, commandTimeout);
        }

        public List<Purchases> GetPurchases() 
        {
            cmd.Clear();
            cmd.Add("", "");

            List<Purchases> listPurchases = cmd.Execute<Purchases>("");

            return listPurchases;
        }

        public void SetPurchases(int productId, int quantity, string measurementUnit, int unitPrice, int totalBuy) 
        {
            cmd.Clear();
            cmd.Add("", "");

            cmd.Add("@ProductId", productId);
            cmd.Add("@Quantity", quantity);
            cmd.Add("@MeasurementUnit", measurementUnit);
            cmd.Add("@UnitPrice", unitPrice);
            cmd.Add("@TotalBuy", totalBuy);

            cmd.Execute("");
        }
    }
}
