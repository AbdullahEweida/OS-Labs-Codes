int [] blocks = {100, 500, 200, 300, 600};
int [] processes = {212, 417, 112, 426};

FirstFit(blocks.ToArray(), processes.ToArray());
WorstFit(blocks.ToArray(), processes.ToArray());
BestFit(blocks.ToArray(), processes.ToArray());

void FirstFit(int[] blocks, int[] processes)
{
    int numP = processes.Length;
    int numB = blocks.Length;
    int [] locations = new int[numP];

    for(int i = 0; i < numP; i++)
    {
        locations[i] = -1;

        for (int j = 0; j < numB; j++)
        {
            if(processes[i] <= blocks[j])
            {
                blocks[j] -= processes[i];
                locations[i] = j;
                break;
            }
        }
    }
    print(locations, processes);
}

void WorstFit(int[] blocks, int[] processes)
{
    Fit(blocks, processes, (x, y) => x < y);
}


void BestFit(int[] blocks, int[] processes)
{
    Fit(blocks, processes, (x, y) => x > y);
}

void Fit(int[] blocks, int[] processes, Func<int, int, bool> Filter)
{
    int numP = processes.Length;
    int numB = blocks.Length;
    int [] locations = new int[numP];

    for(int i = 0; i < numP; i++)
    {
        locations[i] = -1;
        int bestIndex = -1;
        for (int j = 0; j < numB; j++)
        {
            if(processes[i] <= blocks[j] && (bestIndex == -1 || Filter(blocks[bestIndex], blocks[j])))
            {
                bestIndex = j;
            }
        }
        locations[i] = bestIndex;
        
        if(bestIndex != -1)
        {
            blocks[bestIndex] -= processes[i];
        }
    }
    print(locations, processes);
}

void print(int [] allocation, int [] processes)
{
    Console.WriteLine("Process No \t Process Size \t Block No");
    for (int i = 0; i < processes.Length; i++)
    {
        Console.Write(i+1 + "\t\t");
        Console.Write(processes[i] + "\t\t  ");
        Console.WriteLine($"{((allocation[i] == -1) ? "Not Allocated" : allocation[i] + 1)}");
    }
}