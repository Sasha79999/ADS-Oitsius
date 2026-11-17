using System;
using System.Collections.Generic;

class Lab15
{
    static List<string> TopoSort(Dictionary<string, List<string>> before, Dictionary<string, List<string>> after)
    {
        Dictionary<string, int> incoming = new Dictionary<string, int>();
        foreach (string task in before.Keys)
        {
            incoming[task] = before[task].Count;
        }

        Queue<string> queue = new Queue<string>();
        foreach (string task in before.Keys)
        {
            if (incoming[task] == 0)
                queue.Enqueue(task);
        }

        List<string> order = new List<string>();
        while (queue.Count > 0)
        {
            string v = queue.Dequeue();
            order.Add(v);
            foreach (string next in after[v])
            {
                incoming[next] = incoming[next] - 1;
                if (incoming[next] == 0)
                    queue.Enqueue(next);
            }
        }

        return order;
    }

    static bool HasCycle(Dictionary<string, List<string>> before, Dictionary<string, List<string>> after)
    {
        List<string> order = TopoSort(before, after);
        return order.Count < before.Count;
    }

    static void PrintSet(string name, Dictionary<string, List<string>> before, Dictionary<string, List<string>> after)
    {
        List<string> order = TopoSort(before, after);
        Console.WriteLine("Набір " + name);
        Console.WriteLine("Предметів у результаті: " + order.Count);
        Console.WriteLine("Порядок: " + string.Join(", ", order));
        Console.WriteLine("hasCycle: " + HasCycle(before, after));

        List<string> missing = new List<string>();
        foreach (string task in before.Keys)
        {
            if (!order.Contains(task))
                missing.Add(task);
        }
        if (missing.Count > 0)
            Console.WriteLine("Не потрапили в результат: " + string.Join(", ", missing));
        Console.WriteLine();
    }

    static void Main()
    {
        Dictionary<string, List<string>> beforeA = new Dictionary<string, List<string>>();
        beforeA["Вступ"] = new List<string>();
        beforeA["Математика"] = new List<string>();
        beforeA["ООП"] = new List<string> { "Вступ" };
        beforeA["Бази даних"] = new List<string> { "Вступ" };
        beforeA["Алгоритми"] = new List<string> { "Вступ", "Математика" };
        beforeA["Вебтехнології"] = new List<string> { "ООП", "Бази даних" };
        beforeA["Курсовий"] = new List<string> { "Алгоритми", "Вебтехнології" };

        Dictionary<string, List<string>> afterA = new Dictionary<string, List<string>>();
        afterA["Вступ"] = new List<string> { "ООП", "Бази даних", "Алгоритми" };
        afterA["Математика"] = new List<string> { "Алгоритми" };
        afterA["ООП"] = new List<string> { "Вебтехнології" };
        afterA["Бази даних"] = new List<string> { "Вебтехнології" };
        afterA["Алгоритми"] = new List<string> { "Курсовий" };
        afterA["Вебтехнології"] = new List<string> { "Курсовий" };
        afterA["Курсовий"] = new List<string>();

        Dictionary<string, List<string>> beforeB = new Dictionary<string, List<string>>(beforeA);
        beforeB["Бази даних"] = new List<string> { "Вступ", "Вебтехнології" };

        Dictionary<string, List<string>> afterB = new Dictionary<string, List<string>>(afterA);
        afterB["Вебтехнології"] = new List<string> { "Курсовий", "Бази даних" };

        PrintSet("А", beforeA, afterA);
        PrintSet("Б", beforeB, afterB);
    }
}