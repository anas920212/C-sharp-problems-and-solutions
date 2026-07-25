using AutomatedWarehouse.Models;
using AutomatedWarehouse.Robots;

namespace AutomatedWarehouse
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
