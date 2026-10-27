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
            decimal area = (decimal)length * (decimal)width;
            if (area > 0) return checked((int)decimal.Ceiling(area * quantity * factor * (1 + loss)));
        }
        catch (OverflowException)
        {
            // Размеры могут выходить за диапазон decimal, даже когда их произведение помещается в int.
        }
        double total = length * width * quantity * (double)factor * (1 + (double)loss);
        if (total > int.MaxValue) return -1;
        return Math.Max(1, (int)Math.Ceiling(total));
    }
}
