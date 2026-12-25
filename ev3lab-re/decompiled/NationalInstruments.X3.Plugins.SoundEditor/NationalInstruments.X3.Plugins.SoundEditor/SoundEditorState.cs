using System;
using System.Windows.Controls;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public abstract class SoundEditorState
{
	protected ISoundEditor _parent;

	public SoundEditorState(ISoundEditor parent)
	{
		_parent = parent;
	}

	public abstract void InitializeState();

	public virtual void SampleArrive()
	{
		throw new InvalidOperationException("Samples should not arrive while in the state " + this);
	}

	public virtual void MediaEnd()
	{
		throw new InvalidOperationException("Media should not end while in the state " + this);
	}

	public virtual void ClickRecord()
	{
		throw new InvalidOperationException("Should not press record while in the state " + this);
	}

	public virtual void ClickPlay(MediaElement mediaPlayer)
	{
		throw new InvalidOperationException("Should not press play while in the state " + this);
	}

	public virtual void ClickSave(Action<bool> onComplete)
	{
		throw new InvalidOperationException("Should not press save while in the state " + this);
	}

	public virtual void ClickLoad()
	{
		throw new InvalidOperationException("Should not press load while in the state " + this);
	}

	public virtual void ClickZoomOut()
	{
		throw new InvalidOperationException("Should not press save while in the state " + this);
	}

	public virtual void ClickZoomIn()
	{
		throw new InvalidOperationException("Should not press save while in the state " + this);
	}
}
