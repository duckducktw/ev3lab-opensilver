using System.Collections.Generic;
using NationalInstruments.X3.Base.View.Popup;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public class MultiConfigurationType<T> : IConfigurationType<Dictionary<string, string>> where T : IPopupControl<Dictionary<string, string>>, new()
{
	protected object IntializerObject { get; set; }

	public IPopupControl<Dictionary<string, string>> Create()
	{
		T val = new T();
		if (val is IPopupControlInitializer)
		{
			((IPopupControlInitializer)(object)val).Initialize(IntializerObject);
		}
		return val;
	}
}
