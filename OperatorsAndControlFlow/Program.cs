using System.Numerics;
using System.Security.Cryptography;

namespace OperatorsandControlFlow
{
     class Program
    {
     
     static void Main()
     {

        // ---- Task 1 ----

        Console.WriteLine("*******Task 1*****");
        int points = 10;                 // TODO 1: start with 10 points
    // TODO 2: add 5 using +=, then double using *=

        points+=5;
        points*=2;
        bool ab = false;
        Console.WriteLine($"FinalPoints {points}");

    // TODO 3: compare final points with 25 using >= and print the bool
        if(points>=25)
        {
            ab = true;
            
        }

        Console.WriteLine(ab);

      
    // TODO 4: use points++ and ++points in two separate expressions

       Console.WriteLine($"Points++ without next line  {points++}");
       Console.WriteLine($"Points after executing a line {points}");
        Console.WriteLine($"++points without next line  {++points}");
       Console.WriteLine($"Points after executing a line {points}");


    Console.WriteLine("****Task 2*****");

       // ---- Task 2 ----
int marks = 72;                  // TODO 1: change these two values to test
int attendance = 80;

// TODO 2: grade A for 80+, B for 65–79, C for 50–64, otherwise Fail
string grade = "";
  if(marks>=80)
    {
    grade="A";
    }
    else
            {
                if (marks>=65)
                {
                    grade="B";
                }
                else
                {
                    if(marks>=50)
                    {
                        grade = "C";
                    }
                    else
                    {
                        grade="Fail";
                    }
                }
                 
            }         






    // TODO 3: eligible when marks >= 50 AND attendance >= 75
    bool isEligible = false;

    if (marks>=50 && attendance>=75)
            {
                isEligible=true;
            }

    Console.WriteLine($"Marks: {marks}, Attendance: {attendance}");
    Console.WriteLine($"Grade: {grade}");
    Console.WriteLine($"Pass eligible: {isEligible}");





    Console.WriteLine("********Task 3*********");
    
    int choice = 2;                  // TODO 1: test with 1, 3 and 9
    Console.WriteLine("Library Menu");
    Console.WriteLine("1. Borrow   2. Return   3. Renew");
    

// TODO 2: switch on choice with cases 1, 2, 3 and a default
    int[] choicelist = [1,3,9];
    foreach( int choice1 in choicelist)
    {
    Console.WriteLine($"Selected choice: {choice1}");
     switch(choice1)
            {
                case 1:
                Console.WriteLine("Borrowed");
                break;

                case 2:
                Console.WriteLine("Returned");
                break;


                case 3:
                Console.WriteLine("Renew");
                break;

                default:
                Console.WriteLine("Out of range option");
                break;
                

    
            }

    }   


// TODO 3: ?? displays "Guest"
    string? userName = null ;  
    string displayname  = userName??"Guest";
    Console.WriteLine(displayname);


    Console.WriteLine("******Task 4**********");
    // ---- Task 4 ----
    int[] dailyAttendance = { 20, 22, 21, 24, 23 }; // TODO 1: Monday to Friday
    int total = 0;

// TODO 2: foreach — print each value and add it to total
   foreach(int x in dailyAttendance)
            {
                Console.WriteLine(x);
                total+=x;
            }
// TODO 3: for — print "Day 1: 20" through "Day 5: 23"
int dayindex = 1;
   foreach(int x in dailyAttendance)
            {
                Console.WriteLine($"Day {dayindex}: {x}");
                dayindex++;
            }
// TODO 4: while — count down from 3 to 1
     int count=3;
     while(count>=1)
            {
                Console.WriteLine(count);
                count = count-1;
            }
// TODO 5: do-while — print "Attendance recorded" once with runAgain = false
count = 3;
bool runAgain = true;
            do
            {
                if(count==0)
                {
                    runAgain = false;
                }
                count = count-1;
            }while(runAgain == true);
    Console.WriteLine("******Task 5**********");

    int row,seat = 1;
    int totalcount = 0;
    for(row = 01;row<=3;row++)
            {
                for(seat = 01;seat<=4;seat++)
                {
                    Console.WriteLine($"Row:{row}, Seat:{seat}");
                    totalcount = totalcount+1;
                }
            }
    Console.WriteLine(totalcount);

    for(row=1;row<=10;row++)
            {
                if(row==5)
                {
                    continue;
                }
                if(row==8)
                {
                    break;
                }
                Console.WriteLine($"count:{row}");

            } 


    Console.WriteLine("******Task 6**********");
    try
    {
    Console.WriteLine("Enter the dividend");
    int numerator = int.Parse(Console.ReadLine());

    Console.WriteLine("Enter the divisor");
    int denominator = int.Parse(Console.ReadLine());

    int quotient = numerator/denominator;
    Console.WriteLine($"Complete the quotient is {quotient}");
    }
    catch (FormatException)
    {
        Console.WriteLine("The input should be number");
 
            }
    catch (DivideByZeroException)
            {
                Console.WriteLine("Second Number can't be 0");
            }       
    finally
            {
                Console.WriteLine("End of Program.");
                
            }        





           






     }

    

        

    }
}
