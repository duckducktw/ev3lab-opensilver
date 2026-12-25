using System.Windows;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class InitialState : IdleState
{
	public InitialState(ISoundEditor parent)
		: base(parent)
	{
	}

	public override void InitializeState()
	{
		_parent.PlayBarVisible = (Visibility)1;
		_parent.PlayEnabled = false;
		_parent.RecordEnabled = true;
		_parent.IsBusy = false;
		_parent.PlayOrStop = true;
		_parent.RecordOrStop = true;
		_parent.CanClose = true;
	}
}
