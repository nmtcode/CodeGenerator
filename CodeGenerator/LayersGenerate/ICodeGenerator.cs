using Code_Generator.LayersGenerate;
using System.Text;

public interface ICode_Generator
{
    string Namespace { get; set; }
    string DBName { get; set; }
    string ConnectionString { get; set; } // أضفت هذا للسهولة
    bool IsAsync { get; set; } // إضافة هذا السطر
}

public interface ILayer
{
    // كل طبقة يجب أن تعرف كيف تولد محتواها بناءً على الجدول
    StringBuilder Generate(LayerOptions layerOptions);
}