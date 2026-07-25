using System;

//Edible hierarchy 
public abstract class EdibleThings { }

public class ChewingGum : EdibleThings { } //Chewing gum and Food are EdibleThings 

public abstract class Food : EdibleThings { }

public class Soup : Food { } //Soup, Sandwich and Sweets are Food 

public abstract class Sandwich : Food { }

public abstract class Sweets : Food { }

public class GrilledCheese : Sandwich { }  //Grilled Cheese and BahnMi are sandwiches 

public class BahnMi : Sandwich { }

public class IceCream : Sweets { }  //Icecream, waffles, chocolate and candybar are sweets

public class Waffles : Sweets { }

public class Chocolate : Sweets { }

public class CandyBar : Sweets { }


public class Foods : EdibleThings, IEater<EdibleThings>
{
    public void Eat(EdibleThings edible)
    {
        Console.WriteLine($"Eating {edible.GetType().Name}");
    }
    private string Food;

    public Foods(string foods, string cartType)
    {
        Food = foods;
        CartType = cartType;
    }

    public string CartType
    {
        get { return Food; }
        set { Food = value; }
    }
}

// Hierarchy of payments
public abstract class Payments { }

public abstract class cash : Payments { }

public class EUR : Cash { }

public class USD : Cash { }

public class SEK : Cash { }


public class Card : Payments { }

public class Swish : Payments { }

public class BitCoin : Payments { }




public class Cash : Payments, IPaymentProcessor<Cash>
{
    public void Process(Payments payment)
    {
        Console.WriteLine($"Processing {payment.GetType().Name}");
    }

    public void Process(Cash payment) => throw new NotImplementedException();
}


// StreetCartBase
public abstract class StreetCartBase : IStreetCartBase
{
    private string cartType;
    private string paymentMethod;

    public StreetCartBase(string cartType, string paymentMethod)
    {
        this.cartType = cartType;
        this.paymentMethod = paymentMethod;
    }

    // cart
    public void Cart()
    {
        Console.WriteLine($"A {cartType} that sells ice creams for {paymentMethod}.");
        
    }

    public abstract Food GetFood(Cash cash);

    public abstract Cash SetCash(Cash cash);

    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        StreetCartBase other = (StreetCartBase)obj;
        return cartType == other.cartType && paymentMethod == other.paymentMethod;
    }


    public override int GetHashCode()
    {
        return HashCode.Combine(cartType, paymentMethod);
    }

    public override string ToString()
    {
        return base.ToString();
    }

    public IceCream GetIceCream() => throw new NotImplementedException();
}


// Edible Method
public interface IEater<in T> where T : EdibleThings
{
    void Eat(T edible);
}

// Payment method
public interface IPaymentProcessor<in T> where T : Payments
{
    void Process(T payment);
}

//Allowed sublcasses 

public class SandwichCart : StreetCartBase
{
    public SandwichCart(string cartType, string paymentMethod) : base(cartType, paymentMethod)
    {
    }

    public override Food GetFood(Cash cash)
    {
        Sandwich sandwich = new Sandwich();
        return sandwich;
    }

    public override Cash SetCash(Cash cash)
    {
        return Cash();
    }

    private Cash Cash() => throw new NotImplementedException();
}


public class VietnameseCart : StreetCartBase
{
    public VietnameseCart(string cartType, string paymentMethod) : base(cartType, paymentMethod)
    {
    }

    public override Food GetFood(Cash cash) => new BahnMi();

    public override Cash SetCash(Cash cash)
    {
        return new BahnMi();
    }
}
public class SwedenVietnameseCart : StreetCartBase
{
    public SwedenVietnameseCart(string cartType, string paymentMethod) : base(cartType, paymentMethod)
    {
    }

    public override Food GetFood(Cash cash) => new BahnMi();

    public override Cash SetCash(Cash SEK)
    {
        return new BahnMi();
    }
}

public class IceCreamCart : StreetCartBase
{
    public IceCreamCart(string cartType, string paymentMethod) : base(cartType, paymentMethod)
    {
    }

    public override Food GetFood(Cash cash) => new IceCream();

    public override Cash SetCash(Cash Cash)
    {
        return Cash;
    }
}

public class BitcoinGumCart : StreetCartBase
{
    public BitcoinGumCart(string cartType, string paymentMethod) : base(cartType, paymentMethod)
    {
    }

    public override Food GetFood(Cash cash) => new Gum();

    public override Cash SetCash(Cash cash)
    {
        return Cash;
    }
}

public class GumCart : StreetCartBase
{
    public GumCart(string cartType, string paymentMethod) : base(cartType, paymentMethod)
    {
    }

    public override Food GetFood(Cash cash) => new Gum();

    public override Cash SetCash(Cash Cash)
    {
        return Cash;
    }
}
public class ToastCart : StreetCartBase
{
    public ToastCart(string cartType, string paymentMethod) : base(cartType, paymentMethod)
    {
    }

    public override Food GetFood(Cash cash) => new GrilledCheese();

    public override Cash SetCash(Cash Cash)
    {
        return Cash;
    }
}

public class SoupCart : StreetCartBase
{
    public SoupCart(string cartType, string paymentMethod) : base(cartType, paymentMethod)
    {
    }

    public override Food GetFood(Cash cash) => new Soup();

    public override Cash SetCash(Cash payments)
    {
        return Cash;
    }
}

public class EverythingCart : StreetCartBase
{
    public EverythingCart(string cartType, string paymentMethod) : base(cartType, paymentMethod)
    {
    }

    public override Food GetFood(Cash cash) => new Food();

    public override Cash SetCash(Cash cash)
    {
        return Cash;
    }
}

public class IceCreamCart : StreetCartBase
{
    public IceCreamCart(string cartType, string paymentMethod) : base(cartType, paymentMethod)
    {
    }

    public override Food GetFood(Cash cash) => new IceCream();

    public override Cash SetCash(Cash EUR)
    {
        return Cash;
    }
}

public class EverythingForEveryThingCart : StreetCartBase
{
    public EverythingForEveryThingCart(string cartType, string paymentMethod) : base(cartType, paymentMethod)
    {
    }

    public override Food GetFood(Cash cash) => new Food();

    public override Cash SetCash(Payments payments)
    {
        return Cash;
    }
}

//creating interface for both cash and food 
public interface IstreetCartBase
{
    T2 Buy<T1, T2>(T1 c)
        where T1 : Cash
        where T2 : Food, new();

}

public interface IStreetCartBase
{
    void Cart();
    IceCream GetIceCream();
}



public class Program
{
    public static void Main(string[] args)
    {
        // Instantiate an StreetCartBase object
        StreetCartBase streetCartBase = new IceCreamCashCart("Ice Cream Cart", "Cash");
        IStreetCartBase streetCartBaseInterface = streetCartBase;
        // Display information about the ice cream cart
        streetCartBaseInterface.Cart();

        // Instantiate a Cash object
        Cash cash = new Cash();
    }
}
