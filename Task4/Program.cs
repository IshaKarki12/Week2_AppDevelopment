//Task4

// creating an array of 5 favorite numbers
int[] numbers = { 25, 10, 40, 100, 30 };

// sorting the array in ascending order
Array.Sort(numbers);

// reversing the array to make it descending
Array.Reverse(numbers);

// printing each element using a for loop
Console.WriteLine("Array elements after sorting and reversing:");
for (int i = 0; i < numbers.Length; i++)
{
    Console.WriteLine(numbers[i]);
}

// finding the index of a specific number
int searchNumber = 30;
int index = Array.IndexOf(numbers, searchNumber);

Console.WriteLine($"\nThe number {searchNumber} is at index: {index}");



