using Warehouse.Models;
using Warehouse.Robots;

namespace Warehouse
{
    class PackingRobot : WarehouseRobot
    {
        public PackingRobot(string name) : base(name)
        {
        }

        public override void ProcessOrder(Order order)
        {
            order.State = OrderState.Packed.ToString();
        }
    }
}
