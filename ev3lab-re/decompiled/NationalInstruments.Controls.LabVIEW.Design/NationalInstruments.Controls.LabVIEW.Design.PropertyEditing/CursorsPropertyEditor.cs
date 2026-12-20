using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public partial class CursorsPropertyEditor : UserControl
{
	public static readonly DependencyProperty CursorsProperty = DependencyProperty.Register("Cursors", typeof(CursorCollection), typeof(CursorsPropertyEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		CursorsPropertyEditor cursorsPropertyEditor = (CursorsPropertyEditor)(object)sender;
		cursorsPropertyEditor.OnCursorsChanged();
	})));





	internal GraphModelElement GraphModel { get; private set; }

	internal CursorsPropertyEditorInteractor Interactor { get; private set; }

	public CursorCollection Cursors
	{
		get
		{
			return (CursorCollection)((DependencyObject)this).GetValue(CursorsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CursorsProperty, (object)value);
		}
	}

	public CursorsPropertyEditor()
	{
		InitializeComponent();
		Interactor = new CursorsPropertyEditorInteractor(this);
	}

	private void OnCursorsChanged()
	{
		_propertyListing.ItemsSource = Cursors;
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IList<FrameworkElement> list = (from item in exportedValue.ActiveSelection
			where item.Model is GraphModelElement
			select item.View).ToList();
		if (list.Count == 1 && Cursors != null)
		{
			((UIElement)_propertyListing).Visibility = (Visibility)0;
			((UIElement)_addButton).Visibility = (Visibility)0;
			((UIElement)_mixedMessage).Visibility = (Visibility)1;
			GraphModel = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)list[0]) as GraphModelElement;
		}
		else
		{
			((UIElement)_propertyListing).Visibility = (Visibility)1;
			((UIElement)_addButton).Visibility = (Visibility)1;
			((UIElement)_mixedMessage).Visibility = (Visibility)0;
		}
	}

	private void OnAddClick(object sender, RoutedEventArgs e)
	{
		Interactor.AddCursor();
	}

	private void OnDeleteClick(object sender, RoutedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Interactor.DeleteCursor(((FrameworkElement)sender).DataContext as Cursor);
	}

	private Cursor GetCursorFromPropertyListingClick(object sender)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)sender;
		return ((CursorWrapper)val.DataContext).Cursor;
	}

	private void OnEditClick(object sender, RoutedEventArgs e)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		ListModelElement source = (ListModelElement)GraphModel.GetReferenceProperty(new PropertyIdentifier("Children"), createIfNotExists: true);
		XamlElement[] array = source.Where((XamlElement model) => (object)model.ReflectedType == typeof(Cursor)).ToArray();
		Cursor item = (Cursor)((FrameworkElement)sender).DataContext;
		int num = Cursors.IndexOf(item);
		Interactor.LaunchDialog(array[num]);
	}

	[DebuggerNonUserCode]
	static CursorsPropertyEditor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
