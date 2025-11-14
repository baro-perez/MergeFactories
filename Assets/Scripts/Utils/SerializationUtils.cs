using System;

namespace AlvaroPerez.MergeFactories.Utils
{
    public static class SerializationUtils
    {
        public static int DeserializeInt(string str, ref int tokenStart, string delimiter = null)
        {
            var token = string.IsNullOrEmpty(delimiter) ? str.Substring(tokenStart) :
                str.Substring(tokenStart, str.IndexOf(delimiter, tokenStart) - tokenStart);
            if (!int.TryParse(token, out var value))
            {
                throw new ArgumentException("bad format", nameof(str));
            }
            tokenStart += token.Length + (delimiter?.Length ?? 0);
            return value;
        }

        public static float DeserializeFloat(string str, ref int tokenStart, string delimiter = null)
        {
            var token = string.IsNullOrEmpty(delimiter) ? str.Substring(tokenStart) :
                str.Substring(tokenStart, str.IndexOf(delimiter, tokenStart) - tokenStart);
            if (!float.TryParse(token, out var value))
            {
                throw new ArgumentException("bad format", nameof(str));
            }
            tokenStart += token.Length + (delimiter?.Length ?? 0);
            return value;
        }

        public static string DeserializeString(string str, ref int tokenStart, string delimiter = null)
        {
            var token = string.IsNullOrEmpty(delimiter) ? str.Substring(tokenStart) :
                str.Substring(tokenStart, str.IndexOf(delimiter, tokenStart) - tokenStart);
            tokenStart += token.Length + (delimiter?.Length ?? 0);
            return token;
        }

        public static void DeserializeCollection(
            string str, string itemsEnd, string itemSeparator,
            ref int tokenStart,
            Action<string> deserializeToken)
        {
            bool doneParsingItems;
            var endIndex = str.IndexOf(itemsEnd, tokenStart);
            do
            {
                var separatorIndex = str.IndexOf(itemSeparator, tokenStart);
                doneParsingItems = separatorIndex == -1 || separatorIndex > endIndex;

                var delimiterIndex = doneParsingItems ? endIndex : separatorIndex;
                var token = str.Substring(tokenStart, delimiterIndex - tokenStart);

                if (!string.IsNullOrEmpty(token))
                {
                    deserializeToken?.Invoke(token);
                }

                var delimiter = doneParsingItems ? itemsEnd : itemSeparator;
                tokenStart += token.Length + delimiter.Length;
            }
            while (!doneParsingItems);
        }
    }
}
