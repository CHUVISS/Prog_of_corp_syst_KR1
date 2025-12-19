class Program
{
  static void Main()
  {
    Console.WriteLine("=== Задание 2. Банкомат ===");

    Console.Write("Введите сумму для снятия: ");
    if (!int.TryParse(Console.ReadLine(), out int amount))
    {
      Console.WriteLine("Ошибка: нужно ввести ЧИСЛО.");
      return;
    }

    if (amount <= 0 || amount > 150000)
    {
      Console.WriteLine("Ошибка: сумма должна быть от 1 до 150000.");
      return;
    }

    if (amount % 100 != 0)
    {
      Console.WriteLine("Невозможно выдать сумму: не кратна 100.");
      return;
    }

    int[] bills = { 5000, 2000, 1000, 500, 200, 100 };

    foreach (int bill in bills)
    {
      int count = amount / bill;
      if (count > 0)
      {
        Console.WriteLine($"{count} купюр по {bill} руб.");
        amount -= count * bill;
      }
    }
  }
}
