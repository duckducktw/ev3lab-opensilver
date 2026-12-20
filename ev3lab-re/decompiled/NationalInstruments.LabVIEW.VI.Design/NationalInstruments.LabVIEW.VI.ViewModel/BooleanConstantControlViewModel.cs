using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class BooleanConstantControlViewModel : ElementBoundsViewModel
{
	public virtual bool IsUnSet => false;

	public Literal Literal => (Literal)Element;

	public virtual bool Data
	{
		get
		{
			if (!(Literal.Data is bool))
			{
				return false;
			}
			return (bool)Literal.Data;
		}
		set
		{
			using IActiveTransaction activeTransaction = Literal.TransactionManager.BeginTransaction("Set Literal Value", TransactionPurpose.User);
			Literal.Data = value;
			activeTransaction.Commit();
		}
	}

	public BooleanConstantControlViewModel(Literal literal)
		: base(literal)
	{
	}

	internal void NotifyDataChanged()
	{
		NotifyPropertyChanged("Data");
		NotifyPropertyChanged("IsUnSet");
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "Data")
		{
			NotifyPropertyChanged("Data");
		}
	}
}
