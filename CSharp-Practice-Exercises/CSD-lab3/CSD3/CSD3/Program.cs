using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

interface IVisitor
{
    void Visit(Invoice invoice);
    void Visit(InvoiceLine invoiceLine);
}

class ConsoleVisitor : IVisitor
{
    private readonly StringBuilder Output = new StringBuilder();

    public string GetOutput() => Output.ToString();

    public void Visit(Invoice invoice)
    {
        Output.AppendLine("Invoice Date: " + invoice.Date.ToShortDateString());
        Output.AppendLine("Customer number: " + invoice.CustomerNumber);
        Output.AppendLine("Invoice number: " + invoice.InvoiceNumber);
        Output.AppendLine("Payment by: " + invoice.PaymentBy.ToShortDateString());
        Output.AppendLine("Qty Product Unit Price Total");
    }

    public void Visit(InvoiceLine invoiceLine)
    {
        Output.AppendLine($"{invoiceLine.Quantity,-3}{invoiceLine.Product.Title,-20}{invoiceLine.Product.Price,-8}${invoiceLine.Total,-5}$");
    }
}

class XmlVisitor : IVisitor
{
    private readonly StringBuilder XmlOutput = new StringBuilder();

    public string GetOutput() => XmlOutput.ToString();

    public void Visit(Invoice invoice)
    {
        XmlOutput.AppendLine("<Invoice>");
        XmlOutput.AppendLine($"<Date>{invoice.Date.ToShortDateString()}</Date>");
        XmlOutput.AppendLine($"<CustomerNumber>{invoice.CustomerNumber}</CustomerNumber>");
        XmlOutput.AppendLine($"<InvoiceNumber>{invoice.InvoiceNumber}</InvoiceNumber>");
        XmlOutput.AppendLine($"<PaymentBy>{invoice.PaymentBy.ToShortDateString()}</PaymentBy>");
        XmlOutput.AppendLine("<Lines>");
    }

    public void Visit(InvoiceLine invoiceLine)
    {
        XmlOutput.AppendLine("<Line>");
        XmlOutput.AppendLine($"<Quantity>{invoiceLine.Quantity}</Quantity>");
        XmlOutput.AppendLine($"<Title>{invoiceLine.Product.Title}</Title>");
        XmlOutput.AppendLine($"<Price>{invoiceLine.Product.Price}</Price>");
        XmlOutput.AppendLine($"<Total>{invoiceLine.Total}</Total>");
        XmlOutput.AppendLine("</Line>");
    }

    public void EndVisit()
    {
        XmlOutput.AppendLine("</Lines>");
        XmlOutput.AppendLine("</Invoice>");
    }
}

interface IVisitable
{
    void Accept(IVisitor visitor);
}

class Product
{
    public string Title { get; set; }
    public decimal Price { get; set; }
}


class InvoiceLine : IVisitable
{
    public Product Product { get; set; }
    public int Quantity { get; set; }

    public decimal Total => Quantity * Product.Price;

    public void Accept(IVisitor visitor)
    {
        visitor.Visit(this);
    }
}


class Invoice : IVisitable
{
    public DateTime Date { get; set; }
    public int CustomerNumber { get; set; }
    public int InvoiceNumber { get; set; }
    public DateTime PaymentBy { get; set; }
    public List<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();

    public void Accept(IVisitor visitor)
    {
        visitor.Visit(this);
        foreach (var line in Lines)
            line.Accept(visitor);
        (visitor as XmlVisitor)?.EndVisit();
    }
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
                    Product = new Product { Title = "Standard Fruit Laptop", Price = 2000 },
                    Quantity = 1
                }
            }
        };

        var consoleVisitor = new ConsoleVisitor();
        invoice.Accept(consoleVisitor);
        Console.WriteLine(consoleVisitor.GetOutput());

        var xmlVisitor = new XmlVisitor();
        invoice.Accept(xmlVisitor);
        Console.WriteLine(xmlVisitor.GetOutput());
    }
}
