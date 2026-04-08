namespace Linex;

class Program
{
    static void Main(string[] args)
    {
	foreach ( var name in names)
	    {
	    Console.WriteLine(name);
	    }
    }

static List<string>  names = new List<string> {"John", "Bernt", "Tom", "Mithrandir"};



}
