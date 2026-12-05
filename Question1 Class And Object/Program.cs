using AssignmentWeek4;

Console.Title = "Question 1 - Class & Object";
Console.WriteLine("==========================================");
Console.WriteLine("        QUESTION 1: MOBILE INVENTORY      ");
Console.WriteLine("==========================================");

// 1. Create three Mobile objects and increment Mobile.totalMobiles each time
Mobile mobile1 = new Mobile { brand = "Samsung", model = "Galaxy S25", price = 999.99 };
Mobile.totalMobiles++;

Mobile mobile2 = new Mobile { brand = "Apple", model = "iPhone 16 Pro", price = 1199.00 };
Mobile.totalMobiles++;

Mobile mobile3 = new Mobile { brand = "OnePlus", model = "13R", price = 599.50 };
Mobile.totalMobiles++;

// 2. Display all three mobiles
Console.WriteLine("\nMobile Details:");
mobile1.DisplayMobile();
mobile2.DisplayMobile();
mobile3.DisplayMobile();

// 3. Print totalMobiles
Console.WriteLine("\n------------------------------------------");
Console.WriteLine($"Total Mobiles Created: {Mobile.totalMobiles}");

// 4. Find and display the mobile with the highest price
Mobile highestPriceMobile = mobile1;
if (mobile2.price > highestPriceMobile.price)
{
    highestPriceMobile = mobile2;
}
if (mobile3.price > highestPriceMobile.price)
{
    highestPriceMobile = mobile3;
}

Console.WriteLine($"Highest Price Mobile : {highestPriceMobile.brand} {highestPriceMobile.model} (${highestPriceMobile.price:N2})");
Console.WriteLine("==========================================");