using System;
using System.Reflection;

namespace EMR.EFMODEL.Decorator
{
    public class AppCreatorDecorator
    {
        public static void Set<RAW>(RAW raw)
        {
            try
            {
                PropertyInfo piCreator = typeof(RAW).GetProperty("APP_CREATOR");
                PropertyInfo piModifier = typeof(RAW).GetProperty("APP_MODIFIER");

                piCreator.SetValue(raw, "EMR");
                piModifier.SetValue(raw, "EMR");
            }
            catch (Exception)
            {
                
            }
        }
    }
}
