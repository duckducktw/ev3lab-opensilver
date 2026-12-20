using System.Windows;

namespace NationalInstruments.X3.Base.View;

public interface IProvideSuperModalX3ChildWindowCommands
{
	void ProvideCommands(UIElement forWho);
}
