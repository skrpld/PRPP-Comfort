using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

internal sealed class CatalogForm : Page
{
    private readonly FlowLayoutPanel list = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true,
        FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(10) };

    public CatalogForm(Database db) : base(db, "Комфорт — продукция")
    {
        var bar = Bar();
        bar.Controls.Add(new PictureBox { Image = Picture("logo.png"), SizeMode = PictureBoxSizeMode.Zoom, Size = new Size(56, 44) });
        bar.Controls.Add(ActionButton("Добавить продукцию", delegate { Edit(null); }));
        Controls.Add(list);
        Controls.Add(bar);
        list.Resize += delegate { ResizeCards(); };
        Reload();
    }

    private void Edit(string id)
    {
        OpenPage(new ProductForm(Db, id));
        Reload();
    }

    private void ResizeCards()
    {
        foreach (Control card in list.Controls)
            card.Width = Math.Max(520, list.ClientSize.Width - 45);
    }

    private void Reload()
    {
        list.SuspendLayout();
        try
        {
            while (list.Controls.Count > 0) list.Controls[0].Dispose();
            var data = Db.Query(@"SELECT p.id,p.article,p.name,t.name AS type,m.name AS material,p.price_kopecks,
                COALESCE((SELECT SUM(minutes) FROM production WHERE product_id=p.id),0) AS minutes
                FROM product p JOIN product_type t ON t.id=p.type_id JOIN material m ON m.id=p.material_id ORDER BY p.id");
            foreach (DataRow row in data.Rows)
            {
                string id = row["id"].ToString();
                var card = new TableLayoutPanel { ColumnCount = 2, RowCount = 2, Height = 115,
                    BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(9), Cursor = Cursors.Hand };
                card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
                var title = new Label { Text = row["type"] + " | " + row["name"], Dock = DockStyle.Fill,
                    AutoEllipsis = true, Font = new Font(Font, FontStyle.Bold) };
                var detail = new Label { Dock = DockStyle.Fill, Text = "Артикул: " + row["article"]
                    + "\nЦена для партнёра: " + (Convert.ToDecimal(row["price_kopecks"]) / 100).ToString("N2") + " ₽"
                    + "\nМатериал: " + row["material"] };
                var time = Caption(row["minutes"] + " мин");
                var shops = ActionButton("Цеха", delegate { OpenPage(new WorkshopForm(Db, id, row["name"].ToString())); });
                card.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
                card.Controls.Add(title, 0, 0);
                card.Controls.Add(time, 1, 0);
                card.Controls.Add(detail, 0, 1);
                card.Controls.Add(shops, 1, 1);
                foreach (Control item in new Control[] { card, title, detail, time })
                    item.Click += delegate { Edit(id); };
                list.Controls.Add(card);
            }
            ResizeCards();
        }
        finally { list.ResumeLayout(); }
    }
}

internal sealed class WorkshopForm : Page
{
    public WorkshopForm(Database db, string id, string name) : base(db, "Цеха — " + name)
    {
        var bar = Bar();
        bar.Controls.Add(ActionButton("Назад", Close));
        bar.Controls.Add(Caption(name));
        var grid = Grid();
        grid.DataSource = db.Query(@"SELECT w.name AS Цех,w.workers AS Сотрудников,pr.minutes AS [Время, мин]
            FROM production pr JOIN workshop w ON w.id=pr.workshop_id WHERE pr.product_id=? ORDER BY w.id", id);
        if (((DataTable)grid.DataSource).Rows.Count == 0)
            bar.Controls.Add(Caption("Для изделия цеха ещё не указаны."));
        Controls.Add(grid);
        Controls.Add(bar);
    }
}
