using System;
using System.ComponentModel;
using System.Reflection;

namespace NationalInstruments.X3.Plugins;

public class WeakPropertyChangedEventHandler
{
	private readonly WeakReference source;

	private readonly WeakReference target;

	private readonly MethodInfo method;

	public WeakPropertyChangedEventHandler(PropertyChangedEventHandler handler, INotifyPropertyChanged source)
	{
		if (source != null)
		{
			this.source = new WeakReference(source);
		}
		method = handler.Method;
		target = new WeakReference(handler.Target);
	}

	private void Invoke(object sender, PropertyChangedEventArgs args)
	{
		if (target.IsAlive)
		{
			method.Invoke(target.Target, new object[2] { sender, args });
		}
		else if (source.IsAlive)
		{
			((INotifyPropertyChanged)source).PropertyChanged -= this;
		}
	}

	public static implicit operator PropertyChangedEventHandler(WeakPropertyChangedEventHandler weakHandler)
	{
		return weakHandler.Invoke;
	}
}
