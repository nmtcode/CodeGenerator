using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Code_Generator.Helper
{
    public static class clsUtil
    {
        public static string CleanAndCapitalize(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return string.Empty;

            // إزالة المسافات الزائدة أولًا
            str = str.Trim();

            // تقسيم الجملة إلى كلمات
            string[] words = str.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // تحويل كل كلمة إلى Capital
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > 0)
                    words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1).ToLower();
            }

            // إعادة تجميع الكلمات بدون مسافات
            return string.Join("", words);
        }
        public static string GetTab(int count)
        {
            return new string('\t', count);
        }

        // 🟢 دالة تحويل الاسم إلى PascalCase وحذف المسافات
        public static string ToPascalCase(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            // تقسيم على حسب المسافات
            var words = input.Split(new[] { ' ', '_', '-' }, StringSplitOptions.RemoveEmptyEntries);

            // نخلي أول حرف كابيتال والباقي سمول
            var result = string.Concat(words.Select(w => char.ToUpper(w[0]) + w.Substring(1).ToLower()));

            return result;
        }
        public static string DeletePluralSuffix(this string name)
        {
            if (string.IsNullOrEmpty(name)) return name;

            string lowerName = name.ToLower();

            // استثناءات شائعة
            switch (lowerName)
            {
                case "people": return "Person";
                case "children": return "Child";
                case "men": return "Man";
                case "women": return "Woman";
                case "teeth": return "Tooth";
                case "feet": return "Foot";
                case "mice": return "Mouse";
                case "geese": return "Goose";
                case "oxen": return "Ox";
                case "lice": return "Louse";
                case "data": return "Datum";
                case "indices": return "Index";
                case "matrices": return "Matrix";
                case "criteria": return "Criterion";
                case "phenomena": return "Phenomenon";
                case "bacteria": return "Bacterium";
                case "cacti": return "Cactus";
            }

            // كلمات تنتهي بـ ies → y
            if (name.EndsWith("ies", StringComparison.OrdinalIgnoreCase))
                return name.Substring(0, name.Length - 3) + "y";

            // كلمات تنتهي بـ es → حذف es فقط إذا قبلها حرف ساكن مناسب
            if (name.EndsWith("es", StringComparison.OrdinalIgnoreCase))
            {
                string beforeEs = name.Substring(name.Length - 3, 1).ToLower();
                string lastTwo = name.Length >= 4 ? name.Substring(name.Length - 4, 2).ToLower() : "";
                if ("sxz".Contains(beforeEs) || lastTwo == "ch" || lastTwo == "sh")
                    return name.Substring(0, name.Length - 2);
            }

            // كلمات تنتهي بـ s → حذف s فقط إذا الكلمة أطول من 2 حرف
            if (name.EndsWith("s", StringComparison.OrdinalIgnoreCase) && name.Length > 2)
                return name.Substring(0, name.Length - 1);

            return name; // لم ينطبق شيء
        }
        public static string ToPlural(this string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            // القاعدة: إذا انتهت بـ y وما قبلها حرف ساكن -> ies
            if (text.EndsWith("y", StringComparison.OrdinalIgnoreCase) &&
                !"aeiou".Contains(char.ToLower(text[text.Length - 2])))
            {
                return text.Substring(0, text.Length - 1) + "ies";
            }

            // القاعدة: إذا انتهت بـ s, ch, sh, x, z -> es
            if (text.EndsWith("s", StringComparison.OrdinalIgnoreCase) ||
                text.EndsWith("sh", StringComparison.OrdinalIgnoreCase) ||
                text.EndsWith("ch", StringComparison.OrdinalIgnoreCase) ||
                text.EndsWith("x", StringComparison.OrdinalIgnoreCase) ||
                text.EndsWith("z", StringComparison.OrdinalIgnoreCase))
            {
                return text + "es";
            }

            // القاعدة العامة
            return text + "s";
        }
    }



}
