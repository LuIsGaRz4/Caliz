using Sistema.Inventarios.Domain;
using Sistema.Inventarios.Data.Interfaces;

#nullable disable
namespace Sistema.Inventarios.Data
{
    /// <summary>
    /// Implementación de la interfaz IProducts que interactúa con la base de datos para operaciones relacionadas con productos.
    /// </summary>
    public class ProductsRepository : IProducts
    {
        readonly SqlHelper cmd;

        /// <summary>
        /// Constructor de la clase ProductsRepository que inicializa la instancia de SqlHelper con la cadena de conexión y el tiempo de espera del comando proporcionados.
        /// </summary>
        /// <param name="connectionString">Cadena de conexión a la base de datos.</param>
        /// <param name="commandTimeout">Tiempo de espera para los comandos de SQL (predeterminado: 180 segundos).</param>
        public ProductsRepository(string connectionString, int commandTimeout = 180)
        {
            cmd = new(connectionString, commandTimeout);
        }

        /// <summary>
        /// Obtiene una lista de productos al ejecutar un procedimiento almacenado.
        /// </summary>
        /// <returns>Una lista de productos obtenida a partir de la ejecución del procedimiento almacenado.</returns>
        public List<Products> GetProducts()
        {
            // Limpiar los parámetros del comando
            cmd.Clear();

            // Agregar el parámetro de modo de operación
            cmd.Add("@Opc", "SE");

            // Ejecutar el procedimiento almacenado y obtener la lista de productos
            List<Products> listProducts = cmd.Execute<Products>("[dbo].[SP_PRODUCTS_INVENTORY]");

            // Devolver la lista de productos
            return listProducts;
        }

        /// <summary>
        /// Establece información de productos mediante la ejecución de un procedimiento almacenado.
        /// </summary>
        /// <param name="productName">Nombre del producto.</param>
        /// <param name="productDescription">Descripción del producto.</param>
        /// <param name="unitMeasurement">Unidad de medida del producto.</param>
        /// <param name="currentQuantity">Cantidad actual del producto.</param>
        /// <param name="unitPrice">Precio unitario del producto.</param>
        /// <param name="currentStock">Inventario actual del producto.</param>
        /// <param name="barcode">Código de barras del producto.</param>
        public void SetProducts(string productName, string productDescription, string unitMeasurement, int currentQuantity, decimal unitPrice, string currentStock, string barcode)
        {
            // Limpiar los parámetros del comando
            cmd.Clear();

            // Agregar el parámetro de modo de operación para inserción
            cmd.Add("@Opc", "IN");

            // Agregar los parámetros específicos del producto
            cmd.Add("@ProductName", productName);
            cmd.Add("@ProductDescription", productDescription);
            cmd.Add("@UnitMeasurement", unitMeasurement);
            cmd.Add("@CurrentQuantity", currentQuantity);
            cmd.Add("@UnitPrice", unitPrice);
            cmd.Add("@CurrentStock", currentStock);
            cmd.Add("@Barcode", barcode);

            // Ejecutar el procedimiento almacenado para insertar la información del producto
            cmd.Execute("[dbo].[SP_PRODUCTS_INVENTORY]");
        }

        /// <summary>
        /// Realiza una búsqueda de productos en la base de datos según un texto de búsqueda.
        /// </summary>
        /// <param name="searchProduct">Texto de búsqueda para encontrar productos.</param>
        /// <returns>Una lista de objetos Products que coinciden con la búsqueda.</returns>
        public List<Products> SearchProducts(string searchProduct)
        {
            // Limpiar los parámetros del comando
            cmd.Clear();

            // Agregar el parámetro de modo de operación
            cmd.Add("@Opc", "SL");

            // Agregar los parámetros específicos de búsqueda del producto
            cmd.Add("@SearchText", searchProduct);

            // Ejecutar el procedimiento almacenado y obtener la lista de productos
            List<Products> searchResults = cmd.Execute<Products>("[dbo].[SP_PRODUCTS_INVENTORY]");

            // Devolver la lista de resultados de la búsqueda
            return searchResults;
        }

        /// <summary>
        /// Elimina un producto de la base de datos según su identificador único.
        /// </summary>
        /// <param name="productId">Identificador único del producto a eliminar.</param>
        public void DelProducts(int productId)
        {
            // Limpiar los parámetros del comando
            cmd.Clear();

            // Agregar el parámetro de modo de operación
            cmd.Add("@Opc", "DL");

            // Agregar los parámetros específicos para eliminar el producto
            cmd.Add("@ProductId", productId);

            // Ejecutar el procedimiento almacenado para eliminar el producto
            cmd.Execute("[dbo].[SP_PRODUCTS_INVENTORY]");
        }

        /// <summary>
        /// Actualiza el precio y el stock de un producto específico en la base de datos.
        /// </summary>
        /// <param name="productId">Identificador único del producto a actualizar.</param>
        /// <param name="unitPrice">Nuevo precio unitario del producto.</param>
        /// <param name="currentStock">Nuevo stock actual del producto.</param>
        public void UpdProducts(int productId, decimal unitPrice, int currentStock)
        {
            // Limpiar los parámetros del comando
            cmd.Clear();

            // Agregar el parámetro de modo de operación
            cmd.Add("@Opc", "UP");

            // Agregar los parámetros específicos la actualización del producto
            cmd.Add("@ProductId", productId);
            cmd.Add("@UnitPrice", unitPrice);
            cmd.Add("@CurrentStock", currentStock);

            // Ejecutar el procedimiento almacenado para actualizar el producto
            cmd.Execute("[dbo].[SP_PRODUCTS_INVENTORY]");
        }
    }
}