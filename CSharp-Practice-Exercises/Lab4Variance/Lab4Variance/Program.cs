using System;

namespace Lab4Variance
{
    // Edible hierarchy
    public abstract class Edible { }

    public class ChewingGum : Edible { }

    public abstract class Food : Edible { }

    public class Soup : Food { }

    public abstract class Sandwich : Food { }

    public class GrilledCheese : Sandwich { }

    public class BahnMi : Sandwich { }

    public abstract class Sweet : Food { }

    public class IceCream : Sweet { }

    public class Waffles : Sweet { }

    public class Chocolate : Sweet { }

    public class CandyBar : Sweet { }

    // Payment hierarchy
    public abstract class Payment { }

    public abstract class Cash : Payment { }

    public class EUR : Cash { }

    public class USD : Cash { }

    public class SEK : Cash { }

    public abstract class Electronic : Payment { }

    public class Card : Electronic { }

    public class Swish : Electronic { }

    public class Bitcoin : Electronic { }

    // StreetCartBase
    public abstract class StreetCartBase
    {
        public abstract Food SellFood(Cash cash);
    }

    // Allowed subclasses
    public class SandwichCart : StreetCartBase
    {
        public override Food SellFood(Cash cash)
        {
            return new BahnMi();
        }
    }

    public class VietnameseCart : StreetCartBase
    {
        public override Food SellFood(Cash cash)
        {
            return new BahnMi();
        }
    }

    public class SwedensVietnameseCart : StreetCartBase
    {
        public override Food SellFood(Cash cash)
        {
            return new BahnMi();
        }


        public class BitcoinVietnameseCart : StreetCartBase
        {
            public override Food SellFood(Cash cash)
            {
                return new BahnMi();
            }
        }

        public class BitcoinGumCart : StreetCartBase
        {
            public override ChewingGum SellFood(Cash cash)
            {
                return new ChewingGum();
            }
        }

        public class GumCart : StreetCartBase
        {
            public override ChewingGum SellFood(Cash cash)
            {
                return new ChewingGum();
            }
        }

        public class ToastCart : StreetCartBase
        {
            public override GrilledCheese SellFood(Payment payment)
            {
                return new GrilledCheese();
            }
        }

        public class SoupCart : StreetCartBase
        {
            public override Soup SellFood(Payment payment)
            {
                return new Soup();
            }
        }

        public class EverythingCart : StreetCartBase
        {
            public override Food SellFood(Cash cash)
            {
                // return a random food item
                Random rand = new Random();
                int index = rand.Next(1, 6);

                switch (index)
                {
                    case 1:
                        return new Soup();
                    case 2:
                        return new BahnMi();
                    case 3:
                        return new IceCream();
                    case 4:
                        return new ChewingGum();
                    case 5:
                        return new CandyBar();
                    default:
                        return null;
                }
            }
        }

        public class IceCreamCashCart : StreetCartBase
        {
            public override IceCream SellFood(Cash cash)
            {
                return new IceCream();
            }
        }



        public class IceCreamEurCart : StreetCartBase
        {
            public override IceCream SellFood(EUR cash)
            {
                return new IceCream();
            }
        }

        public class EverythingForEverythingCart : StreetCartBase

        {
            public override Food SellFood(Cash cash)
            {
                // Here, we can sell any kind of food for cash
                return new Food();
            }

            public override Food SellFood(Card card)
            {
                // Here, we can sell any kind of food for a card payment
                return new Food();
            }

            public override Food SellFood(Swish swish)
            {
                // Here, we can sell any kind of food for a Swish payment
                return new Food();
            }

            public override Food SellFood(Bitcoin bitcoin)
            {
                // Here, we can sell any kind of food for a Bitcoin payment
                return new Food();
            }
        }
    }


}
