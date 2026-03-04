using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Code_Generator.Helper;

namespace Code_Generator.LayersGenerate
{
    public class clsDataAcceess
    {
        private LayerOptions _Options;
        public clsDataAcceess(LayerOptions Options)
        {
            _Options = Options;
        }

        private string GetHeader()
        {
            return "using System;\r\nusing System.Collections.Generic;\r\nusing System.Data;\r\nusing Microsoft.Data.SqlClient;\r\nusing System.Threading.Tasks;\n\n";
        }

        private string GetStartNamespace()
        {
            return "namespace " + _Options.Namespace + "_DataAccess" + "\r\n{\n";
        }

        private string GetEndNamespace()
        {
            return "}\n";
        }

        private StringBuilder GetStartDTOClass()
        {
            StringBuilder sb = new StringBuilder();
            return sb.Append(clsUtil.GetTab(1) + "public class cls" + _Options.Table.NameWithoutSuffix + "DTO\r\n\t{\n");
        }

        private StringBuilder GetEndDTOClass()
        {
            StringBuilder sb = new StringBuilder();
            return sb.Append(clsUtil.GetTab(1) + "}\n");
        }

        private StringBuilder GetDTOClassAttribute()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < _Options.Table.Attributes.Count; i++)
            {
                string propName = _Options.Table.Attributes[i].Name;

                sb.AppendLine(clsUtil.GetTab(2) + "public "
                    + _Options.Table.Attributes[i].DataTypeTXT + " "
                    + propName + " { get; set; }");
            }

            sb.AppendLine();


            return sb;
        }

        private StringBuilder GetDTOConstractor()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(clsUtil.GetTab(2) + "public cls" + _Options.Table.NameWithoutSuffix + "DTO(");

            sb.Append(GetRecordOfAttributesWithDataTypes());
            sb.Append(")");
            sb.Append(GetContentOfDTOConstractor());

            return sb;

        }

        private StringBuilder GetRecordOfAttributesWithDataTypes()
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < _Options.Table.Attributes.Count - 1; i++)
            {
                string propName = _Options.Table.Attributes[i].Name;
                sb.Append(_Options.Table.Attributes[i].DataTypeTXT + " " + propName + ", ");
            }

            string lastName = _Options.Table.Attributes[_Options.Table.Attributes.Count - 1].Name;
            sb.Append(_Options.Table.Attributes[_Options.Table.Attributes.Count - 1].DataTypeTXT + " " + lastName);

            return sb;
        }

        private StringBuilder GetContentOfDTOConstractor()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine();
            sb.AppendLine(clsUtil.GetTab(2) + "{");

            for (int i = 0; i < _Options.Table.Attributes.Count; i++)
            {
                string propName = _Options.Table.Attributes[i].Name;
                sb.AppendLine(clsUtil.GetTab(3) + "this." + propName + " = " + propName + ";");
            }

            sb.AppendLine(clsUtil.GetTab(2) + "}");

            return sb;
        }

        private StringBuilder GetDTOClass()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(GetStartDTOClass())
              .Append(GetDTOClassAttribute())
              .Append(GetDTOConstractor())
              .Append(GetEndDTOClass());

            return sb;
        }

        private StringBuilder GetStartClass()
        {
            //clsPeopleDataAceess
            StringBuilder sb = new StringBuilder();
            return sb.Append(clsUtil.GetTab(1) + "public class cls" + _Options.Table.NameWithoutSuffix + "DataAccess\r\n\t{\n");
        }

        private StringBuilder GetEndClass()
        {
            StringBuilder sb = new StringBuilder();
            return sb.Append("\n" + clsUtil.GetTab(1) + "}\n");
        }

        private StringBuilder GetFindByClass()
        {
            StringBuilder sb = new StringBuilder();
            bool isAsync = _Options.IsAsync; // نتحقق من الخيار المحدد

            string methodName = $"Get{_Options.Table.NameWithoutSuffix}ByID" + (isAsync ? "Async" : "");
            string taskWrapper = isAsync ? $"Task<cls{_Options.Table.NameWithoutSuffix}DTO?>" : $"cls{_Options.Table.NameWithoutSuffix}DTO?";
            string awaitKeyword = isAsync ? "await " : "";
            string asyncKeyword = isAsync ? "async " : "";

            // السطر الأول: تعريف الدالة
            sb.Append(clsUtil.GetTab(2));
            sb.Append($"public static {asyncKeyword}{taskWrapper} {methodName}({_Options.Table.GetPrimaryKeyDataType} {_Options.Table.GetPrimaryKeyName})\n");

            sb.Append(clsUtil.GetTab(2) + "{\n");
            sb.Append(clsUtil.GetTab(3) + $"if ({_Options.Table.GetPrimaryKeyName} <= 0) return null;\n\n");
            sb.Append(clsUtil.GetTab(3) + $"cls{_Options.Table.NameWithoutSuffix}DTO? cls{_Options.Table.NameWithoutSuffix}DTO = null;\r\n\n\n");
            sb.Append(clsUtil.GetTab(3) + $"using SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);\n\n");

            sb.Append(clsUtil.GetTab(3) + $"using SqlCommand command = new SqlCommand(\"SP_Get{_Options.Table.NameWithoutSuffix}ByID\", connection)\r\n            {{\r\n                CommandType = CommandType.StoredProcedure\r\n            }};\n\n");
            sb.Append(clsUtil.GetTab(3) + $"command.Parameters.AddWithValue(\"@{_Options.Table.GetPrimaryKeyName}\", {_Options.Table.GetPrimaryKeyName});\r\n\n");

            sb.Append(clsUtil.GetTab(3) + $"try\r\n            {{\r\n");

            // إدارة فتح الاتصال والقارئ بناءً على النوع
            if (isAsync)
            {
                sb.Append(clsUtil.GetTab(4) + "await connection.OpenAsync();\r\n");
                sb.Append(clsUtil.GetTab(4) + "using SqlDataReader reader = await command.ExecuteReaderAsync();\r\n\r\n");
                sb.Append(clsUtil.GetTab(4) + "if (await reader.ReadAsync())\r\n");
            }
            else
            {
                sb.Append(clsUtil.GetTab(4) + "connection.Open();\r\n");
                sb.Append(clsUtil.GetTab(4) + "using SqlDataReader reader = command.ExecuteReader();\r\n\r\n");
                sb.Append(clsUtil.GetTab(4) + "if (reader.Read())\r\n");
            }

            sb.Append(clsUtil.GetTab(4) + "{\n");
            sb.Append(GetDataReaderMapping()); // تأكد أن هذه الدالة أيضاً تدعم النوعين إذا كانت تولد كود داخلي
            sb.Append(clsUtil.GetTab(4) + "}\r\n");

            sb.Append(clsUtil.GetTab(3) + "}\r\n");
            sb.Append(clsUtil.GetTab(3) + "catch (Exception ex)\r\n");
            sb.Append(clsUtil.GetTab(3) + "{\r\n");
            sb.Append(clsUtil.GetTab(4) + "Console.WriteLine(ex.Message);\r\n");
            sb.Append(clsUtil.GetTab(3) + "}\r\n\r\n");
            sb.Append(clsUtil.GetTab(3) + $"return cls{_Options.Table.NameWithoutSuffix}DTO;\r\n");
            sb.Append(clsUtil.GetTab(2) + "}\n\n");

            return sb;
        }
        private StringBuilder GetGetAllClass()
        {
            StringBuilder sb = new StringBuilder();
            bool isAsync = _Options.IsAsync;

            // تجهيز الكلمات المفتاحية بناءً على الخيار
            string asyncKeyword = isAsync ? "async " : "";
            string taskWrapper = isAsync ? $"Task<List<cls{_Options.Table.NameWithoutSuffix}DTO>>" : $"List<cls{_Options.Table.NameWithoutSuffix}DTO>";
            string methodName = "GetAll" + (isAsync ? "Async" : "");
            string awaitKeyword = isAsync ? "await " : "";

            // تعريف الدالة
            sb.Append(clsUtil.GetTab(2));
            sb.Append($"public static {asyncKeyword}{taskWrapper} {methodName}()\n");
            sb.Append(clsUtil.GetTab(2) + "{\n");

            sb.Append(clsUtil.GetTab(3) + $"List<cls{_Options.Table.NameWithoutSuffix}DTO> list = new List<cls{_Options.Table.NameWithoutSuffix}DTO>();\n\n");
            sb.Append(clsUtil.GetTab(3) + $"using SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);\n");
            sb.Append(clsUtil.GetTab(3) + $"using SqlCommand command = new SqlCommand(\"SP_GetAll{_Options.Table.NameWithoutSuffix}\", connection) {{ CommandType = CommandType.StoredProcedure }};\n\n");

            sb.Append(clsUtil.GetTab(3) + "try\n");
            sb.Append(clsUtil.GetTab(3) + "{\n");

            // تنفيذ فتح الاتصال والقارئ حسب النوع
            if (isAsync)
            {
                sb.Append(clsUtil.GetTab(4) + "await connection.OpenAsync();\n");
                sb.Append(clsUtil.GetTab(4) + "using SqlDataReader reader = await command.ExecuteReaderAsync();\n");
                sb.Append(clsUtil.GetTab(4) + "while (await reader.ReadAsync())\n");
            }
            else
            {
                sb.Append(clsUtil.GetTab(4) + "connection.Open();\n");
                sb.Append(clsUtil.GetTab(4) + "using SqlDataReader reader = command.ExecuteReader();\n");
                sb.Append(clsUtil.GetTab(4) + "while (reader.Read())\n");
            }

            sb.Append(clsUtil.GetTab(4) + "{\n");
            sb.Append(clsUtil.GetTab(5) + $"list.Add(");

            // ملاحظة: تأكد أن GetDataReaderMapping تدعم الخيارين إذا كان بداخلها await
            sb.Append(GetDataReaderMapping(IsGetAllFunction: true));

            sb.Append(clsUtil.GetTab(4) + "}\n");
            sb.Append(clsUtil.GetTab(3) + "}\n");
            sb.Append(clsUtil.GetTab(3) + "catch (Exception ex) { Console.WriteLine(ex.Message); }\n\n");
            sb.Append(clsUtil.GetTab(3) + "return list;\n");
            sb.Append(clsUtil.GetTab(2) + "}\n\n");

            return sb;
        }
        private StringBuilder GetAddNewClass()
        {
            StringBuilder sb = new StringBuilder();
            bool isAsync = _Options.IsAsync;

            // تجهيز المتغيرات الديناميكية بناءً على الخيار
            string asyncKeyword = isAsync ? "async " : "";
            string taskWrapper = isAsync ? "Task<int>" : "int";
            string methodName = "AddNew" + (isAsync ? "Async" : "");
            string awaitKeyword = isAsync ? "await " : "";

            sb.Append(clsUtil.GetTab(2));
            // السطر المولد: public static [async] [Task<int>/int] AddNew[Async](...)
            sb.Append($"public static {asyncKeyword}{taskWrapper} {methodName}(cls{_Options.Table.NameWithoutSuffix}DTO {_Options.Table.NameWithoutSuffix.ToLower()})\n");

            sb.Append(clsUtil.GetTab(2) + "{\n");
            sb.Append(clsUtil.GetTab(3) + $"if ({_Options.Table.NameWithoutSuffix.ToLower()} == null) return -1;\n\n");
            sb.Append(clsUtil.GetTab(3) + $"int newID = -1;\n\n");

            sb.Append(clsUtil.GetTab(3) + $"using SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);\n\n");
            sb.Append(clsUtil.GetTab(3) + $"using SqlCommand command = new SqlCommand(\"SP_AddNew{_Options.Table.NameWithoutSuffix}\", connection)\r\n");
            sb.Append(clsUtil.GetTab(4) + "{ CommandType = CommandType.StoredProcedure };\n\n");

            // إضافة البراميترز (تأكد أن GetCommendWithParameters لا تعتمد على async)
            sb.Append(clsUtil.GetTab(3) + GetCommendWithParameters(true));
            sb.AppendLine();

            sb.Append(clsUtil.GetTab(3) + $"SqlParameter outputParam = new SqlParameter(\"@New{_Options.Table.NameWithoutSuffix}ID\", SqlDbType.Int)\n");
            sb.Append(clsUtil.GetTab(4) + "{ Direction = ParameterDirection.Output };\n");
            sb.Append(clsUtil.GetTab(3) + "command.Parameters.Add(outputParam);\n\n");

            sb.Append(clsUtil.GetTab(3) + "try\n");
            sb.Append(clsUtil.GetTab(3) + "{\n");

            // تنفيذ فتح الاتصال والـ NonQuery حسب النوع المختار
            if (isAsync)
            {
                sb.Append(clsUtil.GetTab(4) + "await connection.OpenAsync();\n");
                sb.Append(clsUtil.GetTab(4) + "await command.ExecuteNonQueryAsync();\n");
            }
            else
            {
                sb.Append(clsUtil.GetTab(4) + "connection.Open();\n");
                sb.Append(clsUtil.GetTab(4) + "command.ExecuteNonQuery();\n");
            }

            sb.Append(clsUtil.GetTab(4) + "newID = Convert.ToInt32(outputParam.Value);\n");
            sb.Append(clsUtil.GetTab(3) + "}\n");
            sb.Append(clsUtil.GetTab(3) + "catch (Exception ex)\n");
            sb.Append(clsUtil.GetTab(3) + "{\n");
            sb.Append(clsUtil.GetTab(4) + "Console.WriteLine($\"Error: {ex.Message}\");\n");
            sb.Append(clsUtil.GetTab(3) + "}\n\n");

            sb.Append(clsUtil.GetTab(3) + "return newID;\n");
            sb.Append(clsUtil.GetTab(2) + "}\n\n");

            return sb;
        }
        private StringBuilder GetDeleteClass()
        {
            StringBuilder sb = new StringBuilder();
            bool isAsync = _Options.IsAsync;

            string asyncKeyword = isAsync ? "async " : "";
            string taskWrapper = isAsync ? "Task<bool>" : "bool";
            string methodName = "Delete" + (isAsync ? "Async" : "");

            sb.Append(clsUtil.GetTab(2));
            sb.Append($"public static {asyncKeyword}{taskWrapper} {methodName}({_Options.Table.GetPrimaryKeyDataType} {_Options.Table.GetPrimaryKeyName})\n");
            sb.Append(clsUtil.GetTab(2) + "{\n");
            sb.Append(clsUtil.GetTab(3) + $"if ({_Options.Table.GetPrimaryKeyName} <= 0) return false;\n\n");
            sb.Append(clsUtil.GetTab(3) + "bool isSuccess = false;\n\n");
            sb.Append(clsUtil.GetTab(3) + $"using SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);\n");
            sb.Append(clsUtil.GetTab(3) + $"using SqlCommand command = new SqlCommand(\"SP_Delete{_Options.Table.NameWithoutSuffix}\", connection)\n");
            sb.Append(clsUtil.GetTab(3) + "{ CommandType = CommandType.StoredProcedure };\n\n");
            sb.Append(clsUtil.GetTab(3) + $"command.Parameters.AddWithValue(\"@{_Options.Table.GetPrimaryKeyName}\", {_Options.Table.GetPrimaryKeyName});\n\n");
            sb.Append(clsUtil.GetTab(3) + "SqlParameter returnDeleteResult = new SqlParameter(\"@DeleteResult\", SqlDbType.Int) { Direction = ParameterDirection.Output };\n");
            sb.Append(clsUtil.GetTab(3) + "command.Parameters.Add(returnDeleteResult);\n\n");

            sb.Append(clsUtil.GetTab(3) + "try\n");
            sb.Append(clsUtil.GetTab(3) + "{\n");

            if (isAsync)
            {
                sb.Append(clsUtil.GetTab(4) + "await connection.OpenAsync();\n");
                sb.Append(clsUtil.GetTab(4) + "await command.ExecuteNonQueryAsync();\n");
            }
            else
            {
                sb.Append(clsUtil.GetTab(4) + "connection.Open();\n");
                sb.Append(clsUtil.GetTab(4) + "command.ExecuteNonQuery();\n");
            }

            sb.Append(clsUtil.GetTab(4) + "isSuccess = Convert.ToInt32(returnDeleteResult.Value) == 1;\n");
            sb.Append(clsUtil.GetTab(3) + "}\n");
            sb.Append(clsUtil.GetTab(3) + "catch (Exception ex) { Console.WriteLine(ex.Message); }\n\n");
            sb.Append(clsUtil.GetTab(3) + "return isSuccess;\n");
            sb.Append(clsUtil.GetTab(2) + "}\n\n");

            return sb;
        }
        private StringBuilder GetUpdateClass()
        {
            StringBuilder sb = new StringBuilder();
            bool isAsync = _Options.IsAsync;

            string asyncKeyword = isAsync ? "async " : "";
            string taskWrapper = isAsync ? "Task<bool>" : "bool";
            string methodName = "Update" + (isAsync ? "Async" : "");

            sb.Append(clsUtil.GetTab(2));
            sb.Append($"public static {asyncKeyword}{taskWrapper} {methodName}(cls{_Options.Table.NameWithoutSuffix}DTO {_Options.Table.NameWithoutSuffix.ToLower()})\n");
            sb.Append(clsUtil.GetTab(2) + "{\n");

            sb.Append(clsUtil.GetTab(3) + $"if ({_Options.Table.NameWithoutSuffix.ToLower()}.{_Options.Table.GetPrimaryKeyName} <= 0) return false;\n\n");
            sb.Append(clsUtil.GetTab(3) + "bool isSuccess = false;\n\n");

            sb.Append(clsUtil.GetTab(3) + $"using SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);\n");
            sb.Append(clsUtil.GetTab(3) + $"using SqlCommand command = new SqlCommand(\"SP_Update{_Options.Table.NameWithoutSuffix}\", connection)\n");
            sb.Append(clsUtil.GetTab(3) + "{ CommandType = CommandType.StoredProcedure };\n\n");

            // إضافة البراميترز
            sb.Append(clsUtil.GetTab(3) + GetCommendWithParameters());

            sb.Append(clsUtil.GetTab(3) + "SqlParameter returnUpdateResult = new SqlParameter(\"@UpdateResult\", SqlDbType.Int) { Direction = ParameterDirection.Output };\n");
            sb.Append(clsUtil.GetTab(3) + "command.Parameters.Add(returnUpdateResult);\n\n");

            sb.Append(clsUtil.GetTab(3) + "try\n");
            sb.Append(clsUtil.GetTab(3) + "{\n");

            if (isAsync)
            {
                sb.Append(clsUtil.GetTab(4) + "await connection.OpenAsync();\n");
                sb.Append(clsUtil.GetTab(4) + "await command.ExecuteNonQueryAsync();\n");
            }
            else
            {
                sb.Append(clsUtil.GetTab(4) + "connection.Open();\n");
                sb.Append(clsUtil.GetTab(4) + "command.ExecuteNonQuery();\n");
            }

            sb.Append(clsUtil.GetTab(4) + "isSuccess = Convert.ToInt32(returnUpdateResult.Value) == 1;\n");
            sb.Append(clsUtil.GetTab(3) + "}\n");
            sb.Append(clsUtil.GetTab(3) + "catch (Exception ex) { Console.WriteLine(ex.Message); }\n\n");

            sb.Append(clsUtil.GetTab(3) + "return isSuccess;\n");
            sb.Append(clsUtil.GetTab(2) + "}\n\n");

            return sb;
        }

        private StringBuilder GetIsExistClass()
        {
            StringBuilder sb = new StringBuilder();
            bool isAsync = _Options.IsAsync;

            // تجهيز المتغيرات الديناميكية بناءً على الخيار
            string asyncKeyword = isAsync ? "async " : "";
            string taskWrapper = isAsync ? "Task<bool>" : "bool";
            string methodName = "IsExist" + (isAsync ? "Async" : "");

            sb.Append(clsUtil.GetTab(2));
            // السطر المولد: public static [async] [Task<bool>/bool] IsExist[Async](...)
            sb.Append($"public static {asyncKeyword}{taskWrapper} {methodName}({_Options.Table.GetPrimaryKeyDataType} {_Options.Table.GetPrimaryKeyName})\n");

            sb.Append(clsUtil.GetTab(2) + "{\n");
            sb.Append(clsUtil.GetTab(3) + $"if ({_Options.Table.GetPrimaryKeyName} <= 0) return false;\n\n");
            sb.Append(clsUtil.GetTab(3) + "bool isExist = false;\n\n");

            sb.Append(clsUtil.GetTab(3) + $"using SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);\n");
            sb.Append(clsUtil.GetTab(3) + $"using SqlCommand command = new SqlCommand(\"SP_IsExist{_Options.Table.NameWithoutSuffix}\", connection) {{ CommandType = CommandType.StoredProcedure }};\n\n");

            sb.Append(clsUtil.GetTab(3) + $"command.Parameters.AddWithValue(\"@{_Options.Table.GetPrimaryKeyName}\", {_Options.Table.GetPrimaryKeyName});\n");
            sb.Append(clsUtil.GetTab(3) + "SqlParameter returnIsExistResult = new SqlParameter(\"@IsExistResult\", SqlDbType.Int) { Direction = ParameterDirection.Output };\n");
            sb.Append(clsUtil.GetTab(3) + "command.Parameters.Add(returnIsExistResult);\n\n");

            sb.Append(clsUtil.GetTab(3) + "try\n");
            sb.Append(clsUtil.GetTab(3) + "{\n");

            // تنفيذ فتح الاتصال والـ NonQuery بناءً على الوضع المختار
            if (isAsync)
            {
                sb.Append(clsUtil.GetTab(4) + "await connection.OpenAsync();\n");
                sb.Append(clsUtil.GetTab(4) + "await command.ExecuteNonQueryAsync();\n");
            }
            else
            {
                sb.Append(clsUtil.GetTab(4) + "connection.Open();\n");
                sb.Append(clsUtil.GetTab(4) + "command.ExecuteNonQuery();\n");
            }

            sb.Append(clsUtil.GetTab(4) + "isExist = Convert.ToInt32(returnIsExistResult.Value) == 1;\n");
            sb.Append(clsUtil.GetTab(3) + "}\n");
            sb.Append(clsUtil.GetTab(3) + "catch (Exception ex) { Console.WriteLine(ex.Message); }\n\n");

            sb.Append(clsUtil.GetTab(3) + "return isExist;\n");
            sb.Append(clsUtil.GetTab(2) + "}\n\n");

            return sb;
        }

        private StringBuilder GetCommendWithParameters(bool IsAdd = false)
        {
            StringBuilder sb = new StringBuilder();

            foreach (var A in _Options.Table.Attributes)
            {
                // إذا كان إضافة وA هو primary key → تجاهل
                if (IsAdd && A.IsPrimarykey)
                    continue;

                string valueExpression = $"{_Options.Table.NameWithoutSuffix.ToLower()}.{A.Name}";
                if (A.IsNull)
                    valueExpression += " ?? (object)DBNull.Value";

                sb.Append(clsUtil.GetTab(3) + $"command.Parameters.AddWithValue(\"@{A.Name}\", {valueExpression});\r\n");
            }

            sb.AppendLine();
            return sb;

        }
        private StringBuilder GetDataReaderMapping(string readerVariableName = "reader", bool IsGetAllFunction = false)
        {
            StringBuilder GetAttributeShortRecord(clsAttribute attribute)
            {
                if (attribute.DataType == clsAttribute.EnType.DateTime)
                    return new StringBuilder($"Convert.ToDateTime({readerVariableName}[\"{attribute.Name}\"])");
                else if (attribute.DataType == clsAttribute.EnType.Float || attribute.DataType == clsAttribute.EnType.Double)
                    return new StringBuilder($"Convert.ToDouble({readerVariableName}[\"{attribute.Name}\"])");
                else
                    return new StringBuilder($"({attribute.DataTypeTXT}){readerVariableName}[\"{attribute.Name}\"]");
            }
            StringBuilder GetAttributeRecord(clsAttribute attribute)
            {
                if (attribute.IsNull)
                    return new StringBuilder($"{readerVariableName}[\"{attribute.Name}\"] == DBNull.Value ? null : {GetAttributeShortRecord(attribute)}");
                return GetAttributeShortRecord(attribute);
            }

            StringBuilder sb = new StringBuilder();

            if (!IsGetAllFunction)
                sb.AppendLine(clsUtil.GetTab(2) + $"return new cls{_Options.Table.NameWithoutSuffix}DTO");
            else
                sb.AppendLine($"new cls{_Options.Table.NameWithoutSuffix}DTO");

            sb.AppendLine(clsUtil.GetTab(5) + "(");
            foreach (var attr in _Options.Table.Attributes)
            {
                sb.AppendLine(clsUtil.GetTab(6) + GetAttributeRecord(attr) + ",");
            }
            sb.Replace(",", "", sb.Length - 3, 1); // إزالة الفاصلة الأخيرة

            if (!IsGetAllFunction)
                sb.Append("\n" + clsUtil.GetTab(5) + ");\n");
            else
                sb.Append("\n" + clsUtil.GetTab(5) + "));\n");

            return sb;
        }

        public StringBuilder GetFinalResault()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(GetHeader());
            sb.Append(GetStartNamespace());
            sb.Append(GetDTOClass());
            sb.Append(GetClass());
            sb.Append(GetEndNamespace());

            return sb;
        }

        public StringBuilder GetClass()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(GetStartClass());
            sb.Append(GetFindByClass());
            sb.Append(GetGetAllClass());
            sb.Append(GetAddNewClass());
            sb.Append(GetUpdateClass());
            sb.Append(GetDeleteClass());
            sb.Append(GetIsExistClass());
            sb.Append(GetEndClass());

            return sb;
        }




    }

}
