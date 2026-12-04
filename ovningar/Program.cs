//1
// if (6 >= 3)
// {
// Console.WriteLine("Hello, World!");
// }

// Console.ReadLine();



//2
// Console.WriteLine("användarnamn");

// Console.ReadLine();
// if ("name" == "kalleanka");
//     Console.WriteLine("welcome");

// Console.ReadLine();

//3
// Console.WriteLine("användarnamn");

// string name = Console.ReadLine();
// if (name == "kalleanka")
// {
//     Console.WriteLine("lösenord");
//     string lösenord = Console.ReadLine();
//     if (lösenord == "1234")
//     {
//         Console.WriteLine("welcome");
//     }


// }
// Console.ReadLine();

//4
// int a = 0;

// while (a < 32)
// {
//     a++;



//     Console.WriteLine("hello world!");
// }
// Console.ReadLine();

//5
// string pass = "";
// while (pass != "1234")
// {
//     Console.WriteLine("lösenord?");
//     pass = Console.ReadLine();
// }

// Console.WriteLine("rätt");
// Console.ReadLine();


//6
// string a = Console.ReadLine();
// int b = 0; 
// int.TryParse(a, out b);
// int x = b*2;
// Console.WriteLine(x);
// Console.ReadLine();

//7
// string a = Console.ReadLine();
// int b = 0; 
// bool success = int.TryParse(a, out b);
// if (success == true)
// {
// int x = b*2;
// Console.WriteLine(x);
// Console.ReadLine();
// }

// if (success == false)
// {
//     Console.WriteLine("Det är inte en siffra!");
// }
// Console.ReadLine();



//8
// int c = 5;


// while(c != 0) 
// {

//     Console.WriteLine("skriv ett numer ");
//     string a = Console.ReadLine();

//     int b = 1;

//     int.TryParse(a, out b);


//     if (b > 5)
//     {
//         Console.WriteLine("Högre än 5!");
//     }



//     c--;

// }
// Console.ReadLine();
//9
// using System.ComponentModel;

// Console.WriteLine("hur mycket pengar har du?");
// bool w = false;
// while (w != true)
// {
//     string d = Console.ReadLine();
//     int a = 0;
//     w = int.TryParse(d, out a);
//     if (w != true)
//     {
//         Console.WriteLine("det måste vara ett numer");



//     }
//     else
//     {

//         Console.WriteLine("bra!");

//     }


// }

// Console.ReadLine();

//10
// int correctNum = 40;
// bool a = false;
// int guess = 0;
// while (guess != correctNum)
// {

//     Console.WriteLine("gissa rätt sifra");
//     string b = Console.ReadLine();
//     a = int.TryParse(b, out guess);

//     if (guess < correctNum)
//     {
//         Console.WriteLine("siffran är för låg");
//     }

//     else if (guess > correctNum)
//     {
//         Console.WriteLine("siffran är för hög");
//     }

//     else if (guess == correctNum)
//     {
//         Console.WriteLine("rätt nummer");
//     }


// }

// Console.ReadLine();