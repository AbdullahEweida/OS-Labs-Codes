public class Process
{
    // inputs
    public string ID { get; private set; }
    public int ArrivalTime { get; private set; }
    public int BurstTime { get; private set; }
    public int RemainingTime {get; set;}

    // outputs
    public int WaitingTime { get; set; }
    public int TurnaroundTime { get; set; }
    public int CompletionTime { get; set; }
    public Process Clone()
    {
        return new Process(this.ID, this.ArrivalTime, this.BurstTime);
    }
    public Process(string id, int arrivalTime, int burstTime)
    {
        ID = id;
        ArrivalTime = arrivalTime;
        BurstTime = burstTime;
        RemainingTime = burstTime;
    } 
}