// creating a DateTime variable for your birthdate
DateTime birthDate = new DateTime(2003, 11, 10); // change to your birthdate

// creating a DateTime variable for current date and time
DateTime currentDate = DateTime.Now;

// calculating age using TimeSpan
TimeSpan ageSpan = currentDate - birthDate;
int ageInYears = (int)(ageSpan.Days / 365.25); // approximate age in years

// printing details
Console.WriteLine("Birthdate: " + birthDate.ToShortDateString());
Console.WriteLine("Current Date: " + currentDate.ToShortDateString());
Console.WriteLine("Age in years: " + ageInYears);

// adding 10 days to birthdate
DateTime newDate = birthDate.AddDays(10);
Console.WriteLine("Birthdate after adding 10 days: " + newDate.ToShortDateString());
