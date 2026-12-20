using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class MyLabelPresenter : GeneralValueFormatter
{
	public MyLabelPresenter()
	{
		FontSize = 8.0;
	}

	protected override UIElement VisualizeCore<TData>(TData value, ValuePresenterArgs args, UIElement existingVisual)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if ((object)typeof(TData) != typeof(double))
		{
			return base.VisualizeCore(value, args, existingVisual);
		}
		UIElement val = base.VisualizeCore(value, args, existingVisual);
		((FrameworkElement)(TextBlock)val).Width = 21.0;
		return val;
	}
}
