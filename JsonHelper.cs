using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace AnshVivah
{
    public static class JsonHelper
    {
        /// <summary>
        /// Converts a DataSet to a JSON string, with each DataTable as a property.
        /// </summary>
        /// <param name="ds">The DataSet to convert.</param>
        /// <returns>A JSON string representation of the DataSet.</returns>
        public static string DataSetToJSON(DataSet ds)
        {
            if (ds == null)
            {
                return "{}";
            }

            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            foreach (DataTable table in ds.Tables)
            {
                // We convert each DataTable to a list of dictionaries
                dictionary[table.TableName] = ConvertDataTableToList(table);
            }
            return JsonConvert.SerializeObject(dictionary, Formatting.None);
        }

        private static List<Dictionary<string, object>> ConvertDataTableToList(DataTable dt)
        {
            var list = new List<Dictionary<string, object>>();
            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    dict[col.ColumnName] = row[col];
                }
                list.Add(dict);
            }
            return list;
        }
    }
}