using Warehouse.Models;
using Warehouse.Robots;

namespace Warehouse
{
    class DispatchRobot : WarehouseRobot
    {
        public DispatchRobot(string name) : base(name)
        {
        }

        public override void ProcessOrder(Order order)
        {
            order.State = OrderState.Dispatched.ToString();
        }
    }
}
