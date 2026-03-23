using System.ComponentModel.DataAnnotations;

namespace Pug.Dax.Models;

public record DataSetParameterDefinition
{
	[Required]
	public string Name
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}
	
	public string[] PossibleValues
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}
}