namespace NationalInstruments.SourceModel.Shell;

public class SelectionChangedEventManager : WeakEventManagerBase<IUserInterface, SelectionChangedEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is IUserInterface userInterface)
		{
			userInterface.SelectedChanged += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is IUserInterface userInterface)
		{
			userInterface.SelectedChanged -= DeliverEvent;
		}
	}
}
