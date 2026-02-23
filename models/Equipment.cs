namespace ITAssetTracker.Models;

public class Equipment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string NumeroSerie { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public EquipmentStatus Status { get; set; } = EquipmentStatus.Disponivel;
}