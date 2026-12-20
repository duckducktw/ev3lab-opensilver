using System.Runtime.CompilerServices;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public class WizardData
{
	public CreateSubVIFromSelectionValidationIssueResponse UserResponse { get; set; }

	public Document NewDocument { get; set; }

	public Diagram DiagramToOwnNewSubVICall { get; set; }

	public IActiveTransaction OriginalDiagramTopLevelTransaction { get; set; }

	public Point NewSubVIPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public WizardData(CreateSubVIFromSelectionValidationIssueResponse userResponse, Document newDocument, Diagram diagramToOwnNewSubVICall, IActiveTransaction originalDiagramTopLevelTransaction, Point newSubVIPosition)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UserResponse = userResponse;
		NewDocument = newDocument;
		DiagramToOwnNewSubVICall = diagramToOwnNewSubVICall;
		OriginalDiagramTopLevelTransaction = originalDiagramTopLevelTransaction;
		NewSubVIPosition = newSubVIPosition;
	}
}
