using Sistema.Inventarios.Domain;

#nullable disable
namespace Sistema.Inventarios.Data.Interfaces
{
    /// <summary>
    /// Interfaz que define las operaciones relacionadas con la gestión de productos en el sistema.
    /// </summary>
    public interface IProducts
    {
        /// <summary>
        /// Obtiene una lista de productos al ejecutar un procedimiento almacenado.
        /// </summary>
        /// <returns>Una lista de productos obtenida a partir de la ejecución del procedimiento almacenado.</returns>
        List<Products> GetProducts();

        /// <summary>
        /// Establece la información de un nuevo producto en la base de datos.
        /// </summary>
        /// <param name="productName">Nombre del producto.</param>
        /// <param name="productDescription">Descripción del producto.</param>
        /// <param name="unitMeasurement">Unidad de medida del producto.</param>
        /// <param name="currentQuantity">Cantidad actual del producto.</param>
        /// <param name="unitPrice">Precio unitario del producto.</param>
        /// <param name="currentStock">Stock actual del producto.</param>
        /// <param name="barcode">Código de barras del producto.</param>
        void SetProducts(string productName, string productDescription, string unitMeasurement, int currentQuantity, decimal unitPrice, string currentStock, string barcode);

        /// <summary>
        /// Realiza una búsqueda de productos en la base de datos según un texto de búsqueda.
        /// </summary>
        /// <param name="searchProduct">Texto de búsqueda para encontrar productos.</param>
        /// <returns>Una lista de objetos Products que coinciden con la búsqueda.</returns>
        List<Products> SearchProducts(string searchProduct);

        /// <summary>
        /// Elimina un producto de la base de datos según su identificador único.
        /// </summary>
        /// <param name="productId">Identificador único del producto a eliminar.</param>
        void DelProducts(int productId);

        /// <summary>
        /// Actualiza el precio y el stock de un producto específico en la base de datos.
        /// </summary>
        /// <param name="productId">Identificador único del producto a actualizar.</param>
        /// <param name="unitPrice">Nuevo precio unitario del producto.</param>
        /// <param name="currentStock">Nuevo stock actual del producto.</param>
        void UpdProducts(int productId, decimal unitPrice, int currentStock);
    }
}