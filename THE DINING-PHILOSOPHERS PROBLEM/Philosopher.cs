//create a class for the philosopher
public class Philosopher
{
    private int _id;
    private object _leftChopstick;
    private object _rightChopstick;

    public Philosopher(int id, object leftChopstick, object rightChopstick)
    {
        _id = id;
        if(leftChopstick.GetHashCode() < rightChopstick.GetHashCode())// to prevent deadlock, we can order the chopsticks by their hash code and always pick up the lower one first
        {
            _leftChopstick = leftChopstick;// pick up left chopstick first
            _rightChopstick = rightChopstick;// pick up right chopstick second
        }
        else
        {
            _leftChopstick = rightChopstick; // pick up right chopstick first
            _rightChopstick = leftChopstick;// pick up left chopstick second
        }
    }

    public void Eat()
    {
        while (true)
        {
            Console.WriteLine($"Philosopher {_id} is thinking.");
            Thread.Sleep(1000); // simulation Thinking
            lock(_leftChopstick) // pick up left chopstick if available
            {
                Console.WriteLine($"Philosopher {_id} picked up left chopstick.");
                Thread.Sleep(100); // simulation picking up left chopstick
                lock(_rightChopstick) // pick up right chopstick if available
                {
                    Console.WriteLine($"Philosopher {_id} picked up right chopstick.");
                    Console.WriteLine($"Philosopher {_id} is eating.");
                    Thread.Sleep(1000); // simulation Eating
                    Console.WriteLine($"Philosopher {_id} put down right chopstick.");
                }
                Console.WriteLine($"Philosopher {_id} put down left chopstick.");
            }
        }
    }
}