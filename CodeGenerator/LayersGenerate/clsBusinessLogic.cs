using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Code_Generator.Helper;

namespace Code_Generator.LayersGenerate
{
    public class clsBusinessLogic
    {
        private LayerOptions _Options;
        public clsBusinessLogic(LayerOptions Options)
        {
            _Options = Options;
        }
        public StringBuilder GenerateBusinessClass()
        {
            StringBuilder sb = new StringBuilder();
            bool isAsync = _Options.IsAsync;

            string className = "cls" + _Options.Table.NameWithoutSuffix;
            string TableName = _Options.Table.NameWithoutSuffix;
            string dtoName = className + "DTO";
            string pk = _Options.Table.Attributes.FirstOrDefault(a => a.IsPrimarykey)?.Name ?? _Options.Table.Attributes[0].Name;

            // اللاحقة والكلمات المفتاحية
            string suffix = isAsync ? "Async" : "";
            string asyncKwd = isAsync ? "async " : "";
            string awaitKwd = isAsync ? "await " : "";

            // ===== Namespaces =====
            sb.AppendLine("using " + _Options.Namespace + "_DataAccess;");
            sb.AppendLine("using System.Collections.Generic;");
            if (isAsync) sb.AppendLine("using System.Threading.Tasks;");
            sb.AppendLine();

            sb.AppendLine($"namespace {_Options.Namespace}_BusinessLogic");
            sb.AppendLine("{");

            // ===== Class Start =====
            sb.AppendLine(clsUtil.GetTab(1) + $"public class {className}");
            sb.AppendLine(clsUtil.GetTab(1) + "{");

            // Enum Mode & Properties
            sb.AppendLine(clsUtil.GetTab(2) + "public enum enMode { AddNew = 0, Update = 1 };");
            sb.AppendLine(clsUtil.GetTab(2) + "private enMode _Mode = enMode.AddNew;");
            sb.AppendLine();

            foreach (var attr in _Options.Table.Attributes)
                sb.AppendLine(clsUtil.GetTab(2) + $"public {attr.DataTypeTXT} {attr.Name} {{ get; set; }}");

            sb.AppendLine();

            // FK Navigation Properties
            foreach (var fk in _Options.Table.Attributes.Where(a => a.IsForignkey))
            {
                string fkClass = "cls" + fk.ReferencesTable!;
                sb.AppendLine(clsUtil.GetTab(2) + $"public {fkClass.DeletePluralSuffix()}? {fk.Name.Replace("ID", "Info")} {{ get; set; }}");
            }
            sb.AppendLine();

            // DTO Property
            sb.AppendLine(clsUtil.GetTab(2) + $"public {dtoName} Get{dtoName}");
            sb.AppendLine(clsUtil.GetTab(2) + "{");
            sb.AppendLine(clsUtil.GetTab(3) + "get => " + $"new {dtoName}({string.Join(", ", _Options.Table.Attributes.Select(a => a.Name))});");
            sb.AppendLine(clsUtil.GetTab(2) + "}");
            sb.AppendLine();

            // Constructors
            sb.Append(GenerateDefaultConstructor());
            sb.AppendLine(clsUtil.GetTab(2) + $"private {className}({dtoName} dto, enMode mode = enMode.AddNew)");
            sb.AppendLine(clsUtil.GetTab(2) + "{");
            foreach (var attr in _Options.Table.Attributes)
                sb.AppendLine(clsUtil.GetTab(3) + $"this.{attr.Name} = dto.{attr.Name};");
            sb.AppendLine(clsUtil.GetTab(3) + "_Mode = mode;");
            sb.AppendLine(clsUtil.GetTab(2) + "}");
            sb.AppendLine();

            // ===== Factory Method (Create) =====
            string createRet = isAsync ? $"Task<{className}>" : className;
            sb.AppendLine(clsUtil.GetTab(2) + $"public static {asyncKwd}{createRet} Create{suffix}({dtoName} dto, enMode mode = enMode.AddNew)");
            sb.AppendLine(clsUtil.GetTab(2) + "{");
            sb.AppendLine(clsUtil.GetTab(3) + $"var obj = new {className}(dto, mode);");
            foreach (var fk in _Options.Table.Attributes.Where(a => a.IsForignkey))
            {
                string fkClass = "cls" + fk.ReferencesTable!;
                string nullableCheck = fk.IsNull ? $" ?? -1" : "";

                sb.AppendLine(clsUtil.GetTab(3) + $"obj.{fk.Name.Replace("ID", "Info")} = {awaitKwd}{fkClass.DeletePluralSuffix()}.GetByID{suffix}(dto.{fk.Name}{nullableCheck});");
            }
            sb.AppendLine(clsUtil.GetTab(3) + "return obj;");
            sb.AppendLine(clsUtil.GetTab(2) + "}");
            sb.AppendLine();

            // ===== GetByID =====
            string getByIdRet = isAsync ? $"Task<{className}?>" : $"{className}?";
            sb.AppendLine(clsUtil.GetTab(2) + $"public static {asyncKwd}{getByIdRet} GetByID{suffix}({_Options.Table.Attributes.First(a => a.IsPrimarykey).DataTypeTXT} {pk})");
            sb.AppendLine(clsUtil.GetTab(2) + "{");
            sb.AppendLine(clsUtil.GetTab(3) + $"{dtoName}? dto = {awaitKwd}cls{TableName}DataAccess.Get{TableName}ByID{suffix}({pk});");
            sb.AppendLine(clsUtil.GetTab(3) + $"if (dto != null) return {awaitKwd}Create{suffix}(dto, enMode.Update);");
            sb.AppendLine(clsUtil.GetTab(3) + "return null;");
            sb.AppendLine(clsUtil.GetTab(2) + "}");
            sb.AppendLine();

            // ===== Add New & Update (Private) =====
            string boolRet = isAsync ? "Task<bool>" : "bool";
            sb.AppendLine(clsUtil.GetTab(2) + $"private {asyncKwd}{boolRet} _AddNew{suffix}()");
            sb.AppendLine(clsUtil.GetTab(2) + "{");
            sb.AppendLine(clsUtil.GetTab(3) + $"this.{pk} = {awaitKwd}cls{TableName}DataAccess.AddNew{suffix}(this.Get{dtoName});");
            sb.AppendLine(clsUtil.GetTab(3) + $"return this.{pk} != -1;");
            sb.AppendLine(clsUtil.GetTab(2) + "}");
            sb.AppendLine();

            sb.AppendLine(clsUtil.GetTab(2) + $"private {asyncKwd}{boolRet} _Update{suffix}()");
            sb.AppendLine(clsUtil.GetTab(2) + "{");
            sb.AppendLine(clsUtil.GetTab(3) + $"return {awaitKwd}cls{TableName}DataAccess.Update{suffix}(this.Get{dtoName});");
            sb.AppendLine(clsUtil.GetTab(2) + "}");
            sb.AppendLine();

            // ===== Save =====
            sb.AppendLine(clsUtil.GetTab(2) + $"public {asyncKwd}{boolRet} Save{suffix}()");
            sb.AppendLine(clsUtil.GetTab(2) + "{");
            sb.AppendLine(clsUtil.GetTab(3) + "bool result = false;");
            sb.AppendLine(clsUtil.GetTab(3) + "switch (_Mode)");
            sb.AppendLine(clsUtil.GetTab(3) + "{");
            sb.AppendLine(clsUtil.GetTab(4) + "case enMode.AddNew:");
            sb.AppendLine(clsUtil.GetTab(5) + $"if ({awaitKwd}this._AddNew{suffix}()) {{ _Mode = enMode.Update; result = true; }}");
            sb.AppendLine(clsUtil.GetTab(5) + "break;");
            sb.AppendLine(clsUtil.GetTab(4) + "case enMode.Update:");
            sb.AppendLine(clsUtil.GetTab(5) + $"if ({awaitKwd}this._Update{suffix}()) result = true;");
            sb.AppendLine(clsUtil.GetTab(5) + "break;");
            sb.AppendLine(clsUtil.GetTab(3) + "}");
            sb.AppendLine(clsUtil.GetTab(3) + "return result;");
            sb.AppendLine(clsUtil.GetTab(2) + "}");
            sb.AppendLine();

            // ===== Delete, Exist, GetAll =====
            sb.AppendLine(clsUtil.GetTab(2) + $"public static {asyncKwd}{boolRet} Delete{suffix}({_Options.Table.Attributes.First(a => a.IsPrimarykey).DataTypeTXT} {pk}) => {awaitKwd}cls{TableName}DataAccess.Delete{suffix}({pk});");
            sb.AppendLine();
            sb.AppendLine(clsUtil.GetTab(2) + $"public static {asyncKwd}{boolRet} IsExist{suffix}({_Options.Table.Attributes.First(a => a.IsPrimarykey).DataTypeTXT} {pk}) => {awaitKwd}cls{TableName}DataAccess.IsExist{suffix}({pk});");
            sb.AppendLine();

            string getAllRet = isAsync ? $"Task<List<{dtoName}>>" : $"List<{dtoName}>";
            sb.AppendLine(clsUtil.GetTab(2) + $"public static {asyncKwd}{getAllRet} GetAll{suffix}() => {awaitKwd}cls{TableName}DataAccess.GetAll{suffix}();");

            // ===== Class End =====
            sb.AppendLine(clsUtil.GetTab(1) + "}");
            sb.AppendLine("}");

            return sb;
        }
        public StringBuilder GenerateDefaultConstructor()
        {
            StringBuilder sb = new StringBuilder();
            string className = "cls" + _Options.Table.NameWithoutSuffix;

            sb.AppendLine(clsUtil.GetTab(2) + $"public {className}()");
            sb.AppendLine(clsUtil.GetTab(2) + "{");

            foreach (var attr in _Options.Table.Attributes)
            {
                string defaultValue = GetDefaultValue(attr.DataTypeTXT, attr.IsNull);
                sb.AppendLine(clsUtil.GetTab(3) + $"this.{attr.Name} = {defaultValue};");
            }

            sb.AppendLine(clsUtil.GetTab(3) + "_Mode = enMode.AddNew;");
            sb.AppendLine(clsUtil.GetTab(2) + "}");
            return sb;
        }
        private string GetDefaultValue(string type, bool isNull)
        {
            switch (type.ToLower())
            {
                case "int": return isNull ? "null" : "-1";
                case "long": return isNull ? "null" : "-1L";
                case "short": return isNull ? "null" : "(short)-1";
                case "byte": return isNull ? "null" : "(byte)0";
                case "bool": return "false";
                case "string": return "\"\"";
                case "datetime": return isNull ? "null" : "DateTime.Now";
                case "decimal": return "0m";
                case "double": return "0.0";
                case "float": return "0f";
                case "guid": return "Guid.Empty";
                default: return "null";
            }
        }
    }
}
