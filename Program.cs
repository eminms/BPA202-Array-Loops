#region Task-1
//int number= 7481;
//int max = 0;
//while (number > 0)
//{
//    int endNumber = number % 10;
//    if (endNumber > max)
//        max = endNumber; 
//    number = number / 10; 
//}

//Console.WriteLine("En boyuk mertebe: " + max);
#endregion
#region Task-2
//int number=int.Parse(Console.ReadLine());
//if (number < 1)
//{
//    Console.WriteLine("2nin quvveti deyil");
//}
//else
//{
//    while (number % 2 == 0)
//    {
//        number /= 2;
//    }
//    if (number == 1) Console.WriteLine("2nin quvvetidir");
//    else Console.WriteLine("2nin quvveti deyil");
   
//}
#endregion
#region Task-3
//int[] numbers = { 13, 45, 456, 89, 34, 73 };
//Array.Sort(numbers);
//int sum = numbers[0] + numbers[^1];
//Console.WriteLine(sum);
#endregion
#region Task-4
//int[] numbers = { 13, 45, 456, 89, 34, 73 };
//int count = 0;
//for (int i = 0; i < numbers.Length; i++)
//{
//    if (numbers[i] % 2 == 1 && numbers[i] % 3 == 0)
//        count++;
//}
//Console.WriteLine(count);
#endregion
#region Task-5
//int[] numbers = { 13, 45, 456, 89, 34, 73,42 };
//int count = 0;
//for (int i = 0; i < numbers.Length; i++)
//{
//    int count_n = 0;
//    for (int n = 1; n <= numbers[i]; n++)
//    {
//        if (numbers[i] % n == 0)
//            count_n++; //bolenlerinin sayin tapir
//    }
//    if (count_n > 2) //murekkeb olub olmadigini yoxlayir
//    {
//        count++;
//    }
//}
//Console.WriteLine(count);
#endregion