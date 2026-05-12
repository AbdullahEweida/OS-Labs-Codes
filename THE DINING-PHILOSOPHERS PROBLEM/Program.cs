/*
    the Dining Philosophers Problem is a classic synchronization problem in computer science. It involves a group of philosophers sitting around a circular table, where each philosopher alternates between thinking and eating. There are five philosophers and five chopsticks, with one chopstick placed between each pair of philosophers. To eat, a philosopher needs to pick up both the left and right chopsticks. The challenge is to design a protocol that allows the philosophers to eat without causing a deadlock, where all philosophers are waiting for each other to release the chopsticks.
*/
// create Philosophers and chopsticks
object [] chopsticks = new object[5];
Philosopher [] philosophers = new Philosopher[5];

// initialize chopsticks and philosophers
for (int i = 0; i < 5; i++)
{
    chopsticks[i] = new object();
}
for (int i = 0; i < 5; i++)
{
    philosophers[i] = new Philosopher(i, chopsticks[i], chopsticks[(i + 1) % 5]);
}

// create threads
foreach(var philosopher in philosophers)
{
    new Thread(philosopher.Eat).Start();
}