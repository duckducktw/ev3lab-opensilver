using System.ComponentModel;

namespace NationalInstruments.X3.Plugins;

public static class NotifyPropertyChangedExtensions
{
	public static void SubscribeWeak(this INotifyPropertyChanged source, PropertyChangedEventHandler handler)
	{
		source.PropertyChanged += new WeakPropertyChangedEventHandler(handler, source);
	}

	public static void UnsubscribeWeak(this INotifyPropertyChanged source, PropertyChangedEventHandler handler)
	{
		source.PropertyChanged -= new WeakPropertyChangedEventHandler(handler, source);
	}
}
