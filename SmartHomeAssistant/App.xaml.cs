using System.Windows;
using SmartHomeAssistant.Converters;

namespace SmartHomeAssistant
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Регистрируем конвертеры в ресурсах
            Resources.Add("BoolToStatusConverter", new BoolToStatusConverter());
            Resources.Add("BoolToBoughtStatusConverter", new BoolToBoughtStatusConverter());
            Resources.Add("BoolToTextDecoration", new BoolToTextDecorationConverter());
            Resources.Add("BoolToFontWeight", new BoolToFontWeightConverter());
        }
    }
}