using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public delegate void CreateSubVIExecutionComplete(CreateSubVIFromSelectionResult result, Document newDocument, MethodCall newMethodCall);
