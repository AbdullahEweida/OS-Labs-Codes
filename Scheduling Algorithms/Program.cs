List<Process> processes = new List<Process>
{
    new Process("P1", 0, 10),
    new Process("P2", 0, 5),
    new Process("P3", 0, 8)
};

Console.WriteLine("First-Come, First-Served (FCFS) Scheduling:");
FCFS.ScheduleProcesses(processes);
Logger.PrintProcessInfo(processes);



Console.WriteLine("\nRound Robin Scheduling (Quantum = 4):");
RoundRobin.ScheduleProcesses(processes.Select(p => p.Clone()).ToList(), 4);// Clone processes to reset their states for the next scheduling algorithm
Logger.PrintProcessInfo(processes);

Console.WriteLine("\nRound Robin Scheduling Section (Quantum = 4):");
RoundRobin.ScheduleProcessesNoArrivalTime(processes.Select(p => p.Clone()).ToList(), 4);
Logger.PrintProcessInfo(processes);