using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.PropertyEditing.Design;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal static class IsLoadedHelper
{
	public static bool IsLoaded(this FrameworkElement element)
	{
		return VisualTreeHelper.GetParent((DependencyObject)(object)element) != null;
	}
}
