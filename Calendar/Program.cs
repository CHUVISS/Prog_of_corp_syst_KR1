class Program
{
  static void Main()
  {
    Console.WriteLine("=== Задание 1. Календарь мая ===");

    Console.Write("Введите номер дня недели, с которого начинается май (1-Пн ... 7-Вс): ");
    if (!int.TryParse(Console.ReadLine(), out int startDay))
    {
      Console.WriteLine("Ошибка: нужно ввести ЧИСЛО.");
      return;
    }

    if (startDay < 1 || startDay > 7)
    {
      Console.WriteLine("Ошибка: номер дня недели должен быть от 1 до 7.");
      return;
    }

    Console.Write("Введите номер дня месяца (1–31): ");
    if (!int.TryParse(Console.ReadLine(), out int day))
    {
      Console.WriteLine("Ошибка: нужно ввести ЧИСЛО.");
      return;
    }

    if (day < 1 || day > 31)
    {
      Console.WriteLine("Ошибка: день месяца должен быть от 1 до 31.");
      return;
    }

    int dayOfWeek = (startDay + day - 2) % 7 + 1;

    bool isWeekend = dayOfWeek == 6 || dayOfWeek == 7;
    bool isHoliday =
      (day >= 1 && day <= 5) ||
      (day >= 8 && day <= 10);

    Console.WriteLine(
      (isWeekend || isHoliday)
        ? "Этот день является ВЫХОДНЫМ."
        : "Этот день является РАБОЧИМ."
    );
  }
}
