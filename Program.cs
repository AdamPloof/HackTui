using System;
using System.Text;

const string EnterAlternateScreen = "\u001b[?1049h";
const string ExitAlternateScreen = "\u001b[?1049l";
const string ClearScreenAndHome = "\u001b[2J\u001b[H";
const string ClearToEndOfLine = "\u001b[K";
const string ShowCursor = "\u001b[?25h";
const char HorizontalLine = '─';
const int HeaderTopPaddingRows = 1;
const int HeaderContentRows = 1;
const int HeaderBottomPaddingRows = 1;
const int HeaderBorderRows = 1;
const int HeaderHeight = HeaderTopPaddingRows + HeaderContentRows + HeaderBottomPaddingRows + HeaderBorderRows;

void MoveCursorTo(int row, int column) {
    Console.Out.Write($"\u001b[{row};{column}H");
}

void DrawHorizontalLine(int row, int width) {
    if (row < 1 || width < 1) {
        return;
    }

    MoveCursorTo(row, 1);
    Console.Out.Write(new string(HorizontalLine, width));
}

void RenderScreen() {
    var width = Math.Max(Console.WindowWidth, 1);
    var height = Math.Max(Console.WindowHeight, 1);

    Console.Out.Write(ClearScreenAndHome);
    var headerContentRow = 1 + HeaderTopPaddingRows;
    if (headerContentRow <= height) {
        MoveCursorTo(headerContentRow, 1);
        Console.Out.Write("Hello, World");
    }

    var headerBorderRow = HeaderHeight;
    if (headerBorderRow <= height) {
        DrawHorizontalLine(headerBorderRow, width);
    }

    var footerStartRow = Math.Max(height - 2, 1);
    DrawHorizontalLine(footerStartRow, width);

    var footerTextRow = Math.Min(footerStartRow + 1, height);
    if (footerTextRow >= 1 && footerTextRow <= height) {
        MoveCursorTo(footerTextRow, 1);
        Console.Out.Write("footer...");
    }
}

int GetInputRow(int height) {
    return Math.Clamp(HeaderHeight + 1, 1, height);
}

void RenderInputLine(string inputText) {
    var width = Math.Max(Console.WindowWidth, 1);
    var height = Math.Max(Console.WindowHeight, 1);
    var inputRow = GetInputRow(height);

    MoveCursorTo(inputRow, 1);
    Console.Out.Write(ClearToEndOfLine);

    var visibleText = inputText.Length > width ? inputText[..width] : inputText;
    Console.Out.Write(visibleText);

    var cursorColumn = Math.Clamp(visibleText.Length + 1, 1, width);
    MoveCursorTo(inputRow, cursorColumn);
    Console.Out.Flush();
}

var previousTreatControlCAsInput = Console.TreatControlCAsInput;

try {
    Console.TreatControlCAsInput = true;
    Console.Out.Write(EnterAlternateScreen);
    Console.Out.Write(ShowCursor);
    RenderScreen();
    RenderInputLine(string.Empty);

    var inputBuffer = new StringBuilder();

    while (true) {
        var key = Console.ReadKey(intercept: true);
        var isEscape = key.Key == ConsoleKey.Escape;
        var isCtrlC = key.Key == ConsoleKey.C && key.Modifiers.HasFlag(ConsoleModifiers.Control);
        if (isEscape || isCtrlC) {
            break;
        }

        if (key.KeyChar >= ' ' && key.KeyChar <= '~') {
            inputBuffer.Append(key.KeyChar);
            RenderInputLine(inputBuffer.ToString());
        }
    }
} finally {
    Console.TreatControlCAsInput = previousTreatControlCAsInput;
    Console.Out.Write(ExitAlternateScreen);
    Console.Out.Flush();
}
