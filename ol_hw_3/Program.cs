//დავალება 1 - მატრიცის დაბეჭდვა
//int[,] numbers =
//{
//    {1, 2, 3},
//    {4, 5, 6}
//};
//for (int i = 0; i < numbers.GetLength(0); i++)
//{
//    for (int j = 0; j < numbers.GetLength(1); j++)
//    {
//        Console.Write(numbers[i, j] + " ");
//    }
//    Console.WriteLine();
//}



//დავალება 2 - ყველა ელემენტის ჯამის გამოთვლა

//int[,] numbers =
//{
//    {10, 20},
//    {30, 40}
//};

//int sum = 0;
//for (int i = 0; i < numbers.GetLength(0); i++)
//{
//    for (int j = 0; j < numbers.GetLength(1); j++)
//    {
//        sum += numbers[i, j];
//    }

//}
//Console.WriteLine("sum: " + sum);


//დავალება 3 - მაქსიმალური ელემენტის პოვნა

//int[,] numbers =
//{
//    {15, 7, 20},
//    {40, 12, 8}
//};
//int max = numbers[0, 0];

//foreach (int n in numbers)
//    if (n > max) max = n;

//Console.WriteLine("Max number: " + max);




//დავალება 4 - ლუწი ელემენტების რაოდენობა

//int[,] numbers =
//{
//    {2, 5, 8},
//    {7, 10, 3}
//};

//int evenCount = 0;
//for (int i = 0; i < numbers.GetLength(0); i++)
//{
//    for (int j = 0; j < numbers.GetLength(1); j++)
//    {
//        if (numbers[i, j] % 2 == 0)
//        {
//            evenCount++;
//        }
//    }
//}
//Console.WriteLine("even numbers count: " + evenCount);

