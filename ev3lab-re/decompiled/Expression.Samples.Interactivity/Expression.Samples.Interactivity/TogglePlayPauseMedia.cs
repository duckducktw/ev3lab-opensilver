using System.Windows.Controls;
using System.Windows.Interactivity;

namespace Expression.Samples.Interactivity;

public class TogglePlayPauseMedia : TargetedTriggerAction<MediaElement>
{
	protected override void Invoke(object o)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (Target != null)
		{
			if ((int)Target.CurrentState == 3)
			{
				Target.Pause();
			}
			else
			{
				Target.Play();
			}
		}
	}
}
