
List<int> Number = new List<int>();
int n;
bool Fund = false;
char Character;

while (true)
{
    Console.WriteLine("Welcome in the List Number");
    Console.WriteLine("=============================");

    Console.WriteLine("|======================================================|");
    Console.WriteLine("|============[Which operation you want]================|");
    Console.WriteLine("|______________________________________________________|");
    Console.WriteLine("|=====|Add->[A]|========|print->[p]|=====|Max->[l]|====|");
    Console.WriteLine("|______________________________________________________|");
    Console.WriteLine("|=====|Min->[s]|=====|average->[m]|=====|index->[f]|===|");
    Console.WriteLine("|______________________________________________________|");
    Console.WriteLine("|==|Clear->[c]|====|Sorting->[g]|===|Swaping->[i]|=====|");
    Console.WriteLine("|______________________________________________________|");
    Console.WriteLine("|========================|{Ext[q]}|====================|");

    Character = Convert.ToChar(Console.ReadLine());

    if (Character == 'A')
    {
        Console.Write("How many Numbers :");
        int count = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= count; i++)
        {
            Console.Write(value: $"Add{i} :");
            n = Convert.ToInt32(Console.ReadLine());
            Fund = false;
            for (int j = 0; j < Number.Count; j++)
            {
                if (Number[j] == n)
                {
                    Fund = true;
                    break;
                }
            }
            if (Fund)
            {
                Console.WriteLine("======================= ");
                Console.WriteLine("|  it Exised before    |");
                Console.WriteLine("======================= ");
            }
            else
            {
                Number.Add(n);
            }
        }
    }

    if (Character == 'p')
    {
        Console.WriteLine("=======================================");
        if (Number.Count > 0)
            for (int i = 0; i < Number.Count; i++)
            {
                Console.WriteLine(Number[i]);
            }
        else
        {
            Console.WriteLine("List is Empty ");
        }
    }

    int Max = 0;
    int Min = 0;
    int sum = 0;
    if (Number.Count > 0)
    {
        Max = Number[0];
        Min = Number[0];
        sum = 0;
        for (int i = 0; i < Number.Count; i++)
        {
            if (Number[i] > Max) Max = Number[i];
            if (Number[i] < Min) Min = Number[i];
            sum += Number[i];
        }
    }

    if (Character == 'l')
    {
        Console.WriteLine(value: $"Max :{Max}");
    }

    if (Character == 's')
    {
        Console.WriteLine(value: $"Min :{Min}");
    }

    if (Character == 'm')
    {
        if (Number.Count > 0)
        {
            double average = (double)sum / Number.Count;
            Console.WriteLine(value: $"average :{average}");
        }
    }

    if (Character == 'f')
    {
        Console.WriteLine("What is The Numbers :");
        int Indx = Convert.ToInt32(Console.ReadLine());
        bool found = false;
        for (int i = 0; i < Number.Count; i++)
        {
            if (Number[i] == Indx)
            {
                Console.WriteLine(value: $"The index{Indx}");
                found = true;
                break;
            }
        }
        if (!found)
            Console.WriteLine(value: $"This number is not the List");
    }

    if (Character == 'c')
    {
        Number.Clear();
        Console.WriteLine("the List has been deleted..?");
    }

    if (Character == 'g')
    {
        int tamp = 0;
        for (int i = 0; i < Number.Count; i++)
        {
            for (int j = 0; j < Number.Count; j++)
            {
                if (Number[i] > Number[j])
                {
                    tamp = Number[i];
                    Number[i] = Number[j];
                    Number[j] = tamp;
                }
            }
        }
    }

    if (Character == 'i')
    {
        Console.Write("Enter the num1:");
        int num1 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter the num2:");
        int num2 = Convert.ToInt32(Console.ReadLine());
        int index1 = -1;
        int index2 = -1;

        for (int i = 0; i < Number.Count; i++)
        {
            if (Number[i] == num1 && index1 == -1)
                index1 = i;
            if (Number[i] == num2 && index2 == -1)
                index2 = i;
        }

        if (index1 != -1 && index2 != -1)
        {
            int Temp = Number[index1];
            Number[index1] = Number[index2];
            Number[index2] = Temp;
        }
    }

    if (Character == 'q')
    {
        Console.WriteLine("The program has been Closed..? ");
        break;
    }
    Console.WriteLine("Press Enter to return to menu...");
    Console.ReadLine(); // Enter
    for (int i = 0; i <4; i++)
    {
        Console.WriteLine();
    }

}
