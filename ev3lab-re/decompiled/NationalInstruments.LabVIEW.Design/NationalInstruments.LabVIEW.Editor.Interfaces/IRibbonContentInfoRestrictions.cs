using System.Windows;

namespace NationalInstruments.LabVIEW.Editor.Interfaces;

public interface IRibbonContentInfoRestrictions
{
	AdornedTypeAcceptability CanAcceptAdornedType(FrameworkElement element);
}
