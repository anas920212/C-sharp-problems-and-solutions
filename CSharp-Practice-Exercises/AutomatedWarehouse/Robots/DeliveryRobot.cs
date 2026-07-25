using AutomatedWarehouse.Models;
using AutomatedWarehouse.Robots;

namespace AutomatedWarehouse
{
    class DeliveryRobot : WarehouseRobot
    {
        public DeliveryRobot(string name) : base(name)
        {
        }

        public override void ProcessOrder(Order order)
        {
            order.State = OrderState.Delivered.ToString();
        }
    }
}
