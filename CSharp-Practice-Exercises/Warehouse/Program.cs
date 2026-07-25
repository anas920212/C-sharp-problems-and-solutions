using Warehouse.Models; 
using Warehouse.Robots; 
using System; 
using System.Collections.Generic; 

namespace Warehouse 
{
    class Program  
    {
        static void Main(string[] args) 
        {
            List<Order> cart = new List<Order>();
            List<WarehouseRobot> robots = new List<WarehouseRobot>(); 
            robots.Add(new PackingRobot("Packing Man")); 
            robots.Add(new DispatchRobot("Dispatcher Man")); 
            robots.Add(new DeliveryRobot("Delivery Man")); 

            while (true) 
            {
                DisplayMenu(); 

                var key = Console.ReadLine(); 
                var choice = 1; 
                var validation = Int32.TryParse(key, out choice);  

                if (validation && (choice > 0 && choice <= 4)) 
                {
                    switch (choice) //switch-case is a conditional statement that allows a program to execute different blocks of code based on the value of a variable or an expression
                    {
                        case 1:
                            Console.WriteLine("Please provide the product name!");  
                            var productName = Console.ReadLine(); 
                            Product newProduct = new Product(productName); 
                            Order newOrder = new Order(newProduct); 
                            cart.Add(newOrder); 
                            Console.WriteLine(newOrder.OrderedProduct.Name + " is added" + " >> State: " + newOrder.State); 
                            break; 
                        case 2:
                            DisplayStatus(cart); 
                            break;
                        case 3:
                            Automation(robots, cart[cart.Count - 1]); 
                            break;
                        default: 
                            break;
                    }

                    if (choice == 4)
                    {
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Wrong choice!!");
                    DisplayMenu();
                }
            }
        }

        static void DisplayMenu() 
        {
            Console.WriteLine("Welcome to the warehouse management. Choose one of the following:");
            Console.WriteLine("1. Add a new order");
            Console.WriteLine("2. Display status of all orders");
            Console.WriteLine("3. Process the last order by each robot");
            Console.WriteLine("4. Exit the program");
        }

        static void Automation(List<WarehouseRobot> robots, Order newOrder) 
        {
            foreach (WarehouseRobot robot in robots) 
            {
                robot.ProcessOrder(newOrder); 
                Console.WriteLine(robot.Name + " is processing the order! >> State: " + newOrder.State);
            }
        }

        static void DisplayStatus(List<Order> cart) 
        {
            Console.WriteLine("Number of order is: " + cart.Count);

            foreach (Order item in cart) 
            {
                Console.WriteLine(item.OrderedProduct.Name + " >> State: " + item.State);
            }
        }

        /// <summary>
        /// Testing models
        /// </summary>
        static void InitialTest() 
        {
            Console.WriteLine("Warehouse automation application started!");

            Product product = new Product("T-Shirt"); 
            Order order = new Order(product); 
            Console.WriteLine("Product name: " + order.OrderedProduct.Name + " >> State: " + order.State);

            PackingRobot packingRobot = new PackingRobot("Packing Robot");
            packingRobot.ProcessOrder(order); 
            Console.WriteLine(packingRobot.Name + " is processing the order! >> State: " + order.State);

            DispatchRobot dispatchRobot = new DispatchRobot("Dispatch Robot");
            dispatchRobot.ProcessOrder(order);
            Console.WriteLine(dispatchRobot.Name + " is processing the order! >> State: " + order.State);

            DeliveryRobot deliveryRobot = new DeliveryRobot("Delivery Robot");
            deliveryRobot.ProcessOrder(order);
            Console.WriteLine(deliveryRobot.Name + " is processing the order! >> State: " + order.State);
        }

        /// <summary>
        /// Testing robots
        /// </summary>
        /// <param name="robots"></param>
        static void LoopTest(List<WarehouseRobot> robots) 
        {
            Product product2 = new Product("Pant"); 
            Order order2 = new Order(product2); 

            Console.WriteLine("Product name: " + order2.OrderedProduct.Name + " >> State: " + order2.State);

            //automation
            foreach (WarehouseRobot robot in robots) 
            {
                robot.ProcessOrder(order2); 
                Console.WriteLine(robot.Name + " is processing the order! >> State: " + order2.State); 
            }
        }
    }
}
