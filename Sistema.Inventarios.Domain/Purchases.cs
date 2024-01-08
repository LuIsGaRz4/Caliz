#nullable disable
namespace Sistema.Inventarios.Domain
{
    /// <summary>
    /// Clase modelo que representa una compra en el sistema
    /// </summary>
    public class Purchases
    {
        /// <summary>
        /// Obtiene o establece el identificador único de la compra
        /// </summary>
        public int PurchaseId { get; set; }

        /// <summary>
        /// Obtiene o establece el identificador único del producto que se está adquiriendo
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Obtiene o establece la cantidad adquirida en la compra
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Obtiene o establece la unidad de medida del producto.
        /// </summary>
        public string MeasurementUnit { get; set; }

        /// <summary>
        /// Obtiene o establece el precio unitario
        /// </summary>
        public int UnitPrice { get; set; }

        /// <summary>
        /// Obtiene o establece el monto total de la compra
        /// </summary>
        public int TotalBuy { get; set; }

        /// <summary>
        /// Obtiene o establece cualquier anotación hecha de la compra
        /// </summary>
        public int Notes { get; set; }

        /// <summary>
        /// Obtiene o establece el identificador único del usuario encargado de la compra
        /// </summary>
        public int UserId { get; set; }
    }
}
