using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class FrontPanelBindingHelper : ElementViewModel
{
	public FrontPanel FrontPanel => Element as FrontPanel;

	public double Width
	{
		get
		{
			return ConvertToDefault((double?)GetProperty((XamlElement f) => f.GetValueProperty(PropertyIdentifier.Width)));
		}
		set
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Set width", TransactionPurpose.User);
			FrontPanel.SetValueProperty(PropertyIdentifier.Width, value);
			activeTransaction.Commit();
		}
	}

	public double Height
	{
		get
		{
			return ConvertToDefault((double?)GetProperty((XamlElement f) => f.GetValueProperty(PropertyIdentifier.Height)));
		}
		set
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Set height", TransactionPurpose.User);
			FrontPanel.SetValueProperty(PropertyIdentifier.Height, value);
			activeTransaction.Commit();
		}
	}

	public FrontPanelBindingHelper(FrontPanel model)
		: base(model)
	{
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "Width" || propertyName == "Height")
		{
			NotifyPropertyChanged(propertyName);
		}
	}
}
