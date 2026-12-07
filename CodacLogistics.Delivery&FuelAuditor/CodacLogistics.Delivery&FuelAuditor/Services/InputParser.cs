using System.Globalization;
using System.Text.RegularExpressions;

namespace CodacLogistics.Delivery_FuelAuditor.Services
{
    // TURNS TYPED TEXT INTO NUMBERS USING ONE FIXED FORMAT:
    // PERIOD = DECIMAL POINT, COMMA = THOUSANDS SEPARATOR (E.G. 1,250.50)
    // THIS WORKS THE SAME ON EVERY PC, AND AMBIGUOUS INPUT LIKE "100,50" IS REJECTED
    // INSTEAD OF SILENTLY BECOMING 10050
    public static partial class InputParser
    {
        private const NumberStyles AllowedStyles =
            NumberStyles.AllowLeadingSign | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint;

        // OPTIONAL SIGN, DIGITS (COMMAS ONLY IN GROUPS OF THREE), OPTIONAL DECIMAL PART
        [GeneratedRegex(@"^[+-]?(?:[0-9]{1,3}(?:,[0-9]{3})+|[0-9]+)(?:\.[0-9]+)?\z", RegexOptions.CultureInvariant)]
        private static partial Regex NumberPattern();

        // TRIES TO READ A DECIMAL (USED FOR MONEY); RETURNS FALSE INSTEAD OF CRASHING ON BAD INPUT
        public static bool TryParseDecimal(string? input, out decimal value)
        {
            value = 0;
            string? text = Normalize(input);
            return text != null && decimal.TryParse(text, AllowedStyles, CultureInfo.InvariantCulture, out value);
        }

        // TRIES TO READ A DOUBLE (USED FOR DISTANCE); RETURNS FALSE INSTEAD OF CRASHING ON BAD INPUT
        // THE PATTERN ALSO BLOCKS VALUES LIKE "NaN", "Infinity" AND "1e3"
        public static bool TryParseDouble(string? input, out double value)
        {
            value = 0;
            string? text = Normalize(input);
            return text != null && double.TryParse(text, AllowedStyles, CultureInfo.InvariantCulture, out value);
        }

        // TRIMS SPACES AND RETURNS NULL WHEN THE TEXT IS NOT A NUMBER IN THE EXPECTED FORMAT
        private static string? Normalize(string? input)
        {
            if (input == null)
                return null;

            string text = input.Trim();
            return NumberPattern().IsMatch(text) ? text : null;
        }
    }
}
