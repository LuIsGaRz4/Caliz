using Sistema.Inventarios.Domain;

namespace Sistema.Inventarios.Data.Interfaces
{
    /// <summary>
    /// Interfaz que define las operaciones relacionadas con la gestión de las compras en el sistema
    /// </summary>
    public interface IPurchases
    {
        /// <summary>
        /// Obtiene la lista de compras realizadas al ejecutar un procedimiento almacenado
        /// </summary>
        /// <returns>List</returns>
        List<Purchases> GetPurchases();

        ///<summary>
        ///Registra la información de una nueva compra en la base de datos 
        /// </summary>
        /// <param name="productId">Id del producto</param>
        /// <param name="quantity">Cantidad adquirida en la compra</param>
        /// <param name="measurementUnit">Unidad de medida utilizada en la compra</param>
        /// <param name="unitPrice">Precio al que se adquirió cada unidad</param>
        /// <param name="totalBuy">Monto total de la compra</param>
        void SetPurchases(int productId, int quantity, string measurementUnit, int unitPrice, int totalBuy);
    }
}
