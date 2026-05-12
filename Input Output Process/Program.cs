string path = @"TextFile.txt";
// writing in the file
StreamWriter writer = new StreamWriter(path);

writer.WriteLine("Hello World");

writer.Close();

// reading from the file
StreamReader reader = new StreamReader(path);

string line = reader.ReadLine();
Console.WriteLine(line);

reader.Close();