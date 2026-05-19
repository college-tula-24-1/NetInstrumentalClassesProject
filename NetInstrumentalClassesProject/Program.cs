using System.Globalization;
using System.Text;

//DateTime dateTime = new DateTime(2021, 12, 23, 13, 27, 10);
//Console.WriteLine(dateTime);

//DateTime currentDate = DateTime.Now;
//Console.WriteLine(currentDate.ToShortDateString());

//currentDate = currentDate.AddDays(-15);
//Console.WriteLine(currentDate.ToShortDateString());

//string dateStr = "25.11.2025";
//var date = DateTime.Parse(dateStr);
//Console.WriteLine(date);

DateTime date = DateTime.Now;
Console.WriteLine($"{date.ToString()}");
Console.WriteLine($"D: {date.ToString("D")}");
Console.WriteLine($"d: {date.ToString("d")}");
Console.WriteLine($"F: {date.ToString("F")}");
Console.WriteLine($"f: {date.ToString("f")}");
Console.WriteLine($"G: {date.ToString("G")}");
Console.WriteLine($"g: {date.ToString("g")}");
Console.WriteLine($"M: {date.ToString("M")}");
Console.WriteLine($"Y: {date.ToString("Y")}");

DateTimeFormatInfo dtfi = new CultureInfo("ru-RU").DateTimeFormat;

Console.WriteLine($"MM yy dd: {date.ToString("MM yy dd")}");
Console.WriteLine($"MMMM-yyyy-dddd: {date.ToString("MMMM-yyyy-dddd", dtfi)}");

DateOnly dateOnly = new DateOnly();
TimeOnly timeOnly = new TimeOnly();
TimeSpan timeSpan = new TimeSpan();