

ProducerConsumer pc = new ProducerConsumer();
Thread ProducerThread = new Thread(pc.Producer);
Thread ConsumerThread = new Thread(pc.Consumer);

ProducerThread.Start();
ConsumerThread.Start();
class ProducerConsumer
{
    private int _maxSize = 5;
    private Queue<int> _buffer = new Queue<int>();
    private readonly object _lock = new object();
 
    public void Producer()
    {
        int value = 0;
        while (true)
        {
            lock (_lock)
            {
                while (_buffer.Count == _maxSize)
                {
                    Console.WriteLine($"The buffer is full. The producer wait.....");
                    Monitor.Wait(_lock);
                }
                Console.WriteLine($"The value produced is {value}");
                _buffer.Enqueue(value++);
                Monitor.Pulse(_lock);
            }
            Thread.Sleep(100);
        }
    }

    public void Consumer()
    {
        while (true)
        {
            lock (_lock)
            {
                while (_buffer.Count == 0)
                {
                    Console.WriteLine($"The buffer is Empty. The Consumer wait.....");
                    Monitor.Wait(_lock);
                }
                Console.WriteLine($"The value Consumed is {_buffer.Dequeue()}");
                Monitor.Pulse(_lock);
            }
            Thread.Sleep(150);
        }
    }
}