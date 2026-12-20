using System;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace NationalInstruments.X3.PluginInterfaces.View;

public class MediaElementStateEventArgs : EventArgs
{
	public MediaElementState MediaElementState
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public MediaElementStateEventArgs(MediaElementState mediaElementState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		MediaElementState = mediaElementState;
	}
}
