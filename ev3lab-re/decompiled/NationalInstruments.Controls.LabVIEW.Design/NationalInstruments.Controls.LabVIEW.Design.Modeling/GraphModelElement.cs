using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("NationalInstruments.Controls.Graph")]
public class GraphModelElement : FrontPanelModelElement, IProvidePropertyBindingBehavior
{
	private Graph _graph;

	private AxisCollection _currentAxes;

	private PlotCollection _currentPlots;

	private ListModelElement _axesModel;

	private ListModelElement _plotsModel;

	private XamlElement _selectedAxis;

	private XamlElement _selectedPlot;

	private XamlElement _selectedCursor;

	private static PropertyIdentifier _rendererPropIdentifier = new PropertyIdentifier("Renderer");

	private static PropertyIdentifier _plotRenderersPropIdentifier = new PropertyIdentifier("PlotRenderers");

	private static PropertyIdentifier _strokePropIdentifier = new PropertyIdentifier("Stroke");

	private static PropertyIdentifier _fillPropIdentifier = new PropertyIdentifier("Fill");

	private static PropertyIdentifier _axesPropIdentifier = new PropertyIdentifier("Axes");

	private static PropertyIdentifier _scaleKindPropIdentifier = new PropertyIdentifier("ScaleKind");

	private static PropertyIdentifier _orientationPropIdentifier = new PropertyIdentifier("Orientation");

	private static PropertyIdentifier _adjusterPropIdentifier = new PropertyIdentifier("Adjuster");

	public override bool ShowDefaultBindingEditor => false;

	public override IEnumerable<PropertyEntry> Properties
	{
		get
		{
			yield return new CollectionPropertyEntry(new CursorCollection(_graph.Children.OfType<Cursor>()), "Cursors", "Cursors", "Graph");
			foreach (PropertyEntry entry in GetBaseProperties())
			{
				if (ProxiedEntries.Count() > 0)
				{
					_ = ProxiedEntries.First().ProxiedElement;
					if (string.Compare(entry.PropertyName, "Axes") == 0)
					{
						yield return new CollectionPropertyEntry(_graph.Axes, "Axes", "Axes", "Graph");
					}
					else if (string.Compare(entry.PropertyName, "Plots") == 0)
					{
						yield return new CollectionPropertyEntry(_graph.Plots, "Plots", "Plots", "Graph");
					}
					else
					{
						yield return entry;
					}
				}
				else
				{
					yield return entry;
				}
			}
		}
	}

	public XamlElement SelectedAxis
	{
		get
		{
			return _selectedAxis;
		}
		set
		{
			if (!object.ReferenceEquals(value, _selectedAxis))
			{
				_selectedAxis = value;
				OnPropertyChanged("SelectedAxis");
			}
		}
	}

	public XamlElement SelectedPlot
	{
		get
		{
			return _selectedPlot;
		}
		set
		{
			if (!object.ReferenceEquals(value, _selectedPlot))
			{
				_selectedPlot = value;
				OnPropertyChanged("SelectedPlot");
			}
		}
	}

	public XamlElement SelectedCursor
	{
		get
		{
			return _selectedCursor;
		}
		set
		{
			if (!object.ReferenceEquals(value, _selectedCursor))
			{
				_selectedCursor = value;
				OnPropertyChanged("SelectedCursor");
			}
		}
	}

	public bool IsChart { get; set; }

	public override IEnumerable<Element> ItemsToAddToSelection
	{
		get
		{
			VirtualInstrument vi = VirtualInstrument.GetVirtualInstrument(this);
			_ = vi.FrontPanel;
			foreach (Element element in vi.FrontPanel.GetDescendantsBreadthFirst(null))
			{
				if (!(element is XamlElement model))
				{
					continue;
				}
				MarkupExtensionExpression graphBindingExpression = model.GetPropertyExpression(new PropertyIdentifier("ItemsSource")) as MarkupExtensionExpression;
				if (graphBindingExpression == null)
				{
					graphBindingExpression = model.GetPropertyExpression(new PropertyIdentifier("Graph")) as MarkupExtensionExpression;
				}
				if (graphBindingExpression == null)
				{
					graphBindingExpression = model.GetPropertyExpression(new PropertyIdentifier("CursorsSource")) as MarkupExtensionExpression;
				}
				if (graphBindingExpression != null)
				{
					MarkupExtension graphBinding = graphBindingExpression.Expression;
					if ((string)graphBinding.Properties["ElementName"] == XamlName)
					{
						yield return model;
					}
				}
			}
		}
	}

	public GraphModelElement()
	{
		_currentAxes = new AxisCollection();
		_currentPlots = new PlotCollection();
	}

	protected override void OnViewAdded(ProxiedElementEntry entry)
	{
		base.OnViewAdded(entry);
		_graph = entry.ProxiedElement as Graph;
		if (_graph != null)
		{
			_axesModel = GetReferenceProperty(new PropertyIdentifier("Axes"), createIfNotExists: true) as ListModelElement;
			_plotsModel = GetReferenceProperty(new PropertyIdentifier("Plots"), createIfNotExists: true) as ListModelElement;
			if (_axesModel.Count > 0)
			{
				SelectedAxis = _axesModel[0];
			}
			if (_plotsModel.Count > 0)
			{
				SelectedPlot = _plotsModel[0];
			}
		}
	}

	public IEnumerable<PropertyEntry> GetBaseProperties()
	{
		return base.Properties;
	}

	public override void SetValueProperty(PropertyIdentifier propIdent, object value, bool useTransactions)
	{
		base.SetValueProperty(propIdent, value, useTransactions);
		if (propIdent.Name == "DataSource" && value is Array && ((Array)value).Length > 0)
		{
			UpdatePlotsFromDataChange();
		}
	}

	private void UpdatePlotsFromDataChange()
	{
		ListModelElement listModelElement = GetReferenceProperty(new PropertyIdentifier("Plots"), createIfNotExists: true) as ListModelElement;
		XamlElementFactory factory = Host.GetExportedValue<XamlElementFactory>();
		listModelElement.UpdateFromProxiedList((object obj) =>
		{
			XamlElement xamlElement = factory.FromType(typeof(Plot), createProxiedObject: false, new object[0]);
			xamlElement.AddProxiedObject(obj);
			UpdatePlotModelFromPlot(xamlElement, obj as Plot);
			return xamlElement;
		});
	}

	internal virtual void SetAxes(AxisCollection inputAxes, bool undoCall)
	{
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		if (undoCall || ProxiedEntries.Count() == 0)
		{
			return;
		}
		Graph graph = ProxiedEntries.First().ProxiedElement as Graph;
		_currentAxes = new AxisCollection();
		_currentAxes.AddRange(graph.Axes);
		IEnumerable<ICartesianAxis> enumerable = _currentAxes.Where((ICartesianAxis p) => !inputAxes.Contains(p));
		IEnumerable<ICartesianAxis> enumerable2 = inputAxes.Where((ICartesianAxis p) => !_currentAxes.Contains(p));
		int num = graph.Axes.Count;
		ListModelElement listModelElement = GetReferenceProperty(new PropertyIdentifier("Axes"), createIfNotExists: true) as ListModelElement;
		foreach (ICartesianAxis item in enumerable)
		{
			int num2 = 0;
			foreach (string key2 in ((FrameworkElement)graph).Resources.Keys)
			{
				if (object.ReferenceEquals(((FrameworkElement)graph).Resources[(object)key2], item))
				{
					RemoveResource(key2);
					break;
				}
			}
			ListModelElement listModelElement2 = GetReferenceProperty(new PropertyIdentifier("Plots"), createIfNotExists: true) as ListModelElement;
			foreach (Plot plot in graph.Plots)
			{
				XamlElement xamlElement = listModelElement2[num2];
				if (object.ReferenceEquals(item, plot.HorizontalScale))
				{
					ICartesianAxis objB = inputAxes.First((ICartesianAxis t) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Invalid comparison between Unknown and I4
						return (int)t.Orientation == 1;
					});
					foreach (string key3 in ((FrameworkElement)graph).Resources.Keys)
					{
						if (object.ReferenceEquals(((FrameworkElement)graph).Resources[(object)key3], objB))
						{
							xamlElement.SetPropertyAsStaticResource(new PropertyIdentifier("HorizontalScale"), key3, useTransactions: true);
							break;
						}
					}
				}
				else if (object.ReferenceEquals(item, plot.VerticalScale))
				{
					ICartesianAxis objB2 = inputAxes.First((ICartesianAxis t) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Invalid comparison between Unknown and I4
						return (int)t.Orientation == 0;
					});
					foreach (string key4 in ((FrameworkElement)graph).Resources.Keys)
					{
						if (object.ReferenceEquals(((FrameworkElement)graph).Resources[(object)key4], objB2))
						{
							xamlElement.SetPropertyAsStaticResource(new PropertyIdentifier("VerticalScale"), key4, useTransactions: true);
							break;
						}
					}
				}
				num2++;
			}
			if (listModelElement.ContainsObject(item))
			{
				num = listModelElement.IndexOfObject(item);
				listModelElement.RemoveObject(item);
				if (num > 0)
				{
					SelectedAxis = listModelElement[num - 1];
				}
				else
				{
					SelectedAxis = listModelElement[0];
				}
			}
		}
		foreach (DoubleAxis item2 in enumerable2)
		{
			listModelElement.InsertObject(num, item2);
			XamlElement xamlElement2 = listModelElement[num];
			xamlElement2.SetValueProperty(new PropertyIdentifier("MajorDivisions"), item2.MajorDivisions);
			xamlElement2.SetValueProperty(new PropertyIdentifier("MinorDivisions"), item2.MinorDivisions);
			xamlElement2.SetValueProperty(new PropertyIdentifier("MajorGridLines"), item2.MajorGridLines);
			xamlElement2.SetValueProperty(new PropertyIdentifier("Orientation"), item2.Orientation);
			xamlElement2.SetValueProperty(new PropertyIdentifier("Adjuster"), item2.Adjuster);
			xamlElement2.SetValueProperty(new PropertyIdentifier("Range"), item2.Range);
			string key = Guid.NewGuid().ToString();
			AddResource(key, xamlElement2);
			SelectedAxis = listModelElement[num];
		}
		TransactionRecruiter.EnlistPropertyItem(this, "Axes", _currentAxes, inputAxes, (AxisCollection t, TransactionItemCallbackReason _) =>
		{
			SetAxes(t, undoCall: true);
		}, TransactionHints.None);
	}

	internal virtual void SetPlots(PlotCollection plots, bool undoCall)
	{
		if (undoCall || ProxiedEntries.Count() == 0)
		{
			return;
		}
		Graph graph = ProxiedEntries.First().ProxiedElement as Graph;
		_currentPlots = new PlotCollection();
		_currentPlots.AddRange(graph.Plots);
		IEnumerable<Plot> enumerable = _currentPlots.Where((Plot p) => !plots.Contains(p));
		IEnumerable<Plot> enumerable2 = plots.Where((Plot p) => !_currentPlots.Contains(p));
		ListModelElement listModelElement = GetReferenceProperty(new PropertyIdentifier("Plots"), createIfNotExists: true) as ListModelElement;
		foreach (Plot item in enumerable)
		{
			int num = listModelElement.IndexOfObject(item);
			listModelElement.RemoveObject(item);
			if (num > 0)
			{
				SelectedPlot = listModelElement[num - 1];
			}
			else
			{
				SelectedPlot = listModelElement[0];
			}
		}
		foreach (Plot item2 in enumerable2)
		{
			int count = listModelElement.Count;
			listModelElement.InsertObject(count, item2);
			SelectedPlot = listModelElement[count];
			XamlElement plotProxy = listModelElement[count];
			UpdatePlotModelFromPlot(plotProxy, item2);
		}
		TransactionRecruiter.EnlistPropertyItem(this, "Plots", _currentPlots, plots, (PlotCollection t, TransactionItemCallbackReason _) =>
		{
			SetPlots(t, undoCall: true);
		}, TransactionHints.None);
	}

	private void UpdatePlotModelFromPlot(XamlElement plotProxy, Plot newPlot)
	{
		PlotRendererGroup plotRendererGroup = newPlot.Renderer as PlotRendererGroup;
		Graph graph = ProxiedEntries.First().ProxiedElement as Graph;
		if (plotRendererGroup != null)
		{
			XamlElement referenceProperty = plotProxy.GetReferenceProperty(_rendererPropIdentifier, createIfNotExists: true);
			ListModelElement listModelElement = referenceProperty.GetReferenceProperty(_plotRenderersPropIdentifier, createIfNotExists: true) as ListModelElement;
			for (int i = 0; i < listModelElement.Count; i++)
			{
				if (plotRendererGroup.PlotRenderers[i] is LinePlotRenderer)
				{
					XamlElement xamlElement = listModelElement[i];
					xamlElement.SetValueProperty(_strokePropIdentifier, xamlElement.GetValueProperty(_strokePropIdentifier));
				}
				else if (plotRendererGroup.PlotRenderers[i] is PointPlotRenderer)
				{
					XamlElement xamlElement2 = listModelElement[i];
					xamlElement2.SetValueProperty(_strokePropIdentifier, xamlElement2.GetValueProperty(_strokePropIdentifier));
					xamlElement2.SetValueProperty(_fillPropIdentifier, xamlElement2.GetValueProperty(_fillPropIdentifier));
				}
				else if (plotRendererGroup.PlotRenderers[i] is AreaPlotRenderer)
				{
					XamlElement xamlElement3 = listModelElement[i];
					xamlElement3.SetValueProperty(_fillPropIdentifier, xamlElement3.GetValueProperty(_fillPropIdentifier));
				}
				else if (plotRendererGroup.PlotRenderers[i] is BarPlotRenderer)
				{
					XamlElement xamlElement4 = listModelElement[i];
					xamlElement4.SetValueProperty(_strokePropIdentifier, xamlElement4.GetValueProperty(_strokePropIdentifier));
					xamlElement4.SetValueProperty(_fillPropIdentifier, xamlElement4.GetValueProperty(_fillPropIdentifier));
				}
			}
		}
		ICartesianAxis cartesianAxis = graph.Axes.Find((ICartesianAxis p) => object.ReferenceEquals(p, newPlot.HorizontalScale));
		ICartesianAxis cartesianAxis2 = graph.Axes.Find((ICartesianAxis p) => object.ReferenceEquals(p, newPlot.VerticalScale));
		if (cartesianAxis == null)
		{
			cartesianAxis = graph.Axes.FirstOrDefault((ICartesianAxis p) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Invalid comparison between Unknown and I4
				return (int)p.Orientation == 1;
			});
		}
		if (cartesianAxis != null)
		{
			foreach (string key in ((FrameworkElement)graph).Resources.Keys)
			{
				if (object.ReferenceEquals(((FrameworkElement)graph).Resources[(object)key], cartesianAxis))
				{
					plotProxy.SetPropertyAsStaticResource(new PropertyIdentifier("HorizontalScale"), key, useTransactions: true);
					break;
				}
			}
		}
		if (cartesianAxis2 == null)
		{
			cartesianAxis2 = graph.Axes.FirstOrDefault((ICartesianAxis p) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Invalid comparison between Unknown and I4
				return (int)p.Orientation == 0;
			});
		}
		if (cartesianAxis2 == null)
		{
			return;
		}
		foreach (string key2 in ((FrameworkElement)graph).Resources.Keys)
		{
			if (object.ReferenceEquals(((FrameworkElement)graph).Resources[(object)key2], cartesianAxis2))
			{
				plotProxy.SetPropertyAsStaticResource(new PropertyIdentifier("VerticalScale"), key2, useTransactions: true);
				break;
			}
		}
	}

	internal virtual void SetCursors(CursorCollection cursors, bool undoCall)
	{
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		if (undoCall || !ProxiedEntries.Any())
		{
			return;
		}
		Graph graph = ProxiedEntries.First().ProxiedElement as Graph;
		CursorCollection currentCursors = new CursorCollection(graph.Children.OfType<Cursor>());
		Cursor[] array = currentCursors.Where((Cursor p) => !cursors.Contains(p)).ToArray();
		Cursor[] array2 = cursors.Where((Cursor p) => !currentCursors.Contains(p)).ToArray();
		ListModelElement listModelElement = GetReferenceProperty(new PropertyIdentifier("Children"), createIfNotExists: true) as ListModelElement;
		Cursor[] array3 = array;
		foreach (Cursor item in array3)
		{
			int num2 = listModelElement.IndexOfObject(item);
			listModelElement.RemoveObject(item);
			if (num2 > 0)
			{
				SelectedCursor = listModelElement[num2 - 1];
			}
			else if (listModelElement.Count > 0)
			{
				SelectedCursor = listModelElement[0];
			}
			else
			{
				SelectedCursor = null;
			}
		}
		Cursor[] array4 = array2;
		foreach (Cursor cursor in array4)
		{
			listModelElement.AddObject(cursor);
			int index = listModelElement.IndexOfObject(cursor);
			XamlElement xamlElement = (SelectedCursor = listModelElement[index]);
			xamlElement.SetValueProperty(new PropertyIdentifier("CrosshairBrush"), cursor.CrosshairBrush);
			xamlElement.SetValueProperty(new PropertyIdentifier("TargetBrush"), cursor.TargetBrush);
			xamlElement.SetValueProperty(new PropertyIdentifier("TargetSize"), cursor.TargetSize);
			xamlElement.SetValueProperty(new PropertyIdentifier("SnapToData"), cursor.SnapToData);
			xamlElement.SetValueProperty(new PropertyIdentifier("AllowablePlots"), cursor.AllowablePlots);
			xamlElement.SetValueProperty(new PropertyIdentifier("HorizontalCrosshairLength"), cursor.HorizontalCrosshairLength);
			xamlElement.SetValueProperty(new PropertyIdentifier("VerticalCrosshairLength"), cursor.VerticalCrosshairLength);
		}
		TransactionRecruiter.EnlistPropertyItem(this, "Cursors", currentCursors, cursors, (CursorCollection t, TransactionItemCallbackReason _) =>
		{
			SetCursors(t, undoCall: true);
		}, TransactionHints.None);
	}

	public override void SetPropertyValue(PropertyEntry prop, object val)
	{
		if (string.Compare(prop.PropertyName, "Axes", StringComparison.CurrentCulture) == 0)
		{
			SetAxes(val as AxisCollection, undoCall: false);
		}
		else if (string.Compare(prop.PropertyName, "Plots", StringComparison.CurrentCulture) == 0)
		{
			SetPlots(val as PlotCollection, undoCall: false);
		}
		else if (string.Compare(prop.PropertyName, "Cursors", StringComparison.CurrentCulture) == 0)
		{
			SetCursors(val as CursorCollection, undoCall: false);
		}
		else
		{
			base.SetPropertyValue(prop, val);
		}
	}

	public override PropertyValue GetPropertyValue(PropertyEntry prop)
	{
		if (prop.PropertyName.Equals("Cursors"))
		{
			return new BasePropertyValue(prop, new CursorCollection(_graph.Children.OfType<Cursor>()), PropertyValueSource.LocalValue);
		}
		return base.GetPropertyValue(prop);
	}

	private void InitGraphEditState()
	{
		if (ProxiedEntries.Count() != 0)
		{
			Graph graph = ProxiedEntries.First().ProxiedElement as Graph;
			for (int i = 0; i < graph.Axes.Count; i++)
			{
				_currentAxes.Add(graph.Axes[i]);
			}
		}
	}

	public IPropertyTypeModerator CreateModerator()
	{
		return new GraphPropertyTypeModerator(IsChart);
	}

	public Type GetControlTypeInCategory(PropertyIdentifier propertyName, IDataType propertyType)
	{
		return ReflectedType;
	}

	public override void AddFusedParameters(MergeScriptBuilder builder)
	{
		base.AddFusedParameters(builder);
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(this);
		_ = virtualInstrument.FrontPanel;
		foreach (Element item in virtualInstrument.FrontPanel.GetDescendantsBreadthFirst(null))
		{
			if (!(item is XamlElement xamlElement))
			{
				continue;
			}
			MarkupExtensionExpression markupExtensionExpression = xamlElement.GetPropertyExpression(new PropertyIdentifier("ItemsSource")) as MarkupExtensionExpression;
			string propertyName = "ItemsSource";
			string text = "Plots";
			if (markupExtensionExpression == null)
			{
				markupExtensionExpression = xamlElement.GetPropertyExpression(new PropertyIdentifier("Graph")) as MarkupExtensionExpression;
				propertyName = "Graph";
				text = null;
			}
			if (markupExtensionExpression == null)
			{
				markupExtensionExpression = xamlElement.GetPropertyExpression(new PropertyIdentifier("CursorsSource")) as MarkupExtensionExpression;
				propertyName = "CursorsSource";
				text = "Children";
			}
			if (markupExtensionExpression != null)
			{
				MarkupExtension expression = markupExtensionExpression.Expression;
				string text2 = "{Binding ElementName=" + MergeScriptBuilder.CreateParameterReplacementFromString(XamlName.ToString());
				if (!string.IsNullOrEmpty(text))
				{
					text2 = text2 + ", Path=" + text;
				}
				text2 += "}";
				if ((string)expression.Properties["ElementName"] == XamlName)
				{
					builder.PropertyContext.PropertyFusions.Add(new PropertyFusion
					{
						Element = xamlElement,
						PropertyName = propertyName,
						PropertyValue = text2
					});
				}
			}
		}
	}
}
