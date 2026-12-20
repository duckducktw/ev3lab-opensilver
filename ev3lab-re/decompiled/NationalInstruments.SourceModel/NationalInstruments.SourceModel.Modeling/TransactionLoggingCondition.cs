using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public class TransactionLoggingCondition
{
	public bool Enabled { get; set; }

	public string Name { get; set; }

	public Condition Condition { get; set; }

	public FrameworkElement ConfigurationVisual { get; set; }

	public TransactionLoggingCondition(string name)
	{
		Name = name;
		Enabled = false;
	}

	public bool CheckCondition(bool ifDisabled)
	{
		if (!Enabled)
		{
			return ifDisabled;
		}
		return Condition();
	}
}
