using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

internal static class Smoke
{
    [STAThread]
    private static void Main()
    {
        string file = Path.GetTempFileName();
        try
        {
            File.Copy(Path.Combine("Data", "initial.db"), file, true);
            using (var db = new Database(file))
            {
                var calc = new MaterialCalculator(db);
                if (calc.Calculate(1, 1, 1, 1e100, 1e-100) != 4 || calc.Calculate(1, 1, 2, 2, 3) != 43 || calc.Calculate(-1, 1, 1, 1, 1) != -1 ||
                    calc.Calculate(1, 0, 1, 1, 1) != -1 || calc.Calculate(1, 1, 1, double.NaN, 1) != -1)
                    throw new Exception("Ошибка расчёта сырья.");
                if (db.Query("SELECT id FROM product").Rows.Count != 20) throw new Exception("Ошибка импорта.");
                using (var catalog = new CatalogForm(db)) catalog.Show();
                using (var form = new ProductForm(db, "4"))
                {
                    form.Show();
                    Save(form);
                    var saved = db.Query("SELECT type_id,material_id FROM product WHERE id=4").Rows[0];
                    if (!Equals(saved["type_id"], "2") || !Equals(saved["material_id"], "2"))
                        throw new Exception("Saving an unchanged product changed its type or material.");
                }
                using (var form = new ProductForm(db, null))
                {
                    form.Show();
                    var table = (TableLayoutPanel)form.Controls[0];
                    ((TextBox)table.GetControlFromPosition(1, 0)).Text = "1549922";
                    ((TextBox)table.GetControlFromPosition(1, 2)).Text = "Стол";
                    var price = (TextBox)table.GetControlFromPosition(1, 3);
                    foreach (var amount in new[] { "-1", "abc", "", 12.345m.ToString(CultureInfo.CurrentCulture) })
                    {
                        price.Text = amount;
                        try
                        {
                            Save(form);
                            throw new Exception("An invalid price was accepted.");
                        }
                        catch (TargetInvocationException ex)
                        {
                            if (!(ex.InnerException is ArgumentException)) throw;
                        }
                    }
                    price.Text = 12.34m.ToString(CultureInfo.CurrentCulture);
                    Save(form);
                }
                if (db.Query("SELECT id FROM product WHERE article='1549922' AND name='Стол' AND price_kopecks=1234").Rows.Count != 1)
                    throw new Exception("Ошибка добавления продукции.");
                using (var form = new WorkshopForm(db, "1", "Продукция")) form.Show();
            }
        }
        finally { File.Delete(file); }
    }

    private static void Save(ProductForm form)
    {
        typeof(ProductForm).GetMethod("Save", System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic).Invoke(form, null);
    }
}
