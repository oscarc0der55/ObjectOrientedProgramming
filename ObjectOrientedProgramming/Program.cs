// ObjectOrientedProgramming Oscar Norén Fullstackutvecklare NET25
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedProgramming
{

    class Program
    {

        static void Main(string[] args)
        {
            bool runprogram = false;
            //Bool for the while-loop to turn of when the conditions are met.

            while (!runprogram) 
            {
                
                Console.WriteLine("Vill du välja mellan \n1: Cirkel\n2: Triangel\n3: Avsluta program");
                string choice = Console.ReadLine();
                //String choice exists for the switch case and the switch case is in the loop so it doesn't jump to the next if you fail/succeed
                switch (choice) 
                {
                    //Method if you pick circles
                    case "1":
                        Circles();
                        break;

                    case "2":
                        Triangles();
                        break;

                    //runprogram = true finishes the while-loop which cloeses the program because there is nothing outside of it
                    case "3":
                        Console.WriteLine("Avsluta program");
                        runprogram = true;

                        break;
                        //If you pick anything that aren't in the cases you come here
                    default:
                        Console.WriteLine("Välj mellan 1-3!");
                       
                        break;
                }
                

            }
           
        }
        static void Circles()
        {
            
            bool isFinished = false;
            while (!isFinished) 
            {
                
                
                Console.WriteLine("Du har valt Cirkel, vill du räkna ut \n 1: arean \n 2: omkretsen \n 3: volym för klot");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        //Checks that it's an int thats being introduced instead of a string/double
                        //Problem is that it doesn't loop back to this switch case but instead the one before in main
                        //Could probably do this with a while-loop with if-statments that checks if you are typing in an int instead of a try-catch case
                        try
                        {
                            //Clears the console of previous text, makes it easier to read without being overwhelmed
                            Console.Clear();
                            Console.WriteLine("Välj en radie för en cirkel");
                            Circle circle1 = new Circle();
                            circle1._radius = int.Parse(Console.ReadLine());
                            Console.WriteLine("Välj en radie för en annan cirkel");
                            Circle circle2 = new Circle();
                            circle2._radius = int.Parse(Console.ReadLine());
                            double area1 = circle1.GetArea();
                            double area2 = circle2.GetArea();
                            Console.WriteLine($"Cirkel 1 area: {area1} \n Cirkel 2 area: {area2}");
                            isFinished = true;
                            //Needed to break the while-loop
                        }
                        //Gives you an error message if you type in Five instead of 5
                        catch {
                            Console.WriteLine("Bara heltals siffror!");
                        }
                        break;


                    case "2":
                        try
                        {
                            Console.Clear();
                            Console.WriteLine("Välj en radie för en cirkel");
                            Circle circle = new Circle();
                            circle._radius = int.Parse(Console.ReadLine());
                            double perimeter = circle.GetPerimeter();
                            Console.WriteLine($"Cirkelns omkrets: {perimeter}");
                            isFinished = true;
                            
                        }

                        catch
                        {
                            Console.WriteLine("Bara heltals siffror!");
                        }
                        break;


                    case "3":
                        try
                        {
                            Console.Clear();
                            Console.WriteLine("Välj en radie för ett klot");
                            Circle sphere = new Circle();
                            sphere._radius = int.Parse(Console.ReadLine());
                            double volume = sphere.GetVolume();
                            Console.WriteLine($"Klotets volym: {volume}");
                            isFinished = true;
                            
                        }

                        catch
                        {
                            Console.WriteLine("Bara heltals siffror!");
                        }
                        break;

                    default:
                        Console.WriteLine("Välj mellan 1-3!");
                        break;

                }
            }
           
          
           

           
            

          
           
            
        }
    
        static void Triangles()
        {
            bool isFinished = false;
            while (!isFinished)
            {
                Console.WriteLine("Du har valt Triangel, vill du räkna ut \n1: arean \n2: omkretsen \n3: volym för klot");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        try
                        {
                            Console.Clear();
                            Console.WriteLine("Välj en bas för triangeln");
                            Triangel b = new Triangel();
                            b._base = int.Parse(Console.ReadLine());

                            Console.WriteLine("Välj en höjd för triangeln");
                            Triangel h = new Triangel();
                            h._height = int.Parse(Console.ReadLine());
                            //Instead of 1 variable for the radius, the triangles area requires 2 variables which makes it harder to code
                            //There is a way to make it so that the GetArea() method works here but after hours of trying to find it I came up empty
                            double area = (b._base * h._height) / 2;
                            Console.WriteLine($"Triangels area: {area}");
                            isFinished = true;

                        }
                        catch
                        {
                            Console.WriteLine("Bara heltals siffror!");
                        }

                        break;

                    case "2":
                        try
                        {
                            //Felt cheap doing b._base + h._height + d_depth instead of learning how to make it work with the method
                            //I wouldn't have learned anything if I did the same as in case 1 so it's unfinished for now
                            Console.WriteLine("I konstruktion");
                            isFinished = true;
                        }
                        catch
                        {
                            Console.WriteLine("Bara heltals siffror!");
                        }
                        Console.WriteLine("");
                        break;

                    case "3":
                        try
                        {
                            //Same as in case 2
                            Console.WriteLine("I konstruktion");
                            isFinished = true;
                        }
                        catch
                        {
                            Console.WriteLine("Bara heltals siffror!");
                        }
                        Console.WriteLine("");

                        break;

                    default:
                        Console.WriteLine("Välj mellan 1-3!");

                        break;
                }
            }
            
            
        }
    }
}