using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class TextBoxConfigureRibbonContentViewModel : INotifyPropertyChanged
{
	private static readonly PropertyIdentifier _textIdentifier = new PropertyIdentifier("Text");

	private static readonly PropertyIdentifier _acceptsReturnIdentifier = new PropertyIdentifier("AcceptsReturn");

	private PropertyIdentifierDataModel _textModel;

	private PropertyIdentifierDataModel _acceptReturnModel;

	public object Text
	{
		get
		{
			return _textModel.Value;
		}
		set
		{
			_textModel.Value = value;
		}
	}

	public bool IsValueEditable { get; private set; }

	public bool AllowMultiLine
	{
		get
		{
			if (_acceptReturnModel.Value != null)
			{
				return (bool)_acceptReturnModel.Value;
			}
			return false;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public TextBoxConfigureRibbonContentViewModel(IEnumerable<FrameworkElement> strings)
	{
		IEnumerable<XamlElement> enumerable = strings.Select((FrameworkElement s) => (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)s));
		_textModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(enumerable, _textIdentifier);
		_textModel.PropertyChanged += OnTextModelPropertyChanged;
		_acceptReturnModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(enumerable, _acceptsReturnIdentifier);
		_acceptReturnModel.PropertyChanged += OnAcceptReturnPropertyChanged;
		IsValueEditable = !enumerable.Any((XamlElement x) => x.Parent is DataTemplateProxy);
	}

	private void OnAcceptReturnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		RaisePropertyChanged("AllowMultiLine");
	}

	private void OnTextModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		RaisePropertyChanged("Text");
	}

	private void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
