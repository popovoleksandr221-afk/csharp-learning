
var cart = new List<CartItem>
{
    new CartItem { Name = "Laptop", Price = 20000m, Qty = 1 },
    new CartItem { Name = "Mouse",  Price = 450m,   Qty = 2 },
    new CartItem { Name = "Cable",  Price = 99.99m, Qty = 3 }
};

string?[] promoCodes = { null, "sale10", "MINUS100", "XYZ" };
static decimal Total(List<CartItem> items)
{
    decimal sum = 0;
    foreach (var item in items)
    {
        sum += item.Price * item.Qty;
    }
    return sum;
}

static void PrintCart(string title, List<CartItem> items)
{
    Console.WriteLine(title);
    foreach (var item in items)
    {
        Console.WriteLine($" {item.Name,-6}  {item.Price,7} x{item.Qty}");
    }
}

static List<CartItem> WithDiscount(List<CartItem> items, decimal percent)
{
    if (percent > 100 || percent < 0) throw new ArgumentOutOfRangeException(nameof(percent));
    List<CartItem> result = new List<CartItem>();
    foreach (var item in items)
    {
        decimal discount = item.Price * percent / 100;
        decimal newPrice= item.Price - discount; 
        var copy = new CartItem
        {
            Name = item.Name,
            Price = Math.Round(newPrice, 2, MidpointRounding.AwayFromZero),
            Qty = item.Qty
        };
        result.Add(copy);
    }
    return result;
}

static bool TryApplyPromo(string? code, ref decimal total, out string message)
{
    if (string.IsNullOrEmpty(code))
    {
        message = "Promo code is empty";
        return false;
    }
    if (code.ToUpper() == "SALE10")
    {
        total = Math.Round(total * 0.9m, 2, MidpointRounding.AwayFromZero);
        message = "-10%";
        return true;
    }
    message = "Unknown code";
    return false;
}



PrintCart("Original:", cart);
Console.WriteLine($"{Total(cart):F2}");
List<CartItem>  discounted = WithDiscount(cart, 15);
PrintCart("Discounted 15%:", discounted);
Console.WriteLine(Total(discounted));
PrintCart("Original again:", cart);
Console.WriteLine(Total(cart));

decimal total = Total(discounted);
bool ok = TryApplyPromo("SALE10", ref total, out string msg);
Console.WriteLine($"SALE10: {ok} {msg} | total {total:F2}");
ok =  TryApplyPromo("XYZ", ref total, out string  msgg);

Console.WriteLine($"XYZ: {ok} {msg} | total {total:F2}");