namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class MathFunctionViewModel
{
	public string Name { get; set; }

	public string FunctionText { get; set; }

	public MathFunctionViewModel(string name, string functionText)
	{
		Name = name;
		FunctionText = functionText;
	}
}
