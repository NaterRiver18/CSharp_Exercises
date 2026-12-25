//static void Main(string[] args)
//{
//    int[] numbers = { 5, 3, 8, 4, 6 };

//    // 1.
//    int[] sortedArray = BubbleSort(numbers);

//    // 2.
//    int[] reverseArray = { 1, 2, 3 };
//    Reverse(reverseArray);

//    // 3.
//    int index = IndexOf(numbers, 8);

//    // 4.
//    int lastIndex = LastIndexOf(numbers, 3);

//    // 5.
//    int[] resizeArray = { 1, 2, 3 };
//    Array.Resize(ref resizeArray, 5);

//    // 6.
//    int[] oddNumbers = FindAllOddElementsInArray(numbers);
//}

//// 1.
//static int[] BubbleSort(int[] numbers)
//{
//    for (int i = 0; i < numbers.Length - 1; i++)
//    {
//        for (int j = 0; j < numbers.Length - 1 - i; j++)
//        {
//            if (numbers[j] > numbers[j + 1])
//            {
//                int temp = numbers[j];
//                numbers[j] = numbers[j + 1];
//                numbers[j + 1] = temp;
//            }
//        }
//    }

//    return numbers;
//}

//// 2.
//static void Reverse(int[] numbers)
//{
//    for (int i = 0; i < numbers.Length / 2; i++)
//    {
//        int temp = numbers[i];
//        numbers[i] = numbers[numbers.Length - 1 - i];
//        numbers[numbers.Length - 1 - i] = temp;
//    }
//}

//// 3.
//static int IndexOf(int[] numbers, int element)
//{
//    for (int i = 0; i < numbers.Length; i++)
//    {
//        if (numbers[i] == element)
//            return i;
//    }

//    return -1;
//}

//// 4.
//static int LastIndexOf(int[] numbers, int element)
//{
//    for (int i = numbers.Length - 1; i >= 0; i--)
//    {
//        if (numbers[i] == element)
//            return i;
//    }

//    return -1;
//}

//// 5.
//static int[] Resize(int[] numbers, int newSize)
//{
//    Array.Resize(ref numbers, newSize);
//    return numbers;
//}

//// 6.
//static int[] FindAllOddElementsInArray(int[] numbers)
//{
//    int count = 0;

//    for (int i = 0; i < numbers.Length; i++)
//    {
//        if (numbers[i] % 2 != 0)
//            count++;
//    }

//    int[] oddNumbers = new int[count];
//    int index = 0;

//    for (int i = 0; i < numbers.Length; i++)
//    {
//        if (numbers[i] % 2 != 0)
//        {
//            oddNumbers[index] = numbers[i];
//            index++;
//        }
//    }

//    return oddNumbers;
//}



//internal class MyList
//{
//    private int[] items;
//    private int count;

//    public int Count
//    {
//        get { return count; }
//    }

//    public int Capacity
//    {
//        get { return items.Length; }
//    }

//    public MyList()
//    {
//        items = new int[0];
//        count = 0;
//    }

//    public void Add(int element)
//    {
//        if (count == items.Length)
//        {
//            Array.Resize(ref items, items.Length + 2);
//        }

//        items[count] = element;
//        count++;
//    }

//    public void RemoveAt(int index)
//    {
//        if (index < 0 || index >= count)
//            return;

//        for (int i = index; i < count - 1; i++)
//        {
//            items[i] = items[i + 1];
//        }

//        count--;
//    }

//    public void Remove(int element)
//    {
//        for (int i = 0; i < count; i++)
//        {
//            if (items[i] == element)
//            {
//                RemoveAt(i);
//                return;
//            }
//        }
//    }

//    public bool Contains(int element)
//    {
//        for (int i = 0; i < count; i++)
//        {
//            if (items[i] == element)
//                return true;
//        }

//        return false;
//    }
//}

//internal class Program
//{
//    static void Main(string[] args)
//    {
//        MyList numbers = new MyList();

//        numbers.Add(10);
//        numbers.Add(20);
//        numbers.Add(30);
//        numbers.Add(40);

//        numbers.RemoveAt(1);
//        numbers.Remove(30);

//        bool exists = numbers.Contains(10);

//        Console.WriteLine("Count: " + numbers.Count);
//        Console.WriteLine("Capacity: " + numbers.Capacity);
//        Console.WriteLine("Contains 10: " + exists);
//    }
//}




