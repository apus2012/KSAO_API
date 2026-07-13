namespace KSIA.FormService.DTOs
{
    public class FormDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Version { get; set; } = string.Empty;
        public string StructureJson { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<FormVersionDto> Versions { get; set; } = new();
    }

    public class FormVersionDto
    {
        public int Id { get; set; }
        public int FormId { get; set; }
        public string Version { get; set; } = string.Empty;
        public string StructureJson { get; set; } = string.Empty;
        public string? ChangesDescription { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
    }

    public class FormDataDto
    {
        public int Id { get; set; }
        public int FormId { get; set; }
        public string DataJson { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public FormDto? Form { get; set; }
    }
}