using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.Controls;

public class TogglePlayPauseCommand : AttachedCommand<MediaViewer>
{
	public override void Execute(object parameter)
	{
		if (AttachedObject != null)
		{
			if (AttachedObject.IsPlaying)
			{
				AttachedObject.Pause();
			}
			else
			{
				AttachedObject.Play();
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Command is owned by parent control.")]
	protected override void OnAttachedObjectChanged(MediaViewer oldObject, MediaViewer newObject)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		if (oldObject != null)
		{
			oldObject.CurrentStateInvalidated -= OnMediaPlayerStateChanged;
		}
		if (newObject != null)
		{
			newObject.CurrentStateInvalidated += OnMediaPlayerStateChanged;
		}
		base.OnAttachedObjectChanged(oldObject, newObject);
	}

	private void OnMediaPlayerStateChanged(object sender, RoutedEventArgs e)
	{
		OnCanExecuteChanged();
	}

	public override bool CanExecute(object parameter)
	{
		if (base.CanExecute(parameter))
		{
			if (AttachedObject.IsPlaying)
			{
				return AttachedObject.CanPause;
			}
			return AttachedObject.CanPlay;
		}
		return false;
	}
}
