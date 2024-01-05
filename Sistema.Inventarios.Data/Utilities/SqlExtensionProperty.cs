using System.Data;
using System.Reflection;

#nullable disable
namespace Sistema.Inventarios.Data.Utilities
{
    public class SqlExtensionProperty
    {
        public T CreateItemRow<T>(DataRow row, IList<PropertyInfo> properties) where T : new()
        {
            T item = new();
            foreach (var property in properties)
            {
                if (property.PropertyType == typeof(System.DayOfWeek))
                {
                    DayOfWeek day = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), row[property.Name].ToString());
                    property.SetValue(item, day, null);
                }
                else if (property.PropertyType == typeof(System.Double))
                {
                    try
                    {
                        if (row[property.Name] == DBNull.Value)
                            property.SetValue(item, null, null);
                        else
                            property.SetValue(item, Convert.ToDouble(row[property.Name]), null);
                    }
                    catch
                    {
                        property.SetValue(item, null, null);
                    }
                }
                else
                {
                    try
                    {
                        if (row[property.Name] == DBNull.Value)
                            property.SetValue(item, null, null);
                        else
                            property.SetValue(item, row[property.Name], null);
                    }
                    catch
                    {
                        property.SetValue(item, null, null);
                    }
                }
            }
            return item;
        }
    }
}