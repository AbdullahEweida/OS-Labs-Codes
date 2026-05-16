List<Process> processes = new List<Process>
{
    new Process("P0", new List<int>{0, 1, 0}, new List<int>{7, 5, 3}),
    new Process("P1", new List<int>{2, 0, 0}, new List<int>{3, 2, 2}),
    new Process("P2", new List<int>{3, 0, 2}, new List<int>{9, 0, 2}),
    new Process("P3", new List<int>{2, 1, 1}, new List<int>{2, 2, 2}),
    new Process("P4", new List<int>{0, 0, 2}, new List<int>{4, 3, 3})
};
List<int> available = new List<int>{3, 3, 2};

Queue<Process>? sequence = Banker.SafeSequence(processes, available);

Logger.PrintSequence(sequence);