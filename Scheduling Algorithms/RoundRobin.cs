public class RoundRobin
{
    static public void ScheduleProcesses(List<Process> processes, int Quantum)
    {
        Queue<Process> readyQueue = new Queue<Process>();
        int n = processes.Count;
        int currentTime = 0;
        int completedProcesses = 0;

        // order processes by arrival time
        var orderedProcesses = processes.OrderBy(p => p.ArrivalTime).ToList();


        int currentIndex = 0; // Index to track the next process to arrive

        while(completedProcesses < n)
        {

            // Find unimplemented process and arrived
            while(currentIndex < n && orderedProcesses[currentIndex].ArrivalTime <= currentTime)
            {
                readyQueue.Enqueue(orderedProcesses[currentIndex]);
                currentIndex++;
            }

            // If no process is ready, move to the next time unit
            if(readyQueue.Count == 0)
            {
                currentTime++;
                continue;
            }

            Process p = readyQueue.Dequeue();

            // Execute the process for a time slice (Quantum) or until completion
            int timeSlice = Math.Min(Quantum, p.RemainingTime);
            p.RemainingTime -= timeSlice;
            currentTime += timeSlice;

            // if process entered the ready queue during execution, add it to the queue
            while(currentIndex < n && orderedProcesses[currentIndex].ArrivalTime <= currentTime)
            {
                readyQueue.Enqueue(orderedProcesses[currentIndex]);
                currentIndex++;
            }

            // If the process is not completed, add it back to the end of the queue
            if(p.RemainingTime > 0)
            {
                readyQueue.Enqueue(p);
            }
            //If the process is completed
            else
            {
                p.CompletionTime = currentTime;
                p.TurnaroundTime = p.CompletionTime - p.ArrivalTime;
                p.WaitingTime = p.TurnaroundTime - p.BurstTime;
                completedProcesses++;
            }
        }
    }
    
    // this method in the section because doctor tell us, arrival time is 0; 
    // This method is for scheduling processes without considering their arrival time. It assumes all processes are available at time 0.
    static public void ScheduleProcessesNoArrivalTime(List<Process> processes, int Quantum)
    {
        Queue<Process> readyQueue = new Queue<Process>();
        int n = processes.Count;
        int currentTime = 0;
        int completedProcesses = 0;

        for(int i = 0; i < n; i++)
        {
            readyQueue.Enqueue(processes[i]);
        }

        while(completedProcesses < n)
        {
            Process p = readyQueue.Dequeue();

            // Execute the process for a time slice (Quantum) or until completion
            int timeSlice = Math.Min(Quantum, p.RemainingTime);
            p.RemainingTime -= timeSlice;
            currentTime += timeSlice;

            // If the process is not completed, add it back to the end of the queue
            if(p.RemainingTime > 0)
            {
                readyQueue.Enqueue(p);
            }
            //If the process is completed
            else
            {
                p.CompletionTime = currentTime;
                p.TurnaroundTime = p.CompletionTime - p.ArrivalTime;
                p.WaitingTime = p.TurnaroundTime - p.BurstTime;
                completedProcesses++;
            }
        }
        
    }
}

