using Code_Generator.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code_Generator.LayersGenerate
{
    public class clsStoredProcedure
    {

        private LayerOptions _Options;
        public clsStoredProcedure(LayerOptions Options)
        {
            _Options = Options;
        }

        public StringBuilder GenerateAllSP()
        {
            StringBuilder sb = new StringBuilder();

            string tableName = _Options.Table.NameWithoutSuffix;
            string pk = _Options.Table.Attributes.FirstOrDefault(a => a.IsPrimarykey)?.Name ?? _Options.Table.Attributes[0].Name;

            // Helper function for DROP + CREATE + GO
            void AppendSPHeader(string spName)
            {
                sb.AppendLine($"use {_Options.DB_Name};");
                sb.AppendLine($"-- ==============================================");
                sb.AppendLine($"-- Procedure: {spName}");
                sb.AppendLine($"-- ==============================================");
                sb.AppendLine($"IF OBJECT_ID('{spName}', 'P') IS NOT NULL DROP PROCEDURE {spName};");
                sb.AppendLine("GO\n");
            }

            // ===== SP Add =====
            string addSP = $"SP_AddNew{tableName}";
            AppendSPHeader(addSP);
            sb.AppendLine($"CREATE PROCEDURE {addSP}");

            var addAttrs = _Options.Table.Attributes.Where(a => !a.IsPrimarykey).ToList();
            for (int i = 0; i < addAttrs.Count; i++)
            {
                var attr = addAttrs[i];
                sb.AppendLine($"    @{attr.Name} {GetSQLType(attr)}{(i < addAttrs.Count - 1 ? "," : "")}");
            }

            sb.AppendLine($", @New{pk} {GetSQLType(_Options.Table.Attributes.First(a => a.Name == pk))} OUTPUT");
            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"    INSERT INTO {_Options.Table.Name} ({string.Join(", ", addAttrs.Select(a => a.Name))})");
            sb.AppendLine($"    VALUES ({string.Join(", ", addAttrs.Select(a => "@" + a.Name))});");
            sb.AppendLine($"    SET @New{pk} = SCOPE_IDENTITY();");
            sb.AppendLine("END");
            sb.AppendLine("GO\n");

            // ===== SP Update =====
            string updateSP = $"SP_Update{tableName}";
            AppendSPHeader(updateSP);
            sb.AppendLine($"CREATE PROCEDURE {updateSP}");

            var allAttrs = _Options.Table.Attributes.ToList();
            for (int i = 0; i < allAttrs.Count; i++)
            {
                var attr = allAttrs[i];
                sb.AppendLine($"    @{attr.Name} {GetSQLType(attr)}{(i < allAttrs.Count - 1 ? "," : "")}");
            }
            sb.AppendLine($", @UpdateResult INT OUTPUT");
            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"    UPDATE {_Options.Table.Name} SET");
            sb.AppendLine(string.Join(",\n", _Options.Table.Attributes.Where(a => !a.IsPrimarykey)
                .Select(a => $"        {a.Name} = @{a.Name}")));
            sb.AppendLine($"    WHERE {pk} = @{pk};");
            sb.AppendLine("    SET @UpdateResult = 1;");
            sb.AppendLine("END");
            sb.AppendLine("GO\n");

            // ===== SP Delete =====
            string deleteSP = $"SP_Delete{tableName}";
            AppendSPHeader(deleteSP);
            sb.AppendLine($"CREATE PROCEDURE {deleteSP}");
            sb.AppendLine($"    @{pk} {GetSQLType(_Options.Table.Attributes.First(a => a.Name == pk))},");
            sb.AppendLine("    @DeleteResult INT OUTPUT");
            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"    DELETE FROM {_Options.Table.Name} WHERE {pk} = @{pk};");
            sb.AppendLine("    SET @DeleteResult = 1;");
            sb.AppendLine("END");
            sb.AppendLine("GO\n");

            // ===== SP GetAll =====
            string getAllSP = $"SP_GetAll{tableName}";
            AppendSPHeader(getAllSP);
            sb.AppendLine($"CREATE PROCEDURE {getAllSP}");
            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"    SELECT * FROM {_Options.Table.Name};");
            sb.AppendLine("END");
            sb.AppendLine("GO\n");

            // ===== SP FindByID =====
            string findSP = $"SP_Get{tableName}ByID";
            AppendSPHeader(findSP);
            sb.AppendLine($"CREATE PROCEDURE {findSP}");
            sb.AppendLine($"    @{pk} {GetSQLType(_Options.Table.Attributes.First(a => a.Name == pk))}");
            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"    SELECT * FROM {_Options.Table.Name} WHERE {pk} = @{pk};");
            sb.AppendLine("END");
            sb.AppendLine("GO\n");

            // ===== SP IsExist =====
            string existSP = $"SP_IsExist{tableName}";
            AppendSPHeader(existSP);
            sb.AppendLine($"CREATE PROCEDURE {existSP}");
            sb.AppendLine($"    @{pk} {GetSQLType(_Options.Table.Attributes.First(a => a.Name == pk))},");
            sb.AppendLine("    @IsExistResult INT OUTPUT");
            sb.AppendLine("AS");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"    IF EXISTS (SELECT 1 FROM {_Options.Table.Name} WHERE {pk} = @{pk})");
            sb.AppendLine("        SET @IsExistResult = 1;");
            sb.AppendLine("    ELSE");
            sb.AppendLine("        SET @IsExistResult = 0;");
            sb.AppendLine("END");
            sb.AppendLine("GO\n");

            return sb;
        }

        private string GetSQLType(clsAttribute attr)
        {
            return attr.DataType switch
            {
                clsAttribute.EnType.Int => "INT",
                clsAttribute.EnType.Long => "BIGINT",
                clsAttribute.EnType.Short => "SMALLINT",
                clsAttribute.EnType.Byte => "TINYINT",
                clsAttribute.EnType.Bool => "BIT",
                clsAttribute.EnType.Decimal => "DECIMAL(18,2)",
                clsAttribute.EnType.Double => "FLOAT",
                clsAttribute.EnType.Float => "REAL",
                clsAttribute.EnType.String => "NVARCHAR(255)",
                clsAttribute.EnType.DateTime => "DATETIME",
                clsAttribute.EnType.Guid => "UNIQUEIDENTIFIER",
                _ => "NVARCHAR(MAX)"
            };
        }
    }
}
