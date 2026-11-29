
using System.Globalization;

string?[] operations =
    { "100", "abc", null, "0", "-5", "250", "1000", "  ", "150", "0.5" };

decimal balance = 500;
int successCount = 0;
int errorCount = 0;
int skipCount = 0;

for (int i = 0; i < operations.Length; i++)
{
    int numberOperation = i + 1;
    string? text = operations[i];
    try
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine($"#{numberOperation} Пропуск: пустая операция");
            skipCount++;
            continue;
        }
        if (!decimal.TryParse(text, NumberStyles.Number,
                CultureInfo.InvariantCulture, out decimal amount))
        {
            Console.WriteLine($"#{numberOperation} Ошибка ввода: '{text}' не число");
            errorCount++;
            continue;
        }
        balance = Withdraw(balance, amount);
        Console.WriteLine($"#{numberOperation} OK: -{amount}, баланс {balance}");
        successCount++;
    }
    catch (ArgumentOutOfRangeException e)
    {
        Console.WriteLine($"#{numberOperation} Отклонено: {e.Message}");
        errorCount++;
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine($"#{numberOperation} Отклонено: {e.Message}");
        errorCount++;
    }
    finally
    {
        
        Console.WriteLine($"#{numberOperation} done");
        
    }

}
Console.WriteLine($"Итог: баланс {balance}, успешно {successCount}, ошибок {errorCount}, пропусков {skipCount}");
static decimal Withdraw(decimal balance, decimal amount)
{
    if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive");
    if (amount > balance) throw new InvalidOperationException($"Недостаточно средств: нужно {amount}, есть {balance}");
    return balance-amount;
}