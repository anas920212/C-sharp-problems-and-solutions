using Warehouse.Models;
using Warehouse.Robots;

namespace Warehouse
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
