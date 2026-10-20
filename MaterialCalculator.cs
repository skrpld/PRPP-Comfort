using System;
using System.Globalization;

internal sealed class MaterialCalculator
{
    private readonly Database db;
    public MaterialCalculator(Database database)
    {
        db = database;
    }

    public int Calculate(int productTypeId, int materialId, int quantity, double length, double width)
    {
        if (quantity <= 0 || !(length > 0) || !(width > 0) || double.IsInfinity(length) || double.IsInfinity(width))
            return -1;
        var factors = db.Query("SELECT t.factor,m.loss FROM product_type t CROSS JOIN material m WHERE t.id=? AND m.id=?",
            productTypeId, materialId);
        if (factors.Rows.Count == 0) return -1;
        var row = factors.Rows[0];
        decimal factor = decimal.Parse(row["factor"].ToString(), CultureInfo.InvariantCulture);
        decimal loss = decimal.Parse(row["loss"].ToString(), CultureInfo.InvariantCulture);
        try
        {
            decimal amount = (decimal)length * (decimal)width * quantity * factor * (1 + loss);
            return amount > 0 ? checked((int)decimal.Ceiling(amount)) : 1;
        }
        catch (OverflowException) { return -1; }
    }
}
