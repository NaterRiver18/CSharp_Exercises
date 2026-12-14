//დავწეროთ ეს რადგან კონსოლმა ქართული ასოები გამოიტანოს კითხვის ნიშნის ნაცვლად.
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;


//სავარჯიშო №1 — კალკულატორი 
//მარტივი 
//შექმენით პროგრამა, რომელიც: 
//მიიღებს მომხმარებლისგან ორ რიცხვს. 
//შეკრებს ამ რიცხვებს. 
//გამოაკლებს ერთმანეთს. 
//გაამრავლებს ერთმანეთს. 
//გაყოფს პირველ რიცხვს მეორეზე. 
//დაბეჭდეთ ყველა შედეგი ეკრანზე. 
//გამოიყენეთ: +, -, *, /.
//მაგალითი
//Enter first number: 10
//Enter second number: 5
//Addition: 15
//Subtraction: 5
//Multiplication: 50
//Division: 2

////N1
//Console.OutputEncoding = System.Text.Encoding.UTF8;
//Console.InputEncoding = System.Text.Encoding.UTF8;
////დავწეროთ ეს რადგან კონსოლმა ქართული ასოები გამოიტანოს კითხვის ნიშნის ნაცვლად.

//Console.WriteLine("შეიყვანე პირველი რიცხვი: ");
//int a = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine("შეიყვანე მეორე რიცხვი: ");
//int b = Convert.ToInt32(Console.ReadLine());

//int jami = a + b;
//int sxvaoba = a - b;
//int gamravleba = a * b;
//int gayofa = a / b;

//Console.WriteLine("ჯამი: " + jami);
//Console.WriteLine("სხვაობა: " + sxvaoba);
//Console.WriteLine("გამრავლება: " + gamravleba);
//Console.WriteLine("გაყოფა: " + gayofa);

//კონსოლი ბოლოს რაღაცეებს რომ წერს შეგვიძლია გავაქროთ სანამ ენთერს არ დაავჭერთ.
//Console.ReadKey();



//სავარჯიშო №2 — ლუწი თუ კენტი? 
//მარტივი 
//შექმენით პროგრამა, რომელიც მომხმარებლისგან მიიღებს ერთ მთელ რიცხვს და შეამოწმებს, არის თუ არა ის ლუწი ან კენტი. 
//თუ რიცხვი ლუწია, დაბეჭდეთ Even. 
//თუ კენტია, დაბეჭდეთ Odd. 
//გამოიყენეთ: %, if-else, ==.
//მაგალითი
//Enter number: 7
//Result: Odd

////N2
//Console.WriteLine("შეიყვანეთ რიცხვი: ");
//int n = Convert.ToInt32(Console.ReadLine());
//if (n % 2 == 0)
//{
//    Console.WriteLine("Even");
//}
//else
//{
//    Console.WriteLine("Odd");
//}
//Console.ReadKey();


//სავარჯიშო №3 — სრულწლოვანების შემოწმება 
//მარტივი 
//შექმენით პროგრამა, რომელიც მომხმარებელს შეეკითხება ასაკს. 
//თუ ასაკი 18 ან მეტია, დაბეჭდეთ You are an adult. 
//სხვა შემთხვევაში დაბეჭდეთ You are a minor. 
//გამოიყენეთ: if-else, >=.
//მაგალითი
//Enter your age: 16

//You are a minor 

////N3
//Console.Write("შეიყვანეთ ასაკი: ");
//int age = Convert.ToInt32(Console.ReadLine());
//if (age >= 18)
//{
//    Console.WriteLine("You are an adult");
//}
//else
//{
//    Console.WriteLine("You are a minor");
//}
//Console.ReadKey();




//სავარჯიშო №4 — სამი რიცხვიდან უდიდესის პოვნა 
//საშუალო 
//მომხმარებელმა უნდა შეიყვანოს სამი რიცხვი. 
//პროგრამამ უნდა განსაზღვროს, რომელი რიცხვია ყველაზე დიდი და დაბეჭდოს მისი მნიშვნელობა. 
//გამოიყენეთ: if-else if-else, >.
//მაგალითი
//Enter first number: 15
//Enter second number: 30
//Enter third number: 20

//Largest number: 30


//N4

//Console.Write("შეიყვანეთ პირველი რიცხვი: ");
//int a = Convert.ToInt32(Console.ReadLine());
//Console.Write("შეიყვანეთ მეორე რიცხვი: ");
//int b = Convert.ToInt32(Console.ReadLine());
//Console.Write("შეიყვანეთ მესამე რიცხვი: ");
//int c = Convert.ToInt32(Console.ReadLine());
//if (a > b && a > c)
//{
//    Console.WriteLine("ყველაზე დიდია a რომელიც უდრის: " + a);
//}
//else if (b > a && b > c)
//{
//    Console.WriteLine("ყველაზე დიდია b რომელიც უდრის: " + b);
//}
//else if (c > a && c > b)
//{
//    Console.WriteLine("ყველაზე დიდია c რომელიც უდრის: " + c);
//}
//else
//{
//    Console.WriteLine("ყველაზე დიდი რიცხვი არ არსებობს, რადგან ზოგი ერთმანეთს უდრის.");
//}
//Console.ReadKey();



//სავარჯიშო №5 — სტუდენტის შეფასება 
//საშუალო 
//შექმენით პროგრამა, რომელიც მიიღებს სტუდენტის ქულას 0-დან 100-მდე. 
//განსაზღვრეთ შეფასება შემდეგი წესებით: 
//ქულა
//შეფასება
//90 - 100 
//A 
//80-89 
//B 
//70-79 
//C 
//50-69 
//D 
//0-49 
//F 
//თუ მომხმარებელმა შეიყვანა 0-ზე ნაკლები ან 100-ზე მეტი რიცხვი, დაბეჭდეთ Invalid score. 
//გამოიყენეთ: if-else if-else, შედარების ოპერატორები. 


////N5
//Console.Write("შეიყვანეთ სტუდენტის ქულა 0-დან 100-მდე: ");
//int score = Convert.ToInt32(Console.ReadLine());
//if (score <= 100 && score >= 90)
//{
//    Console.WriteLine("A");
//}
//else if (score <= 89 && score >= 80)
//{
//    Console.WriteLine("B");
//}
//else if (score <= 79 && score >== 70)
//{
//    Console.WriteLine("C");
//}
//else if (score <= 69 && score >= 50)
//{
//    Console.WriteLine("D");
//}
//else if (score <= 49 && score >= 0)
//{
//    Console.WriteLine("F");
//}
//else
//{
//    Console.WriteLine("Invalid score");
//}
//Console.ReadKey();


//სავარჯიშო №6 — ფასდაკლების სისტემა 
//საშუალო 
//წარმოიდგინეთ, რომ გაქვთ ონლაინ მაღაზია. 
//მომხმარებელმა უნდა შეიყვანოს: 
//პროდუქტის ფასი. 
//არის თუ არა VIP მომხმარებელი (true ან false). 
//ფასდაკლების წესები: 
//თუ მომხმარებელი VIP - ია, მიიღოს 20 % -იანი ფასდაკლება. 
//თუ VIP არ არის, მაგრამ პროდუქტის ფასი 100 ლარზე მეტია, მიიღოს 10 % -იანი ფასდაკლება. 
//სხვა შემთხვევაში ფასდაკლება არ ეკუთვნის.
//დაბეჭდეთ საბოლოო გადასახდელი თანხა. 
//გამოიყენეთ: if-else if-else, && ან შესაბამისი ლოგიკა, არითმეტიკული ოპერატორები. 
//მაგალითი 
//Product price: 200
//Is VIP: false

//Discount: 10 %
//Final price: 180 GEL


//N6

//Console.WriteLine("შეიყვანეთ პროდუქტის ფასი: ");
//int price = Convert.ToInt32(Console.ReadLine());
//bool VIP = false;
//Console.WriteLine("არის მომხმარებელი VIP? " + VIP);
//if (VIP == true)
//{
//    price = price - ((price * 20) / 100);
//}
//else if (VIP == false && price > 100)
//{
//    price = price - ((price * 10) / 100);
//}
//else
//{
//    Console.WriteLine("ფასდაკლება არ ეკუთვნის.");
//}
//Console.WriteLine("საბოლოო გადასახდელი თანხა: " + price + " GEL");
//Console.ReadKey();


//სავარჯიშო №7 — მარტივი ავტორიზაციის სისტემა 
//საშუალო 
//შექმენით მარტივი ავტორიზაციის პროგრამა. 
//წინასწარ განსაზღვრეთ: 
//Username: admin
//Password: 12345
//მომხმარებელმა უნდა შეიყვანოს სახელი და პაროლი. 
//თუ ორივე სწორია, დაბეჭდეთ Login successful. 
//თუ რომელიმე არასწორია, დაბეჭდეთ Invalid username or password. 
//გამოიყენეთ: if-else, &&, ==.
//მაგალითი
//Username: admin
//Password: 12345

//Login successful



////N7

//string Username = "admin";
//string Password = "12345";

//Console.WriteLine("შეიყვანეთ სახელი: ");
//string username = Console.ReadLine();
//Console.WriteLine("შეიყვანეთ პაროლი: ");
//string password = Console.ReadLine();

//if (username == Username && password == Password)
//{
//    Console.WriteLine("Login successful");
//}
//else
//{
//    Console.WriteLine("Invalid username or password");
//}
//Console.ReadKey();


//სავარჯიშო №8 — კვირის დღეები 
//საშუალო 
//შექმენით პროგრამა, რომელიც მომხმარებლისგან მიიღებს რიცხვს 1-დან 7-მდე. 
//პროგრამამ switch კონსტრუქციის გამოყენებით უნდა დაბეჭდოს შესაბამისი კვირის დღე. 
//რიცხვი 
//დღე 
//1 
//Monday 
//2 
//Tuesday 
//3 
//Wednesday 
//4 
//Thursday 
//5 
//Friday 
//6 
//Saturday 
//7 
//Sunday 
//სხვა ნებისმიერი რიცხვის შემთხვევაში დაბეჭდეთ Invalid day. 
//გამოიყენეთ: switch, case, break, default. 


//N8


//Console.WriteLine("შეიყვანეთ რიცხვი 1-დან 7-მდე: ");
//int day = Convert.ToInt32(Console.ReadLine());
//switch (day)
//{
//    case 1:
//        Console.WriteLine("Monday");
//        break;
//    case 2:
//        Console.WriteLine("Tuesday");
//        break;
//    case 3:
//        Console.WriteLine("Wednesday");
//        break;
//    case 4:
//        Console.WriteLine("Thursday");
//        break;
//    case 5:
//        Console.WriteLine("Friday");
//        break;

//    case 6:
//        Console.WriteLine("Saturday");
//        break;
//    case 7:
//        Console.WriteLine("Sunday");
//        break;
//    default:
//        Console.WriteLine("Invalid day");
//        break;
//}
//Console.ReadKey();



//სავარჯიშო №9 — მარტივი საბანკო სისტემა 
//რთული 
//წარმოიდგინეთ, რომ ქმნით მარტივ საბანკო პროგრამას. 
//მომხმარებლის ანგარიშზე თავდაპირველად არის 1000 ლარი. 
//პროგრამამ მომხმარებელს უნდა შესთავაზოს სამი მოქმედება: 
//ბალანსის ნახვა. 
//თანხის შეტანა. 
//თანხის გამოტანა. 
//მოთხოვნები:
//ბალანსის ნახვისას დაბეჭდეთ არსებული თანხა. 
//თანხის შეტანისას გაზარდეთ ბალანსი. 
//თანხის გამოტანისას შეამოწმეთ, აქვს თუ არა მომხმარებელს საკმარისი თანხა. 
//თუ თანხა არასაკმარისია, დაბეჭდეთ Insufficient balance. 
//თუ მომხმარებელი შეიყვანს არასწორ მოქმედებას, დაბეჭდეთ Invalid operation. 
//გამოიყენეთ: switch, if-else, +=, -=, >=.
//მაგალითი
//1.Check balance
//2. Deposit 
//3. Withdraw 
//Choose operation: 2
//Enter amount: 500

//New balance: 1500 GEL


//N9

//int balance = 1000;

//Console.WriteLine("1. Check balance");
//Console.WriteLine("2. Deposit");
//Console.WriteLine("3. Withdraw");
//Console.WriteLine("\nChoose operation:");

//int operation = Convert.ToInt32(Console.ReadLine());
//switch (operation)
//{
//    case 1:
//        Console.WriteLine("Current balance: " + balance + " GEL");
//        break;
//    case 2:
//        Console.WriteLine("Enter amount:");
//        int deposit = Convert.ToInt32(Console.ReadLine());
//        balance += deposit;
//        Console.WriteLine("New balance: " + balance + " GEL");
//        break;
//    case 3:
//        Console.WriteLine("Enter amount:");
//        int withdraw = Convert.ToInt32(Console.ReadLine());
//        if (balance >= withdraw)
//        {
//            balance -= withdraw;
//            Console.WriteLine("New balance: " + balance + " GEL");
//        }
//        else
//        {
//            Console.WriteLine("Insufficient balance");
//        }
//        break;

//    default:
//        Console.WriteLine("Invalid operation");
//        break;
//}
//Console.ReadKey();



//სავარჯიშო №10 — კინოთეატრის ბილეთების სისტემა 
//რთული 
//შექმენით კინოთეატრის ბილეთების ფასის გამოთვლის პროგრამა. 
//მომხმარებელმა უნდა შეიყვანოს: 
//ასაკი.
//არის თუ არა სტუდენტი (true ან false). 
//ფილმის საწყისი ფასი — 20 ლარი. 
//ფასდაკლების წესები: 
//0 - დან 6 წლამდე — ბილეთი უფასოა. 
//7-დან 17 წლამდე — 50%-იანი ფასდაკლება. 
//18 წლის ან მეტი ასაკის სტუდენტი — 20%-იანი ფასდაკლება. 
//დანარჩენ შემთხვევებში — სრული ფასი. 
//დამატებითი მოთხოვნები: 
//ასაკი არ უნდა იყოს უარყოფითი. 
//არასწორი ასაკის შემთხვევაში დაბეჭდეთ Invalid age. 
//საბოლოოდ დაბეჭდეთ გადასახდელი თანხა. 
//გამოიყენეთ: if-else if-else, &&, შედარების ოპერატორები, არითმეტიკული ოპერატორები. 
//მაგალითი 
//Enter age: 20
//Are you a student? true 

//Ticket price: 20 GEL
//Discount: 20 %
//Final price: 16 GEL


//N10


//int ticketPrice = 20;
//int discount = 0;
//int finalPrice = ticketPrice;
//Console.WriteLine("Enter age:");
//int age = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine("Are you a student? (true/false)");
//bool isStudent = Convert.ToBoolean(Console.ReadLine());
//if (age < 0)
//{
//    Console.WriteLine("Invalid age");
//}
//else if (age >= 0 && age <= 6)
//{
//    discount = 100;
//    finalPrice = 0;
//}
//else if (age >= 7 && age <= 17)
//{
//    discount = 50;
//    finalPrice = ticketPrice - ((ticketPrice * discount) / 100);
//}
//else if (age >= 18 && isStudent == true)
//{
//    discount = 20;
//    finalPrice = ticketPrice - ((ticketPrice * discount) / 100);
//}
//else
//{
//    discount = 0;
//    finalPrice = ticketPrice;
//}
//if (age >= 0)
//{
//    Console.WriteLine("Ticket price: " + ticketPrice + " GEL");
//    Console.WriteLine("Discount: " + discount + "%");
//    Console.WriteLine("Final price: " + finalPrice + " GEL");
//}
//Console.ReadKey();




