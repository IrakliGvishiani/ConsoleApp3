namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ///////////////////////
            ///////////////////////////////// 1.
            //Console.WriteLine("Enter First Number : ");
            //double number1 = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Enter Second Number : ");
            //double number2 = Convert.ToDouble(Console.ReadLine());

            //double sum = number1 + number2;
            //Console.WriteLine(sum);



            ///////////////////////////
            /////////////////////////////// 2.

            //Console.WriteLine("Enter First Number : ");
            //int number1 = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Enter Second Number : ");
            //int number2 = Convert.ToInt32(Console.ReadLine());

            //int result = number1 + number2;

            //if (result > 10)
            //{
            //    Console.WriteLine("Result is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine("Result is 10 or less");
            //}



            ///////////////////////////
            /////////////////////////////// 3.

            //Console.WriteLine("Enter First Number : ");
            //double number1 = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Enter Second Number : ");
            //double number2 = Convert.ToDouble(Console.ReadLine());

            //double sum = number1 * number2;

            //bool isEven;
            //if(sum % 2 == 0)
            //{
            //    isEven = true;
            //}
            //else
            //{
            //    isEven = false;
            //}

            //Console.WriteLine($"{sum} , {isEven}");


            ///////////////////////////
            /////////////////////////////// 4.

            //Console.WriteLine("Enter First Number : ");
            //double number1 = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Enter Operation (+, -, *, /) : ");
            //char operation = Convert.ToChar(Console.ReadLine());

            //Console.WriteLine("Enter Second Number : ");
            //double number2 = Convert.ToDouble(Console.ReadLine());

            //double result = 0;


            //// IF ELSE IF VERSION
            ///
            //if (operation == '+')
            //{
            //    result = number1 + number2;
            //}
            //else if (operation == '-')
            //{
            //    result = number1 - number2;
            //}
            //else if (operation == '*')
            //{
            //     result = number1 * number2;
            //}
            //else if(operation == '/')
            //{
            //    result = number1 / number2;
            //}
            //else
            //{
            //    Console.WriteLine("Invalid Operation");
            //}

            //switch (operation) {
            //    case '+': result = number1 + number2;
            //    break;

            //        case '-': result = number1 - number2;
            //        break;

            //        case '*': result = number1 * number2;
            //        break;

            //        case '/': result = number1 / number2;
            //        break;
            //    default: Console.WriteLine("Invalid Operation");
            //        break;
            //}


            //Console.WriteLine(result);




            /////////////////////////////
            //////////////////////////// 5.

            //Console.WriteLine("Enter Number : ");
            //double number = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Enter Number of Percent :");
            //double percent = Convert.ToDouble(Console.ReadLine());

            //double result = (number / 100) * percent;

            //Console.WriteLine(result);


            /////////////////////////////
            /////////////////////////// 6.

            //Console.WriteLine("Enter 6 Digits of Number");
            //string number = Console.ReadLine();

            //if (number.Length != 6)
            //{
            //    Console.WriteLine("Error! Please enter exactly 6 digits.");
            //    return;
            //}
            //Console.WriteLine(number);
            //Console.WriteLine("Enter First Position (1 - 6)");
            //int a = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter Second Position (1 - 6)");
            //int b = int.Parse(Console.ReadLine());


            //char[] digits = number.ToCharArray();

            //char temp = digits[a - 1];
            //digits[a - 1] = digits[b - 1];
            //digits[b - 1] = temp;

            //string result = new string(digits);
            //Console.WriteLine("Result after swapping: " + result);


            ///////////////////////////////
            ///////////////////// 7.

            //Console.WriteLine("Enter Temperature Value : ");
            //double tempValue = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Enter Temperature Symbol you want to convert (C - F) : ");
            //char symbol = Convert.ToChar(Console.ReadLine().ToUpper());

            //char targetSymbol = symbol == 'C' ? 'F' : 'C';
            //if (symbol == 'C')
            //{
            //     tempValue = (tempValue * 9.0 / 5) + 32;

            //}
            //else if (symbol == 'F')
            //{
            //    tempValue = (tempValue - 32) * 5.0 / 9;

            //}
            //else
            //{
            //    Console.WriteLine("Invalid Symbol");
            //    return;
            //}

            //Console.WriteLine($"Converted Temperature: {tempValue} {targetSymbol}");


            ///////////////////////////////
            ///////////////// 8.

            Console.WriteLine("Enter Date etc. (12/22/2021) ");
            DateTime inputDate = Convert.ToDateTime(Console.ReadLine());

         
            DayOfWeek dayOfWeek = inputDate.DayOfWeek;

            string dayName = dayOfWeek.ToString();
            switch (dayOfWeek) {
                case DayOfWeek.Monday:
                    dayName = "Monday";
                    break;
                    case DayOfWeek.Tuesday: dayName = "Tuesday";
                    break;
                case DayOfWeek.Wednesday: dayName = "Wednesday";
                    break;
                    case DayOfWeek.Thursday: dayName = "Thursday";
                    break;
                    case DayOfWeek.Friday: dayName = "Friday";
                    break;
                    case DayOfWeek.Saturday: dayName = "Saturday";
                    break;
                    case DayOfWeek.Sunday: dayName = "Sunday";
                    break;
                default:
                    Console.WriteLine("Erorr");
                    break;
            }


            int month = inputDate.Month;

            string monthName = month.ToString();

            if (month == 3 || month == 4 || month == 5)
            {
                monthName = "Spring";
            }
            else if (month == 6 || month == 7 || month == 8)
            {
                monthName = "Summer";
            }
            else if (month == 9 || month == 10 || month == 11)
            {
                monthName = "Autumn";
            }
            else
            {
                monthName = "Winter";
            }

            Console.WriteLine(inputDate);
            Console.WriteLine($"Day: {dayName}, Season: {monthName}");

        }
    }
}
