using System;
using System.Collections.Generic;

namespace Code_Generator.Helper
{
    // 🟢 يمثل الجدول
    public class clsTable
    {
        public string Name { get; set; }

        public string NameWithoutSuffix { get { return Name.DeletePluralSuffix(); } }

        public string GetPrimaryKeyName
        {
            get
            {
                string S = "";

                for (int i = 0; i < Attributes.Count; i++)
                {
                    if (Attributes[i].IsPrimarykey)
                        return Attributes[i].Name;
                }

                return "NoPrimaryKey";
            }
        }

        public string GetPrimaryKeyDataType
        {
            get
            {
                string S = "";

                for (int i = 0; i < Attributes.Count; i++)
                {
                    if (Attributes[i].IsPrimarykey)
                        return Attributes[i].DataTypeTXT;
                }

                return "int";
            }
        }
        public List<clsAttribute> Attributes { get; set; } = new List<clsAttribute>();

        public clsTable() { }

        public clsTable(string name)
        {
            Name = name;
        }

        // تعديل الدالة لتقبل كل الخصائص
        public void AddAttribute(string Name, clsAttribute.EnType DataType, bool isNull = false, bool isPrimaryKey = false, bool isForignKey = false, string? referencesTable = null)
        {
            Attributes.Add(new clsAttribute
            {
                Name = Name,
                DataType = DataType,
                IsNull = isNull,
                IsPrimarykey = isPrimaryKey,
                IsForignkey = isForignKey,
                ReferencesTable = referencesTable
            });
        }
        public void Print()
        {
            if (this == null)
            {
                Console.WriteLine("Table is null.");
                return;
            }

            Console.WriteLine($"Table: {Name}");
            Console.WriteLine("Attributes:");

            foreach (var attr in Attributes)
            {
                Console.WriteLine($"- Name: {attr.Name}");
                Console.WriteLine($"  DataType: {attr.DataTypeTXT}");
                Console.WriteLine($"  IsNull: {attr.IsNull}");
                Console.WriteLine($"  IsPrimaryKey: {attr.IsPrimarykey}");
                Console.WriteLine($"  IsForeignKey: {attr.IsForignkey}");
                Console.WriteLine();
            }
        }

    }

    // 🟢 يمثل العمود في الجدول
    public class clsAttribute
    {
        public enum EnType
        {
            Int, Short, Long, Byte, SByte, UInt, ULong, UShort, Char, String, Bool, Double, Float,
            Decimal, DateTime, TimeSpan, Guid, Object, Unknown
        };

        public string Name { get; set; }
        public string? ReferencesTable { get; set; } = null;
        public EnType DataType { get; set; }
        public string DataTypeTXT
        {
            get
            {
                string s = DataType switch
                {
                    EnType.Int => "int",
                    EnType.Short => "short",
                    EnType.Long => "long",
                    EnType.Byte => "byte",
                    EnType.SByte => "sbyte",
                    EnType.UInt => "uint",
                    EnType.ULong => "ulong",
                    EnType.UShort => "ushort",
                    EnType.Char => "char",
                    EnType.String => "string",
                    EnType.Bool => "bool",
                    EnType.Double => "double",
                    EnType.Float => "float",
                    EnType.Decimal => "decimal",
                    EnType.DateTime => "DateTime",
                    EnType.TimeSpan => "TimeSpan",
                    EnType.Guid => "Guid",
                    EnType.Object => "object",
                    _ => "unknown"
                };

                return s + (IsNull && s != "string" ? "?" : "");
            }
        }
        public bool IsNull { get; set; }
        public bool IsPrimarykey { get; set; }
        public bool IsForignkey { get; set; }



    }
}
