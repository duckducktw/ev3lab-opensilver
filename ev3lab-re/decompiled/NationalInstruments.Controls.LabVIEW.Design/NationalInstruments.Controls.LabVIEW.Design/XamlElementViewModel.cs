using System.ComponentModel;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public abstract class XamlElementViewModel : INotifyPropertyChanged
{
	private XamlElement _model;

	public XamlElement Model => _model;

	public event PropertyChangedEventHandler PropertyChanged;

	protected XamlElementViewModel(XamlElement model)
	{
		_model = model;
		RegisterForModelChanges();
	}

	protected virtual void RegisterForModelChanges()
	{
	}

	protected void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
