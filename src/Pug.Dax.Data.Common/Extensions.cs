using Pug.Dax.Models;

namespace Pug.Dax.Data.Common;

public static class RunRequestExtensions
{
	public static IReadOnlyList<string> Validate(this RunRequest request)
	{
		if (request is null)
		{
			throw new RunRequestValidationException("RunRequest is null.");
		}

		ValidateDataUnitDataSources(request.DataSources, request.DataUnits);
		ValidateRelationshipReferences(request.DataUnits, request.DataUnitRelationships);
		return ValidateNoCircularDependencies(request.DataUnits, request.DataUnitRelationships);
	}

	private static void ValidateDataUnitDataSources(
		IReadOnlyCollection<DataSource> dataSources,
		IReadOnlyCollection<DataUnit> dataUnits)
	{
		HashSet<string> dataSourceNames = new (
			dataSources
				.Where(x => !string.IsNullOrWhiteSpace(x.Name))
				.Select(x => x.Name),
			StringComparer.OrdinalIgnoreCase);

		foreach (DataUnit dataUnit in dataUnits)
		{
			if (string.IsNullOrWhiteSpace(dataUnit.DataSource))
			{
				throw new RunRequestValidationException(
					$"DataUnit '{dataUnit.Name ?? "<unnamed>"}' has no DataSource specified.");
			}

			if (!dataSourceNames.Contains(dataUnit.DataSource))
			{
				throw new RunRequestValidationException(
					$"DataUnit '{dataUnit.Name ?? "<unnamed>"}' references unknown DataSource '{dataUnit.DataSource}'.");
			}
		}
	}

	private static void ValidateRelationshipReferences(
		IReadOnlyCollection<DataUnit> dataUnits,
		IReadOnlyCollection<DataUnitRelationship> relationships)
	{
		HashSet<string> dataUnitNames = new (
			dataUnits
				.Where(x => !string.IsNullOrWhiteSpace(x.Name))
				.Select(x => x.Name),
			StringComparer.OrdinalIgnoreCase);

		foreach (DataUnitRelationship relationship in relationships)
		{
			if (!dataUnitNames.Contains(relationship.DataUnit))
			{
				throw new RunRequestValidationException(
					$"DataUnitRelationship references unknown DataUnit '{relationship.DataUnit}'.");
			}

			foreach (DataUnitDependency dependency in relationship.Dependencies)
			{
				if (!dataUnitNames.Contains(dependency.DataUnit))
				{
					throw new RunRequestValidationException(
						$"DataUnit '{relationship.DataUnit}' depends on unknown DataUnit '{dependency.DataUnit}'.");
				}
			}
		}
	}

	private static IReadOnlyList<string> ValidateNoCircularDependencies(
		IReadOnlyCollection<DataUnit> dataUnits,
		IReadOnlyCollection<DataUnitRelationship> relationships)
	{
		string[] allDataUnitNames = dataUnits
									.Where(x => x is not null && !string.IsNullOrWhiteSpace(x.Name))
									.Select(x => x.Name)
									.Distinct(StringComparer.OrdinalIgnoreCase)
									.ToArray();

		Dictionary<string, List<string>> dependentsByDependency = new (StringComparer.OrdinalIgnoreCase);
		Dictionary<string, int> inDegree = new (StringComparer.OrdinalIgnoreCase);

		foreach (string dataUnitName in allDataUnitNames)
		{
			dependentsByDependency[dataUnitName] = [];
			inDegree[dataUnitName] = 0;
		}

		foreach (DataUnitRelationship relationship in relationships)
		{
			string dependent = relationship.DataUnit;

			foreach (DataUnitDependency dependency in relationship.Dependencies ?? [])
			{
				string prerequisite = dependency.DataUnit;
				dependentsByDependency[prerequisite].Add(dependent);
				inDegree[dependent]++;
			}
		}

		Queue<string> queue = new (
			allDataUnitNames.Where(name => inDegree[name] == 0));

		List<string> ordered = new (allDataUnitNames.Length);

		while (queue.Count > 0)
		{
			string current = queue.Dequeue();
			ordered.Add(current);

			foreach (string dependent in dependentsByDependency[current])
			{
				inDegree[dependent]--;

				if (inDegree[dependent] == 0)
				{
					queue.Enqueue(dependent);
				}
			}
		}

		if( ordered.Count == allDataUnitNames.Length ) return ordered;
		
		string[] remaining = inDegree
							.Where(x => x.Value > 0)
							.Select(x => x.Key)
							.OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
							.ToArray();

		throw new RunRequestValidationException(
			$"Circular dependency detected between DataUnits: {string.Join(", ", remaining)}.");

	}

}