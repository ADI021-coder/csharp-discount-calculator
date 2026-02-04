{
    Console.WriteLine("Hello World");
    Console.WriteLine("Simple C# program to calculate discount on an item");
    Console.Write("enter item price: ");
		string userPrice = Console.ReadLine();
		double price = Convert.ToDouble(userPrice);
		
		double disAmount = price*0.1;
		double finalPrice = price - disAmount;
		
		if (price >= 1000)
		{
			
			Console.WriteLine("you are eligible for 10% discount");
		}
		else if (price < 1000)
		{
			Console.WriteLine("you are not eligible for any discount");
		}
		
		Console.WriteLine("Your purchase is of amount " + price + " the discounted amount would be " + disAmount + " your final amount after discount would be " + finalPrice);
}