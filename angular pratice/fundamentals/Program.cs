// using System.Speech.Synthesis;

// int x=10;
// x=25;
// SpeechSynthesizer synth = new SpeechSynthesizer();
// synth.Speak("Hello, welcome to the world of C# programming!");
// Employee e1=new Employee();
// string name="""
// magbul
// basha
// """;
// Console.WriteLine(name);
// Employee.Display();
// class Datatypes
// {
//     static void displayAllTypes()
//     {
// int a=10;
// byte b=10;
// Console.WriteLine(a);
// Console.WriteLine(b);

//     }
// }

// Console.WriteLine($"Day is:{new ConditionalStatements.Day().displayDay(5)}");

// namespace ConditionalStatements
// {
//     class Day
//     {
//         public string displayDay(int dayno)
//         {string name=dayno switch
//         {
//             1=>"Monday",
//             2=>"Tuesday",
//             3=>"Wednesday",
//             4=>"Thursday",
//             5=>"Friday",
//             6=>"Saturday",
//             7=>"Sunday",
//             _=>"Invalid Day"
//         };
//         return name;
//         }}
//     }
Console.WriteLine($"Grade is: {new ConditionalStatements.Grade().displayGrade(33)}");

namespace ConditionalStatements
{
    class Grade
    {
        public string displayGrade(int marks)
        {
            string grade = marks switch
            {
                < 0 or > 100 => "Invalid Marks",
                > 90 => "S Grade",
                >= 80 => "A Grade",
                >= 70 => "B Grade",
                >= 60 => "C Grade",
                >= 50 => "D Grade",
                >= 40 => "E Grade",
                _ => "Fail"
            };

            return grade;
        }
    }
}