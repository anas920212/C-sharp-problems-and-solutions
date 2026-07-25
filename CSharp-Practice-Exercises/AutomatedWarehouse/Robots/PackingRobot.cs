using AutomatedWarehouse.Models;
using AutomatedWarehouse.Robots;

namespace AutomatedWarehouse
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
