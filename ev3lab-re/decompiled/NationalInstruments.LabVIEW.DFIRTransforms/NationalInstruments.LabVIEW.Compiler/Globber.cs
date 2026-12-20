using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Globber", Justification = "TODO")]
public class Globber
{
	private class BasicAssignClumpsToGlobs : IAssignClumpsToGlobs
	{
		public void AssignClumpsToGlobs(IList<Clump> diagramClumps)
		{
			diagramClumps.VerifyArgumentIsNotNull("diagramClumps");
			foreach (Clump diagramClump in diagramClumps)
			{
				List<Clump> clumpsOfDiagram = diagramClump.ClumpsOfDiagram;
				if (clumpsOfDiagram.Count == 1)
				{
					continue;
				}
				foreach (Clump item in clumpsOfDiagram)
				{
					List<Clump> downstreamClumps = item.DownstreamClumps;
					int index = downstreamClumps.Count - 1;
					if (FindBestClumpForGlob(item, downstreamClumps, out var clumpToMoveToEndIndex))
					{
						clumpToMoveToEndIndex.Verify(clumpToMoveToEndIndex >= 0 && clumpToMoveToEndIndex < downstreamClumps.Count, ExceptionGenerator.InvalidOperation, "clumpToMoveToEndIndex");
						Clump clump = downstreamClumps[clumpToMoveToEndIndex];
						if (item.IsDiagramClump || item.IsLastDiagramShare)
						{
							clump.SharesWithDiagram = true;
							clump.IsLastDiagramShare = true;
							item.IsLastDiagramShare = false;
						}
						Clump clump2 = item;
						if (!clump2.IsDiagramClump && clump2.Owner != null)
						{
							clump2 = clump2.Owner;
						}
						clump.Owner = clump2;
					}
					if (clumpToMoveToEndIndex >= 0)
					{
						clumpToMoveToEndIndex.Verify(clumpToMoveToEndIndex < downstreamClumps.Count, ExceptionGenerator.InvalidOperation, "clumpToMoveToEndIndex");
						Clump clump3 = downstreamClumps[clumpToMoveToEndIndex];
						if (!clump3.IsDiagramClump && downstreamClumps[index] != clump3)
						{
							downstreamClumps[clumpToMoveToEndIndex] = downstreamClumps[index];
							downstreamClumps[index] = clump3;
						}
					}
				}
			}
		}

		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "clump", Justification = "TODO")]
		[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
		private bool FindBestClumpForGlob(Clump clump, IList<Clump> downstreamClumps, out int clumpToMoveToEndIndex)
		{
			int num = 0;
			int num2 = -1;
			int num3 = -1;
			for (int i = 0; i < downstreamClumps.Count; i++)
			{
				Clump clump2 = downstreamClumps[i];
				int num4 = 0;
				bool flag = clump2.Owner == null;
				num4 = clump2.MaxShareableDepth;
				if (flag && num4 > num)
				{
					num2 = i;
					num = num4;
				}
				else
				{
					num3 = i;
				}
			}
			bool result = false;
			if (num > 0)
			{
				result = true;
				clumpToMoveToEndIndex = num2;
			}
			else
			{
				clumpToMoveToEndIndex = num3;
			}
			return result;
		}
	}

	public const string ListOfGlobsAttributeName = "Globber:ListOfGlobs";

	private List<Glob> _globs;

	public static IAssignClumpsToGlobs DefaultAssignClumpsToGlobs => new BasicAssignClumpsToGlobs();

	private Clumper Clumper { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Glob> Globs => _globs;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "clumper", Justification = "TODO")]
	public Globber(Clumper clumper)
	{
		clumper.VerifyArgumentIsNotNull("clumper");
		Clumper = clumper;
		_globs = new List<Glob>();
	}

	public void Glob(IAssignClumpsToGlobs clumpAssigner)
	{
		clumpAssigner.VerifyArgumentIsNotNull("clumpAssigner");
		clumpAssigner.AssignClumpsToGlobs(Clumper.DiagramClumps);
		Clumper.SetClumpIds();
		Clumper.SetClumpParallelBits();
		Clump rootClump = Clumper.RootClump;
		rootClump.Glob = new Glob();
		_globs.Add(rootClump.Glob);
		rootClump.Glob.AddClump(rootClump);
		foreach (Clump diagramClump in Clumper.DiagramClumps)
		{
			foreach (Clump item in diagramClump.ClumpsOfDiagram)
			{
				if (item.Owner != null)
				{
					item.Glob = item.Owner.Glob;
					item.Glob.AddClump(item);
				}
				else
				{
					item.Glob = new Glob();
					_globs.Add(item.Glob);
					item.Glob.AddClump(item);
				}
			}
		}
	}
}
