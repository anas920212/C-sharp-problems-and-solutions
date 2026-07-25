using System;
public class Program
{
    class shape
    {
        public string Pencil { get; set; }
        public string pen { get; set; }

        public string Drawing()
        {
            return Pencil + " " + pen;
        }
    }
    class Triangle : shape
    {
        public string right { get; set; }
        public string left { get; set; }


    }

    public static void Main(string[] args)
    {
        Triangle tri = new Triangle();
        tri.Pencil = "metadoor";
        tri.pen = "Ink";
        tri.right = "dane";
        tri.left = "ba pase";




        Console.WriteLine(tri.Drawing());
        Console.WriteLine(tri.right);
        Console.WriteLine(tri.left);

    }
}