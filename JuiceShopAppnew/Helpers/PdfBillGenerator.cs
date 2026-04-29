using iTextSharp.text;
using iTextSharp.text.pdf;
using JuiceShopAppnew.Models;
using System;
using System.Collections.Generic;
using System.IO;

namespace JuiceShopAppnew.Helpers
{
    public class PdfBillGenerator
    {
        public static void GenerateBill(int orderId, string customerName, List<CartItem> items, decimal total)
        {
            string folderPath = @"C:\JuiceShopBills";

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, $"Bill_{orderId}.pdf");

            Document doc = new Document(PageSize.A4);
            PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));

            doc.Open();

            // 🧾 TITLE
            Paragraph title = new Paragraph("JUICE SHOP RECEIPT")
            {
                Alignment = Element.ALIGN_CENTER
            };
            doc.Add(title);

            doc.Add(new Paragraph("\nOrder ID: " + orderId));
            doc.Add(new Paragraph("Customer: " + customerName));
            doc.Add(new Paragraph("Date: " + DateTime.Now));
            doc.Add(new Paragraph("\n----------------------------------\n"));

            // 📦 TABLE
            PdfPTable table = new PdfPTable(4);
            table.AddCell("Product");
            table.AddCell("Qty");
            table.AddCell("Price");
            table.AddCell("Total");

            foreach (var item in items)
            {
                table.AddCell(item.Name);
                table.AddCell(item.Quantity.ToString());
                table.AddCell(item.Price.ToString());
                table.AddCell(item.Total.ToString());
            }

            doc.Add(table);

            doc.Add(new Paragraph("\n----------------------------------"));
            doc.Add(new Paragraph("TOTAL: Rs " + total));

            doc.Close();
        }
    }
}