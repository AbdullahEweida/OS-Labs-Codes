public class Banker
{
    public static Queue<Process>? SafeSequence(List<Process> processes, List<int> available)
    {
        Queue<Process> sequence = new Queue<Process>();
        int numProcesses = processes.Count;
        
        List<int> work = new List<int>(available);
        bool[] finish = new bool[numProcesses];

        bool flag = true;
        while (flag)
        {
            flag = false;
            for (int p = 0; p < numProcesses; p++)
            {
                if (!finish[p])
                {
                    var process = processes[p];
                    int numResources = process.Allocations.Count;
                    bool canAllocate = true;

                    for (int i = 0; i < numResources; i++)
                    {
                        if (process.Need[i] > work[i])
                        {
                            canAllocate = false;
                            break;
                        }
                    }

                    if (canAllocate)
                    {
                        for (int i = 0; i < numResources; i++)
                        {
                            work[i] += process.Allocations[i];
                        }

                        sequence.Enqueue(process);
                        finish[p] = true;
                        flag = true;
                    }
                }
            }
        }

        if (sequence.Count == numProcesses)
        {
            return sequence;   
        }

        return null;
    }
}