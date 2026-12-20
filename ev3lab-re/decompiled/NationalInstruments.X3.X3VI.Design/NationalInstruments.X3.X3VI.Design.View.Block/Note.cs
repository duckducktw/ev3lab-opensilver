namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class Note
{
	public string Name { get; set; }

	public string Value { get; set; }

	public Note()
	{
	}

	public Note(string name, string value)
	{
		Name = name;
		Value = value;
	}
}
