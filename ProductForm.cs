using System;
using System.Data;
using System.Windows.Forms;

internal sealed class ProductForm : Editor
{
    private readonly string id;
    private readonly TextBox article = new TextBox();
    private readonly TextBox name = new TextBox();
    private readonly NumericUpDown price = Number(9999999999m, 2);
    private readonly ComboBox type;
    private readonly ComboBox material;

    public ProductForm(Database db, string productId) : base(db, productId == null ? "Добавление продукции" : "Редактирование продукции")
    {
        id = productId;
        type = Choice(Db.Query("SELECT id,name FROM product_type ORDER BY name"));
        material = Choice(Db.Query("SELECT id,name FROM material ORDER BY name"));
        Field("Артикул", article);
        Field("Тип продукции", type);
        Field("Наименование", name);
        Field("Цена для партнёра, ₽", price);
        Field("Основной материал", material);
        Buttons(Save);
        if (id == null) return;
        DataRow row = Db.Query("SELECT * FROM product WHERE id=?", id).Rows[0];
        article.Text = row["article"].ToString();
        name.Text = row["name"].ToString();
        type.SelectedValue = row["type_id"];
        material.SelectedValue = row["material_id"];
        price.Value = Convert.ToDecimal(row["price_kopecks"]) / 100;
    }

    private void Save()
    {
        string code = Required(article, "Артикул");
        string title = Required(name, "Наименование");
        long amount = Convert.ToInt64(price.Value * 100);
        if (id == null)
            Db.Query("INSERT INTO product(article,type_id,name,price_kopecks,material_id) VALUES(?,?,?,?,?)",
                code, type.SelectedValue, title, amount, material.SelectedValue);
        else
            Db.Query("UPDATE product SET article=?,type_id=?,name=?,price_kopecks=?,material_id=? WHERE id=?",
                code, type.SelectedValue, title, amount, material.SelectedValue, id);
        Close();
    }
}
