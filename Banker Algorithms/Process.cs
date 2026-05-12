using System.Collections.Generic;

public class Process
{
    public string Name { get; private set; }
    public List<int> Allocations { get; private set; }
    public List<int> Max { get; private set; }
    
    public List<int> Need { get; private set; }

    public Process(string name, List<int> allocations, List<int> max)
    {
        Name = name;
        Allocations = allocations;
        Max = max;
        Need = new List<int>(allocations.Count);

        for (int i = 0; i < allocations.Count; i++)
        {
            Need.Add(max[i] - allocations[i]);
        }
    }
}