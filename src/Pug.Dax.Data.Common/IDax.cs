
using Pug.Dax.Models;
using static System.String;

namespace G1.Reporting.Data.Common;

public interface IDax
{
	Task RegisterAsync( DataUnitDefinition dataUnitDefinition );

	Task<IEnumerable<DataUnitDefinition>> GetAvailableDataAsync();
}