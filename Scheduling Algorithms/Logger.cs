public class Logger
{
    static public void PrintProcessInfo(List<Process> processes)
    {
        Console.WriteLine("ID\tArrival Time\tBurst Time\tWaiting Time\tTurnaround Time\tCompletion Time");
        foreach (var process in processes)
        {
            Console.WriteLine($"{process.ID}\t{process.ArrivalTime}\t\t{process.BurstTime}\t\t{process.WaitingTime}\t\t{process.TurnaroundTime}\t\t{process.CompletionTime}");
        }
        Console.WriteLine($"Average Waiting Time: {processes.Average(p => p.WaitingTime)}");
        Console.WriteLine($"Average Turnaround Time: {processes.Average(p => p.TurnaroundTime)}");
    }
}