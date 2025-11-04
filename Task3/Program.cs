//Task 3
// Declaring and initialing variables
byte b = 10;
short s = 1000;
int i = 50000;
long l = 1000000L;
float f = 3.5f;
double d = 9.99;
decimal dec = 19.99m;
char ch = 'A';
bool flag = true;

//Converting variable to string and storing it in New variable
string strNumber = 42.ToString(); // int to string
double parsedDouble = Convert.ToDouble("3.14"); // string to double

//Printing all variables
Console.WriteLine("byte value: " + b);
Console.WriteLine("short value: " + s);
Console.WriteLine("int value: " + i);
Console.WriteLine("long value: " + l);
Console.WriteLine("float value: " + f);
Console.WriteLine("double value: " + d);
Console.WriteLine("decimal value: " + dec);
Console.WriteLine("char value: " + ch);
Console.WriteLine("bool value: " + flag);
Console.WriteLine("Converted int (42) to string: " + strNumber);
Console.WriteLine("Converted string (\"3.14\") to double: " + parsedDouble);