using System.Text;

namespace CodacLogistics.Delivery_FuelAuditor.UI
{
    // TONES FOR STATUS LINES (GREEN / AMBER / RED, MATCHING THE README FLOWCHART)
    // THE TEXT LABEL IS ALWAYS PRINTED TOO, SO COLOR IS NEVER THE ONLY SIGNAL
    public enum StatusTone
    {
        Good,
        Warning,
        Bad
    }

    // KEEPS ALL CONSOLE STYLING (COLORS, LINES, BARS) IN ONE PLACE
    // SO PROGRAM.CS STAYS FOCUSED ON THE AUDIT FLOW
    public static class ConsoleStyle
    {
        // TOTAL WIDTH OF BANNERS AND DIVIDER LINES
        public const int Width = 52;

        // COLOR PALETTE: ONE ACCENT FOR HEADINGS, MUTED GRAY FOR LABELS AND HINTS,
        // AND SEMANTIC COLORS FOR RESULTS (CHOSEN TO STAY READABLE ON BOTH DARK AND LIGHT TERMINAL THEMES)
        public const ConsoleColor Accent = ConsoleColor.DarkCyan;
        public const ConsoleColor Muted = ConsoleColor.DarkGray;
        public const ConsoleColor Good = ConsoleColor.DarkGreen;
        public const ConsoleColor Warning = ConsoleColor.DarkYellow;
        public const ConsoleColor Bad = ConsoleColor.Red;

        // PARTIAL BLOCKS LET A BAR GROW IN 1/8-CHARACTER STEPS FOR SMOOTHER CHARTS
        private static readonly string[] PartialBlocks = { "", "▏", "▎", "▍", "▌", "▋", "▊", "▉" };

        // FALSE WHEN OUTPUT GOES TO A FILE OR PIPE, OR WHEN THE NO_COLOR VARIABLE IS SET (SEE NO-COLOR.ORG)
        public static bool UseColor { get; private set; }

        // PREPARES THE CONSOLE; CALL ONCE AT STARTUP
        public static void Initialize()
        {
            // UTF-8 IS NEEDED FOR THE BOX-DRAWING AND BAR CHARACTERS
            Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

            UseColor = !Console.IsOutputRedirected
                && string.IsNullOrEmpty(Environment.GetEnvironmentVariable("NO_COLOR"));

            // RESTORE THE TERMINAL'S NORMAL COLOR IF THE USER PRESSES CTRL+C
            if (UseColor)
                Console.CancelKeyPress += (_, _) => Console.ResetColor();
        }

        // WRITES TEXT IN A COLOR (OR PLAIN WHEN COLOR IS OFF), THEN RESETS THE COLOR
        public static void Write(string text, ConsoleColor? color = null)
        {
            if (UseColor && color.HasValue)
            {
                Console.ForegroundColor = color.Value;
                Console.Write(text);
                Console.ResetColor();
            }
            else
            {
                Console.Write(text);
            }
        }

        public static void WriteLine(string text = "", ConsoleColor? color = null)
        {
            Write(text, color);
            Console.WriteLine();
        }

        // ROUNDED BOX WITH THE APP TITLE
        public static void WriteBanner(string title, string subtitle)
        {
            string border = new string('─', Width - 2);

            WriteLine($"╭{border}╮", Muted);
            WriteBoxLine(title, Accent);
            WriteBoxLine(subtitle, null);
            WriteLine($"╰{border}╯", Muted);
        }

        private static void WriteBoxLine(string text, ConsoleColor? color)
        {
            Write("│", Muted);
            Write($"  {text}".PadRight(Width - 2), color);
            WriteLine("│", Muted);
        }

        // INPUT STEP HEADING, E.G. "STEP 1 OF 2 · DRIVER PROFILE"
        public static void WriteSection(string step, string title)
        {
            Console.WriteLine();
            Write($"  {step.ToUpperInvariant()}", Accent);
            WriteLine($" · {title.ToUpperInvariant()}");
            WriteLine($"  {new string('─', Width - 4)}", Muted);
        }

        // PROMPT WITH AN OPTIONAL MUTED HINT, E.G. "Day 1 (PHP): "
        public static void WritePrompt(string label, string? hint)
        {
            Write($"  {label}");

            if (!string.IsNullOrEmpty(hint))
                Write($" ({hint})", Muted);

            Write(": ");
        }

        public static void WriteError(string message)
        {
            WriteLine($"  × {message}", Bad);
        }

        public static void WriteHint(string message)
        {
            WriteLine($"  {message}", Muted);
        }

        // DOUBLE-LINE HEADER WITH A TITLE ON THE LEFT AND DETAILS ON THE RIGHT
        public static void WriteReportHeader(string title, string details)
        {
            string rule = new string('═', Width);
            int gap = Math.Max(2, Width - 4 - title.Length - details.Length);

            WriteLine(rule, Accent);
            Write($"  {title}", Accent);
            WriteLine($"{new string(' ', gap)}{details}", Muted);
            WriteLine(rule, Accent);
        }

        public static void WriteReportFooter()
        {
            WriteLine(new string('═', Width), Accent);
        }

        // REPORT SUB-HEADING, E.G. "FUEL EXPENSE BREAKDOWN"
        public static void WriteHeading(string title)
        {
            Console.WriteLine();
            WriteLine($"  {title.ToUpperInvariant()}", Accent);
        }

        // LABEL / VALUE PAIR WITH THE VALUES LINED UP IN ONE COLUMN
        public static void WriteField(string label, string value)
        {
            Write($"  {label,-16}", Muted);
            Console.WriteLine(value);
        }

        // THIN DIVIDER INSIDE THE REPORT
        public static void WriteDivider()
        {
            WriteLine($"  {new string('─', Width - 4)}", Muted);
        }

        // COLORED RESULT LINE WITH A BULLET, E.G. "● Within Budget"
        public static void WriteStatus(string text, StatusTone tone)
        {
            ConsoleColor color = tone switch
            {
                StatusTone.Good => Good,
                StatusTone.Warning => Warning,
                _ => Bad
            };

            WriteLine($"  ● {text}", color);
        }

        // BUILDS A HORIZONTAL BAR WHOSE LENGTH IS PROPORTIONAL TO VALUE / MAX
        public static string Bar(decimal value, decimal max, int width)
        {
            if (value <= 0 || max <= 0 || width <= 0)
                return string.Empty;

            // LENGTH IN 1/8-CHARACTER STEPS; ANY NON-ZERO AMOUNT GETS AT LEAST A THIN SLIVER
            int eighths = (int)Math.Round(value / max * width * 8, MidpointRounding.AwayFromZero);
            eighths = Math.Clamp(eighths, 1, width * 8);

            return new string('█', eighths / 8) + PartialBlocks[eighths % 8];
        }
    }
}
