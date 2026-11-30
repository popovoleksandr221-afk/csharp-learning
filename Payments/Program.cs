
using System.Globalization;


int sucssesCount= 0;
int errorCount = 0;
Dictionary<string, decimal> res = new Dictionary<string, decimal>();
string?[] lines =
{
    "anna;1200.50;card",
    "petr;300;cash",
    "anna;-50;card",
    "jan;abc;card",
    ";100;card",
    "petr;4700;transfer",
    "eva;700;crypto",
    null,
    "jan;999.99;cash",
    "olga;200",
    "eva;1000;card",
    "olga;5000.01;transfer"
};

static bool TryParsePayment(string? line, out string customer,
    out decimal amount, out string error)
{
   
    if (string.IsNullOrWhiteSpace(line))
    {
        error = "empty line";
        amount = 0;
        customer =  "";
        return false;
    }
    string[] input = line?.Split(";");
    if (input.Length != 3)
    {
        error = $"expected 3 fields, got {input.Length}";
        amount = 0;
        customer =  "";
        return false;
    }

    if (string.IsNullOrEmpty(input[0]))
    {
        error = $"empty customer";
        amount = 0;
        customer =  "";
        return false;
    }
    customer = input[0];
    if (!decimal.TryParse(input[1], NumberStyles.Number,
            CultureInfo.InvariantCulture, out amount))
    {
        error = $"invalid amount '{input[1]}'";
        customer =  "";
        return false;
    }

    if (amount <= 0)
    {
        error = $"amount must be positive";
        customer =  "";
        return false;
    }

    if (!input[2].Equals("card") && !input[2].Equals("cash") && !input[2].Equals("transfer"))
    {
        error = $"unknown method '{input[2]}'";
        customer =  "";
        return false;
    }

    error = "";
    return true ;
}

for (int i = 0; i < lines.Length; i++)
{
    int n = i + 1;
    if (!TryParsePayment(lines[i], out string customer, out decimal amount, out string error))
    {
        Console.WriteLine($"Line {n}: {error}");
        errorCount++;
        continue;
    }

    res.TryGetValue(customer, out decimal money);
    res[customer] = money + amount;
    sucssesCount++;
}

Console.WriteLine("---");
    
foreach (var person in res)
{
    string rang = GetTier(person.Value);
    Console.WriteLine($"{person.Key}: {person.Value:F2} ({rang})");
}

Console.WriteLine($"Valid: {sucssesCount}, invalid: {errorCount}");



 string GetTier(decimal total)
 {
     string result = total switch
     {
         < 1000 => "Bronze",
         <= 5000 => "Silver",
         >5000 => "Gold"
     };
    return result;
}