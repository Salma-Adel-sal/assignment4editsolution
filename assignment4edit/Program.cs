namespace assignment4edit
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            //Console.WriteLine("enter number");
            //int.TryParse(Console.ReadLine(), out int number);
            //string result = number switch
            //{
            //    _ when number % 3 == 0 && number % 4 == 0 => "yes",
            //    _ => "no"

            //};
            //Console.WriteLine(result);
            #endregion
            #region 2
            //Console.WriteLine("enter number");
            //int.TryParse(Console.ReadLine(), out int number);
            //string result = number switch
            //{
            //  < 0 => "negative",

            //    > 0 => "positive"

            //};
            //Console.WriteLine(result);
            #endregion
            #region 3

            //Console.WriteLine("enter first number ");
            //int.TryParse(Console.ReadLine(), out int a);

            //Console.WriteLine("enter second number ");
            //int.TryParse(Console.ReadLine(), out int b);

            //Console.WriteLine("enter third number ");
            //int.TryParse(Console.ReadLine(), out int c);

            //int min , max ;
            //if (a >= b && a >= c) 
            //max = a;

            //else if (b >= c && b >= c) 
            //  max = b;
            //else
            //    max = c;


            //if (a<=b && a<=c)
            //   min = a;
            //else if (b<=c && b<=c)
            //    min = b;
            //else
            //    min = c;

            //Console.WriteLine($"max = {max}");
            //Console.WriteLine($"min = {min}");




            #endregion
            #region 4
            //bool isparsed;
            //int num;
            //do
            //{
            //    Console.WriteLine("enter number");
            //    isparsed = int.TryParse(Console.ReadLine(), out num);
            //}while (!isparsed);
            //if (num % 2 == 0)
            //    Console.WriteLine("even");
            //else
            //    Console.WriteLine("odd");
            #endregion
            #region 5
            //Console.WriteLine("enter a letter ");
            //string input = Console.ReadLine().ToLower();

            //switch (input)
            //{
            //    case "a":

            //        case "e":
            //        case "i":
            //    case "o":
            //        case "u":

            //        Console.WriteLine("vowel");

            //    break;
            //        default:
            //        Console.WriteLine("consonant");
            //        break;

            //}


            #endregion
            #region 6
            //Console.WriteLine("enter  a number ");
            //int.TryParse(Console.ReadLine(), out int result);

            //for (int i = 1; i <= result; i++)
            //    Console.WriteLine(i);

            #endregion
            #region 7
            //Console.WriteLine("enter  a number ");
            //int.TryParse(Console.ReadLine(), out int result);

            //for (int i = 1; i <= 12; i++)
            //   Console.Write(i*result + " ");

            #endregion
            #region 8
            //Console.WriteLine("enter  a number ");
            //int.TryParse(Console.ReadLine(), out int result);

            //for (int i = 2; i <= result; i += 2) 
            //  Console.Write(i + " ");
            #endregion
            #region 9
            //Console.WriteLine("enter base");
            //int.TryParse(Console.ReadLine(), out int x);

            //Console.WriteLine("enter exponent");
            //int.TryParse(Console.ReadLine(), out int  y);

            //int result = 1;
            //for (int i = 1; i <= y; i++)
            //{
            //    result *= x;
            //}
            //Console.WriteLine(result);
            #endregion
            #region 10
            //int total = 0;
            //Console.WriteLine("enter marks of 5 subject");

            //for (int i = 1; i <= 5; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out int mark);
            //    total += mark;
            //}
            //int average = total / 5;
            //int percentage = average;

            //Console.WriteLine($"total marks = {total}");
            //Console.WriteLine($"average marks = {average}");
            //Console.WriteLine($"percentage = {percentage}");

            #endregion
            #region 11
            //Console.WriteLine("enter month number");
            //int.TryParse(Console.ReadLine(), out int result);

            //int days = 0;

            //switch (result)
            //{
            //    case 1:
            //    case 3:
            //    case 5:
            //    case 7:
            //    case 8:
            //    case 10:
            //    case 12:
            //        days = 31;
            //        break;

            //    case 4:
            //    case 6:
            //    case 9:
            //    case 11:
            //        days = 30;
            //        break;

            //    case 2:
            //        days = 28;
            //        break;
            //}
            //Console.WriteLine("days in month:" + days);


            #endregion
            #region 12
            //int num1 = 10;
            //int num2 = 5;

            //Console.WriteLine($"numbers :{num1} and {num2}");
            //Console.WriteLine(num1 + num2);
            //Console.WriteLine(num1 - num2);
            //Console.WriteLine(num1 * num2);
            #endregion
            #region 13
            //Console.WriteLine("enter string");
            //string text = Console.ReadLine();

            //string reversed = new string(text.Reverse().ToArray());
            //Console.WriteLine(reversed);

            #endregion
            #region 14
            //Console.WriteLine("enter an enteger");

            //string num = Console.ReadLine();

            //string reversed = new string(num.Reverse().ToArray());
            //Console.WriteLine(reversed);
            #endregion
            #region 15
            //    Console.WriteLine("starting number ");
            //    int.TryParse(Console.ReadLine(), out int start);

            //    Console.WriteLine("ending number");
            //    int.TryParse(Console.ReadLine(), out int  end);

            //    Console.WriteLine("the prime number between "+ start + "and" + end + "are :");

            //    for (int num = start; num <= end; num++)
            //    {
            //        if (num <= 2)
            //            continue;

            //        int i;
            //        for (i = 2; i <= num / 2; i++)
            //        {
            //            switch (num % i)
            //            {
            //                case 0:

            //                    goto skip;

            //            }
            //        }
            //    }

            //    Console.Write(num + " ");
            //skip:;// msh 3arfa a3mlha

            #endregion
            #region 16
            //Console.WriteLine("enter number");
            //int.TryParse(Console.ReadLine(), out int num);

            //string binary = "";
            //while (num > 0)
            //{
            //    binary = (num % 2) + binary;
            //    num /= 2;
            //}
            //Console.WriteLine("binary = "+ binary);



            #endregion
            #region 17
            //int.TryParse(Console.ReadLine(), out int x1);
            //int.TryParse(Console.ReadLine() , out int y1);
            //int.TryParse(Console.ReadLine(), out int x2);
            //int.TryParse(Console.ReadLine(), out int y2);
            //int.TryParse(Console.ReadLine(), out int x3);
            //int.TryParse(Console.ReadLine(), out int y3);

            //if ((x2 - x1) * (y3 - y1) == (x3 - x1) * (y2 - y1))
            //    Console.WriteLine("yes on the same line");
            //else
            //    Console.WriteLine("no not in the same line");


            #endregion
            #region 18
            //Console.WriteLine("enter time");
            //int.TryParse(Console.ReadLine(), out int time);

            //switch (time)
            //{

            //    case 2:
            //        case 3:
            //        Console.WriteLine("highly efficient");
            //        break;
            //        case 4:
            //        Console.WriteLine("increase your spead");
            //        break;
            //        case 5:
            //        Console.WriteLine("you need training");
            //        break;
            //    default:
            //        if (time > 5)
            //            Console.WriteLine("leave the company");
            //        break;

            //}
            #endregion
            #region 19
            //Console.WriteLine("enter matrix");
            //int.TryParse(Console.ReadLine(), out int n);

            //for (int i = 0; i < n; i++) 
            //{
            //    for (int j = 0; j < n; j++) 
            //    {
            //        if (i == j)
            //            Console.Write("1");
            //        else
            //            Console.Write("0");

            //    }
            //    Console.WriteLine();
            //}
            #endregion
            #region 20
            //int[] numbers = { 10, 20, 30, 40, 50 };
            //int sum = 0;
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    sum += numbers[i];
            //}
            //Console.WriteLine(sum);


            #endregion
            #region 21
            // a3mlha azay dih

            #endregion
            #region 22

            #endregion
            #region 23
            // int[] numbers = { 5, 6, 7, 8, 1, 10 };
            // int max = numbers[0];
            // int min = numbers[0];

            //for(int i=1; i < numbers.Length;i++ )

            // {
            //     if ( numbers[i] > max )
            //         max = numbers[i];

            //     if ( numbers[i] < min )
            //         min = numbers[i];
            // }
            // Console.WriteLine(max);
            // Console.WriteLine(min);

            #endregion
            #region 24
            //int[] numbers = { 4, 6, 9, 10, 2, 1 };
            //int first = int.MinValue;
            //int second = int.MinValue;

            //foreach (int i in numbers)
            //{
            //    if (i >  first)
            //    {
            //        second = first;
            //        first = i;
            //    }
            //    else if (i> second &&  i < first)
            //    {
            //        second = i;
            //    }

            //}
            //Console.WriteLine(second);
            #endregion
            #region 25

            #endregion
            #region 26
          //  Console.WriteLine("enter sentance");
          //Console.WriteLine(string.Join(" ",Console.ReadLine().Split().Reverse()));

            #endregion
            #region 27
            //Console.WriteLine("enter array elements");
            //Console.WriteLine(string.Join(" ", Console.ReadLine().Split().Reverse()));
            #endregion

        }

    }
}
