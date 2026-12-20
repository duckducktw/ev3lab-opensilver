using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Xml;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[ExportXamlElement("NationalInstruments.LabVIEW.FrontPanelRuntime.FrontPanelCanvas")]
public class FrontPanel : FrameworkElementModel, IElementQualifiedScope, IQualifiedScope, IQualifiedObject, IMergeTarget, IChildPositioner, IDesignerParent, IXamlScope
{
	private string _xaml;

	private bool _loaded;

	private List<XamlElement> _scopedElements = new List<XamlElement>();

	protected EmbeddedNestedQualifiedScope ScopeHelper { get; set; }

	protected override Type CompileTimeType => ReflectedType;

	internal ModelParserOptions Options { get; set; }

	public double ActualHeight { get; set; }

	public double ActualWidth { get; set; }

	public override bool FavorChildSelection => true;

	public VirtualInstrument VirtualInstrument => (VirtualInstrument)Parent;

	internal string OriginalXaml
	{
		get
		{
			return _xaml;
		}
		set
		{
			_xaml = value;
			_loaded = false;
		}
	}

	public bool Partial
	{
		get
		{
			return ScopeHelper.Partial;
		}
		set
		{
			ScopeHelper.Partial = value;
		}
	}

	public new IQualifiedScope ParentScope => ScopeHelper.ParentScope;

	public IEnumerable<IQualifiedScope> ChildScopes => ScopeHelper.ChildScopes;

	public IEnumerable<IQualifiedObject> QualifiedObjects => ScopeHelper.QualifiedObjects;

	public IEnumerable<IQualifiedDependency> QualifiedDependencies => ScopeHelper.QualifiedDependencies;

	public IEnumerable<IQualifiedDependency> AllQualifiedDependencies => ScopeHelper.AllQualifiedDependencies;

	public IEnumerable<IQualifiedObject> AllQualifiedObjects => ScopeHelper.AllQualifiedObjects;

	public IEnumerable<QualifiedRelationship> AllRelationships => ScopeHelper.AllRelationships;

	public ReparentingStyle ReparentingStyle => ReparentingStyle.Interactive;

	public IEnumerable<XamlElement> ScopedElements => _scopedElements;

	public override bool Selectable => false;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<DependencyChangedEventArgs> DependencyChanged
	{
		add
		{
			ScopeHelper.DependencyChanged += value;
		}
		remove
		{
			ScopeHelper.DependencyChanged -= value;
		}
	}

	public FrontPanel()
	{
		_xaml = string.Empty;
		_loaded = true;
		ScopeHelper = new EmbeddedNestedQualifiedScope(this);
		Name = new QualifiedName("FrontPanel");
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Can only adopt FrontPanelCanvas")]
	public void AdoptFrontPanelCanvas(FrontPanelCanvas canvas)
	{
		AddProxiedObject(canvas);
		((FrameworkElement)canvas).DataContext = this;
	}

	public string GetXaml(XamlGeneratorOption options, XamlPlatformOption platform)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		xmlWriterSettings.IndentChars = "    ";
		xmlWriterSettings.OmitXmlDeclaration = true;
		xmlWriterSettings.ConformanceLevel = ConformanceLevel.Fragment;
		XmlWriterSettings settings = xmlWriterSettings;
		using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, settings))
		{
			GenerateXaml(xmlWriter, options, platform);
			xmlWriter.Flush();
		}
		return stringBuilder.ToString();
	}

	[SuppressMessage("NationalInstruments", "NI004:DoNotInstantiateMefExportedTypes", MessageId = "NationalInstruments.SourceModel.Modeling.Proxy.XamlModelGenerator.#ctor", Justification = "TODO")]
	public virtual void GenerateXaml(XmlWriter writer, XamlGeneratorOption options, XamlPlatformOption platform)
	{
		if (!_loaded)
		{
			LoadFromXaml();
		}
		XamlModelGenerator exportedValue = Host.GetExportedValue<XamlModelGenerator>();
		exportedValue.Initialize(writer, options, PropertyContext.EmptyContext);
		XamlModelGenerator.Platform = platform;
		XamlGeneratingHints xamlGeneratingHints = ((options == XamlGeneratorOption.CompileTime) ? XamlGeneratingHints.CompileTime : XamlGeneratingHints.DesignTime);
		exportedValue.GenerateXamlElement(this, XamlGeneratingHints.WriteDescendantNamespaces | xamlGeneratingHints);
	}

	internal ModelParserResult LoadFromXaml()
	{
		XamlModelParser xamlModelParser = Host.CreateInstance<XamlModelParser>();
		using MemoryStream o = new MemoryStream(Encoding.UTF8.GetBytes(OriginalXaml));
		xamlModelParser.Initialize(o, Options);
		xamlModelParser.TopLevelProxy = this;
		ModelParserResult result = xamlModelParser.Parse();
		_loaded = true;
		return result;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitFrontPanel(this);
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.After)
			{
				base.AcceptVisitor(visitor);
			}
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public IEnumerable<IQualifiedObject> Resolve(QualifiedName sourceScope, QualifiedName targetName)
	{
		return ScopeHelper.Resolve(sourceScope, targetName);
	}

	public IEnumerable<IQualifiedDependency> GetDependencySources(IQualifiedObject target)
	{
		return ScopeHelper.GetDependencySources(target);
	}

	public IEnumerable<IQualifiedObject> GetDependencyTargets(IQualifiedDependency source)
	{
		return ScopeHelper.GetDependencyTargets(source);
	}

	public string GetUniqueName(string baseName, Func<string, string> transform, StringComparison comparison)
	{
		return ScopeHelper.GetUniqueName(baseName, transform, comparison);
	}

	public void AddQualifiedDependent(IQualifiedDependent source)
	{
		ScopeHelper.AddQualifiedDependent(source);
	}

	public void AddQualifiedObject(IQualifiedObject target)
	{
		ScopeHelper.AddQualifiedObject(target);
	}

	public void AttachParentScope(IElementQualifiedScope parentScope)
	{
		ScopeHelper.AttachParentScope(parentScope);
	}

	public void DetachParentScope()
	{
		ScopeHelper.DetachParentScope();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void ExtractChildScope(IElementQualifiedScope scope)
	{
		ScopeHelper.ExtractChildScope(scope);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void MergeChildScope(IElementQualifiedScope scope)
	{
		ScopeHelper.MergeChildScope(scope);
	}

	public void NotifyDependencyChanged(DependencyChangedEventArgs e)
	{
		ScopeHelper.NotifyDependencyChanged(e);
	}

	public void RemoveQualifiedDependent(IQualifiedDependent source)
	{
		ScopeHelper.RemoveQualifiedDependent(source);
	}

	public void RemoveQualifiedObject(IQualifiedObject target)
	{
		ScopeHelper.RemoveQualifiedObject(target);
	}

	public void UpdateQualifiedObjectName(IQualifiedObject target, QualifiedName oldName)
	{
		ScopeHelper.UpdateQualifiedObjectName(target, oldName);
	}

	public void UpdateQualifiedDependencyTargetName(IQualifiedDependency dependency, QualifiedName oldTargetName, bool resolveShouldManagePostTransactionDelegate)
	{
		ScopeHelper.UpdateQualifiedDependencyTargetName(dependency, oldTargetName, resolveShouldManagePostTransactionDelegate);
	}

	public MergeResult Merge(MergeScriptResolver resolver, IEnumerable<Element> toMerge)
	{
		Children.AddRange(toMerge);
		MergeResult mergeResult = new MergeResult();
		mergeResult.ElementsAdded = toMerge.ToList();
		return mergeResult;
	}

	public void SetChildTopPosition(Element child, double topPosition)
	{
		CanvasChildPositionImplementation.SetChildTopPosition(child, topPosition);
	}

	public void SetChildLeftPosition(Element child, double leftPosition)
	{
		CanvasChildPositionImplementation.SetChildLeftPosition(child, leftPosition);
	}

	public Point GetChildPosition(Element child)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return CanvasChildPositionImplementation.GetChildPosition(child);
	}

	public void SetChildHeight(Element child, double height)
	{
		CanvasChildPositionImplementation.SetChildHeight(child, height);
	}

	public void SetChildWidth(Element child, double width)
	{
		CanvasChildPositionImplementation.SetChildWidth(child, width);
	}

	public void AddChildren(IEnumerable<ReparentingInformation> infos)
	{
		DesignerSurfaceProperties.ParentInfosToElement(infos, this);
	}

	public bool CanAddChildren(IEnumerable<ReparentingInformation> infos)
	{
		return true;
	}

	public bool CanRemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		return true;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void FinishPlacement(IEnumerable<ReparentingInformation> info)
	{
	}

	public void RemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
	}

	public void UpdatePositions(IEnumerable<ReparentingInformation> infos)
	{
		DesignerSurfaceProperties.MoveElementsOnPanel(infos);
	}

	public XamlElement FindName(string name)
	{
		return _scopedElements.FirstOrDefault((XamlElement xamlElement) => xamlElement.XamlName == name);
	}

	public void RegisterName(XamlElement element, string name)
	{
		if (FindName(name) == null)
		{
			_scopedElements.Add(element);
			TransactionRecruiter.EnlistListItem(this, _scopedElements, ListChangeTypes.Add, null, element, _scopedElements.Count - 1, TransactionHints.None);
			return;
		}
		throw new ArgumentException("An element with the specified name already exists.");
	}

	public void UnregisterName(string name)
	{
		XamlElement xamlElement = FindName(name);
		if (xamlElement != null)
		{
			int index = _scopedElements.IndexOf(xamlElement);
			_scopedElements.Remove(xamlElement);
			TransactionRecruiter.EnlistListItem(this, _scopedElements, ListChangeTypes.Remove, xamlElement, null, index, TransactionHints.None);
		}
	}

	public void UpdateName(string oldName, string newName)
	{
	}
}
