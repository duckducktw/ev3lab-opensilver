using System;

namespace NationalInstruments.GuidedHelpFramework.ViewModel;

public class UpdateThumbnailRequestEventArgs : EventArgs
{
	public UpdateThumbnailCallback UpdateThumbnailCallback { get; set; }

	public int ParentIndex { get; set; }

	public int Index { get; set; }

	public bool Delay { get; set; }

	public UpdateThumbnailRequestEventArgs(UpdateThumbnailCallback callback, int parentIndex, int index, bool delay)
	{
		UpdateThumbnailCallback = callback;
		ParentIndex = parentIndex;
		Index = index;
		Delay = delay;
	}
}
