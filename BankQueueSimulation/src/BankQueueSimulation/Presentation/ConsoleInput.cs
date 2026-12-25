using System.Globalization;

namespace BankQueueSimulation.Presentation;

/// <summary>Đọc dữ liệu từ bàn phím, hỏi lại tới khi hợp lệ. Nhận cả dấu phẩy và dấu chấm thập phân.</summary>
public static class ConsoleInput
{
    public static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        string? line = Console.ReadLine();
        if (line is null)
        {
            throw new EndOfInputException();
        }
        return line.Trim();
    }

    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            string text = ReadLine(prompt);
            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine($"  Hãy nhập số nguyên từ {min} đến {max}.");
        }
    }

    public static double ReadDouble(string prompt, double minExclusive)
    {
        while (true)
        {
            string text = ReadLine(prompt).Replace(',', '.');
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                && value > minExclusive)
            {
                return value;
            }
            Console.WriteLine($"  Hãy nhập số thực lớn hơn {minExclusive.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    /// <summary>Đọc danh sách số cách nhau bởi dấu cách hoặc dấu chấm phẩy, ví dụ "0.5 0.75 1 1.2".</summary>
    public static IReadOnlyList<double> ReadDoubleList(string prompt)
    {
        while (true)
        {
            string text = ReadLine(prompt);
            string[] parts = text.Split(new[] { ' ', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            var values = new List<double>();
            bool ok = parts.Length > 0;
            foreach (string part in parts)
            {
                if (double.TryParse(part.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v)
                    && v > 0)
                {
                    values.Add(v);
                }
                else
                {
                    ok = false;
                    break;
                }
            }
            if (ok)
            {
                return values;
            }
            Console.WriteLine("  Hãy nhập các số dương cách nhau bởi dấu cách, ví dụ: 0.5 0.75 1 1.2");
        }
    }

    public static void Pause()
    {
        ReadLine("\nNhấn Enter để tiếp tục...");
    }
}
