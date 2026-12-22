//სავარჯიშო №1 — რიცხვების დაბეჭდვა
//მარტივი
//დაწერეთ პროგრამა, რომელიც for ციკლის გამოყენებით დაბეჭდავს რიცხვებს 1-დან 100-მდე.
//დამატებითი პირობა:
//· დაბეჭდეთ მხოლოდ ლუწი რიცხვები.
//· დაბეჭდეთ მხოლოდ კენტი რიცხვები.
//· დაბეჭდეთ რიცხვები 100-დან 1-მდე

//for (int i = 1; i <= 100; i++)
//{
//    Console.WriteLine(i);
//}


//for (int i = 1; i <= 100; i++)
//{
//    if (i % 2 == 0)
//    {
//        Console.WriteLine(i);
//    }
//}

//for (int i = 1; i <= 100; i++)
//{
//    if (i % 2 != 0)
//    {
//        Console.WriteLine(i);
//    }
//}


//for (int i = 100; i >= 0; i--)
//{
//    Console.WriteLine(i);
//}



//for (int i = 100; i >= 0; i--)
//{
//    if (i % 2 == 0)
//    {
//        Console.WriteLine(i);
//    }
//}



//სავარჯიშო №2 — რიცხვების ჯამი
//მარტივი
//მომხმარებელს შეაყვანინეთ რიცხვი N.
//პროგრამამ უნდა გამოთვალოს 1-დან N-მდე არსებული ყველა რიცხვის ჯამი.
//მაგალითი:
//Input: 5
//Output: 15
//ახსნა: 1 + 2 + 3 + 4 + 5 = 15
//გამოიყენეთ for ციკლი.

//Console.WriteLine("შეიყვანეთ რიცხვი: ");
//int num = Convert.ToInt32(Console.ReadLine());
//int sum = 0;
//for (int i = 1; i <= num; i++)
//{
//    sum += i;
//}
//Console.WriteLine(sum);


//სავარჯიშო №3 — სტუდენტების სია
//მარტივი
//შექმენით სტუდენტების მასივი:
//string[] students =
//{
//"Nika",
//"Giorgi",
//"Ana",
//"Mariam",
//"Luka"
//};
//foreach ციკლის გამოყენებით დაბეჭდეთ ყველა სტუდენტის სახელი.
//დამატებითი პირობა:
//· დაითვალეთ სტუდენტების რაოდენობა.
//· თითოეულ სტუდენტს მიანიჭეთ ნომერი.
//· დაბეჭდეთ მხოლოდ ის სტუდენტები, რომელთა სახელიც 4 სიმბოლოზე მეტია.




////გავაერთიანე ბარემ ყველა პირობა.
//string[] students = { "Nika", "Giorgi", "Ana", "Mariam", "Luka" };
//int counter = 0;
//foreach (String student in students)
//{
//    if (student.Length > 4)
//    {
//        counter += 1;
//        Console.WriteLine($"Student N{counter}: " + student);
//    }
//}




//სავარჯიშო №4 — პაროლის შემოწმება
//მარტივი
//შექმენით პროგრამა, რომელიც მომხმარებელს სთხოვს პაროლის შეყვანას.
//სწორი პაროლია: admin123.
//პროგრამამ მომხმარებელს პაროლი უნდა სთხოვოს მანამ, სანამ სწორ პაროლს არ შეიყვანს.
//გამოიყენეთ while ციკლი.
//დამატებითი პირობა: წარმატებული ავტორიზაციის შემდეგ გამოიტანეთ შეტყობინება:
//Welcome to the system!

//String true_password = "admin123";
//String password = "";

//while (password != true_password)
//{ 
//    Console.WriteLine("Please enter your password!");
//    password = Console.ReadLine();
//}
//Console.WriteLine("Welcome to the system!"); 

//სავარჯიშო №5 — რიცხვის გამოცნობა
//საშუალო
//შექმენით პროგრამა, რომელშიც წინასწარ განსაზღვრული იქნება საიდუმლო რიცხვი, მაგალითად 25.
//მომხმარებელმა უნდა გამოიცნოს ეს რიცხვი.
//პროგრამამ უნდა შეამოწმოს:
//· თუ შეყვანილი რიცხვი მეტია საიდუმლო რიცხვზე — დაბეჭდოს Too high!.
//· თუ ნაკლებია — დაბეჭდოს Too low!.
//· თუ სწორია — დაბეჭდოს Correct!.
//გამოიყენეთ do while ციკლი.


//int secret = 25;
//int guess;
//do
//{
//    Console.WriteLine("Guess the secret number: ");
//    guess = Convert.ToInt32(Console.ReadLine());
//    if (guess > secret)
//    {
//        Console.WriteLine("Too high!");
//    }
//    else if (guess < secret)
//    {
//        Console.WriteLine("Too low!");
//    }
//    else
//    {
//        Console.WriteLine("Correct!");
//    }
//} while (guess != secret);


//სავარჯიშო №6 — კალკულატორი Exception Handling-ით
//საშუალო
//შექმენით მარტივი კალკულატორი.
//მომხმარებელმა უნდა შეიყვანოს:
//· პირველი რიცხვი.
//· მეორე რიცხვი.
//· მათემატიკური ოპერაცია(+, -, *, /).
//პროგრამამ უნდა შეასრულოს შესაბამისი მოქმედება.
//აუცილებელი პირობები:
//· გამოიყენეთ try-catch.
//· დაამუშავეთ FormatException.
//· დაამუშავეთ DivideByZeroException.
//· არ დაუშვათ არასწორი ოპერაციის შესრულება.


//try
//{
//    Console.Write("შეიყვანეთ პირველი რიცხვი: ");
//    double num1 = Convert.ToDouble(Console.ReadLine());

//    Console.Write("შეიყვანეთ მეორე რიცხვი: ");
//    double num2 = Convert.ToDouble(Console.ReadLine());

//    Console.Write("შეიყვანეთ ოპერაცია (+, -, *, /): ");
//    string operation = Console.ReadLine();

//    switch (operation)
//    {
//        case "+":
//            Console.WriteLine("შედეგი: " + (num1 + num2));
//            break;
//        case "-":
//            Console.WriteLine("შედეგი: " + (num1 - num2));
//            break;
//        case "*":
//            Console.WriteLine("შედეგი: " + (num1 * num2));
//            break;
//        case "/":
//            if (num2 == 0)
//            {
//                throw new DivideByZeroException();
//            }
//            Console.WriteLine("შედეგი: " + (num1 / num2));
//            break;
//        default:
//            Console.WriteLine("არასწორი ოპერაცია!");
//            break;
//    }
//}
//catch (FormatException)
//{
//    Console.WriteLine("შეიყვანეთ სწორი რიცხვი!");
//}
//catch (DivideByZeroException)
//{
//    Console.WriteLine("ნულზე გაყოფა შეუძლებელია!");
//}




//სავარჯიშო №7 — მასივის ელემენტების დამუშავება
//საშუალო
//მოცემულია მასივი:
//int[] numbers = { 10, 25, 30, 45, 50, 65, 70 };
//დაწერეთ პროგრამა foreach ციკლის გამოყენებით, რომელიც:
//· გამოთვლის ყველა რიცხვის ჯამს.
//· იპოვის ყველაზე დიდ რიცხვს.
//· იპოვის ყველაზე პატარა რიცხვს.
//· დაითვლის ლუწი რიცხვების რაოდენობას.


//int[] numbers = { 10, 25, 30, 45, 50, 65, 70 };

//int sum = 0;
//int max = numbers[0];
//int min = numbers[0];
//int evenCount = 0;

//foreach (int number in numbers)
//{
//    sum += number;
//    if (number > max)
//    {
//        max = number;
//    }
//    if (number < min)
//    {
//        min = number;
//    }
//    if (number % 2 == 0)
//    {
//        evenCount++;
//    }
//}
//Console.WriteLine("ჯამი: " + sum);
//Console.WriteLine("უდიდესი რიცხვი: " + max);
//Console.WriteLine("უმცირესი რიცხვი: " + min);
//Console.WriteLine("ლუწი რიცხვების რაოდენობა: " + evenCount);


//სავარჯიშო №8 — ვარსკვლავების სამკუთხედი
//საშუალო
//გამოიყენეთ Nested Loops და დაბეჭდეთ შემდეგი ფიგურა:
//*
//**
//***
//****
//*****
//******
//დამატებითი პირობა: მომხმარებელმა თავად უნდა განსაზღვროს, რამდენი სტრიქონი უნდა ჰქონდეს სამკუთხედს.



//Console.Write("შეიყვანეთ სტრიქონების რაოდენობა: ");
//int rows = Convert.ToInt32(Console.ReadLine());

//for (int i = 1; i <= rows; i++)
//{
//    for (int j = 1; j <= i; j++)
//    {
//        Console.Write("*");
//    }
//    Console.WriteLine();
//}




//სავარჯიშო №9 — გამრავლების ტაბულა
//საშუალო
//Nested Loops-ის გამოყენებით შექმენით გამრავლების ტაბულა 1-დან 10-მდე.
//შედეგი უნდა იყოს ცხრილის ფორმატში.
//დამატებითი პირობა: მომხმარებელს უნდა შეეძლოს განსაზღვროს ტაბულის მაქსიმალური რიცხვი.


//Console.Write("შეიყვანეთ ტაბულის მაქსიმალური რიცხვი: ");
//int max = Convert.ToInt32(Console.ReadLine());

//for (int i = 1; i <= max; i++)
//{
//    for (int j = 1; j <= max; j++)
//    {
//        Console.Write((i * j) + "\t");
//    }

//    Console.WriteLine();
//}



//სავარჯიშო №10 — სტუდენტების შეფასების სისტემა
//რთული
//შექმენით პატარა კონსოლური პროგრამა სტუდენტების შეფასებების სამართავად.
//პროგრამამ მომხმარებელს უნდა შესთავაზოს მენიუ:
//1.სტუდენტის დამატება
//2. სტუდენტების სიის ნახვა
//3. შეფასებების ნახვა
//4. საშუალო ქულის გამოთვლა
//5. გამოსვლა
//მოთხოვნები:
//1.გამოიყენეთ do while, რათა მენიუ მუდმივად გამოჩნდეს, სანამ მომხმარებელი გამოსვლას არ აირჩევს.
//2. გამოიყენეთ List, სადაც შეინახავთ სტუდენტების სახელებს.
//3. გამოიყენეთ List, სადაც შეინახავთ სტუდენტების ქულებს.
//4. სტუდენტის დამატებისას მომხმარებელს შეაყვანინეთ სახელი და ქულა (0-დან 100-მდე).
//5. გამოიყენეთ foreach სტუდენტების სიის გამოსატანად.
//6. გამოიყენეთ for საშუალო ქულის გამოსათვლელად.
//7. გამოიყენეთ try-catch არასწორი მონაცემების დასამუშავებლად.
//8. არ დაუშვათ ქულის შეყვანა 0-ზე ნაკლები ან 100-ზე მეტი.
//9. თუ სტუდენტი ჯერ არ არის დამატებული, შესაბამისი შეტყობინება გამოიტანეთ.
//საბოლოო შედეგი: სტუდენტს უნდა ჰქონდეს პატარა, ფუნქციონალური კონსოლური აპლიკაცია.




//List<string> students = new List<string>();
//List<int> grades = new List<int>();

//int choice;

//do
//{
//    Console.WriteLine("\n--- სტუდენტების შეფასების სისტემა ---");
//    Console.WriteLine("1. სტუდენტის დამატება");
//    Console.WriteLine("2. სტუდენტების სიის ნახვა");
//    Console.WriteLine("3. შეფასებების ნახვა");
//    Console.WriteLine("4. საშუალო ქულის გამოთვლა");
//    Console.WriteLine("5. გამოსვლა");

//    Console.Write("აირჩიეთ მოქმედება: ");

//    try
//    {
//        choice = Convert.ToInt32(Console.ReadLine());
//        switch (choice)
//        {
//            case 1:
//                Console.Write("შეიყვანეთ სტუდენტის სახელი: ");
//                string name = Console.ReadLine();
//                Console.Write("შეიყვანეთ სტუდენტის ქულა: ");
//                int grade = Convert.ToInt32(Console.ReadLine());
//                if (grade < 0 || grade > 100)
//                {
//                    Console.WriteLine("ქულა უნდა იყოს 0-დან 100-მდე!");
//                }
//                else
//                {
//                    students.Add(name);
//                    grades.Add(grade);

//                    Console.WriteLine("სტუდენტი წარმატებით დაემატა!");
//                }
//                break;
//            case 2:
//                if (students.Count == 0)
//                {
//                    Console.WriteLine("სტუდენტები ჯერ არ დამატებულა!");
//                }
//                else
//                {
//                    Console.WriteLine("\nსტუდენტების სია:");
//                    foreach (string student in students)
//                    {
//                        Console.WriteLine(student);
//                    }
//                }
//                break;
//            case 3:
//                if (students.Count == 0)
//                {
//                    Console.WriteLine("სტუდენტები ჯერ არ დამატებულა!");
//                }
//                else
//                {
//                    Console.WriteLine("\nსტუდენტების შეფასებები:");
//                    for (int i = 0; i < students.Count; i++)
//                    {
//                        Console.WriteLine(students[i] + " - " + grades[i]);
//                    }
//                }
//                break;
//            case 4:
//                if (grades.Count == 0)
//                {
//                    Console.WriteLine("შეფასებები ჯერ არ დამატებულა!");
//                }
//                else
//                {
//                    int sum = 0;
//                    for (int i = 0; i < grades.Count; i++)
//                    {
//                        sum += grades[i];
//                    }
//                    double average = (double)sum / grades.Count;
//                    Console.WriteLine("საშუალო ქულა: " + average);
//                }
//                break;
//            case 5:
//                Console.WriteLine("პროგრამიდან გამოსვლა...");
//                break;
//            default:
//                Console.WriteLine("არასწორი არჩევანი!");
//                break;
//        }
//    }
//    catch (FormatException)
//    {
//        Console.WriteLine("გთხოვთ, შეიყვანოთ სწორი მონაცემი!");
//        choice = 0;
//    }
//} while (choice != 5);
