using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class ShowHideRibbonGroup : RibbonGroup
{
	private ShowHideInfo _info;

	private FrontPanelModelElement[] _models;

	private bool _initializing;




	public ShowHideRibbonGroup()
	{
		InitializeComponent();
	}

	public void Initialize(FrameworkElement newSelectedElement, ShowHideInfo info)
	{
		Initialize((IList<FrameworkElement>)new FrameworkElement[1] { newSelectedElement }, info);
	}

	public void Initialize(IList<FrameworkElement> newSelectedElements, ShowHideInfo info)
	{
		_initializing = true;
		_info = info;
		_models = newSelectedElements.Select((FrameworkElement av) => (FrontPanelModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)av)).ToArray();
		Setup();
		_initializing = false;
	}

	private bool IsModelsLabelVisible(FrontPanelModelElement fp)
	{
		bool result = false;
		FrontPanelModelElement frontPanelModelElement = null;
		if (fp.HasBuddy("Label"))
		{
			frontPanelModelElement = (FrontPanelModelElement)fp.GetBuddyElement("Label");
		}
		else if (fp.GetOwnerElement() != null)
		{
			frontPanelModelElement = fp;
		}
		if (frontPanelModelElement != null)
		{
			result = frontPanelModelElement.GetBuddyElementVisible();
		}
		return result;
	}

	private bool? GetLabelVisibleState()
	{
		bool? flag = null;
		bool flag2 = true;
		FrontPanelModelElement[] models = _models;
		foreach (FrontPanelModelElement fp in models)
		{
			bool flag3 = IsModelsLabelVisible(fp);
			if (flag2)
			{
				flag = flag3;
				flag2 = false;
			}
			else if (flag3 != flag)
			{
				flag = null;
			}
		}
		return flag;
	}

	public static Element GetLabelParent(FrontPanelModelElement model)
	{
		Element result = null;
		if (model.GetOwnerElement() != null)
		{
			result = model.Parent;
		}
		else if (model.HasBuddy("Label"))
		{
			FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)model.GetBuddyElement("Label");
			result = frontPanelModelElement.Parent;
		}
		return result;
	}

	private void ShowLabel(bool show)
	{
		if (_initializing)
		{
			return;
		}
		using IActiveTransaction activeTransaction = _models[0].TransactionManager.BeginTransaction(show ? "Show Label" : "Hide Label", TransactionPurpose.User);
		FrontPanelModelElement[] models = _models;
		foreach (FrontPanelModelElement frontPanelModelElement in models)
		{
			FrontPanelModelElement frontPanelModelElement2 = null;
			if (frontPanelModelElement.HasBuddy("Label"))
			{
				frontPanelModelElement2 = (FrontPanelModelElement)frontPanelModelElement.GetBuddyElement("Label");
			}
			else if (frontPanelModelElement.GetOwnerElement() != null)
			{
				frontPanelModelElement2 = frontPanelModelElement;
			}
			if (frontPanelModelElement2 == null)
			{
				continue;
			}
			ICompositionHost host = ((DependencyObject)(object)this).GetHost();
			IUserInterface exportedValue = host.CompositionContainer.GetExportedValue<IUserInterface>();
			IEnumerable<FrameworkElement> source = exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View);
			DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(host);
			FrameworkElement val = activeDesigner.TryGetVisualForModel(frontPanelModelElement2);
			SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)val);
			if (selectionTool != null && val != null)
			{
				if (show)
				{
					selectionTool.SelectItem(val, deselectOthers: false);
				}
				else if (source.Contains(val))
				{
					selectionTool.DeselectItem(val);
				}
			}
			frontPanelModelElement2.SetBuddyElementVisible(show);
		}
		activeTransaction.Commit();
	}

	public void Setup()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_panel).Children).Clear();
		int num = 0;
		foreach (PropertyInfoAndModelValueEntry visibilityProperty in _info.VisibilityProperties)
		{
			DataTemplate val = null;
			if ((object)visibilityProperty.ValueType == typeof(bool) || (visibilityProperty.Id.Name == "InteractionMode" && visibilityProperty.ModelCreator != null))
			{
				val = (DataTemplate)((FrameworkElement)this).Resources[(object)"CheckBoolTemplate"];
			}
			else if ((object)visibilityProperty.ValueType == typeof(Visibility))
			{
				val = (DataTemplate)((FrameworkElement)this).Resources[(object)"CheckVisTemplate"];
			}
			else if ((object)visibilityProperty.ValueType == typeof(ScrollBarVisibility))
			{
				val = (DataTemplate)((FrameworkElement)this).Resources[(object)"CheckScrollbarVisTemplate"];
			}
			if (val != null)
			{
				FrameworkElement val2 = (FrameworkElement)val.LoadContent();
				PropertyIdentifierDataModel dataModel = visibilityProperty.ModelCreator.AttemptToCreate(_models, visibilityProperty.Id);
				ShowHideRibbonGroupDataModel dataContext = new ShowHideRibbonGroupDataModel(dataModel, visibilityProperty.Name);
				val2.DataContext = dataContext;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_panel).Children).Add((UIElement)(object)val2);
				num++;
				continue;
			}
			throw new NotSupportedException("couldn't get editor for property");
		}
		((Control)_showLabelCheckBox).IsEnabled = _info.ShowLabelCheck;
		if (_models.All((FrontPanelModelElement m) => m.GetOwnerElement() != null))
		{
			((Control)_showLabelCheckBox).IsEnabled = true;
		}
		if (_models.Any((FrontPanelModelElement m) => GetLabelParent(m) == null))
		{
			((Control)_showLabelCheckBox).IsEnabled = false;
		}
		((ToggleButton)_showLabelCheckBox).IsChecked = GetLabelVisibleState();
	}

	public void ShowLabelChecked(object sender, RoutedEventArgs args)
	{
		ShowLabel(show: true);
	}

	public void ShowLabelUnchecked(object sender, RoutedEventArgs args)
	{
		ShowLabel(show: false);
	}

}
