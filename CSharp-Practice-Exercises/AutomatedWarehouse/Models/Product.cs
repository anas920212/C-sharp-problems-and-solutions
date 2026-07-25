namespace AutomatedWarehouse.Models
{
    public class Product
    {
        private string _name;
        internal string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    value = "Product Name";
                }

                _name = value;
            } 
        }

        public Product(string name)
        {
            Name = name;
        }
    }
}
