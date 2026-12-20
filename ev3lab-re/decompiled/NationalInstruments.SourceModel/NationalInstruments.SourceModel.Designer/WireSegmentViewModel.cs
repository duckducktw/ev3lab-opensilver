using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class WireSegmentViewModel : ElementViewModel
{
	private bool _boundsChanged;

	public WireSegment Segment => (WireSegment)Element;

	public Rect Bounds
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Segment.Bounds;
		}
	}

	public WireSegmentViewModel(WireSegment element)
		: base(element)
	{
	}

	protected override void UserModificationComplete()
	{
		base.UserModificationComplete();
		if (_boundsChanged)
		{
			NotifyBoundsChanged();
		}
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "Bounds")
		{
			if (InUserModification)
			{
				_boundsChanged = true;
				NeedUserModificationComplete();
			}
			else
			{
				NotifyBoundsChanged();
			}
		}
	}

	private void NotifyBoundsChanged()
	{
		_boundsChanged = false;
		NotifyPropertyChanged("Bounds");
	}
}
