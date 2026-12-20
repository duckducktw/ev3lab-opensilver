using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data.Internal;

internal static class Pipeline
{
	internal static void GuardConnectionIsCycleFree(PipelineTargetPort targetPort, PipelineSourcePort sourcePort)
	{
		HashSet<PipelineStep> visitedTargets = new HashSet<PipelineStep>();
		Queue<PipelineStep> unvisitedTargets = new Queue<PipelineStep>();
		PipelineStep step = sourcePort.Step;
		unvisitedTargets.Enqueue(targetPort.Step);
		while (unvisitedTargets.Count > 0)
		{
			PipelineStep pipelineStep = unvisitedTargets.Dequeue();
			visitedTargets.Add(pipelineStep);
			NIValidation.GuardCondition(!object.ReferenceEquals(step, pipelineStep), "Cannot connect ports because connection will form a cycle.", new object[0]);
			IEnumerable<PipelineStep> items = (from port in pipelineStep.KnownPorts.OfType<PipelineSourcePort>()
				from connection in port.Connections
				let step2 = connection.Step
				where !visitedTargets.Contains(step2) && !unvisitedTargets.Contains(step2)
				select step2).Distinct();
			items.ForEach(unvisitedTargets.Enqueue);
		}
	}

	public static void Validate(PipelineStep target)
	{
		target.GuardParam("target").NotNull().Satisfies(target.Kind.HasFlag(PipelineStepKind.Target), "Expected a {0} step representing the end of a pipeline. Received a step with kind {1}", PipelineStepKind.Target, target.Kind)
			.Satisfies(target.IsActingAsTarget, "{0} step is not acting as a {1} step.", target.Kind, PipelineStepKind.Target);
		Dictionary<PipelineStep, List<PipelinePort>> dictionary = ValidatePipelineDependencies(target);
		foreach (PipelineStep key in dictionary.Keys)
		{
			try
			{
				key.Validate();
			}
			catch (Exception innerException)
			{
				throw new InvalidOperationException("Step failed validation.", innerException);
			}
		}
	}

	private static Dictionary<PipelineStep, List<PipelinePort>> ValidatePipelineDependencies(PipelineStep target)
	{
		Dictionary<PipelineStep, List<PipelinePort>> dictionary = new Dictionary<PipelineStep, List<PipelinePort>>();
		Queue<PipelinePort> queue = new Queue<PipelinePort>();
		(from targetPort in target.KnownPorts.OfType<PipelineTargetPort>()
			where targetPort.IsConnected
			select targetPort).ForEach(queue.Enqueue);
		queue.Count.GuardValue("Target incoming ports").Satisfies(queue.Count > 0, "Target step has no incoming connections to its target ports.", new object[0]);
		while (queue.Count > 0)
		{
			PipelinePort pipelinePort = queue.Dequeue();
			if (!dictionary.ContainsKey(pipelinePort.Step))
			{
				dictionary.Add(pipelinePort.Step, new List<PipelinePort>());
			}
			dictionary[pipelinePort.Step].Add(pipelinePort);
			if (pipelinePort is PipelineTargetPort)
			{
				PipelineTargetPort pipelineTargetPort = pipelinePort.AssertType<PipelineTargetPort>(new string[0]);
				pipelineTargetPort.IsConnected.GuardValue("target port connection").Satisfies(pipelineTargetPort.IsConnected || pipelineTargetPort.Step.IsActingAsSource, "Required Target port {0} on step {1} was not connected.", pipelineTargetPort, pipelineTargetPort.Step);
				pipelineTargetPort.Sources.ForEach(queue.Enqueue);
			}
			else
			{
				PipelineSourcePort pipelineSourcePort = pipelinePort.AssertType<PipelineSourcePort>(new string[0]);
				IEnumerable<PipelineTargetPort> logicalDependencies = pipelineSourcePort.LogicalDependencies;
				logicalDependencies.GuardValue("Source port connections").Satisfies(logicalDependencies.Any() || pipelineSourcePort.Step.Kind.HasFlag(PipelineStepKind.Source), "Only source ports on Source steps do not have logical dependencies.", new object[0]);
				logicalDependencies.ForEach(queue.Enqueue);
			}
		}
		return dictionary;
	}
}
