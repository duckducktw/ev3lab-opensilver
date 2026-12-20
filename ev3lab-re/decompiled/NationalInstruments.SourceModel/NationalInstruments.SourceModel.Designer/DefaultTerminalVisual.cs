using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class DefaultTerminalVisual : Grid, ITerminalVisual
{
	private Ellipse _visual;

	private static readonly Brush _selectedTerminalFillBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, (byte)0, byte.MaxValue));

	private static readonly Brush _terminalFillBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)128, (byte)0, (byte)0));

	private static readonly Brush _terminalStrokeBrush = (Brush)new SolidColorBrush(Color.FromArgb((byte)128, (byte)128, (byte)0, (byte)0));

	public bool ShouldShowTerminalNames => true;

	internal DefaultTerminalVisual()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		_visual = new Ellipse();
		((Shape)_visual).Stroke = _terminalStrokeBrush;
		((FrameworkElement)_visual).Width = 10.0;
		((FrameworkElement)_visual).Height = 10.0;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)_visual);
	}

	public void Initialize(TerminalVisualPositioning positioning)
	{
	}

	public bool ScaleTo(double scale)
	{
		return true;
	}

	public void HighlightTerminal(bool highlight)
	{
		if (highlight)
		{
			((Shape)_visual).Fill = _selectedTerminalFillBrush;
			((FrameworkElement)_visual).Width = 14.0;
			((FrameworkElement)_visual).Height = 14.0;
		}
		else
		{
			((Shape)_visual).Fill = _terminalFillBrush;
			((FrameworkElement)_visual).Width = 10.0;
			((FrameworkElement)_visual).Height = 10.0;
		}
	}

	public Rect UpdateArrangeRect(Rect defaultArrangeRect, Point transformedHotspot, TerminalVisualPositioning determinedPositioning, Terminal terminal, bool isHighlighted)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return defaultArrangeRect;
	}

	static DefaultTerminalVisual()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
	}
}
