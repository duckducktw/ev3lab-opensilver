using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class PlaybackState : SoundEditorState
{
	public PlaybackState(ISoundEditor parent)
		: base(parent)
	{
	}

	public override void InitializeState()
	{
		_parent.PlayBarLocation = _parent.StartBarLocation;
		_parent.PlayBarVisible = (Visibility)0;
		_parent.RecordEnabled = false;
		_parent.PlayEnabled = true;
		_parent.IsBusy = true;
		_parent.PlayOrStop = false;
		_parent.CanClose = false;
	}

	public override void ClickPlay(MediaElement mediaPlayer)
	{
		mediaPlayer.Stop();
		_parent.State = new LoadedState(_parent);
	}

	public override void MediaEnd()
	{
		_parent.State = new LoadedState(_parent);
	}
}
