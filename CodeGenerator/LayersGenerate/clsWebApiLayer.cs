using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Code_Generator.Helper;

namespace Code_Generator.LayersGenerate
{
    public class clsWebApiController
    {
        private LayerOptions _Options;
        public clsWebApiController(LayerOptions Options)
        {
            _Options = Options;
        }
        public StringBuilder GenerateAPIController()
        {
            StringBuilder sb = new StringBuilder();

            bool isAsync = _Options.IsAsync;
            bool isSecured = _Options.IsSecured;
            string tableName = _Options.Table.NameWithoutSuffix;

            // استخدام الدالة الموجودة في الـ Util للحصول على صيغة الجمع الصحيحة
            string pluralName = tableName.ToPlural();

            string pk = _Options.Table.Attributes.FirstOrDefault(a => a.IsPrimarykey)?.Name ?? _Options.Table.Attributes[0].Name;
            string controllerName = $"{pluralName}Controller";

            // إعداد الكلمات المفتاحية بناءً على خيار Async
            string asyncKwd = isAsync ? "async " : "";
            string awaitKwd = isAsync ? "await " : "";
            string taskActionResult = isAsync ? "Task<ActionResult" : "ActionResult";
            string suffix = isAsync ? "Async" : "";

            // ===== Namespaces =====
            sb.AppendLine("using Microsoft.AspNetCore.Mvc;");
            sb.AppendLine("using System.Collections.Generic;");
            if (isAsync) sb.AppendLine("using System.Threading.Tasks;");
            sb.AppendLine("using Microsoft.AspNetCore.Http;");
            if (isSecured)
            {
                sb.AppendLine("using Microsoft.AspNetCore.Authorization;");
                sb.AppendLine("using Microsoft.AspNetCore.RateLimiting;");
                sb.AppendLine("using System.Security.Claims;");
            }
            sb.AppendLine($"using {_Options.Namespace}_DataAccess;");
            sb.AppendLine($"using {_Options.Namespace}_BusinessLogic;");
            sb.AppendLine();

            sb.AppendLine($"namespace {_Options.Namespace + ".Controllers"}");
            sb.AppendLine("{");

            // ===== Controller Attributes =====
            if (isSecured)
            {
                sb.AppendLine(clsUtil.GetTab(1) + "[Authorize]");
                sb.AppendLine(clsUtil.GetTab(1) + "[EnableRateLimiting(\"AuthLimiter\")]");
            }
            sb.AppendLine(clsUtil.GetTab(1) + "[ApiController]");
            sb.AppendLine(clsUtil.GetTab(1) + $"[Route(\"api/{pluralName}\")]");
            sb.AppendLine(clsUtil.GetTab(1) + $"public class {controllerName} : ControllerBase");
            sb.AppendLine(clsUtil.GetTab(1) + "{");

            // ===== GetByID =====
            sb.AppendLine(clsUtil.GetTab(2) + $"[HttpGet(\"{{{pk}}}\", Name = \"Get{tableName}ById\")]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[ProducesResponseType(StatusCodes.Status200OK)]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[ProducesResponseType(StatusCodes.Status404NotFound)]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[ProducesResponseType(StatusCodes.Status400BadRequest)]");

            string authServiceParam = isSecured ? $", [FromServices] IAuthorizationService authorizationService" : "";
            sb.AppendLine(clsUtil.GetTab(2) + $"public {asyncKwd}{taskActionResult}<cls{tableName}DTO>> Get{tableName}ById(int {pk}{authServiceParam})");
            sb.AppendLine(clsUtil.GetTab(2) + "{");
            sb.AppendLine(clsUtil.GetTab(3) + $"if ({pk} <= 0) return BadRequest(\"Invalid {pk}\");");
            sb.AppendLine();
            sb.AppendLine(clsUtil.GetTab(3) + $"var item = {awaitKwd}cls{tableName}.GetByID{suffix}({pk});");
            sb.AppendLine(clsUtil.GetTab(3) + $"if (item == null) return NotFound($\"{tableName} with ID {{{pk}}} not found.\");");

            if (isSecured)
            {
                sb.AppendLine();
                sb.AppendLine(clsUtil.GetTab(3) + $"var authResult = await authorizationService.AuthorizeAsync(User, {pk}, \"{tableName}OwnerOrAdmin\");");
                sb.AppendLine(clsUtil.GetTab(3) + "if (!authResult.Succeeded) return Forbid();");
            }

            sb.AppendLine(clsUtil.GetTab(3) + $"return Ok(item.Getcls{tableName}DTO);");
            sb.AppendLine(clsUtil.GetTab(2) + "}\n");

            // ===== GetAll =====
            if (isSecured) sb.AppendLine(clsUtil.GetTab(2) + "[Authorize(Roles = \"Admin\")]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[HttpGet(\"All\", Name = \"GetAll{pluralName}\")]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[ProducesResponseType(StatusCodes.Status200OK)]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[ProducesResponseType(StatusCodes.Status404NotFound)]");
            sb.AppendLine(clsUtil.GetTab(2) + $"public {asyncKwd}{taskActionResult}<IEnumerable<cls{tableName}DTO>>> GetAll{pluralName}()");
            sb.AppendLine(clsUtil.GetTab(2) + "{");
            sb.AppendLine(clsUtil.GetTab(3) + $"var list = {awaitKwd}cls{tableName}.GetAll{suffix}();");
            sb.AppendLine(clsUtil.GetTab(3) + "if (list == null || list.Count == 0) return NotFound(\"No Data Found!\");");
            sb.AppendLine(clsUtil.GetTab(3) + "return Ok(list);");
            sb.AppendLine(clsUtil.GetTab(2) + "}\n");

            // ===== Add New =====
            if (isSecured) sb.AppendLine(clsUtil.GetTab(2) + "[Authorize(Roles = \"Admin\")]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[HttpPost(Name = \"Add{tableName}\")]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[ProducesResponseType(StatusCodes.Status201Created)]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[ProducesResponseType(StatusCodes.Status400BadRequest)]");
            sb.AppendLine(clsUtil.GetTab(2) + $"public {asyncKwd}{taskActionResult}<cls{tableName}DTO>> Add{tableName}(cls{tableName}DTO newDTO)");
            sb.AppendLine(clsUtil.GetTab(2) + "{");
            sb.AppendLine(clsUtil.GetTab(3) + "if (newDTO == null) return BadRequest(\"Invalid data.\");");
            sb.AppendLine();
            sb.AppendLine(clsUtil.GetTab(3) + $"var entity = {awaitKwd}cls{tableName}.Create{suffix}(newDTO, cls{tableName}.enMode.AddNew);");
            sb.AppendLine(clsUtil.GetTab(3) + $"if ({awaitKwd}entity.Save{suffix}())");
            sb.AppendLine(clsUtil.GetTab(3) + "{");
            sb.AppendLine(clsUtil.GetTab(4) + $"return CreatedAtRoute(\"Get{tableName}ById\", new {{ {pk} = entity.{pk} }}, entity.Getcls{tableName}DTO);");
            sb.AppendLine(clsUtil.GetTab(3) + "}");
            sb.AppendLine(clsUtil.GetTab(3) + "return BadRequest(\"Unable to add item.\");");
            sb.AppendLine(clsUtil.GetTab(2) + "}\n");

            // ===== Update =====
            if (isSecured) sb.AppendLine(clsUtil.GetTab(2) + "[Authorize(Roles = \"Admin\")]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[HttpPut(\"{{{pk}}}\", Name = \"Update{tableName}\")]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[ProducesResponseType(StatusCodes.Status200OK)]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[ProducesResponseType(StatusCodes.Status400BadRequest)]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[ProducesResponseType(StatusCodes.Status404NotFound)]");
            sb.AppendLine(clsUtil.GetTab(2) + $"public {asyncKwd}{taskActionResult}<cls{tableName}DTO>> Update{tableName}(int {pk}, cls{tableName}DTO updatedDTO)");
            sb.AppendLine(clsUtil.GetTab(2) + "{");
            sb.AppendLine(clsUtil.GetTab(3) + $"if (updatedDTO == null || {pk} <= 0) return BadRequest(\"Invalid data.\");");
            sb.AppendLine();
            sb.AppendLine(clsUtil.GetTab(3) + $"var entity = {awaitKwd}cls{tableName}.GetByID{suffix}({pk});");
            sb.AppendLine(clsUtil.GetTab(3) + "if (entity == null) return NotFound();");
            sb.AppendLine();
            foreach (var attr in _Options.Table.Attributes.Where(a => !a.IsPrimarykey))
            {
                sb.AppendLine(clsUtil.GetTab(3) + $"entity.{attr.Name} = updatedDTO.{attr.Name};");
            }
            sb.AppendLine();
            sb.AppendLine(clsUtil.GetTab(3) + $"if ({awaitKwd}entity.Save{suffix}()) return Ok(entity.Getcls{tableName}DTO);");
            sb.AppendLine(clsUtil.GetTab(3) + "return BadRequest(\"Unable to update item.\");");
            sb.AppendLine(clsUtil.GetTab(2) + "}\n");

            // ===== Delete =====
            if (isSecured) sb.AppendLine(clsUtil.GetTab(2) + "[Authorize(Roles = \"Admin\")]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[HttpDelete(\"{{{pk}}}\", Name = \"Delete{tableName}\")]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[ProducesResponseType(StatusCodes.Status200OK)]");
            sb.AppendLine(clsUtil.GetTab(2) + $"[ProducesResponseType(StatusCodes.Status404NotFound)]");
            sb.AppendLine(clsUtil.GetTab(2) + $"public {asyncKwd}{taskActionResult}<string>> Delete{tableName}(int {pk})");
            sb.AppendLine(clsUtil.GetTab(2) + "{");
            sb.AppendLine(clsUtil.GetTab(3) + $"if ({pk} <= 0) return BadRequest();");
            sb.AppendLine(clsUtil.GetTab(3) + $"if ({awaitKwd}cls{tableName}.Delete{suffix}({pk})) return Ok($\"{tableName} deleted.\");");
            sb.AppendLine(clsUtil.GetTab(3) + "return NotFound();");
            sb.AppendLine(clsUtil.GetTab(2) + "}\n");

            sb.AppendLine(clsUtil.GetTab(1) + "}");
            sb.AppendLine("}");

            return sb;
        }
    }
}
