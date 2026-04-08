namespace Linex;

class Program
{
    static void Main(string[] args)
    {
	var sortedNames = fNames.OrderBy(fNames => fNames);
	var grouped = fNames.GroupBy(s => s[0]);
	
	foreach ( var name in fNames)
	{
	    Console.WriteLine(name);
	}

	foreach (var name in lNames)
	{
	    Console.WriteLine(name);
	}

	foreach (var group in grouped)
	{
	    Console.WriteLine($"Group: {group.Key}");
	    foreach (var student in group)
	    {
		Console.WriteLine(student);

	foreach (var name in sortedNames)
	{
	    Console.WriteLine(name);
	}
    }

    static List<string> fNames = new List<string> {"John", "Bernt", "Tom", "Gandalf"};
    static List<string> lNames = new List<string> {"James", "Burnt", "Riddle", "The White"};


}
