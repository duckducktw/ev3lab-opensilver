using System.Windows.Input;

namespace NationalInstruments.LabVIEW.VI.Designer;

public interface IPropertyCommand : ICommand
{
	void SetTarget(PropertyCommandTarget target);
}
