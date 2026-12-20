using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.Controls.Internal;

internal class DependencyPropertyListenerChangedEventArgs : EventArgs
{
	private DependencyPropertyChangedEventArgs _e;

	private DependencyObject _source;

	private string _propertyName;

	public DependencyObject Source => _source;

	public object OldValue => _e.OldValue;

	public object NewValue => _e.NewValue;

	public object Property => _e.Property;

	public string PropertyName => _propertyName;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "e", Justification = "matches delegate definition")]
	public DependencyPropertyListenerChangedEventArgs(DependencyObject source, string propertyName, DependencyPropertyChangedEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		_source = source;
		_propertyName = propertyName;
		_e = e;
	}
}
