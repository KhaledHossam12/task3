List<int> nums = new List<int>();
bool f = true;
do
{
    Console.WriteLine("P:print the list");
    Console.WriteLine("A:add number");
    Console.WriteLine("M:find the mean of the numbers");
    Console.WriteLine("L:find the maximum number");
    Console.WriteLine("S:find the minimum number");
    Console.WriteLine("F:find the index of the number");
    Console.WriteLine("C:clear the list");
    Console.WriteLine("W:swap two numbers");
    Console.WriteLine("R:reverse the list");
    Console.WriteLine("O:sort the list");
    Console.WriteLine("V:remove the number");
    Console.WriteLine("Q:finish the program");
    char a = Convert.ToChar(Console.ReadLine());

    if (a == 'P')
    {
        if (nums.Count == 0)
        {
            Console.WriteLine("the list is empty");
        }
        else
        {
            Console.WriteLine("The list:");
            for (int i = 0; i < nums.Count; i++)
            {
                Console.WriteLine(nums[i]);
            }
        }
    }
    else if (a == 'A')
    {
        int s = Convert.ToInt32(Console.ReadLine());
        bool d = true;
        for(int i = 0; i < nums.Count; i++)
        {
            if (s == nums[i])
            {
                d = false;
            }
        }
        if (d)
        {
            nums.Add(s);
            Console.WriteLine($"the number {s} is added");
        }
        else
        {
            Console.WriteLine("The value already exists in the list");
        }
     
    }
    else if (a == 'M')
    {
        if (nums.Count == 0)
        {
            Console.WriteLine("the list is empty");
        }
        else
        {
            double sum = 0;

            for (int i = 0; i < nums.Count; i++)
            {
                sum += nums[i];
            }

            double mean = sum / nums.Count;
            Console.WriteLine($"the mean of the numbers in the list is {mean}");
        }
    }
    else if (a == 'L')
    {
        if (nums.Count == 0)
        {
            Console.WriteLine("the list is empty");
        }
        else
        {
            int n = nums[0];

            for (int i = 0; i < nums.Count; i++)
            {
                if (nums[i] > n)
                {
                    n = nums[i];
                }
            }

            Console.WriteLine($"the maximum number in the list is {n}");
        }
    }
    else if (a == 'S')
    {
        if (nums.Count == 0)
        {
            Console.WriteLine("the list is empty");
        }
        else
        {
            int m = nums[0];

            for (int i = 0; i < nums.Count; i++)
            {
                if (nums[i] < m)
                {
                    m = nums[i];
                }
            }

            Console.WriteLine($"the minimum number in the list is {m}");
        }
    }
    else if (a == 'F')
    {
        if (nums.Count == 0)
        {
            Console.WriteLine("the list is empty");
        }
        else
        {
            int index = 0;
            bool k = false;
            int v = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < nums.Count; i++)
            {
                if (nums[i] == v)
                {
                    k = true;
                    index = i;
                    break;
                }
            }

            if (k)
            {
                Console.WriteLine($"the value found at the index {index}");
            }
            else
            {
                Console.WriteLine("the value is not found at the list");
            }
        }
    }
    else if (a == 'C')
    {
        if (nums.Count == 0)
        {
            Console.WriteLine("the list is empty");
        }
        else
        {
            nums.Clear();
            Console.WriteLine("the list is cleared successfully");
        }
    } 
    else if(a == 'W')
    {
        if (nums.Count == 0)
        {
            Console.WriteLine("the list is empty");
        }
        else
        {
            int index1 = Convert.ToInt32(Console.ReadLine());
            int index2 = Convert.ToInt32(Console.ReadLine());
            if (index1 < nums.Count && index1 >= 0 && index2 >= 0 && index2 < nums.Count)
            {
                int temp=nums[index1];//temp=5
                nums[index1] = nums[index2];//index1=6
                nums[index2] = temp;//index2=5
                Console.WriteLine("swapped successfully");
            }
            else
            {
                Console.WriteLine("invalid indexes");
            }
        }

    }
    else if (a=='R')
    {
        if (nums.Count == 0)
        {
            Console.WriteLine("the list is empty");
        }
        else
        {
            nums.Reverse();
            for(int i=0; i<nums.Count; i++)
            {
                Console.WriteLine(nums[i]);
            }
            Console.WriteLine("Reversed successfully");
        }

    }
    else if (a=='O')
    {
        if (nums.Count == 0)
        {
            Console.WriteLine("the list is empty");
        }
        else
        {
            int temp;
            int j;
            int i;
            for (i = 1; i < nums.Count(); i++)
            {
                temp=nums[i];
                j = i - 1;
                while (j >= 0 && temp < nums[j])
                {
                    nums[j + 1] = nums[j];
                    j--;
                }
                nums[j + 1] = temp;

            }
            Console.WriteLine("the list is sorted");
        }

    }
    else if (a=='V')
    {
        if (nums.Count == 0)
        {
            Console.WriteLine("the list is empty");
        }
        else
        {
            int value=Convert.ToInt32(Console.ReadLine());
            bool n = false;
            for(int i = 0; i < nums.Count; i++)
            {
                if (value == nums[i])
                {
                    n = true;
                }
            }
            if (n)
            {
                nums.Remove(value);
                Console.WriteLine($"{value} is removed");

            }else
            {
                Console.Write("this value does not existed in the list");
            }
        }
    }
    else if (a == 'Q')
    {
        Console.WriteLine("The program has finished");
        f = false;
        break;
    }
    else
    {
        Console.WriteLine("Invalid input");
    }
} while (f);

