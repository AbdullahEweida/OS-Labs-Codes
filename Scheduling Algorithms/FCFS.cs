public class FCFS
{
    static public void ScheduleProcesses(List<Process> processes)
    {
        // sort processes by arrival time
        processes = processes.OrderBy(p => p.ArrivalTime).ToList();
        int currentTime = 0;

        foreach (var process in processes)
        {
            if(currentTime < process.ArrivalTime)
            {
                currentTime = process.ArrivalTime; // if the CPU is idle, move to the arrival time of the process
            }
            process.WaitingTime = currentTime - process.ArrivalTime;
            currentTime += process.BurstTime; // move current time by the burst time of the process
            process.CompletionTime = currentTime;
            process.TurnaroundTime = process.CompletionTime - process.ArrivalTime;
        }
    }
    // if arrival time is 0;
    // for section
    static public void ScheduleProcessesNoArrivalTime(List<Process> processes)
    {
        int currentTime = 0;

        foreach (var process in processes)
        {
            process.WaitingTime = currentTime;
            currentTime += process.BurstTime; // move current time by the burst time of the process
            process.CompletionTime = currentTime;
            process.TurnaroundTime = process.CompletionTime;
        }
    }
}