public class Logger
{
    public static void PrintSequence(Queue<Process>? sequence)
    {
        if (sequence == null)
        {
            Console.WriteLine("The system is NOT safe (Deadlock possible).");
            return;
        }

        Console.WriteLine("The safe sequence is:");
        foreach (var process in sequence)
        {
            Console.Write(process.Name + " \t");
        }
        Console.WriteLine();
    }
}