using System;
using System.Data;

namespace Code_Generator.Helper
{
    public static class clsTableHelper
    {
        public static clsTable FromDataTable(string tableName, DataTable dt)
        {
            clsTable table = new clsTable(tableName);

            foreach (DataRow row in dt.Rows)
            {
                // تحويل اسم النوع النصي إلى Enum
                clsAttribute.EnType dataType;
                bool parsed = Enum.TryParse(row["DataType"].ToString(), true, out dataType);
                if (!parsed)
                    dataType = clsAttribute.EnType.Unknown;

                // إضافة العمود
                table.AddAttribute(
                    Name: row["AttributeName"].ToString(),
                    DataType: dataType,
                    isNull: Convert.ToBoolean(row["IsNull"]),
                    isPrimaryKey: Convert.ToBoolean(row["IsPrimaryKey"]),
                    isForignKey: Convert.ToBoolean(row["IsForeignKey"]),
                    referencesTable: row["ReferencesTable"].ToString()
                );
            }

            return table;
        }

        // تعديل AddAttribute لتقبل كل الخصائص
        public static void AddAttribute(this clsTable table, string Name, clsAttribute.EnType DataType, bool isNull = false, bool isPrimaryKey = false, bool isForignKey = false)
        {
            table.Attributes.Add(new clsAttribute
            {
                Name = Name,
                DataType = DataType,
                IsNull = isNull,
                IsPrimarykey = isPrimaryKey,
                IsForignkey = isForignKey
            });
        }
    }
}
