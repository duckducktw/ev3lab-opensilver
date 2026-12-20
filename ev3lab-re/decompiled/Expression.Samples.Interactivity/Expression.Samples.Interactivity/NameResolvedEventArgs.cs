using System;
using System.Windows;

namespace Expression.Samples.Interactivity;

internal sealed class NameResolvedEventArgs : EventArgs
{
	private DependencyObject oldObject;

	private DependencyObject newObject;

	public DependencyObject OldObject => oldObject;

	public DependencyObject NewObject => newObject;

	public NameResolvedEventArgs(DependencyObject oldObject, DependencyObject newObject)
	{
		this.oldObject = oldObject;
		this.newObject = newObject;
	}
}
