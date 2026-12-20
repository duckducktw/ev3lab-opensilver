using System.Windows;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class IconEditor : ElementViewModel
{
	public FrontPanelModelElement Icon => (FrontPanelModelElement)Element;

	public VirtualInstrument VI => VirtualInstrument.GetVirtualInstrument(Element);

	public double Width
	{
		get
		{
			return Icon.Width;
		}
		set
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Update icon width", TransactionPurpose.User);
			Icon.Width = value;
			activeTransaction.Commit();
		}
	}

	public double Height
	{
		get
		{
			return Icon.Height;
		}
		set
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Update icon height", TransactionPurpose.User);
			Icon.Height = value;
			activeTransaction.Commit();
		}
	}

	public IconEditor(FrontPanelModelElement model)
		: base(model)
	{
	}

	public new void AddCommandBindings(UIElement element)
	{
		element.GetCommandBindings().Add(new CommandBinding(VIIconEditorControl.IncreaseIconWidthCommand, IncreaseIconWidth));
		element.GetCommandBindings().Add(new CommandBinding(VIIconEditorControl.IncreaseIconHeightCommand, IncreaseIconHeight));
		element.GetCommandBindings().Add(new CommandBinding(VIIconEditorControl.DecreaseIconWidthCommand, DecreaseIconWidth));
		element.GetCommandBindings().Add(new CommandBinding(VIIconEditorControl.DecreaseIconHeightCommand, DecreaseIconHeight));
	}

	private void IncreaseIconWidth(object sender, ExecutedRoutedEventArgs e)
	{
		Width += 14.0;
	}

	private void IncreaseIconHeight(object sender, ExecutedRoutedEventArgs e)
	{
		Height += 14.0;
	}

	private void DecreaseIconWidth(object sender, ExecutedRoutedEventArgs e)
	{
		Width -= 14.0;
	}

	private void DecreaseIconHeight(object sender, ExecutedRoutedEventArgs e)
	{
		Height -= 14.0;
	}
}
