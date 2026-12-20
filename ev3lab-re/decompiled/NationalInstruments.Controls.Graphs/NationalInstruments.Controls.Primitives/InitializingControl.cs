using System.ComponentModel;
using System.Windows.Controls;

namespace NationalInstruments.Controls.Primitives;

public abstract class InitializingControl : Control, ISupportInitialize
{
	public virtual void BeginInit()
	{
	}

	public virtual void EndInit()
	{
	}
}
