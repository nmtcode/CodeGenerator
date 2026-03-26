using Code_Generator.Helper;
using Code_Generator.LayersGenerate;
using System.Text;

namespace Code_Generator
{
    public class GeneratorOptions
    {
        public string Namespace { get; set; }
        public string DB_Name { get; set; }
        public string FolderPath { get; set; }
        public bool IsAsync { get; set; }
        public bool IsSecured { get; set; }

        public bool GenerateDataAccess { get; set; }
        public bool GenerateBusiness { get; set; }
        public bool GenerateApi { get; set; }
        public bool GenerateStoredProcedure { get; set; }
        public bool GenerateFlutter { get; set; }
    }

    public class CodeGenerator
    {
        private readonly GeneratorOptions _options;
        private readonly List<clsTable> _Tables;

        public CodeGenerator(GeneratorOptions options, List<clsTable> tables)
        {
            _options = options;
            _Tables = tables;
        }

        public void GenerateFullSystem()
        {
            LayerOptions layerOptions = new LayerOptions();

            layerOptions.Namespace = _options.Namespace;
            layerOptions.IsAsync = _options.IsAsync;
            layerOptions.DB_Name = _options.DB_Name;
            layerOptions.IsSecured = _options.IsSecured;
            foreach (var table in _Tables)
            {
                layerOptions.Table = table;
                if (_options.GenerateDataAccess)
                {
                    var dal = new DataAccessLayerGenerator().Generate(layerOptions);
                    SaveToFile(dal.ToString(), table.NameWithoutSuffix + "DataAccess.cs", $"DataAccess ({(layerOptions.IsAsync? "Async" : "Sync")})");
                }

                if (_options.GenerateBusiness)
                {
                    var bll = new BusinessLayerGenerator().Generate(layerOptions);
                    SaveToFile(bll.ToString(), table.NameWithoutSuffix + ".cs", $"Business ({(layerOptions.IsAsync ? "Async" : "Sync")})");
                }

                if (_options.GenerateApi)
                {
                    var bll = new WebApiLayerGenerator().Generate(layerOptions);
                    string Title = $"{(layerOptions.IsAsync ? "Async" : "Sync")}" + "_" + $"{(layerOptions.IsSecured ? "Secured" : "No Secured")}";
                    SaveToFile(bll.ToString(), table.NameWithoutSuffix + "Controller.cs", $"WebApiController ({Title})");
                }

                if (_options.GenerateStoredProcedure)
                {
                    var bll = new StoredProcedureGenerator().Generate(layerOptions);
                    SaveToFile(bll.ToString(), table.NameWithoutSuffix + ".sql", "StoredProcedure");
                }
                if (_options.GenerateFlutter)
                {
                    var bll = new FlutterDTOGenerator().Generate(layerOptions);
                    SaveToFile(bll.ToString(), table.NameWithoutSuffix + ".dart", "FlutterDTO");

                    bll = new FlutterServiceGenerator().Generate(layerOptions);
                    SaveToFile(bll.ToString(), table.NameWithoutSuffix + ".dart", "FlutterService");
                }
            }

        }

        private void SaveToFile(string content, string fileName, string subFolder)
        {
            try
            {
                // 1. تحديد المسار الكامل: FolderPath الذي اختاره المستخدم + اسم الطبقة
                string targetDirectory = Path.Combine(_options.FolderPath, _options.Namespace, subFolder);

                // 2. التأكد من وجود المجلد، وإذا لم يوجد يتم إنشاؤه
                if (!Directory.Exists(targetDirectory))
                {
                    Directory.CreateDirectory(targetDirectory);
                }

                // 3. دمج المسار مع اسم الملف
                string filePath = Path.Combine(targetDirectory, fileName);

                // 4. كتابة الملف (سيقوم بتبديله إذا كان موجوداً مسبقاً)
                File.WriteAllText(filePath, content, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                // يفضل هنا عمل Log للخطأ أو إظهار رسالة
                throw new Exception($"Error saving file {fileName}: {ex.Message}");
            }
        }
    }

    public class DataAccessLayerGenerator : ILayer
    {
        public StringBuilder Generate(LayerOptions layerOptions)
        {
            return new clsDataAcceess(layerOptions).GetFinalResault();
        }
    }

    public class BusinessLayerGenerator : ILayer
    {
        public StringBuilder Generate(LayerOptions layerOptions)
        {
            return new clsBusinessLogic(layerOptions).GenerateBusinessClass();
        }
    }

    public class WebApiLayerGenerator : ILayer
    {
        public StringBuilder Generate(LayerOptions layerOptions)
        {
            return new clsWebApiController(layerOptions).GenerateAPIController();
        }

    }

    public class StoredProcedureGenerator : ILayer
    {
        public StringBuilder Generate(LayerOptions layerOptions)
        {
            return new clsStoredProcedure(layerOptions).GenerateAllSP();
        }

    }
    public class FlutterDTOGenerator : ILayer
    {
        public StringBuilder Generate(LayerOptions layerOptions)
        {
            return new clsFlutter(layerOptions).GenerateFlutterDTO();
        }

    }
    public class FlutterServiceGenerator : ILayer
    {
        public StringBuilder Generate(LayerOptions layerOptions)
        {
            return new clsFlutter(layerOptions).GenerateFlutterService();
        }

    }

}