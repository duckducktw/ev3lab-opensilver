using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Xml;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.PlatformFramework.Diagnostics;

public class ProjectItemViewModel : INotifyPropertyChanged, IWeakEventListener
{
	private IQualifiedObject _itemData;

	private SolidColorBrush _color;

	private ObservableCollection<ProjectItemViewModel> _children;

	public IQualifiedObject ItemData
	{
		get
		{
			return _itemData;
		}
		set
		{
			Uninitialize();
			_itemData = value;
			Initialize();
		}
	}

	public SolidColorBrush Color
	{
		get
		{
			return _color;
		}
		set
		{
			_color = value;
			NotifyChanged("Color");
		}
	}

	public ObservableCollection<ProjectItemViewModel> Children => _children;

	public QualifiedName Name => ItemData.Name;

	public string FullProjectPath
	{
		get
		{
			SourceFileReference sourceFileReference = ItemData as SourceFileReference;
			Project project = ItemData as Project;
			if (sourceFileReference != null)
			{
				return sourceFileReference.StoragePath;
			}
			return project?.StoragePath;
		}
	}

	public string DirtyName
	{
		get
		{
			string text = string.Empty;
			IMethodInfo methodInfo = ItemData as IMethodInfo;
			IConstructorInfo constructorInfo = ItemData as IConstructorInfo;
			IDataType dataType = ItemData as IDataType;
			Envoy envoy = ItemData as Envoy;
			Project project = ItemData as Project;
			if (methodInfo != null)
			{
				text = methodInfo.MemberName;
			}
			else if (constructorInfo != null)
			{
				text = constructorInfo.MemberName;
			}
			else if (dataType != null)
			{
				text = dataType.MemberName;
			}
			else if (envoy != null)
			{
				text = envoy.Name.ToString();
				if (envoy is SourceFileReference { ReferencedFileLoaded: not false } sourceFileReference && sourceFileReference.ReferencedFile.TransactionManager.IsDirty)
				{
					text += " *";
				}
			}
			else if (project != null)
			{
				text = project.StoragePath;
				if (string.IsNullOrEmpty(project.StoragePath))
				{
					text = Project.UntitledProjectName;
				}
				else
				{
					int num = text.LastIndexOf('\\');
					if (num != -1)
					{
						text = text.Substring(num + 1);
					}
				}
				if (project.TransactionManager.IsDirty)
				{
					text += " *";
				}
			}
			return text;
		}
	}

	public ImageSource Icon
	{
		get
		{
			ImageSource result = null;
			IMethodInfo methodInfo = ItemData as IMethodInfo;
			IConstructorInfo constructorInfo = ItemData as IConstructorInfo;
			IDataType dataType = ItemData as IDataType;
			Envoy envoy = ItemData as Envoy;
			Project project = ItemData as Project;
			if (methodInfo != null)
			{
				result = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(GetType(), "Images/MethodProjectItem_16x16.png");
			}
			else if (constructorInfo != null)
			{
				result = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(GetType(), "Images/MethodProjectItem_16x16.png");
			}
			else if (dataType != null)
			{
				result = (ImageSource)(object)((!IsFrameworkElementType(dataType)) ? ResourceHelpers.LoadBitmapImage(GetType(), "Images/TypeProjectItem_16x16.png") : ResourceHelpers.LoadBitmapImage(GetType(), "Images/FrameworkElementProjectItem_16x16.png"));
			}
			else if (envoy != null)
			{
				AssemblyReference assemblyReference = envoy as AssemblyReference;
				TargetEnvoy targetEnvoy = envoy as TargetEnvoy;
				if (assemblyReference != null)
				{
					result = assemblyReference.Icon;
				}
				else
				{
					result = (ImageSource)(object)((targetEnvoy == null) ? ResourceHelpers.LoadBitmapImage(GetType(), "Images/Document32.png") : ResourceHelpers.LoadBitmapImage(GetType(), "Images/Document32.png"));
				}
			}
			if (project != null)
			{
				result = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(GetType(), "Images/Project_16x16.png");
			}
			return result;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public ProjectItemViewModel(IQualifiedObject p)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		Color = new SolidColorBrush(Colors.Transparent);
		_children = new ObservableCollection<ProjectItemViewModel>();
		ItemData = p;
	}

	public override bool Equals(object obj)
	{
		if (obj is ProjectItemViewModel projectItemViewModel)
		{
			return ItemData.Equals(projectItemViewModel.ItemData);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	private void HandleChildrenCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			foreach (object newItem in e.NewItems)
			{
				if (newItem is IQualifiedObject p)
				{
					int newStartingIndex = e.NewStartingIndex;
					if (newStartingIndex >= 0 && newStartingIndex <= _children.Count)
					{
						_children.Insert(newStartingIndex, new ProjectItemViewModel(p));
					}
					else
					{
						_children.Add(new ProjectItemViewModel(p));
					}
				}
			}
			break;
		}
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (object o in e.OldItems)
			{
				if (o is IQualifiedObject)
				{
					ProjectItemViewModel projectItemViewModel = _children.Find((ProjectItemViewModel x) => x.ItemData.Equals(o));
					projectItemViewModel.Uninitialize();
					_children.Remove(projectItemViewModel);
				}
			}
			break;
		}
		}
	}

	private void InitializeDataTypeChildren(BuiltinDataType dataType)
	{
		IConstructorInfo[] constructors = dataType.GetConstructors();
		IConstructorInfo[] array = constructors;
		foreach (IConstructorInfo constructorInfo in array)
		{
			if (constructorInfo.IsPublic)
			{
				_children.Add(new ProjectItemViewModel((BuiltinConstructorInfo)constructorInfo));
			}
		}
		IMethodInfo[] methods = dataType.GetMethods();
		IMethodInfo[] array2 = methods;
		foreach (IMethodInfo methodInfo in array2)
		{
			if (methodInfo.IsPublic)
			{
				_children.Add(new ProjectItemViewModel((BuiltinMethodInfo)methodInfo));
			}
		}
	}

	private void InitializeAssemblyReferenceChildren(AssemblyReference assemblyReference)
	{
		Type[] types = assemblyReference.Assembly.GetTypes();
		foreach (Type type in types)
		{
			BuiltinDataType builtinDataType = (BuiltinDataType)BuiltinDataType.FromType(type);
			if (builtinDataType.IsPublic)
			{
				_children.Add(new ProjectItemViewModel(builtinDataType));
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void InitializeAssemblyReferenceChildren(SourceFileReference assemblyReference)
	{
		if (!(assemblyReference.Definition is AssemblyLoaderDefinition assemblyLoaderDefinition))
		{
			return;
		}
		Type[] types = assemblyLoaderDefinition.Assembly.GetTypes();
		foreach (Type type in types)
		{
			BuiltinDataType builtinDataType = (BuiltinDataType)BuiltinDataType.FromType(type);
			if (builtinDataType.IsPublic)
			{
				_children.Add(new ProjectItemViewModel(builtinDataType));
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void InitializeChildCollection(IParentChildCollection<Element> newChildren)
	{
		ClearChildCollection();
		foreach (Element newChild in newChildren)
		{
			if (newChild is Envoy)
			{
				_children.Add(new ProjectItemViewModel((Envoy)newChild));
			}
		}
	}

	private void ClearChildCollection()
	{
		_children.ForEach((ProjectItemViewModel x) =>
		{
			x.Uninitialize();
		});
		_children.Clear();
	}

	private void Initialize()
	{
		Project project = ItemData as Project;
		Envoy envoy = ItemData as Envoy;
		AssemblyReference assemblyReference = ItemData as AssemblyReference;
		if (ItemData is BuiltinDataType dataType)
		{
			InitializeDataTypeChildren(dataType);
		}
		else if (assemblyReference != null)
		{
			InitializeAssemblyReferenceChildren(assemblyReference);
		}
		else if (envoy != null)
		{
			PropertyChangedEventManager.AddListener(envoy, this, string.Empty);
			if (envoy is SourceFileReference { ReferencedFileLoaded: not false } sourceFileReference)
			{
				PropertyChangedEventManager.AddListener((INotifyPropertyChanged)sourceFileReference.ReferencedFile.TransactionManager, this, string.Empty);
			}
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(envoy.Children, this);
			InitializeChildCollection(envoy.Children);
		}
		else if (project != null)
		{
			PropertyChangedEventManager.AddListener(project, this, string.Empty);
			PropertyChangedEventManager.AddListener((INotifyPropertyChanged)project.TransactionManager, this, string.Empty);
		}
		NotifyChanged("Name");
		NotifyChanged("DirtyName");
		NotifyChanged("Icon");
		NotifyChanged("FullProjectPath");
	}

	private void Uninitialize()
	{
		Envoy envoy = ItemData as Envoy;
		Project project = ItemData as Project;
		_ = ItemData;
		if (envoy != null)
		{
			PropertyChangedEventManager.RemoveListener(envoy, this, string.Empty);
			if (envoy is SourceFileReference { ReferencedFileLoaded: not false } sourceFileReference)
			{
				PropertyChangedEventManager.RemoveListener((INotifyPropertyChanged)sourceFileReference.ReferencedFile.TransactionManager, this, string.Empty);
			}
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(envoy.Children, this);
			ClearChildCollection();
		}
		else if (project != null)
		{
			PropertyChangedEventManager.RemoveListener(project, this, string.Empty);
			PropertyChangedEventManager.RemoveListener((INotifyPropertyChanged)project.TransactionManager, this, string.Empty);
		}
	}

	private void OnTransactionManagerPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsDirty")
		{
			NotifyChanged("DirtyName");
		}
	}

	private void OnProjectItemPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "StoragePath")
		{
			NotifyChanged("Name");
			NotifyChanged("DirtyName");
			NotifyChanged("FullProjectPath");
		}
		else if (e.PropertyName == "Name")
		{
			NotifyChanged("Name");
			NotifyChanged("DirtyName");
			NotifyChanged("FullProjectPath");
		}
		else if (e.PropertyName == "ReferencedFile")
		{
			if (ItemData is SourceFileReference { ReferencedFileLoaded: not false } sourceFileReference)
			{
				PropertyChangedEventManager.AddListener((INotifyPropertyChanged)sourceFileReference.ReferencedFile.TransactionManager, this, string.Empty);
			}
			NotifyChanged("Name");
			NotifyChanged("DirtyName");
			NotifyChanged("FullProjectPath");
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool IsFrameworkElementType(IDataType type)
	{
		Type typeFromHandle = typeof(FrameworkElement);
		Type type2 = BuiltinDataType.ToType(type);
		while ((object)type2 != null)
		{
			if ((object)type2 == typeFromHandle)
			{
				return true;
			}
			type2 = type2.BaseType;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Fragement", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Draggable", Justification = "TODO")]
	public string GetDraggableSourceFragement()
	{
		BuiltinMethodInfo builtinMethodInfo = ItemData as BuiltinMethodInfo;
		MergeScriptBuilder mergeScriptBuilder = new MergeScriptBuilder();
		mergeScriptBuilder.BeginMergeGroup(".");
		MergeItemInfo mergeItemInfo = null;
		if (builtinMethodInfo != null)
		{
			string text = builtinMethodInfo.CompiledMethod.DeclaringType.FullName + ":" + builtinMethodInfo.Name.ToString();
			text = text.Replace('.', ':');
			text = text.Replace(" ", "\\ ");
			mergeItemInfo = new MergeItemInfo("<MethodCall Target=\"" + text + "\" xmlns=\"http://www.ni.com/VirtualInstrument.xsd\"/>");
			mergeScriptBuilder.AddItem(mergeItemInfo);
		}
		if (ItemData is BuiltinConstructorInfo builtinConstructorInfo)
		{
			string text2 = builtinConstructorInfo.CompiledMethod.DeclaringType.FullName + ":" + builtinConstructorInfo.Name.ToString();
			text2 = text2.Replace('.', ':');
			text2 = text2.Replace(" ", "\\ ");
			mergeItemInfo = new MergeItemInfo("<MethodCall Target=\"" + text2 + "\" xmlns=\"http://www.ni.com/VirtualInstrument.xsd\"/>");
			mergeScriptBuilder.AddItem(mergeItemInfo);
		}
		if (ItemData is IDataType dataType && IsFrameworkElementType(dataType))
		{
			Type type = BuiltinDataType.ToType(dataType);
			string name = type.Name;
			string text3 = type.Namespace;
			string text4 = type.Assembly.FullName.Split(new char[1] { ',' })[0];
			MergeItemInfo mergeItemInfo2 = new MergeItemInfo("<local:" + name + " xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\" xmlns:local=\"clr-namespace:" + text3 + ";assembly=" + text4 + "\" xmlns:designer=\"clr-namespace:NationalInstruments.SourceModel.Designer;assembly=NationalInstruments.SourceModel\" designer:DesignerNodeProperties.BaseName=\"Control\" Width=\"100\" Height=\"100\" />");
			mergeItemInfo2.Path = "*";
			mergeItemInfo = mergeItemInfo2;
			mergeScriptBuilder.AddItem(mergeItemInfo);
		}
		if (ItemData is SourceFileReference sourceFileReference)
		{
			string text5 = sourceFileReference.Name.ToEncodedString();
			switch (sourceFileReference.DocumentTypeIdentifier)
			{
			case "NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument":
				mergeItemInfo = new MergeItemInfo("<MethodCall Target=\"" + text5 + "\" xmlns=\"http://www.ni.com/VirtualInstrument.xsd\"/>");
				mergeScriptBuilder.AddItem(mergeItemInfo);
				break;
			}
		}
		mergeScriptBuilder.EndMergeGroup();
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlWriter writer = XmlWriter.Create(stringBuilder))
		{
			mergeScriptBuilder.WriteToStream(writer);
		}
		return stringBuilder.ToString();
	}

	private void NotifyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			ITransactionManager transactionManager = sender as ITransactionManager;
			SourceFileReference sourceFileReference = sender as SourceFileReference;
			Project project = sender as Project;
			if (transactionManager != null)
			{
				OnTransactionManagerPropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
			else if (sourceFileReference != null || project != null)
			{
				OnProjectItemPropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
			return true;
		}
		if ((object)managerType == typeof(CollectionChangedEventManager))
		{
			HandleChildrenCollectionChanged(sender, (NotifyCollectionChangedEventArgs)e);
			return true;
		}
		return false;
	}
}
