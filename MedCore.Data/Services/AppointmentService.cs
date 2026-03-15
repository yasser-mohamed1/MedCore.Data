using MedCore.Data.Data;
using MedCore.Data.Enums;
using MedCore.Data.Models;
using MedCore.Data.Queries;
using Microsoft.EntityFrameworkCore;

namespace MedCore.Data.Services;

public class AppointmentService
{
    private readonly MedCoreDbContext _context;

    public AppointmentService(MedCoreDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, string Message, DateTime? NextAvailableSlot)> BookAppointmentAsync(
        int patientId, int doctorScheduleId, CancellationToken cancellationToken = default)
    {
        var schedule = await _context.Schedules
            .FirstOrDefaultAsync(s => s.Id == doctorScheduleId, cancellationToken);

        if (schedule == null)
            return (false, "Schedule not found.", null);

        if (schedule.IsBooked)
            return (false, "Schedule is already booked.", null);

        var appointment = new Appointment
        {
            PatientId = patientId,
            ScheduleId = doctorScheduleId,
            Status = AppointmentStatus.Pending
        };

        schedule.IsBooked = true;
        
        _context.Appointments.Add(appointment);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return (true, "Appointment booked successfully.", null);
        }
        catch (Exception ex) when (ex is DbUpdateConcurrencyException || ex is DbUpdateException)
        {
            // Concurrency conflict or unique constraint (already booked) occurred!
            var nextSlot = CompiledQueries.GetAvailableSlotsByDoctor(_context, schedule.DoctorId)
                .FirstOrDefault();

            return (false, 
                "The selected slot was just booked by another user.", 
                nextSlot?.StartTime);
        }
    }

    public async Task<(bool Success, string Message)> CancelAppointmentAsync(
        int appointmentId, string reason, CancellationToken cancellationToken = default)
    {
        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var appointment = await _context.Appointments
                .Include(a => a.DoctorSchedule)
                .FirstOrDefaultAsync(a => a.Id == appointmentId, cancellationToken);

            if (appointment == null)
                return (false, "Appointment not found.");

            if (appointment.Status == AppointmentStatus.Cancelled)
                return (false, "Appointment is already cancelled.");

            appointment.Status = AppointmentStatus.Cancelled;
            appointment.CancellationReason = reason;

            if (appointment.DoctorSchedule != null)
            {
                appointment.DoctorSchedule.IsBooked = false;
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return (true, "Appointment cancelled successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return (false, $"An error occurred during cancellation: {ex.Message}");
        }
    }
}
