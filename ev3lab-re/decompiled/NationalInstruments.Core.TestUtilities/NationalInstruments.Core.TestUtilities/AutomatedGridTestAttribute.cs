using System;
using System.Collections.Generic;
using System.Globalization;

namespace NationalInstruments.Core.TestUtilities;

[AttributeUsage(AttributeTargets.Method)]
public class AutomatedGridTestAttribute : Attribute
{
	public Operation Operation { get; private set; }

	public Complexity Complexity { get; private set; }

	public Platform Platform { get; private set; }

	public Target Target { get; private set; }

	public int Version { get; private set; }

	public AutomatedGridTestAttribute(Operation operation, Platform platform, Target target, int version)
		: this(operation, Complexity.None, platform, target, version)
	{
	}

	public AutomatedGridTestAttribute(Operation operation, Complexity complexity, Platform platform, Target target, int version)
	{
		if (!Enum.IsDefined(typeof(Operation), operation))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Operation {0} not defined", new object[1] { operation }));
		}
		if (!Enum.IsDefined(typeof(Complexity), complexity))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Complexity {0} not defined", new object[1] { complexity }));
		}
		if (platform == Platform.None)
		{
			throw new ArgumentException("Platform cannot be non-Platform values.");
		}
		if (target == Target.None)
		{
			throw new ArgumentException("Target cannot be non-Target values.");
		}
		if (version < 1)
		{
			throw new ArgumentOutOfRangeException("version");
		}
		for (int i = 0; i < 32; i++)
		{
			int num = (int)platform & (1 << i);
			if (num != 0 && !Enum.IsDefined(typeof(Platform), num))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Platform is not defined for value \"{0}\"", new object[1] { num }));
			}
		}
		for (int j = 0; j < 32; j++)
		{
			int num2 = (int)target & (1 << j);
			if (num2 != 0 && !Enum.IsDefined(typeof(Target), num2))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Target is not defined for value \"{0}\"", new object[1] { num2 }));
			}
		}
		Operation = operation;
		Complexity = complexity;
		Platform = platform;
		Target = target;
		Version = version;
	}

	public List<string> GetPerformanceTags()
	{
		List<string> list = new List<string>();
		list.Add(OperationToGridTagString());
		if (Complexity != Complexity.None)
		{
			list.Add(ComplexityToGridTagString());
		}
		list.AddRange(PlatformToGridTagStrings());
		list.AddRange(TargetToGridTagStrings());
		return list;
	}

	private string OperationToGridTagString()
	{
		switch (Operation)
		{
		case Operation.LoadVI:
			return "op.load_vi";
		case Operation.FrontPanelBlockDiagramSwitch:
			return "op.switch_fpbd";
		case Operation.DropNodeKeepPace:
			return "op.drop_node_keep_pace";
		case Operation.ClickClickPlaceNodeKeepPace:
			return "op.click_click_place_node_keep_pace";
		case Operation.WireNode:
			return "op.wire_node";
		case Operation.WireNodeFPS:
			return "op.wire_node_fps";
		case Operation.DragMoveElements:
		case Operation.MakeSpace:
			return "op.drag_move_elements";
		case Operation.SwitchRibbonTab:
			return "op.switch_ribbon_tab";
		case Operation.ChangeNodeValue:
			return "op.change_node_value";
		case Operation.RunToExecute:
			return "op.run_to_execute";
		case Operation.OpenPropertiesPane:
			return "op.open_prop_pane";
		case Operation.CreateNewVi:
			return "op.create_new_vi";
		case Operation.SelectDeselectAll:
			return "op.select_deselect_all";
		case Operation.BaseFileIOBenchmark:
			return "op.base_fileio_benchmark";
		case Operation.SaveVI:
			return "op.save_vi";
		case Operation.MoveWiredNodes:
			return "op.move_wired_nodes";
		case Operation.DragMoveElementsKeyboard:
			return "op.drag_move_elements_keyboard";
		case Operation.NoOutput:
			return "op.no_output";
		case Operation.LoadProject:
			return "op.load_project";
		case Operation.DialogLoad:
			return "op.dialog_load";
		case Operation.SwitchToIconEditor:
			return "op.switch_to_icon_editor";
		case Operation.AddFilesToProject:
			return "op.add_files_to_project";
		case Operation.CopyPaste:
			return "op.copy_paste";
		case Operation.ShowAdornment:
			return "op.show_adornment";
		case Operation.ProjectExplorerItemDragAndDrop:
			return "op.project_explorer_item_drag_and_drop";
		default:
			throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "Operation {0} doesn't have a string defined.", new object[1] { Operation }));
		}
	}

	private string ComplexityToGridTagString()
	{
		return Complexity switch
		{
			Complexity.Simple => "complexity.simple", 
			Complexity.Typical => "complexity.typical", 
			Complexity.LargeProject => "complexity.large_project", 
			Complexity.Deep => "complexity.deep", 
			Complexity.Flat => "complexity.flat", 
			Complexity.Arrayed => "complexity.arrayed", 
			_ => throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "Complexity {0} doesn't have a string defined.", new object[1] { Complexity })), 
		};
	}

	private List<string> TargetToGridTagStrings()
	{
		Target target = Target;
		List<string> list = new List<string>();
		if ((target & Target.Desktop) == Target.Desktop)
		{
			list.Add("target.desktop");
			target &= ~Target.Desktop;
		}
		if ((target & Target.Tablet) == Target.Tablet)
		{
			list.Add("target.tablet");
			target &= ~Target.Tablet;
		}
		if (target != Target.None)
		{
			throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "Unhandled target {0} doesn't have a string defined.", new object[1] { target }));
		}
		return list;
	}

	private List<string> PlatformToGridTagStrings()
	{
		Platform platform = Platform;
		List<string> list = new List<string>();
		if ((platform & Platform.WPF) == Platform.WPF)
		{
			list.Add("platform.wpf");
			platform &= ~Platform.WPF;
		}
		if ((platform & Platform.Silverlight) == Platform.Silverlight)
		{
			list.Add("platform.silverlight");
			platform &= ~Platform.Silverlight;
		}
		if ((platform & Platform.SilverlightOutOfBrowser) == Platform.SilverlightOutOfBrowser)
		{
			list.Add("platform.silverlight_oob");
			platform &= ~Platform.SilverlightOutOfBrowser;
		}
		if (platform != Platform.None)
		{
			throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "Unhandled platform {0} doesn't have a string defined.", new object[1] { platform }));
		}
		return list;
	}
}
