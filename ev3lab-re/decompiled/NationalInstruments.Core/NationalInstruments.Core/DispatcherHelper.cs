using System.Windows;
using System.Windows.Threading;

namespace NationalInstruments.Core;

public static class DispatcherHelper
{
	public static Dispatcher Dispatcher => ((DependencyObject)Deployment.Current).Dispatcher;
}
