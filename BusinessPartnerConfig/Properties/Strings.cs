using MBMScripts;
using System;
using System.Xml.Linq;

namespace BusinessPartnerConfig.Properties
{
    internal partial class Strings
    {
        public static string Get(string key)
        {
            if(key.StartsWith("#")) 
            {
                return SeqLocalization.Localize(key);
            };
            return ResourceManager.GetString(key, resourceCulture) ?? key;
        }

        /// <summary>
        /// Gets the localized string with format:
        /// <br>  {0} => index</br>
        /// <br>  {1} => ordinalSuffix</br>
        /// </summary>
        /// <param name="key"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public static string Get(string key, int index)
        {
            string text = ResourceManager.GetString(key, resourceCulture) ?? key;
            string ordinalSuffix = GetOrdinalSuffix(index);
            return string.Format(text, index, ordinalSuffix);
        }

        public static string GetOrdinalSuffix(int index)
        {
            int lastTwoDigits = index % 100;
            if (lastTwoDigits >= 11 && lastTwoDigits <= 13)
            {
                return index + "th";
            }
            int lastDigit = index % 10;
            string suffix = lastDigit switch
            {
                1 => "st",
                2 => "nd",
                3 => "rd",
                _ => "th"
            };
            return suffix;
        }
    }
}
