using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using NationalInstruments.Composition;

[assembly: NeutralResourcesLanguage("en")]
[assembly: ComVisible(false)]
[assembly: InternalsVisibleTo("NationalInstruments.Shell.PF.Tests")]
[assembly: InternalsVisibleTo("NationalInstruments.SourceModel.TestUtilities")]
[assembly: AssemblyConfiguration("Release Build")]
[assembly: SuppressMessage("Microsoft.Naming", "CA1701:ResourceStringCompoundWordsShouldBeCasedCorrectly", MessageId = "Filename", Scope = "resource", Target = "NationalInstruments.Shell.Resources.MultipleSaveAsDialog.resources", Justification = "TODO")]
[assembly: AssemblyCompany("National Instruments")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRA013:AssembliesHaveTitle", Justification = "TODO")]
[assembly: ParticipatesInComposition]
[assembly: SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Scope = "type", Target = "NationalInstruments.PropertyEditing.Design.TypeBasedPropertyEditors", Justification = "This is designer generated code")]
[assembly: SuppressMessage("Microsoft.Design", "CA2210:AssembliesShouldHaveValidStrongNames", Justification = "Removing strong name to stay consistant with WPF versions")]
[assembly: SuppressMessage("Microsoft.Design", "CA1014:MarkAssembliesWithClsCompliant", Justification = "This project will never be visial outside of National Instruments and will probably only be used in C# projects.")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRN001:ThereIsOnlyOneRestrictedNamespace", Scope = "namespace", Target = "NationalInstruments.Shell.Restricted", Justification = "TODO")]
[assembly: SuppressMessage("Microsoft.Design", "CA1020:AvoidNamespacesWithFewTypes", Scope = "namespace", Target = "NationalInstruments.Shell.Extensions", Justification = "TODO")]
[assembly: AssemblyCopyright("Copyright (C) National Instruments 2020.  All Rights Reserved.")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRA008:AssembliesHaveDefaultAlias", Justification = "TODO")]
[assembly: SuppressMessage("Microsoft.Design", "CA1020:AvoidNamespacesWithFewTypes", Scope = "namespace", Target = "NationalInstruments.Shell.Restricted", Justification = "TODO")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRA009:AssembliesHaveDescription", Justification = "TODO")]
[assembly: SuppressMessage("Microsoft.Design", "CA1020:AvoidNamespacesWithFewTypes", Scope = "namespace", Target = "XamlGeneratedNamespace")]
[assembly: SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Scope = "type", Target = "XamlGeneratedNamespace.GeneratedInternalTypeHelper")]
[assembly: AssemblyFileVersion("1.0.10317.5")]
[assembly: AssemblyVersion("1.0.2.0")]
