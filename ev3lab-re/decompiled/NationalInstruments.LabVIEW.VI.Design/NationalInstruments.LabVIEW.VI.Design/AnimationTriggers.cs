using System.Windows.Controls.Primitives;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.Design;

public sealed class AnimationTriggers
{
	private AnimationTriggers()
	{
	}

	public static int TriggerToItemIndex(XamlElement selectedElement, EventInfoEventType trigger)
	{
		int result = 0;
		if (selectedElement.ReflectedType.IsSubclassOf(typeof(ButtonBase)))
		{
			switch (trigger)
			{
			case EventInfoEventType.NoEvent:
				result = 0;
				break;
			case EventInfoEventType.MouseEnter:
				result = 1;
				break;
			case EventInfoEventType.MouseLeave:
				result = 2;
				break;
			case EventInfoEventType.MouseMove:
				result = 3;
				break;
			case EventInfoEventType.Click:
				result = 4;
				break;
			case EventInfoEventType.Loaded:
				result = 5;
				break;
			case EventInfoEventType.PropertyChanged:
				result = 6;
				break;
			case EventInfoEventType.VIStopped:
				result = 7;
				break;
			}
		}
		else
		{
			switch (trigger)
			{
			case EventInfoEventType.NoEvent:
				result = 0;
				break;
			case EventInfoEventType.MouseLeftButtonDown:
				result = 1;
				break;
			case EventInfoEventType.MouseLeftButtonUp:
				result = 2;
				break;
			case EventInfoEventType.MouseEnter:
				result = 3;
				break;
			case EventInfoEventType.MouseLeave:
				result = 4;
				break;
			case EventInfoEventType.MouseMove:
				result = 5;
				break;
			case EventInfoEventType.Loaded:
				result = 6;
				break;
			case EventInfoEventType.PropertyChanged:
				result = 7;
				break;
			case EventInfoEventType.VIStopped:
				result = 8;
				break;
			}
		}
		return result;
	}

	public static EventInfoEventType TriggerIndexToEvent(XamlElement selectedElement, int trigger)
	{
		EventInfoEventType result = EventInfoEventType.NoEvent;
		if (selectedElement.ReflectedType.IsSubclassOf(typeof(ButtonBase)))
		{
			switch (trigger)
			{
			case 0:
				result = EventInfoEventType.NoEvent;
				break;
			case 1:
				result = EventInfoEventType.MouseEnter;
				break;
			case 2:
				result = EventInfoEventType.MouseLeave;
				break;
			case 3:
				result = EventInfoEventType.MouseMove;
				break;
			case 4:
				result = EventInfoEventType.Click;
				break;
			case 5:
				result = EventInfoEventType.Loaded;
				break;
			case 6:
				result = EventInfoEventType.PropertyChanged;
				break;
			case 7:
				result = EventInfoEventType.VIStopped;
				break;
			}
		}
		else
		{
			switch (trigger)
			{
			case 0:
				result = EventInfoEventType.NoEvent;
				break;
			case 1:
				result = EventInfoEventType.MouseLeftButtonDown;
				break;
			case 2:
				result = EventInfoEventType.MouseLeftButtonUp;
				break;
			case 3:
				result = EventInfoEventType.MouseEnter;
				break;
			case 4:
				result = EventInfoEventType.MouseLeave;
				break;
			case 5:
				result = EventInfoEventType.MouseMove;
				break;
			case 6:
				result = EventInfoEventType.Loaded;
				break;
			case 7:
				result = EventInfoEventType.PropertyChanged;
				break;
			case 8:
				result = EventInfoEventType.VIStopped;
				break;
			}
		}
		return result;
	}
}
