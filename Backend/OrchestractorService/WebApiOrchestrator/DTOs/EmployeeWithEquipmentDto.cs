namespace WebApiOrchestrator.DTOs
{
    public class EmployeeWithEquipmentDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public List<EquipmentDto> Equipments { get; set; } = [];

    }
}
