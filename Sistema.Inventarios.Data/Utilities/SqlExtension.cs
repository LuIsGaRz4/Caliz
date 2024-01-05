using System.Data;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Sistema.Inventarios.Data.Utilities
{
    public static class SqlExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<T> ToList<T>(this DataTable table) where T : new()
        {
            IList<PropertyInfo> properties = typeof(T).GetProperties().ToList();
            List<T> result = new();
            foreach (var row in table.Rows)
            {
                var item = CreateItemRow<T>((DataRow)row, properties);
                result.Add(item);
            }
            return result;
        }

        #region Methods Private
        private static T CreateItemRow<T>(DataRow row, IList<PropertyInfo> properties) where T : new()
        {
            SqlExtensionProperty property = new();
            return property.CreateItemRow<T>(row, properties);
        }
        #endregion
    }
}