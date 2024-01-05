#nullable disable
namespace Sistema.Inventarios.Domain
{
    /// <summary>
    /// Clase modelo que representa un producto en el sistema.
    /// </summary>
    public class Products
    {
        /// <summary>
        /// Obtiene o establece el identificador único del producto.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del producto.
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// Obtiene o establece la descripción del producto.
        /// </summary>
        public string ProductDescription { get; set; }

        /// <summary>
        /// Obtiene o establece la unidad de medida del producto.
        /// </summary>
        public string UnitMeasurement { get; set; }

        /// <summary>
        /// Obtiene o establece la cantidad actual del producto.
        /// </summary>
        public int CurrentQuantity { get; set; }

        /// <summary>
        /// Obtiene o establece el precio unitario del producto.
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Obtiene o establece el stock actual del producto.
        /// </summary>
        public int CurrentStock { get; set; }

        /// <summary>
        /// Obtiene o establece el código de barras del producto.
        /// </summary>
        public string Barcode { get; set; }
    }

}