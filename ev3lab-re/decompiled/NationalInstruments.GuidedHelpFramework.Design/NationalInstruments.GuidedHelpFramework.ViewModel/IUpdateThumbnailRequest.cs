using System;

namespace NationalInstruments.GuidedHelpFramework.ViewModel;

public interface IUpdateThumbnailRequest
{
	event EventHandler<UpdateThumbnailRequestEventArgs> UpdateThumbnailRequest;
}
