using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PlatformFramework.Diagnostics;

public class ProjectViewModel : IWeakEventListener
{
	private SortedProjectItemsCollection _sortedProjectItems;

	private ProjectItemViewModel _projectModel;

	private ICompositionHost _host;

	private bool _colorsEnabled;

	public static readonly SolidColorBrush BothColor = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)231, (byte)141, (byte)206));

	public static readonly SolidColorBrush CallerColor = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)153, (byte)175, (byte)150));

	public static readonly SolidColorBrush CalleeColor = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)180, (byte)201, (byte)231));

	public static readonly SolidColorBrush NotLoadedColor = new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)200, (byte)128, (byte)125));

	public static readonly SolidColorBrush NoColor = new SolidColorBrush(Colors.Transparent);

	public SortedProjectItemsCollection SortedProjectItems => _sortedProjectItems;

	public ProjectItemViewModel ProjectModel
	{
		get
		{
			return _projectModel;
		}
		set
		{
			_projectModel = value;
		}
	}

	public bool ColorsEnabled
	{
		get
		{
			return _colorsEnabled;
		}
		set
		{
			_colorsEnabled = value;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "h", Justification = "TODO")]
	public ProjectViewModel(ICompositionHost h)
	{
		_host = h;
		_sortedProjectItems = new SortedProjectItemsCollection();
		SortedProjectItems.ProjectManager = _host.CompositionContainer.GetExportedValue<IDocumentManager>();
		if (SortedProjectItems.ProjectManager != null)
		{
			ProjectModel = new ProjectItemViewModel(SortedProjectItems.ProjectManager.ActiveProject);
			SortedProjectItems.ProjectManager.PropertyChanged += OnActiveProjectChanged;
		}
		ColorsEnabled = false;
	}

	private void OnActiveProjectChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ActiveProject")
		{
			SortedProjectItems.ProjectManager = _host.CompositionContainer.GetExportedValue<IDocumentManager>();
			ProjectModel.ItemData = SortedProjectItems.ProjectManager.ActiveProject;
			UpdateProjectItemColors(null);
		}
	}

	public void UpdateProjectItemColors(ProjectItemViewModel selectedItem)
	{
		if (!ColorsEnabled)
		{
			return;
		}
		if (selectedItem != null)
		{
			if (selectedItem.ItemData is SourceFileReference sourceFileReference)
			{
				if (sourceFileReference.ReferencedFileLoaded)
				{
					SetProjectItemColorsHierarchy(sourceFileReference.ReferencedFile);
					return;
				}
				PropertyChangedEventManager.AddListener(sourceFileReference, this, string.Empty);
				sourceFileReference.BeginGetSourceFile(_host.Dispatcher, null);
			}
		}
		else
		{
			SetProjectItemColorsLoadStatus();
		}
	}

	public void ClearProjectItemColors()
	{
		foreach (ProjectItemViewModel sortedProjectItem in SortedProjectItems)
		{
			sortedProjectItem.Color = NoColor;
		}
	}

	private void SetProjectItemColorsHierarchy(SourceFile file)
	{
		if (file == null)
		{
			return;
		}
		HashSet<SourceFile> callers = file.MainDefinition.GetCallers();
		HashSet<QualifiedName> calleeNames = file.MainDefinition.GetCalleeNames();
		foreach (ProjectItemViewModel sortedProjectItem in SortedProjectItems)
		{
			if (sortedProjectItem.ItemData is SourceFileReference { ReferencedFileLoaded: var referencedFileLoaded } sourceFileReference)
			{
				bool flag = referencedFileLoaded && callers.Contains(sourceFileReference.ReferencedFile);
				bool flag2 = calleeNames.Contains(sourceFileReference.Name);
				if (flag && flag2)
				{
					sortedProjectItem.Color = BothColor;
				}
				else if (flag)
				{
					sortedProjectItem.Color = CallerColor;
				}
				else if (flag2)
				{
					sortedProjectItem.Color = CalleeColor;
				}
				else if (!referencedFileLoaded)
				{
					sortedProjectItem.Color = NotLoadedColor;
				}
				else
				{
					sortedProjectItem.Color = NoColor;
				}
			}
		}
	}

	private void SetProjectItemColorsLoadStatus()
	{
		foreach (ProjectItemViewModel sortedProjectItem in SortedProjectItems)
		{
			SourceFileReference sourceFileReference = sortedProjectItem.ItemData as SourceFileReference;
			if (!sourceFileReference.ReferencedFileLoaded)
			{
				sortedProjectItem.Color = NotLoadedColor;
			}
			else
			{
				sortedProjectItem.Color = NoColor;
			}
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			OnModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
			return true;
		}
		return false;
	}

	private void OnModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		SourceFileReference sourceFileReference = sender as SourceFileReference;
		if (sourceFileReference.ReferencedFileLoaded)
		{
			SetProjectItemColorsHierarchy(sourceFileReference.ReferencedFile);
			PropertyChangedEventManager.RemoveListener(sourceFileReference, this, string.Empty);
		}
	}

	static ProjectViewModel()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
	}
}
