using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using NationalInstruments.Composition;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public partial class ComboBoxAdorner : UserControl
{
	private FrameworkElement _adornedElement;

	private XamlElement _dropDownModelElement;

	private ComboBoxModelElement _modelElement;




	public ICompositionHost Host { get; private set; }

	public FrameworkElement AdornedElement
	{
		get
		{
			return _adornedElement;
		}
		set
		{
			_adornedElement = value;
		}
	}

	public ComboBoxAdorner()
	{
		InitializeComponent();
	}

	public ComboBoxAdorner(FrameworkElement el)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		ListBox val = null;
		_modelElement = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)el) as ComboBoxModelElement;
		Host = _modelElement.Host;
		_adornedElement = el;
		InitializeComponent();
		using (IActiveTransaction activeTransaction = _modelElement.TransactionManager.BeginTransaction("noop", TransactionPurpose.User))
		{
			XamlElementFactory exportedValue = Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
			_dropDownModelElement = exportedValue.FromType(typeof(ListBox), new object[0]);
			((ListBoxModelElement)_dropDownModelElement).ForComboBoxAdorner = true;
			XamlElement xamlElement = exportedValue.FromType(typeof(Canvas), new object[0]);
			xamlElement.SetValueProperty(PropertyIdentifier.Width, 200);
			xamlElement.SetValueProperty(PropertyIdentifier.Height, 35);
			xamlElement.SetValueProperty(PropertyIdentifier.Background, (object)new SolidColorBrush(Color.FromArgb((byte)47, (byte)16, (byte)16, (byte)16)));
			_dropDownModelElement.Children.Add(xamlElement);
			activeTransaction.Commit();
		}
		val = (ListBox)_dropDownModelElement.ProxiedObject;
		DesignerNodeProperties.SetSelectionTarget((DependencyObject)(object)val, _adornedElement);
	}

	private void SetupDropdownList()
	{
		if (_dropDownModelElement == null)
		{
			return;
		}
		using IActiveTransaction activeTransaction = _modelElement.TransactionManager.BeginTransaction("noop", TransactionPurpose.User);
		if (_dropDownModelElement.Parent == null)
		{
			_modelElement.Parent.Children.Add(_dropDownModelElement);
			_dropDownModelElement.SetValueProperty(PropertyIdentifier.CanvasLeft, Canvas.GetLeft((UIElement)(object)_adornedElement));
			_dropDownModelElement.SetValueProperty(PropertyIdentifier.CanvasTop, Canvas.GetTop((UIElement)(object)_adornedElement) + _adornedElement.Height);
			_dropDownModelElement.SetValueProperty(PropertyIdentifier.Width, _adornedElement.Width);
			_dropDownModelElement.SetValueProperty(PropertyIdentifier.Height, 132);
			int count = _modelElement.Children.Count;
			for (int i = 0; i < count; i++)
			{
			}
		}
		activeTransaction.Commit();
	}

	private void TearDownDropdownList()
	{
		if (_dropDownModelElement.Parent == null)
		{
			return;
		}
		using IActiveTransaction activeTransaction = _modelElement.TransactionManager.BeginTransaction("noop", TransactionPurpose.User);
		int count = _dropDownModelElement.Children.Count;
		for (int i = 0; i < count - 1; i++)
		{
			_modelElement.Children.Add(_dropDownModelElement.Children[0].Children[0]);
			_dropDownModelElement.Children.Remove(_dropDownModelElement.Children[0]);
		}
		_dropDownModelElement.Parent.Children.Remove(_dropDownModelElement);
		activeTransaction.Commit();
	}

	private void PanelControlStackPanel_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
	}

	private void MoveUp(object sender, RoutedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int selectedIndex = ((Selector)(ComboBox)_adornedElement).SelectedIndex;
		if (_modelElement.MoveUp(selectedIndex))
		{
			((Selector)(ComboBox)_adornedElement).SelectedIndex = selectedIndex - 1;
		}
	}

	private void MoveDown(object sender, RoutedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int selectedIndex = ((Selector)(ComboBox)_adornedElement).SelectedIndex;
		if (_modelElement.MoveDown(selectedIndex))
		{
			((Selector)(ComboBox)_adornedElement).SelectedIndex = selectedIndex + 1;
		}
	}

	private void Add(object sender, RoutedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int selectedIndex = ((Selector)(ComboBox)_adornedElement).SelectedIndex;
		if (_modelElement.AddAfter(selectedIndex))
		{
			((Selector)(ComboBox)_adornedElement).SelectedIndex = selectedIndex + 1;
		}
	}

	private void Remove(object sender, RoutedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int selectedIndex = ((Selector)(ComboBox)_adornedElement).SelectedIndex;
		if (_modelElement.Remove(selectedIndex))
		{
			((Selector)(ComboBox)_adornedElement).SelectedIndex = selectedIndex - 1;
		}
	}

	private void Prev(object sender, RoutedEventArgs args)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		ComboBox val = (ComboBox)_adornedElement;
		int selectedIndex = ((Selector)val).SelectedIndex;
		_ = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)val).Items).Count;
		if (selectedIndex > 0)
		{
			((Selector)val).SelectedIndex = selectedIndex - 1;
		}
	}

	private void Next(object sender, RoutedEventArgs args)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		ComboBox val = (ComboBox)_adornedElement;
		int selectedIndex = ((Selector)val).SelectedIndex;
		int count = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)val).Items).Count;
		if (selectedIndex <= count - 2)
		{
			((Selector)val).SelectedIndex = selectedIndex + 1;
		}
	}

}
