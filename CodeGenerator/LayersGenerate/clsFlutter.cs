using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code_Generator.LayersGenerate
{
    public class clsFlutter
    {
        private LayerOptions _Options;
        public clsFlutter(LayerOptions Options)
        {
            _Options = Options;
        }
        public StringBuilder GenerateFlutterService()
        {
            StringBuilder sb = new StringBuilder();
            string className = _Options.Table.NameWithoutSuffix;
            string apiRoute = _Options.Table.Name; // نفس اسم الجدول في API

            sb.AppendLine("import 'dart:convert';");
            sb.AppendLine("import 'package:http/http.dart' as http;");
            sb.AppendLine($"import '{className}DTO.dart';\n");

            sb.AppendLine($"class {className}Service {{");
            sb.AppendLine("  final String baseUrl = 'http://YOUR_API_URL/api/" + apiRoute + "';\n");

            // getAll
            sb.AppendLine($"  Future<List<{className}DTO>> getAll() async {{");
            sb.AppendLine("    var response = await http.get(Uri.parse(baseUrl + '/GetAll" + className + "s'));");
            sb.AppendLine("    if (response.statusCode == 200) {");
            sb.AppendLine("      List jsonList = json.decode(response.body);");
            sb.AppendLine($"      return jsonList.map((e) => {className}DTO.fromJson(e)).toList();");
            sb.AppendLine("    }");
            sb.AppendLine("    return [];");
            sb.AppendLine("  }\n");

            // getByID
            sb.AppendLine($"  Future<{className}DTO?> getByID(int id) async {{");
            sb.AppendLine("    var response = await http.get(Uri.parse(baseUrl + '/Get" + className + "ByID/$id'));");
            sb.AppendLine("    if (response.statusCode == 200) {");
            sb.AppendLine($"      return {className}DTO.fromJson(json.decode(response.body));");
            sb.AppendLine("    }");
            sb.AppendLine("    return null;");
            sb.AppendLine("  }\n");

            // add
            sb.AppendLine($"  Future<bool> add({className}DTO item) async {{");
            sb.AppendLine("    var response = await http.post(Uri.parse(baseUrl + '/AddNew" + className + "'),");
            sb.AppendLine("        headers: {'Content-Type': 'application/json'}, body: json.encode(item.toJson()));");
            sb.AppendLine("    return response.statusCode == 201;");
            sb.AppendLine("  }\n");

            // update
            sb.AppendLine($"  Future<bool> update({className}DTO item) async {{");
            sb.AppendLine("    var response = await http.put(Uri.parse(baseUrl + '/Update" + className + "'),");
            sb.AppendLine("        headers: {'Content-Type': 'application/json'}, body: json.encode(item.toJson()));");
            sb.AppendLine("    return response.statusCode == 200;");
            sb.AppendLine("  }\n");

            // delete
            sb.AppendLine("  Future<bool> delete(int id) async {");
            sb.AppendLine("    var response = await http.delete(Uri.parse(baseUrl + '/Delete" + className + "ByID/$id'));");
            sb.AppendLine("    return response.statusCode == 200;");
            sb.AppendLine("  }");

            sb.AppendLine("}");
            return sb;
        }
        public StringBuilder GenerateFlutterDTO()
        {
            StringBuilder sb = new StringBuilder();
            string className = _Options.Table.NameWithoutSuffix;

            sb.AppendLine($"class {className}DTO {{");

            // خصائص الجدول
            foreach (var attr in _Options.Table.Attributes)
            {
                string type = ConvertToFlutterType(attr.DataTypeTXT.ToLower());
                sb.AppendLine($"  {type}? {attr.Name};");
            }

            sb.AppendLine();
            // Constructor
            sb.AppendLine($"  {className}DTO({{");
            foreach (var attr in _Options.Table.Attributes)
            {
                sb.AppendLine($"    this.{attr.Name},");
            }
            sb.AppendLine("  });\n");

            // fromJson
            sb.AppendLine($"  factory {className}DTO.fromJson(Map<String, dynamic> json) => {className}DTO(");
            foreach (var attr in _Options.Table.Attributes)
            {
                string cast = ConvertToFlutterCast(attr.DataTypeTXT.ToLower());
                sb.AppendLine($"    {attr.Name}: json['{attr.Name}']{cast},");
            }
            sb.AppendLine("  );\n");

            // toJson
            sb.AppendLine("  Map<String, dynamic> toJson() => {");
            foreach (var attr in _Options.Table.Attributes)
            {
                sb.AppendLine($"    '{attr.Name}': {attr.Name},");
            }
            sb.AppendLine("  };");

            sb.AppendLine("}");
            return sb;
        }
        // مساعدة لتحويل نوع SQL إلى Flutter
        private string ConvertToFlutterType(string sqlType)
        {
            switch (sqlType.ToLower())
            {
                case "int": return "int";
                case "bigint": return "int";
                case "decimal": return "double";
                case "float": return "double";
                case "bit": return "bool";
                case "nvarchar":
                case "varchar":
                case "text":
                default: return "String";
            }
        }
        // مساعدة للـ cast في fromJson
        private string ConvertToFlutterCast(string sqlType)
        {
            switch (sqlType.ToLower())
            {
                case "int":
                case "bigint": return " as int?";
                case "decimal":
                case "float": return " as double?";
                case "bit": return " as bool?";
                default: return " as String?";
            }
        }
    }
}
