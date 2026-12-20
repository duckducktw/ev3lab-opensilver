using System.Windows.Controls;
using System.Windows.Interactivity;

namespace Expression.Samples.Interactivity;

public class PauseMedia : TargetedTriggerAction<MediaElement>
{
	protected override void Invoke(object o)
	{
		if (Target != null)
		{
			Target.Pause();
		}
	}
}
