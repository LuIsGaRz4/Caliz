
using System.Configuration;
using System.Runtime.CompilerServices;

namespace Sistema.Inventarios.Common.Utilities
{
    public static class AppSettingsHelper
    {
        /// <summary>
        /// Método de extensión que recupera la cadena de conexión del archivo de configuración de la aplicación 
        /// utilizando el nombre de la cadena de conexión proporcionado.
        /// </summary>
        /// <param name="connectionString">El nombre de la cadena de conexión en el archivo de configuración.</param>
        /// <returns>La cadena de conexión asociada con el nombre especificado.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string ConnectionString(this string connectionString)
        {
            return ConfigurationManager.ConnectionStrings[connectionString].ConnectionString;
        }
    }
}