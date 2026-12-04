string firstName = string.Empty;
firstName = "Arman";

firstName = "123";
Console.WriteLine(firstName);

firstName = "Arman";
string lastName = "Koca";

// Raw string literal.
string filePath = @"C:\Users\ArmanKoca\Documents\file.txt";

// String interpolation 
Console.WriteLine($"{firstName} {lastName}");

// Combined.
Console.WriteLine($@"C:\Users\{firstName + lastName}\Documents\file.txt");
