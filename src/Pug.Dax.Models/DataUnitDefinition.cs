
using System.ComponentModel.DataAnnotations;
using static System.String;

namespace Pug.Dax.Models;

public record DataUnitDefinition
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
	
	[Required( AllowEmptyStrings = true)]
	public string Description
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}

	[Required]
	public DataSource Source
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}
	
	public DataSetParameterDefinition[] Parameters
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}

	public string[][] RequiredParametersGroups
	{
		get;
#if NET6_0_OR_GREATER
		init;
#else
		set;
#endif
	}
}