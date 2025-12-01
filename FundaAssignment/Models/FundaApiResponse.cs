namespace FundaAssignment.Models;

/// <summary>
/// Represents the JSON response from the Funda API
/// </summary>
public class FundaApiResponse
{
    public Paging? Paging { get; set; }
    public List<Object>? Objects { get; set; }
}

public class Paging
{
    public int AantalPaginas { get; set; }
    public int HuidigePagina { get; set; }
}

public class Object
{
    public int? MakelaarId { get; set; }
    public string? MakelaarNaam { get; set; }
}
