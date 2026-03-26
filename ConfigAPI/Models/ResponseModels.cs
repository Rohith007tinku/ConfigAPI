public class EntityResponse
{
    public string EntityName { get; set; }
    public List<FieldResponse> Fields { get; set; }
}

public class FieldResponse
{
    public string Field { get; set; }
    public bool IsRequired { get; set; }
    public int MaxLength { get; set; }
    public string Source { get; set; }
}