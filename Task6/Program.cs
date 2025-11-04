Console.WriteLine("TASK6");

//  Creating a List<string> containing the names of 3 favorite fruits
List<string> fruits = new List<string>() { "Apple", "Mango", "Banana" };

// Adding a new fruit to the list
fruits.Add("Orange");

// Removing one fruit from the list
fruits.Remove("Banana");

//  Printing all fruits in the list using a foreach loop
Console.WriteLine("Fruits in the list:");
foreach (string fruit in fruits)
{
    Console.WriteLine(fruit);
}

// Creating a Dictionary<int, string> where keys are fruit IDs (1, 2, 3)
Dictionary<int, string> fruitDict = new Dictionary<int, string>()
{
    { 1, "Apple" },
    { 2, "Mango" },
    { 3, "Banana" }
};

// Adding a new entry to the dictionary
fruitDict.Add(4, "Orange");

// Printing all key-value pairs in the dictionary
Console.WriteLine("\nFruits in the dictionary:");
foreach (KeyValuePair<int, string> kvp in fruitDict)
{
    Console.WriteLine("ID: " + kvp.Key + ", Fruit: " + kvp.Value);
}


