using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class GraphInteractionPalette : Control
{
	private ToggleButton _panButton;

	private ToggleButton _zoomInClickButton;

	private ToggleButton _zoomOutClickButton;

	private ToggleButton _zoomInDragButton;

	private ToggleButton _zoomHDragButton;

	private ToggleButton _zoomVDragButton;

	private Button _zoomToFitButton;

	private List<ToggleButton> _toolList;

	private Dictionary<ButtonBase, GraphInteraction> _interactionMap = new Dictionary<ButtonBase, GraphInteraction>();

	public static readonly DependencyProperty GraphProperty = DependencyProperty.Register("Graph", typeof(Graph), typeof(GraphInteractionPalette), new PropertyMetadata((PropertyChangedCallback)OnGraphChanged));

	public Graph Graph
	{
		get
		{
			return (Graph)((DependencyObject)this).GetValue(GraphProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GraphProperty, (object)value);
		}
	}

	public GraphInteractionPalette()
	{
		base.DefaultStyleKey = typeof(GraphInteractionPalette);
		_toolList = new List<ToggleButton>();
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Eventually I intend to modify this class to use commands, which will reduce complexity -jmeyer")]
	public override void OnApplyTemplate()
	{
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		_toolList.Clear();
		DependencyObject templateChild = base.GetTemplateChild("PART_PanButton");
		_panButton = (ToggleButton)(object)((templateChild is ToggleButton) ? templateChild : null);
		if (_panButton != null)
		{
			_interactionMap[(ButtonBase)(object)_panButton] = GraphInteraction.Pan;
			_toolList.Add(_panButton);
		}
		DependencyObject templateChild2 = base.GetTemplateChild("PART_ZoomInClickButton");
		_zoomInClickButton = (ToggleButton)(object)((templateChild2 is ToggleButton) ? templateChild2 : null);
		if (_zoomInClickButton != null)
		{
			_interactionMap[(ButtonBase)(object)_zoomInClickButton] = GraphInteraction.ZoomInClick;
			_toolList.Add(_zoomInClickButton);
		}
		DependencyObject templateChild3 = base.GetTemplateChild("PART_ZoomOutClickButton");
		_zoomOutClickButton = (ToggleButton)(object)((templateChild3 is ToggleButton) ? templateChild3 : null);
		if (_zoomOutClickButton != null)
		{
			_interactionMap[(ButtonBase)(object)_zoomOutClickButton] = GraphInteraction.ZoomOutClick;
			_toolList.Add(_zoomOutClickButton);
		}
		DependencyObject templateChild4 = base.GetTemplateChild("PART_ZoomInDragButton");
		_zoomInDragButton = (ToggleButton)(object)((templateChild4 is ToggleButton) ? templateChild4 : null);
		if (_zoomInDragButton != null)
		{
			_interactionMap[(ButtonBase)(object)_zoomInDragButton] = GraphInteraction.ZoomInDrag;
			_toolList.Add(_zoomInDragButton);
		}
		DependencyObject templateChild5 = base.GetTemplateChild("PART_ZoomHDragButton");
		_zoomHDragButton = (ToggleButton)(object)((templateChild5 is ToggleButton) ? templateChild5 : null);
		if (_zoomHDragButton != null)
		{
			_interactionMap[(ButtonBase)(object)_zoomHDragButton] = GraphInteraction.ZoomHorizontalDrag;
			_toolList.Add(_zoomHDragButton);
		}
		DependencyObject templateChild6 = base.GetTemplateChild("PART_ZoomVDragButton");
		_zoomVDragButton = (ToggleButton)(object)((templateChild6 is ToggleButton) ? templateChild6 : null);
		if (_zoomVDragButton != null)
		{
			_interactionMap[(ButtonBase)(object)_zoomVDragButton] = GraphInteraction.ZoomVerticalDrag;
			_toolList.Add(_zoomVDragButton);
		}
		DependencyObject templateChild7 = base.GetTemplateChild("PART_ZoomToFitButton");
		_zoomToFitButton = (Button)(object)((templateChild7 is Button) ? templateChild7 : null);
		if (_zoomToFitButton != null)
		{
			((ButtonBase)_zoomToFitButton).Click += ZoomToFitButton_Click;
		}
		HookUpButtonCheckedHandlers(attach: true);
	}

	private void ZoomToFitButton_Click(object sender, RoutedEventArgs e)
	{
		Graph.ZoomToFit();
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Eventually I intend to modify this class to use commands, which will reduce complexity -jmeyer")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Eventually I intend to modify this class to use commands, which will reduce complexity -jmeyer")]
	private void HookUpButtonCheckedHandlers(bool attach)
	{
		if (attach)
		{
			_zoomInClickButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Checked += ToolWasPressed;
			});
			_zoomOutClickButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Checked += ToolWasPressed;
			});
			_zoomInDragButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Checked += ToolWasPressed;
			});
			_panButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Checked += ToolWasPressed;
			});
			_zoomHDragButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Checked += ToolWasPressed;
			});
			_zoomVDragButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Checked += ToolWasPressed;
			});
			_zoomInClickButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Unchecked += ToolWasUnPressed;
			});
			_zoomOutClickButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Unchecked += ToolWasUnPressed;
			});
			_zoomInDragButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Unchecked += ToolWasUnPressed;
			});
			_panButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Unchecked += ToolWasUnPressed;
			});
			_zoomHDragButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Unchecked += ToolWasUnPressed;
			});
			_zoomVDragButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Unchecked += ToolWasUnPressed;
			});
		}
		else
		{
			_zoomInClickButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Checked -= ToolWasPressed;
			});
			_zoomOutClickButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Checked -= ToolWasPressed;
			});
			_zoomInDragButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Checked -= ToolWasPressed;
			});
			_panButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Checked -= ToolWasPressed;
			});
			_zoomHDragButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Checked -= ToolWasPressed;
			});
			_zoomVDragButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Checked -= ToolWasPressed;
			});
			_zoomInClickButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Unchecked -= ToolWasUnPressed;
			});
			_zoomOutClickButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Unchecked -= ToolWasUnPressed;
			});
			_zoomInDragButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Unchecked -= ToolWasUnPressed;
			});
			_panButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Unchecked -= ToolWasUnPressed;
			});
			_zoomHDragButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Unchecked -= ToolWasUnPressed;
			});
			_zoomVDragButton.IfNotNull((ToggleButton button) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected Obj, but got Unknown
				button.Unchecked -= ToolWasUnPressed;
			});
		}
	}

	private void ToolWasUnPressed(object sender, RoutedEventArgs e)
	{
		Graph.DefaultInteraction = GraphInteraction.None;
	}

	private void ToolWasPressed(object sender, RoutedEventArgs e)
	{
		ToggleButton val = (ToggleButton)((sender is ToggleButton) ? sender : null);
		HookUpButtonCheckedHandlers(attach: false);
		foreach (ToggleButton tool in _toolList)
		{
			if (!object.ReferenceEquals(val, tool))
			{
				tool.IsChecked = false;
			}
		}
		Graph.DefaultInteraction = _interactionMap[(ButtonBase)(object)val];
		HookUpButtonCheckedHandlers(attach: true);
	}

	private static void OnGraphChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		GraphInteractionPalette palette = sender as GraphInteractionPalette;
		if (palette != null && palette.Graph != null)
		{
			ButtonBase key = palette._interactionMap.FirstOrDefault((KeyValuePair<ButtonBase, GraphInteraction> kvp) => kvp.Value == palette.Graph.DefaultInteraction).Key;
			ToggleButton val = (ToggleButton)(object)((key is ToggleButton) ? key : null);
			if (val != null)
			{
				val.IsChecked = true;
			}
		}
	}

	static GraphInteractionPalette()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
