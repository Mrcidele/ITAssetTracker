using ITAssetTracker.Data;
using ITAssetTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTracker.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AssignmentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public AssignmentsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<Assignment>> EmprestarEquipamento(Guid employeeId, Guid equipmentId)
    {
        var equipment = await _context.Equipments.FindAsync(equipmentId);
        if (equipment == null) return NotFound("Equipamento não encontrado.");

        var employee = await _context.Employees.FindAsync(employeeId);
        if (employee == null) return NotFound("Funcionário não encontrado.");

        if (equipment.Status != EquipmentStatus.Disponivel)
            return BadRequest("O equipamento não está disponível para empréstimo.");

        var assignment = new Assignment
        {
            EmployeeId = employeeId,
            EquipmentId = equipmentId
        };

        equipment.Status = EquipmentStatus.EmUso;

        _context.Assignments.Add(assignment);
        await _context.SaveChangesAsync();

        return Ok(assignment);
    }

    [HttpPut("{id}/return")]
    public async Task<IActionResult> DevolverEquipamento(Guid id)
    {
        var assignment = await _context.Assignments
            .Include(a => a.Equipment)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (assignment == null) return NotFound("Empréstimo não encontrado.");
        if (assignment.DataDevolucao != null) return BadRequest("Este equipamento já foi devolvido.");

        assignment.DataDevolucao = DateTime.UtcNow;
        if (assignment.Equipment != null)
        {
            assignment.Equipment.Status = EquipmentStatus.Disponivel;
        }

        await _context.SaveChangesAsync();

        return NoContent(); 
    }
}