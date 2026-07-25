using System;
namespace AutomatedWarehouse.Models
{
    class Order
    {
        internal Product OrderedProduct { get; set; }
        internal string State { get; set; }

        public Order(Product orderedProduct)
        {
            OrderedProduct = orderedProduct;
            State = OrderState.Ordered.ToString();
        }
    }
}
