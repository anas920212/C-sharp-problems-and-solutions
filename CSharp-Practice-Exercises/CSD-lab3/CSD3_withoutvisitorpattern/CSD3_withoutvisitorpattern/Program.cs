using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

class Invoice
{
    public DateTime Date { get; set; }
    public int CustomerNumber { get; set; }
    public int InvoiceNumber { get; set; }
    public DateTime PaymentBy { get; set; }
    public List<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();

    public void PrintInvoice()
    {
        Console.WriteLine("Invoice Date: " + Date.ToShortDateString());
        Console.WriteLine("Customer number: " + CustomerNumber);
        Console.WriteLine("Invoice number: " + InvoiceNumber);
        Console.WriteLine("Payment by: " + PaymentBy.ToShortDateString());
        Console.WriteLine("Qty Product Unit Price Total");

        decimal total = 0;

        foreach (var line in Lines)
        {
            Console.WriteLine($"{line.Quantity,-3}{line.Product.Title,-20}{line.Product.Price,-8}${line.Total,-5}$");
            total += line.Total;
        }

        Console.WriteLine("Total: $" + total);
    }

    public string GetXmlOutput()
    {
        var output = new StringBuilder();
        output.AppendLine("<Invoice>");
        output.AppendLine($"<Date>{Date.ToShortDateString()}</Date>");
        output.AppendLine($"<CustomerNumber>{CustomerNumber}</CustomerNumber>");
        output.AppendLine($"<InvoiceNumber>{InvoiceNumber}</InvoiceNumber>");
        output.AppendLine($"<PaymentBy>{PaymentBy.ToShortDateString()}</PaymentBy>");
        output.AppendLine("<Lines>");

        foreach (var line in Lines)
        {
            output.AppendLine("<Line>");
            output.AppendLine($"<Quantity>{line.Quantity}</Quantity>");
            output.AppendLine($"<Title>{line.Product.Title}</Title>");
            output.AppendLine($"<Price>{line.Product.Price}</Price>");
            output.AppendLine($"<Total>{line.Total}</Total>");
            output.AppendLine("</Line>");
        }

        output.AppendLine("</Lines>");
        output.AppendLine("</Invoice>");

        return output.ToString();
    }
}

class InvoiceLine
{
    public Product Product { get; set; }
    public int Quantity { get; set; }

    public decimal Total => Quantity * Product.Price;
}

class Product
{
    public string Title { get; set; }
    public decimal Price { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        var invoice = new Invoice
        {
            Date = new DateTime(2023, 01, 05),
            CustomerNumber = 5678,
            InvoiceNumber = 1234,
            PaymentBy = new DateTime(2023, 02, 05),
            Lines = new List<InvoiceLine>
            {
                new InvoiceLine
                {
                    Product = new Product { Title = "Mythical Man-Month", Price = 45 },
                    Quantity = 1
                },
                new InvoiceLine
                {
                    Product = new Product { Title = "Ream of paper (500)", Price = 5 },
                    Quantity = 4
                },
                new InvoiceLine
                {
                    Product = new Product { Title = "Standart Fruit Laptop", Price = 2000 },
                    Quantity = 1
                }
            }
        };

        invoice.PrintInvoice();

        var xmlOutput = invoice.GetXmlOutput();
        Console.WriteLine(xmlOutput);
    }
}
