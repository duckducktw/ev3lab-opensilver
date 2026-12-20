using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using Divelements.SandRibbon;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design.CommandBar;

public partial class FrontPanelAppearanceRibbonBar : NationalInstruments.ShellControls.Ribbon.RibbonGroup
{
	public static readonly DependencyProperty ProjectProperty = DependencyProperty.Register("Project", typeof(Project), typeof(FrontPanelAppearanceRibbonBar), new PropertyMetadata((PropertyChangedCallback)ProjectChanged));

	public static readonly DependencyProperty FrontPanelCanvasVisibilityProperty = DependencyProperty.Register("FrontPanelCanvasVisibility", typeof(Visibility), typeof(FrontPanelAppearanceRibbonBar), new PropertyMetadata((object)(Visibility)0, (PropertyChangedCallback)OnFrontPanelCanvasVisibilityChanged));







	[ImportMany]
	public IEnumerable<Lazy<ISkinProvider, ISkinProviderInfo>> SkinProviders { get; set; }

	public Project Project
	{
		get
		{
			return (Project)((DependencyObject)this).GetValue(ProjectProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ProjectProperty, (object)value);
		}
	}

	public Visibility FrontPanelCanvasVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(FrontPanelCanvasVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(FrontPanelCanvasVisibilityProperty, (object)value);
		}
	}

	private void Initialize()
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected Obj, but got Unknown
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		if (editSite != null)
		{
			CompositionBatch batch = new CompositionBatch();
			batch.AddPart(this);
			editSite.Host.CompositionContainer.Compose(batch);
		}
		if (SkinProviders != null)
		{
			List<string> list = new List<string>();
			int num = 0;
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_skinCombo).Items).Clear();
			foreach (Lazy<ISkinProvider, ISkinProviderInfo> skinProvider in SkinProviders)
			{
				list.Add(skinProvider.Metadata.SkinName);
			}
			list.Sort();
			foreach (string item in list)
			{
				System.Windows.Controls.ComboBoxItem comboBoxItem = new System.Windows.Controls.ComboBoxItem();
				((ContentControl)comboBoxItem).Content = item;
				if (!((IEnumerable<object>)((ItemsControl)_skinCombo).Items).Any((object c) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					return string.Compare((string)((ContentControl)(System.Windows.Controls.ComboBoxItem)c).Content, (string)((ContentControl)comboBoxItem).Content, StringComparison.Ordinal) == 0;
				}))
				{
					((PresentationFrameworkCollection<object>)(object)((ItemsControl)_skinCombo).Items).Add((object)comboBoxItem);
					if (GetCurrentSkin().SkinName == item)
					{
						((Selector)_skinCombo).SelectedIndex = num;
					}
					num++;
				}
			}
		}
		Binding val = new Binding("ActiveProject");
		val.Source = ((DependencyObject)(object)this).GetDocumentManager();
		val.Mode = (BindingMode)1;
		((FrameworkElement)this).SetBinding(ProjectProperty, val);
	}

	public void OnSkinSelected(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count <= 0)
		{
			return;
		}
		string text = (string)((ContentControl)(System.Windows.Controls.ComboBoxItem)e.AddedItems[0]).Content;
		if (text != GetCurrentSkin().SkinName)
		{
			using (IActiveTransaction activeTransaction = Project.TransactionManager.BeginTransaction("Change skin", TransactionPurpose.User))
			{
				GetCurrentSkin().SkinName = text;
				activeTransaction.Commit();
			}
			Project.TransactionManager.DefaultDirtyState = true;
		}
	}

	private FrontPanelSkin GetCurrentSkin()
	{
		FrontPanelSkin frontPanelSkin = null;
		IDocumentManager documentManager = ((DependencyObject)(object)this).GetDocumentManager();
		if (documentManager != null)
		{
			Project activeProject = documentManager.ActiveProject;
			if (activeProject != null)
			{
				ProjectSettings projectSettings = activeProject.Children.OfType<ProjectSettings>().SingleOrDefault();
				if (projectSettings != null)
				{
					frontPanelSkin = projectSettings.Children.OfType<FrontPanelSkin>().SingleOrDefault();
				}
			}
		}
		if (frontPanelSkin == null)
		{
			frontPanelSkin = new FrontPanelSkin();
			frontPanelSkin.SkinName = "Metallic";
		}
		return frontPanelSkin;
	}

	private static void ProjectChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		((FrontPanelAppearanceRibbonBar)sender)?.OnProjectChanged();
	}

	public void OnProjectChanged()
	{
		string skinName = GetCurrentSkin().SkinName;
		int selectedIndex = 0;
		if (_skinCombo == null || ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_skinCombo).Items).Count <= 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_skinCombo).Items).Count; i++)
		{
			if ((string)((ContentControl)(System.Windows.Controls.ComboBoxItem)((PresentationFrameworkCollection<object>)(object)((ItemsControl)_skinCombo).Items)[i]).Content == skinName)
			{
				flag = true;
				selectedIndex = i;
				break;
			}
		}
		if (flag)
		{
			((Selector)_skinCombo).SelectedIndex = selectedIndex;
		}
	}

	public FrontPanelAppearanceRibbonBar(VIPanelControl panel, Grid grid)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		((FrameworkElement)this).DataContext = panel;
		Binding val = new Binding("Visibility");
		val.Source = grid;
		((FrameworkElement)this).SetBinding(FrontPanelCanvasVisibilityProperty, val);
		InitializeComponent();
	}

	private static void OnFrontPanelCanvasVisibilityChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		FrontPanelAppearanceRibbonBar frontPanelAppearanceRibbonBar = (FrontPanelAppearanceRibbonBar)sender;
		frontPanelAppearanceRibbonBar.FrontPanelCanvasVisibilityChanged();
	}

	public void FrontPanelCanvasVisibilityChanged()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		((Control)_skinCombo).IsEnabled = (int)FrontPanelCanvasVisibility == 0;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_fixedSizeRadio.Command = VIPanelControl.FixedSizeCommand;
		_scaleToFitRadio.Command = VIPanelControl.ScaleToFitCommand;
		Initialize();
	}

	[DebuggerNonUserCode]
	static FrontPanelAppearanceRibbonBar()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
	}
}
