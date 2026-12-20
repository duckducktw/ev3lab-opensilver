using System.Windows;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

internal class PlotOptionsInteractor
{
	private PlotOptions _editor;

	public PlotOptionsInteractor(PlotOptions editor)
	{
		_editor = editor;
	}

	public void SetProperty(XamlElement rendererProxy, PropertyIdentifier identifier, object value, bool initializing)
	{
		if (_editor.PlotModel != null && !initializing)
		{
			rendererProxy.SetValueProperty(identifier, value);
		}
	}

	public void ChangeAxis(DoubleAxis axis)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		if (axis == null)
		{
			return;
		}
		Graph graph = _editor.GraphModel.ProxiedObject as Graph;
		foreach (string key in ((FrameworkElement)graph).Resources.Keys)
		{
			if (object.ReferenceEquals(((FrameworkElement)graph).Resources[(object)key], axis))
			{
				string name = (((int)axis.Orientation == 1) ? "HorizontalScale" : "VerticalScale");
				_editor.PlotModel.SetPropertyAsStaticResource(new PropertyIdentifier(name), key, useTransactions: true);
			}
		}
	}
}
