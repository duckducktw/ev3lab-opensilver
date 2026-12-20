namespace NationalInstruments.GuidedHelpFramework.ViewModel;

public class UpdateThumbnailRequestEventManager : WeakEventManagerBase<IUpdateThumbnailRequest, UpdateThumbnailRequestEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is IUpdateThumbnailRequest updateThumbnailRequest)
		{
			updateThumbnailRequest.UpdateThumbnailRequest += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is IUpdateThumbnailRequest updateThumbnailRequest)
		{
			updateThumbnailRequest.UpdateThumbnailRequest -= DeliverEvent;
		}
	}
}
