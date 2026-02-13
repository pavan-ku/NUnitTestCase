

namespace Naava.Application.Helpers
{
    public class HtmlHelper
    {
        public HtmlHelper()
        {

        }
        public string ReplacePlaceholders(Dictionary<string, object> dataDictionary, string htmlString)
        {

            foreach (var keyValuePair in dataDictionary)
            {

                string placeholder = "{" + keyValuePair.Key + "}";
                object value = keyValuePair.Value;

                if (value != null)
                {
                    string? replacement = value.ToString();
                    htmlString = htmlString.Replace(placeholder, replacement);
                }
            }

            return htmlString;

        }

    }
}
