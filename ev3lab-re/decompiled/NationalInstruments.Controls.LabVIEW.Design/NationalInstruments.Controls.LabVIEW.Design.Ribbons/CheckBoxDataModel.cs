using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class CheckBoxDataModel : INotifyPropertyChanged, IWeakEventListener
{
	private static readonly PropertyIdentifier _contentIdentifier = new PropertyIdentifier("Content");

	private readonly PropertyIdentifierDataModel _contentDataModel;

	public string CheckBoxContent
	{
		get
		{
			if (_contentDataModel != null)
			{
				if (_contentDataModel.Value is string result)
				{
					return result;
				}
				return "{object}";
			}
			return null;
		}
		set
		{
			_contentDataModel.Value = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public CheckBoxDataModel(IEnumerable<XamlElement> elements)
	{
		_contentDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements, _contentIdentifier, OnSourcePropertyChanged);
		Action<XamlElement> action = (XamlElement element) =>
		{
			PropertyChangedEventManager.AddListener(element, this, "Bindings");
		};
		elements.ForEach(action);
	}

	private void OnSourcePropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		RaisePropertyChanged("CheckBoxContent");
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			_ = (PropertyChangedEventArgs)e;
			RaisePropertyChanged("CheckBoxContent");
			return true;
		}
		return false;
	}

	private void RaisePropertyChanged(string property)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
	}
}
