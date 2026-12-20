using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.Core.Platform;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

public partial class MultipleSaveDirtyDialog : BaseWindow
{
	public static readonly DependencyProperty UnsavedItemsProperty = DependencyProperty.Register("UnsavedItems", typeof(ObservableCollection<SaveDocumentItem>), typeof(MultipleSaveDirtyDialog), new PropertyMetadata((PropertyChangedCallback)null));

	private ICompositionHost _host;



	public bool Canceled { get; set; }

	public Project Project { get; set; }

	public string ProjectName
	{
		get
		{
			if (!string.IsNullOrEmpty(Project.StoragePath))
			{
				return Project.StoragePath;
			}
			return Project.UntitledProjectName;
		}
	}

	public Visibility ProjectNameVisibility
	{
		get
		{
			IApplicationFeatureSet exportedValueOrDefault = _host.GetExportedValueOrDefault<IApplicationFeatureSet>();
			if (exportedValueOrDefault != null && !exportedValueOrDefault.ShowProjectRibbonTab)
			{
				return (Visibility)1;
			}
			if (!Project.TransactionManager.IsDirty)
			{
				return (Visibility)1;
			}
			return (Visibility)0;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public ObservableCollection<SaveDocumentItem> UnsavedItems
	{
		get
		{
			return ((DependencyObject)this).GetValue(UnsavedItemsProperty) as ObservableCollection<SaveDocumentItem>;
		}
		set
		{
			((DependencyObject)this).SetValue(UnsavedItemsProperty, (object)value);
		}
	}

	public MultipleSaveDirtyDialog(Project project, IEnumerable<IReferencedFileProjectItem> items, ICompositionHost host)
	{
		_host = host;
		Canceled = true;
		Project = project;
		UnsavedItems = SaveDocumentItem.InitializeItems(items, _host.CompositionContainer.GetExportedValue<IDocumentManager>());
		InitializeComponent();
	}

	private void OnSaveAll(object sender, RoutedEventArgs e)
	{
		SaveAll();
	}

	internal void SaveAll()
	{
		_host.CompositionContainer.GetExportedValue<IDocumentManager>().SaveAll((bool success) =>
		{
			if (success)
			{
				Canceled = false;
				Close();
			}
		});
	}

	private void OnDiscardAll(object sender, RoutedEventArgs e)
	{
		Canceled = false;
		Close();
	}

	private void OnCancel(object sender, RoutedEventArgs e)
	{
		Canceled = true;
		Close();
	}

	[DebuggerNonUserCode]
	static MultipleSaveDirtyDialog()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
	}
}
