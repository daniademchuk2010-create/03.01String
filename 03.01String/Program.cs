



using System.Globalization;
using System.Runtime.InteropServices;

string name = "Hello world";
Console.WriteLine("enter Index");
int index = int.Parse(Console.ReadLine());
Console.WriteLine("Enter new word");
string newword = Console.ReadLine();
Console.WriteLine(name.Insert(index, newword));

Console.WriteLine("Enter words:");
string word1 = Console.ReadLine();

for (int i = word1.Length - 1; i >= 0; i--)
{
    Console.Write(word1[i]);
}

Console.WriteLine("Enter Words");
string message = "huufsbhufbubhfshghbBBBHBHHhgkjhnndkjna";
int countSmall = 0;
int countBig = 0;
int total = message.Length;
foreach (char letters in message)
{
    if(char.IsLower(letters))
    {
        countSmall++;
    }
    if(char.IsUpper(letters))
    {
        countBig++;
    }



    double percentBig = (double)countBig * 100 / total;
    double percentSmall = (double)countSmall * 100 / total;

    Console.WriteLine($"Big letters: {percentBig:F2}%");
    Console.WriteLine($"Small letters: {percentSmall:F2}%");
}


//string name;

//name = "IRa";

//string lname  = "Olinuil";  

//string fullname = name + " " + lname;
//Console.WriteLine($"Full name: {fullname}");


//char[] letters = { 'h', 'e', 'l', 'l', 'o' };
////string greating = new string(letters);
//string greating = new string(letters,1,3);
//Console.WriteLine($"Greating :{greating}");

//string[] words = { "Hello ", "my", "dear", "friend" };
//for (int i = 0; i < words.Length; i++)
//{
//    Console.WriteLine(words[i]);
//}
//Console.WriteLine("---------------");
//foreach (var w in letters)
//{
//    Console.WriteLine(w);
//}
//string message = string.Join("-", words);
//Console.WriteLine($"Message : {message}");

//string [] splitedWords = message.Split("-");
//foreach (var word in splitedWords)
//{
//    Console.WriteLine(word);
//}

//string lines = "Lorem Ipsum is simply dummy text of the printing and " +
//    "typesetting industry. Lorem Ipsum has been the industry's standard dummy " +
//    "text ever since 1966, when designers at Letraset and James Mosley, the l" +
//    "ibrarian at St Bride Printing Library in London, took a 1914 Cicero translation " +
//    "and scrambled it to make dummy text for Letraset's Body Type sheets.\r\n ";

//string []  split_lines = lines.Split(new char[] { ' ', '.', ',','!','?'}, StringSplitOptions.RemoveEmptyEntries);
//foreach (string w in split_lines)
//{
//    Console.WriteLine($"|{w}|");
//}
//string.Join("-", words);
//DateTime datenow  = DateTime.Now;
//Console.WriteLine(datenow.ToShortDateString());
//Console.WriteLine(datenow.ToString("hh:mm:ss"));
//Console.WriteLine(datenow.ToString("dd-MM-yyyy"));


//DateTime vacation = new DateTime(2026, 12, 18);

//TimeSpan difference = vacation - datenow;
//Console.WriteLine(difference);
//Console.WriteLine($"Milliseconds : {difference.Milliseconds}");
//Console.WriteLine($"Seconds : {difference.Seconds}");
//Console.WriteLine($"Minutes: {difference.Minutes}");
//Console.WriteLine($"hours: {difference.Hours}");
//Console.WriteLine($"Days: {difference.Days}");

//datenow.AddDays(17);
//datenow.AddHours(7);
//datenow.AddMinutes(55);
//Console.WriteLine(datenow);

//decimal money = 35.08m;


//CultureInfo culture = new CultureInfo("de-De");
//Console.WriteLine(money);
//Console.WriteLine($"{money:f2}");
//Console.WriteLine($"Price of product :{money} $");

//string nullstr = null;
//if (nullstr != null)
//    nullstr.ToLower();


//string emptySTR = "";


//if (string.IsNullOrEmpty(emptySTR) && string.IsNullOrEmpty(nullstr)) ;
//Console.WriteLine("Is null or empty");

//string str = "        ";
//if (string.IsNullOrWhiteSpace(str))
//    Console.WriteLine("Is null or whitespaces");

//string str1 = "This is text";
//string str2 = "This is test";

//if (string.Compare(str1, str2) == 0)
//    Console.WriteLine("Str is same");
//else
//    Console.WriteLine("in not same");

//string str3 = "This is testing";
//if (str3.Contains("test"))
//    Console.WriteLine("Is test in line");
//else
//    Console.WriteLine("No test in line");

//string str4 = "Every morning i brush my teeth";
//string substring = str4.Substring(6, 7);



//int number = 23;
//string result = String.Format("Number : {0:d5}", number);
//Console.WriteLine($"Number {number:d5}");

//double number2 = 25.09;
//Console.WriteLine($"Number 2 : {number2}");
//Console.WriteLine($"Number 2 : {number2:f3}");

//long phone = 380987654321;
//string p1 = string.Format("}0 +# (###) ###-##-##",phone);
//Console.WriteLine(p1);

//Console.WriteLine($"Name : {"Ivan"}, Age : {23}");

//string s1 = "hello";
//string s2 = "world";
//string s3 = s1 + " " + s2;
//string s4 = String.Concat(s3, "!!!");
//Console.WriteLine(s4);

//string line1 = "Hello world";
//Console.WriteLine(line1.IndexOf('o'));
//Console.WriteLine(line1.IndexOf("oiu"));
//Console.WriteLine(line1.IndexOf('o'));


//string str6 = " ? Me tendo to be honest";
