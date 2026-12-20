using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class Icon : Content, IMergeTarget
{
	public static readonly double DefaultWidth = 56.0;

	public static readonly double DefaultHeight = 56.0;

	private FrontPanelModelElement _iconCanvas;

	private string _xaml = string.Empty;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private string _designTimeXaml = string.Empty;

	private bool _isDefault = true;

	public FrontPanelModelElement IconCanvasProxy
	{
		get
		{
			return _iconCanvas;
		}
		private set
		{
			if (_iconCanvas != value)
			{
				if (_iconCanvas != null)
				{
					Children.Remove(_iconCanvas);
				}
				_iconCanvas = value;
				if (_iconCanvas != null)
				{
					Children.Add(_iconCanvas);
				}
			}
		}
	}

	public Panel IconCanvas
	{
		get
		{
			object proxiedObject = _iconCanvas.ProxiedObject;
			return (Panel)((proxiedObject is Panel) ? proxiedObject : null);
		}
	}

	public string RuntimeXaml
	{
		get
		{
			if (IsDefault)
			{
				return string.Empty;
			}
			if (string.IsNullOrEmpty(_xaml))
			{
				XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
				xmlWriterSettings.Indent = true;
				xmlWriterSettings.IndentChars = "    ";
				xmlWriterSettings.OmitXmlDeclaration = true;
				xmlWriterSettings.ConformanceLevel = ConformanceLevel.Fragment;
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				StringWriter stringWriter2 = stringWriter;
				try
				{
					using XmlWriter xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings);
					stringWriter2 = null;
					GenerateXaml(xmlWriter, XamlGeneratorOption.CompileTime);
					xmlWriter.Flush();
					_xaml = stringWriter.ToString();
				}
				finally
				{
					stringWriter2?.Dispose();
				}
			}
			return _xaml;
		}
		set
		{
			TransactionRecruiter.EnlistPropertyItem(this, "RuntimeXaml", _xaml, value, (string b, TransactionItemCallbackReason _) =>
			{
				_xaml = b;
			}, TransactionHints.None);
			_xaml = value;
		}
	}

	public VirtualInstrument VirtualInstrument => VirtualInstrument.GetVirtualInstrument(this);

	internal string DesignTimeXaml
	{
		set
		{
			_designTimeXaml = value;
		}
	}

	public bool IsDefault
	{
		get
		{
			return _isDefault;
		}
		set
		{
			TransactionRecruiter.EnlistPropertyItem(this, "IsDefault", IsDefault, value, (bool b, TransactionItemCallbackReason _) =>
			{
				_isDefault = b;
			}, TransactionHints.None);
			_isDefault = value;
		}
	}

	[DefaultValue(null)]
	[Import]
	public IProvideDefaultIcon DefaultIconProvider { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	public Icon()
	{
		_xaml = string.Empty;
	}

	public XamlElement InitIconCanvas(ICompositionHost host)
	{
		host.CompositionContainer.SatisfyImportsOnce(this);
		XamlElementFactory exportedValue = host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		IconCanvasProxy = (FrontPanelModelElement)exportedValue.FromType(typeof(IconPanel), createProxiedObject: false, new object[0]);
		return _iconCanvas;
	}

	protected override void OnFirstAttach(ContentState oldState)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		base.OnFirstAttach(oldState);
		if (oldState == ContentState.FullyParsed && VirtualInstrument.GetVirtualInstrument(this).LoadedFromVersion.CompareTo(new Version("1.0.0.271")) == -1)
		{
			_iconCanvas.SetValueProperty(PropertyIdentifier.Background, (object)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)224, (byte)224, (byte)224)));
		}
		if (IsDefault)
		{
			ResetToDefault();
		}
	}

	public void EnsureView()
	{
		if (VirtualInstrument != null)
		{
			int num = VirtualInstrument.Inputs.Count();
			int num2 = VirtualInstrument.Outputs.Count();
			Math.Max(1, Math.Max(num, num2));
			double num3 = 14 + ((num > 0 || num2 > 0) ? (VirtualInstrument.DataItems.Max((DataItem d) => d.CallIndex) * 14) : 0);
			double num4 = ((num > 0 && num2 > 0) ? 28 : 14);
			if (IconCanvasProxy.Height < num3)
			{
				IconCanvasProxy.Height = num3;
			}
			if (IconCanvasProxy.Width < num4)
			{
				IconCanvasProxy.Width = num4;
			}
		}
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitIcon(this);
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

	[SuppressMessage("NationalInstruments", "NI004:DoNotInstantiateMefExportedTypes", MessageId = "NationalInstruments.SourceModel.Modeling.Proxy.XamlModelGenerator.#ctor", Justification = "TODO")]
	public virtual void GenerateXaml(XmlWriter writer, XamlGeneratorOption options)
	{
		XamlModelGenerator exportedValue = IconCanvasProxy.Host.GetExportedValue<XamlModelGenerator>();
		exportedValue.Initialize(writer, options, PropertyContext.EmptyContext);
		XamlGeneratingHints xamlGeneratingHints = ((options == XamlGeneratorOption.CompileTime) ? XamlGeneratingHints.CompileTime : XamlGeneratingHints.DesignTime);
		exportedValue.GenerateXamlElement(IconCanvasProxy, XamlGeneratingHints.WriteDescendantNamespaces | xamlGeneratingHints);
	}

	public MergeResult Merge(MergeScriptResolver resolver, IEnumerable<Element> toMerge)
	{
		List<Element> list = new List<Element>();
		foreach (Element item in toMerge)
		{
			FrontPanelModelElement frontPanelModelElement = item as FrontPanelModelElement;
			IDropObject dropObject = item as IDropObject;
			if (frontPanelModelElement != null && ((object)frontPanelModelElement.ReflectedType == typeof(System.Windows.Shapes.Path) || typeof(Shape).IsAssignableFrom(frontPanelModelElement.ReflectedType) || (object)frontPanelModelElement.ReflectedType == typeof(TextBlock) || dropObject.IsDropObject) && !frontPanelModelElement.ReflectedType.IsSubclassOf(typeof(Panel)))
			{
				list.Add(item);
			}
		}
		IconCanvasProxy.Children.AddRange(list);
		MergeResult mergeResult = new MergeResult();
		mergeResult.ElementsAdded = list;
		return mergeResult;
	}

	public void ResetToDefault()
	{
		Reset();
		IsDefault = true;
		RuntimeXaml = string.Empty;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	public void ApplyIconTemplate(Panel template)
	{
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		if (template == null)
		{
			return;
		}
		if (template.Background != null)
		{
			_iconCanvas.SetValueProperty(new PropertyIdentifier("Background"), template.Background);
		}
		(from x in _iconCanvas.Children.OfType<FrontPanelModelElement>()
			where x.Name.ToString().ToLower(CultureInfo.CurrentCulture).Contains("template")
			select x).ToList().ForEach((FrontPanelModelElement x) =>
		{
			_iconCanvas.Children.Remove(x);
		});
		XamlElementFactory exportedValue = VirtualInstrument.Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		int num = 0;
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)template.Children)
		{
			XamlElement xamlElement = exportedValue.FromType(((object)item).GetType(), createProxiedObject: false, new object[0]);
			xamlElement.SetValueProperty(new PropertyIdentifier("BaseName", typeof(DesignerNodeProperties)), "Template");
			FrameworkElement val = (FrameworkElement)(object)((item is FrameworkElement) ? item : null);
			if (val != null)
			{
				xamlElement.SetValueProperty(PropertyIdentifier.Width, val.Width);
				xamlElement.SetValueProperty(PropertyIdentifier.Height, val.Height);
				xamlElement.SetValueProperty(new PropertyIdentifier("HorizontalAlignment"), val.HorizontalAlignment);
				xamlElement.SetValueProperty(new PropertyIdentifier("VerticalAlignment"), val.VerticalAlignment);
				xamlElement.SetValueProperty(new PropertyIdentifier("Margin"), val.Margin);
				xamlElement.SetValueProperty(new PropertyIdentifier("Row", typeof(Grid)), Grid.GetRow(val));
				xamlElement.SetValueProperty(new PropertyIdentifier("Column", typeof(Grid)), Grid.GetColumn(val));
				xamlElement.SetValueProperty(new PropertyIdentifier("RowSpan", typeof(Grid)), Grid.GetRowSpan(val));
				xamlElement.SetValueProperty(new PropertyIdentifier("ColumnSpan", typeof(Grid)), Grid.GetColumnSpan(val));
			}
			Shape val2 = (Shape)(object)((item is Shape) ? item : null);
			if (val2 != null)
			{
				xamlElement.SetValueProperty(new PropertyIdentifier("Fill"), val2.Fill);
				xamlElement.SetValueProperty(new PropertyIdentifier("Stroke"), val2.Stroke);
				xamlElement.SetValueProperty(new PropertyIdentifier("StrokeThickness"), val2.StrokeThickness);
				if (val2 is Rectangle)
				{
					xamlElement.SetValueProperty(new PropertyIdentifier("RadiusX"), 0.0);
					xamlElement.SetValueProperty(new PropertyIdentifier("RadiusY"), 0.0);
				}
			}
			TextBlock val3 = (TextBlock)(object)((item is TextBlock) ? item : null);
			if (val3 != null)
			{
				xamlElement.SetValueProperty(new PropertyIdentifier("Text"), val3.Text);
				xamlElement.SetValueProperty(new PropertyIdentifier("FontFamily"), val3.FontFamily);
				xamlElement.SetValueProperty(new PropertyIdentifier("FontSize"), val3.FontSize);
				xamlElement.SetValueProperty(new PropertyIdentifier("FontWeight"), val3.FontWeight);
				xamlElement.SetValueProperty(new PropertyIdentifier("Foreground"), val3.Foreground);
			}
			System.Windows.Shapes.Path val4 = (System.Windows.Shapes.Path)(object)((item is System.Windows.Shapes.Path) ? item : null);
			if (val4 != null)
			{
				xamlElement.SetValueProperty(new PropertyIdentifier("Data"), val4.Data);
				Rect elementRect = DesignerNodeHelpers.GetElementRect((UIElement)(object)val4);
				xamlElement.SetValueProperty(PropertyIdentifier.Width, elementRect.Width);
				xamlElement.SetValueProperty(PropertyIdentifier.Height, elementRect.Height);
				xamlElement.SetValueProperty(new PropertyIdentifier("Stretch"), (object)(Stretch)1);
			}
			VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(this);
			virtualInstrument.GiveXamlElementUniqueName(xamlElement, virtualInstrument);
			_iconCanvas.Children.Insert(num, xamlElement);
			num++;
		}
	}

	private void Reset()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		IconCanvasProxy.Children.Clear();
		IconCanvasProxy.Height = DefaultHeight;
		IconCanvasProxy.Width = DefaultWidth;
		_iconCanvas.SetValueProperty(PropertyIdentifier.Background, (object)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)224, (byte)224, (byte)224)));
		ApplyDefaultIconTemplate();
		EnsureView();
	}

	public void ApplyDefaultIconTemplate()
	{
		if (DefaultIconProvider != null)
		{
			ApplyIconTemplate(DefaultIconProvider.GetDefaultIconPanel());
		}
	}

	internal void CreateCanvasFromTypeless(TypelessXamlElement typelessIcon)
	{
		TypelessToPureModelVisitor exportedValue = Host.CompositionContainer.GetExportedValue<TypelessToPureModelVisitor>();
		FrontPanelModelElement frontPanelModelElement = exportedValue.TransformTypelessRoot(typelessIcon) as FrontPanelModelElement;
		if ((object)frontPanelModelElement.ReflectedType != typeof(IconPanel))
		{
			Element[] array = frontPanelModelElement.Children.ToArray();
			object valueProperty = frontPanelModelElement.GetValueProperty(new PropertyIdentifier("Background"));
			frontPanelModelElement = Host.GetExportedValue<XamlElementFactory>().FromXamlElement(frontPanelModelElement, typeof(IconPanel), null) as IconPanelModelElement;
			frontPanelModelElement.SetValueProperty(new PropertyIdentifier("Background"), valueProperty);
			Element[] array2 = array;
			foreach (Element item in array2)
			{
				frontPanelModelElement.Children.Add(item);
			}
		}
		frontPanelModelElement.ClearValueProperty(new PropertyIdentifier("ClipToBounds", typeof(UIHelpers)));
		frontPanelModelElement.ClearValueProperty(new PropertyIdentifier("ClipToBounds"));
		IconCanvasProxy = frontPanelModelElement;
	}
}
