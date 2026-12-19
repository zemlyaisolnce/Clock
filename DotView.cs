namespace ClockLab;

public class DotView : GraphicsView, IDrawable
{
    static string[] digits =
    {
        "111101101101111", // 0
        "010110010010111", // 1
        "111001111100111", // 2
        "111001111001111", // 3
        "101101111001001", // 4
        "111100111001111", // 5
        "111100111101111", // 6
        "111001001001001", // 7
        "111101111101111", // 8
        "111101111001111", // 9
    };

    string text = "";

    public string Text
    {
        get => text;
        set
        {
            text = value;
            Invalidate();
        }
    }

    public DotView()
    {
        Drawable = this;
    }

    public void Draw(ICanvas canvas, RectF rect)
    {
        if (text == "") return;

        // считаем ширину текста в клетках         цифра = 3, двоеточие и точка = 1, плюс 1 пробел после каждого
        int cols = 0;
        foreach (char ch in text)
        {
            cols += (char.IsDigit(ch) ? 3 : 1) + 1;
        }
        cols--;

        // размер одной клетки и отступы, чтобы текст был по центру
        float cell = Math.Min(rect.Width / cols, rect.Height / 5);
        float x = (rect.Width - cols * cell) / 2;
        float y = (rect.Height - 5 * cell) / 2;

        canvas.FillColor = Colors.Grey;

        foreach (char ch in text)
        {
            if (char.IsDigit(ch))
            {
                string d = digits[ch - '0'];
                for (int i = 0; i < 15; i++)
                {
                    if (d[i] == '1')
                    {
                        // i % 3 - столбец, i / 3 - строка
                        canvas.FillRectangle(x + i % 3 * cell, y + i / 3 * cell, cell * 0.9f, cell * 0.9f);
                    }
                }
                x += 4 * cell;
            }
            else
            {
                if (ch == ':')
                {
                    canvas.FillRectangle(x, y + 1 * cell, cell * 0.9f, cell * 0.9f);
                    canvas.FillRectangle(x, y + 3 * cell, cell * 0.9f, cell * 0.9f);
                }
                else
                {
                    canvas.FillRectangle(x, y + 4 * cell, cell * 0.9f, cell * 0.9f);
                }
                x += 2 * cell;
            }
        }
    }
}