using System;
using System.Runtime.CompilerServices;
using System.Windows;

namespace Expression.Samples.Interactivity.DataHelpers;

public class BindingChangedEventArgs : EventArgs
{
	public DependencyPropertyChangedEventArgs EventArgs
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public BindingChangedEventArgs(DependencyPropertyChangedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		EventArgs = e;
	}
}
