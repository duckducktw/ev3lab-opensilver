using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

public partial class DesignerPaletteHolder : UserControl, IWeakEventListener
{
	private bool _handlersInstalled;

	private readonly Dictionary<string, DesignerPalette> _paletteMap;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private string _currentPaletteName;

	private DesignerEditControl _activeDesigner;

	private DesignerPalette _activePalette;







	private ICompositionHost Host { get; set; }

	public DesignerPaletteOptions Options { get; private set; }

	public DesignerPalette ActivePalette
	{
		get
		{
			return _activePalette;
		}
		set
		{
			if (_activePalette != value)
			{
				_activePalette = value;
				if (ActivePaletteChanged != null)
				{
					ActivePaletteChanged(this, EventArgs.Empty);
				}
			}
		}
	}

	public DesignerPalette this[string paletteName]
	{
		get
		{
			if (_paletteMap.ContainsKey(paletteName))
			{
				return _paletteMap[paletteName];
			}
			return null;
		}
	}

	private DesignerEditControl ActiveDesigner
	{
		get
		{
			return _activeDesigner;
		}
		set
		{
			if (_activeDesigner != value)
			{
				if (_activeDesigner != null)
				{
					PropertyChangedEventManager.RemoveListener(_activeDesigner, this, string.Empty);
				}
				_activeDesigner = value;
				OnActiveDesignerChanged();
				if (_activeDesigner != null)
				{
					PropertyChangedEventManager.AddListener(_activeDesigner, this, string.Empty);
				}
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler ActivePaletteChanged;

	public DesignerPaletteHolder()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += OnLoaded;
		_paletteMap = new Dictionary<string, DesignerPalette>();
		InitializeComponent();
		Options = new DesignerPaletteOptions();
	}

	public DesignerPalette CreatePalette(DesignerEditControl editControl)
	{
		DesignerPalette designerPalette = null;
		if (editControl != null)
		{
			string text = ((DependencyObject)editControl).GetValue(DesignerEditControl.PaletteNameProperty) as string;
			if (!string.IsNullOrEmpty(text) && !_paletteMap.ContainsKey(text))
			{
				designerPalette = Host.CompositionContainer.GetExportedValue<DesignerPaletteController>().CreatePalette(editControl);
				if (designerPalette != null)
				{
					designerPalette.Options = Options;
					_paletteMap.Add(designerPalette.PaletteName, designerPalette);
					DependencyObject parent = ((FrameworkElement)designerPalette).Parent;
					Panel val = (Panel)(object)((parent is Panel) ? parent : null);
					if (val != null)
					{
						DesignerPaletteHolder designerPaletteHolder = ((FrameworkElement)val).Parent as DesignerPaletteHolder;
						if (designerPaletteHolder != null && !((object)this).Equals((object?)designerPaletteHolder))
						{
							((PresentationFrameworkCollection<UIElement>)(object)((Panel)SpotForPalettes).Children).Add((UIElement)(object)designerPalette);
						}
						else if (designerPaletteHolder != null && ((object)this).Equals((object?)designerPaletteHolder))
						{
							((PresentationFrameworkCollection<UIElement>)(object)val.Children).Remove((UIElement)(object)designerPalette);
						}
					}
				}
			}
		}
		ActivatePalette(editControl);
		return designerPalette;
	}

	public void ActivatePalette(DesignerEditControl editControl)
	{
		if (editControl != null)
		{
			string paletteName = editControl.PaletteName;
			ActivatePalette(paletteName);
		}
		else
		{
			ActivatePalette(string.Empty);
		}
	}

	public void ActivatePalette(string name)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		DesignerPalette designerPalette = null;
		if (!string.IsNullOrEmpty(name) && _paletteMap.ContainsKey(name))
		{
			designerPalette = _paletteMap[name];
		}
		if (ActivePalette == designerPalette)
		{
			return;
		}
		foreach (DesignerPalette item in ((IEnumerable)((Panel)SpotForPalettes).Children).OfType<DesignerPalette>())
		{
			if ((int)((UIElement)item).Visibility != 1 && item != designerPalette)
			{
				((UIElement)item).Visibility = (Visibility)1;
			}
		}
		ActivePalette = designerPalette;
		if (ActivePalette != null)
		{
			if (!((PresentationFrameworkCollection<UIElement>)(object)((Panel)SpotForPalettes).Children).Contains((UIElement)(object)ActivePalette))
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)SpotForPalettes).Children).Add((UIElement)(object)ActivePalette);
			}
			if ((int)((UIElement)ActivePalette).Visibility != 0)
			{
				((UIElement)ActivePalette).Visibility = (Visibility)0;
			}
		}
		_currentPaletteName = name;
	}

	internal bool ContainsPalette(string paletteName)
	{
		return _paletteMap.ContainsKey(paletteName);
	}

	private void OnActiveDesignerChanged()
	{
		DesignerEditControl designerEditControl = ActiveDesigner;
		UpdateNoPaletteText(designerEditControl);
		bool flag = true;
		if (designerEditControl != null)
		{
			if (designerEditControl.ActiveTool is IDesignerTool { IsModalTool: not false })
			{
				flag = false;
			}
			if (PlacementTool.GetPlacementTool((FrameworkElement)(object)designerEditControl) == null && !(designerEditControl.ActiveTool is IPlacementTool))
			{
				designerEditControl = null;
			}
		}
		if (flag)
		{
			CreatePalette(designerEditControl);
		}
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		if (!_handlersInstalled)
		{
			Host = ((DependencyObject)(object)this).GetHost();
			IUserInterface userInterface = ((DependencyObject)(object)this).GetUserInterface();
			if (userInterface != null)
			{
				userInterface.ActiveEditorChanged += HandleActiveEditorChanged;
				userInterface.ActiveDocumentChanged += HandleActiveDocumentChanged;
				_handlersInstalled = true;
				ActiveDesigner = DesignerEditControl.GetActiveDesigner((DependencyObject)(object)this);
			}
		}
	}

	private void HandleActiveDocumentChanged(object sender, ActiveDocumentChangedArgs e)
	{
		ActiveDesigner = DesignerEditControl.GetActiveDesigner((DependencyObject)(object)this);
	}

	private void HandleActiveEditorChanged(object sender, ActiveEditorChangedArgs e)
	{
		ActiveDesigner = DesignerEditControl.GetActiveDesigner((DependencyObject)(object)this);
	}

	private void UpdateNoPaletteText(DesignerEditControl editor)
	{
		Document document = null;
		bool flag = false;
		IDesignerTool designerTool = null;
		if (editor != null)
		{
			designerTool = editor.ActiveTool as IDesignerTool;
			if (PlacementTool.GetPlacementTool((FrameworkElement)(object)editor) != null || editor.ActiveTool is IPlacementTool)
			{
				flag = true;
			}
			document = Document.GetDocument((DependencyObject)(object)editor);
		}
		if (designerTool != null && designerTool.IsModalTool)
		{
			return;
		}
		((UIElement)_noEditorText).Visibility = (Visibility)1;
		((UIElement)_noPaletteForDocument).Visibility = (Visibility)1;
		((UIElement)_noPlacementText).Visibility = (Visibility)1;
		((UIElement)_noActiveDocumentText).Visibility = (Visibility)1;
		if (editor != null)
		{
		}
		if (editor != null && !flag)
		{
			((UIElement)_noPlacementText).Visibility = (Visibility)0;
		}
		if (editor == null && document != null)
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			if (editSite != null && editSite.ActiveEditors.Count() > 1)
			{
				((UIElement)_noEditorText).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)_noPaletteForDocument).Visibility = (Visibility)0;
			}
		}
		if (editor == null && document == null)
		{
			((UIElement)_noActiveDocumentText).Visibility = (Visibility)0;
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "ActiveTool")
			{
				OnActiveDesignerChanged();
			}
		}
		return true;
	}

}
