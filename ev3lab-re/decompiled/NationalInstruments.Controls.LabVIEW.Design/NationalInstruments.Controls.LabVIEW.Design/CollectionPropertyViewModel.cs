using System.Collections.Generic;
using System.Collections.Specialized;
using System.Windows.Input;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design;

public abstract class CollectionPropertyViewModel : PropertyIdentifierDataModel
{
	private XamlElement _model;

	private XamlElementViewModelCollection _collection;

	private SimpleCommand _deleteCommand;

	public XamlElementViewModelCollection Collection
	{
		get
		{
			if (_collection == null)
			{
				ListModelElement source = (ListModelElement)_model.GetReferenceProperty(Identifier);
				CreateAndBindCollection(source);
			}
			return _collection;
		}
	}

	public XamlElementViewModel SelectedItem
	{
		get
		{
			return GetSelectedViewModel();
		}
		set
		{
			if (!object.ReferenceEquals(value, SelectedItem))
			{
				SetSelectedViewModel(value);
				OnSelectedItemChanged();
			}
		}
	}

	public int SelectedIndex
	{
		get
		{
			return Collection.IndexOf(SelectedItem);
		}
		set
		{
			SetSelectedIndex(value);
		}
	}

	public bool SelectedItemEditingEnabled => SelectedItem != null;

	public ICommand DeleteCommand
	{
		get
		{
			if (_deleteCommand == null)
			{
				_deleteCommand = new SimpleCommand((object c) => SelectedItem != null, (object c) =>
				{
					OnDeleteCommand();
				});
			}
			return _deleteCommand;
		}
	}

	public static IEnumerable<XamlElement> ToEnumerable(XamlElement element)
	{
		yield return element;
	}

	protected CollectionPropertyViewModel(XamlElement source, PropertyIdentifier property)
		: base(ToEnumerable(source), property)
	{
		_model = source;
	}

	protected override void UpdatePropertyValueIfNeededCore()
	{
		base.UpdatePropertyValueIfNeededCore();
		ListModelElement source = (ListModelElement)_model.GetReferenceProperty(Identifier);
		CreateAndBindCollection(source);
		RaisePropertyChanged("Collection");
	}

	private void CreateAndBindCollection(ListModelElement source)
	{
		if (_collection != null)
		{
			_collection.CollectionChanged -= OnCollectionItemsChanged;
		}
		_collection = CreateViewModelCollection(source);
		_collection.CollectionChanged += OnCollectionItemsChanged;
	}

	protected virtual void OnCollectionItemsChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnSelectedItemChanged();
	}

	protected virtual void OnSelectedItemChanged()
	{
		if (_deleteCommand != null)
		{
			_deleteCommand.InvalidateCanExecute();
		}
		RaisePropertyChanged("SelectedItem");
		RaisePropertyChanged("SelectedIndex");
		RaisePropertyChanged("SelectedItemEditingEnabled");
	}

	protected virtual void OnDeleteCommand()
	{
		Collection.Remove(SelectedItem);
	}

	protected abstract XamlElementViewModel GetSelectedViewModel();

	protected abstract void SetSelectedViewModel(XamlElementViewModel selectedItem);

	protected abstract void SetSelectedIndex(int selectedIndex);

	protected abstract XamlElementViewModelCollection CreateViewModelCollection(ListModelElement source);
}
