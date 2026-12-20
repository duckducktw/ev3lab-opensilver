using NationalInstruments.X3.Base.View.Popup;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public class ConfigurationType<T> : IConfigurationType<string> where T : IPopupControl<string>, new()
{
	protected object IntializerObject { get; set; }

	public IPopupControl<string> Create()
	{
		T val = new T();
		if (val is IPopupControlInitializer)
		{
			((IPopupControlInitializer)(object)val).Initialize(IntializerObject);
		}
		return val;
	}
}
