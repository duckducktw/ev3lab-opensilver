using System.Windows;

namespace NationalInstruments;

internal class DefaultDebugHostProvider : IDebugHostProvider
{
	public IDebugHost DebugHost => DebugHostSupport.GetDebugHost((DependencyObject)(object)Application.Current.RootVisual);
}
