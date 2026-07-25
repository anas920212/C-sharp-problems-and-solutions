using Warehouse.Models;

namespace Warehouse.Robots
{
    abstract class WarehouseRobot
    {
        internal string Name { get; set; }

        public WarehouseRobot(string name)
        {
            Name = name;
        }

        public abstract void ProcessOrder(Order order);
    }
}
