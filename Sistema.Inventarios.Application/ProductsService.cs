using Sistema.Inventarios.Data;
using Sistema.Inventarios.Data.Interfaces;
using Sistema.Inventarios.Common.Utilities;

#nullable disable
namespace Sistema.Inventarios.Applications
{
    /// <summary>
    /// Servicio para gestionar productos.
    /// </summary>
    public class ProductsService
    {
        private readonly IProducts products;

        /// <summary>
        /// Constructor.
        /// </summary>
        public ProductsService()
        {
            products = new ProductsRepository("Inventory".ConnectionString());
        }

        /// <summary>
        /// Registra un nuevo producto de manera asíncrona en la base de datos.
        /// </summary>
        /// <param name="productName">Nombre del producto.</param>
        /// <param name="productDescription">Descripción del producto.</param>
        /// <param name="unitMeasurement">Unidad de medida del producto.</param>
        /// <param name="currentQuantity">Cantidad actual del producto.</param>
        /// <param name="unitPrice">Precio unitario del producto.</param>
        /// <param name="currentStock">Stock actual del producto.</param>
        /// <param name="barcode">Código de barras del producto.</param>
        /// <returns>Una tarea que representa la operación asíncrona.</returns>
        public async Task ProductRegistrationAsync(string productName, string productDescription, string unitMeasurement, int currentQuantity, decimal unitPrice, string currentStock, string barcode)
        {
            // Utiliza Task.Run para ejecutar el código de forma asíncrona en un hilo secundario.
            await Task.Run(() =>
            {
                // Llama al método SetProducts para realizar el registro del producto.
                products.SetProducts(productName,
                                     productDescription,
                                     unitMeasurement,
                                     currentQuantity,
                                     unitPrice,
                                     currentStock,
                                     barcode);
            });
        }

        /// <summary>
        /// Elimina de manera asíncrona un producto de la base de datos según su identificador.
        /// </summary>
        /// <param name="productId">Identificador del producto a eliminar.</param>
        /// <returns>Una tarea que representa la operación asíncrona.</returns>
        public Task DeleteProductAsync(int productId)
        {
            // Utiliza Task.Run para ejecutar el código de forma asíncrona en un hilo secundario.
            return Task.Run(() => products.DelProducts(productId));
        }

        /// <summary>
        /// Obtiene de manera asíncrona la lista de productos desde la base de datos.
        /// </summary>
        /// <returns>Una tarea que representa la operación asíncrona y devuelve la lista de productos.</returns>
        public Task<List<Domain.Products>> GetListOfProductsAsync()
        {
            // Utiliza Task.Run para ejecutar el código de forma asíncrona en un hilo secundario.
            return Task.Run(() => products.GetProducts());
        }

        /// <summary>
        /// Realiza una búsqueda de productos de manera asíncrona en la base de datos según un texto de búsqueda.
        /// </summary>
        /// <param name="searchText">Texto utilizado para la búsqueda de productos.</param>
        /// <returns>Una tarea que representa la operación asíncrona y devuelve la lista de resultados de la búsqueda.</returns>
        public Task<List<Domain.Products>> SearchProductsAsync(string searchText)
        {
            // Utiliza Task.Run para ejecutar el código de forma asíncrona en un hilo secundario.
            return Task.Run(() => products.SearchProducts(searchText));
        }

        /// <summary>
        /// Actualiza de manera asíncrona el precio y el stock de un producto específico en la base de datos.
        /// </summary>
        /// <param name="productId">Identificador único del producto a actualizar.</param>
        /// <param name="unitPrice">Nuevo precio unitario del producto.</param>
        /// <param name="currentStock">Nuevo stock actual del producto.</param>
        /// <returns>Una tarea que representa la operación asíncrona.</returns>
        public Task UpdateProductAsync(int productId, decimal unitPrice, int currentStock)
        {
            // Utiliza Task.Run para ejecutar el código de forma asíncrona en un hilo secundario.
            return Task.Run(() => products.UpdProducts(productId, unitPrice, currentStock));
        }
    }
}