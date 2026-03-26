namespace ConfigAPI.Models
{
    public class FieldConfig
    {
        public int Id { get; set; }
        public string EntityName { get; set; }
        public string FieldName { get; set; }
        public bool IsRequired { get; set; }
        public int MaxLength { get; set; }
        public string Source { get; set; }
    }
}