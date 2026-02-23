namespace ITAssetTracker.Models;

public class Assignment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    
    public Guid EquipmentId { get; set; }
    public Equipment? Equipment { get; set; }
    
    public DateTime DataEmprestimo { get; set; } = DateTime.UtcNow;
    public DateTime? DataDevolucao { get; set; }
}