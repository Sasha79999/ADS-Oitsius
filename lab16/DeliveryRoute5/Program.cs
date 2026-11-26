using System;
using System.Collections.Generic;

class Lab16
{
    static (Dictionary<string, int> dist, Dictionary<string, string> prev, int taken, int processed) Dijkstra(Dictionary<string, List<(string, int)>> graph, string start)
    {
        Dictionary<string, int> dist = new Dictionary<string, int>();
        Dictionary<string, string> prev = new Dictionary<string, string>();
        HashSet<string> done = new HashSet<string>();
        int taken = 0;
        int processed = 0;

        foreach (string name in graph.Keys)
        {
            dist[name] = int.MaxValue;
        }
        dist[start] = 0;

        PriorityQueue<string, int> queue = new PriorityQueue<string, int>();
        queue.Enqueue(start, 0);

        while (queue.Count > 0)
        {
            string v = queue.Dequeue();
            taken = taken + 1;

            if (done.Contains(v))
                continue;
            done.Add(v);

            processed = processed + 1;
            foreach ((string nb, int w) in graph[v])
            {
                int candidate = dist[v] + w;

                if (candidate < dist[nb])
                {
                    dist[nb] = candidate;
                    prev[nb] = v;
                    queue.Enqueue(nb, candidate);
                }
            }
        }

        return (dist, prev, taken, processed);
    }

    static List<string> BuildRoute(Dictionary<string, string> prev, string start, string target)
    {
        List<string> route = new List<string>();
        if (target != start && !prev.ContainsKey(target))
            return route;

        string v = target;
        while (v != start)
        {
            route.Add(v);
            v = prev[v];
        }
        route.Add(start);
        route.Reverse();
        return route;
    }

    static void Main()
    {
        Dictionary<string, List<(string, int)>> graph = new Dictionary<string, List<(string, int)>>();

        graph["Склад"] = new List<(string, int)> { ("Школа", 7), ("Ринок", 2), ("Лікарня", 12) };
        graph["Школа"] = new List<(string, int)> { ("Склад", 7), ("Ринок", 3), ("Бібліотека", 4) };
        graph["Ринок"] = new List<(string, int)> { ("Склад", 2), ("Школа", 3), ("Лікарня", 9) };
        graph["Лікарня"] = new List<(string, int)> { ("Склад", 12), ("Ринок", 9), ("Вокзал", 6), ("Парк", 5) };
        graph["Бібліотека"] = new List<(string, int)> { ("Школа", 4), ("Вокзал", 10) };
        graph["Вокзал"] = new List<(string, int)> { ("Бібліотека", 10), ("Лікарня", 6), ("Парк", 3) };
        graph["Парк"] = new List<(string, int)> { ("Вокзал", 3), ("Лікарня", 5) };
        graph["Хутір"] = new List<(string, int)>();

        var result = Dijkstra(graph, "Склад");
        Dictionary<string, int> dist = result.dist;
        Dictionary<string, string> prev = result.prev;

        Console.WriteLine("Вийнято з черги: " + result.taken + "; оброблено вершин: " + result.processed);

        string[] targets = { "Парк", "Лікарня", "Хутір" };
        foreach (string target in targets)
        {
            List<string> route = BuildRoute(prev, "Склад", target);
            if (route.Count == 0)
                Console.WriteLine(target + ": маршруту немає");
            else
                Console.WriteLine(target + ": " + string.Join(" -> ", route) + " (" + dist[target] + " хв)");
        }
    }
}