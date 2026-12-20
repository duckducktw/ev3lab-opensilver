using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.Core;

namespace NationalInstruments.SourceModel.SilverlightSupport;

public static class UIPositionExtensions
{
	public static UIPosition CurrentPosition()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		UIElement rootVisual = UIHelpers.RootVisual;
		return new UIPosition(rootVisual, Mouse.GetPosition(rootVisual));
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO")]
	public static UIPosition CurrentPosition(FrameworkElement reference)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return new UIPosition((UIElement)(object)reference, Mouse.GetPosition((UIElement)(object)reference));
	}
}
