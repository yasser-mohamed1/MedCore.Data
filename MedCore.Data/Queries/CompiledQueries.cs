using MedCore.Data.Data;
using MedCore.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MedCore.Data.Queries;

public static class CompiledQueries
{
    public static IEnumerable<DoctorSchedule> GetAvailableSlotsByDoctor(MedCoreDbContext context, int doctorId)
    {
        return context.Schedules
            .AsNoTracking()
            .Where(s => s.DoctorId == doctorId && s.IsBooked == false)
            .OrderBy(s => s.StartTime);
    }

    public static IEnumerable<Appointment> GetAppointmentsByPatient(MedCoreDbContext context, int patientId)
    {
        return context.Appointments
            .AsNoTracking()
            .Include(a => a.DoctorSchedule)
            .ThenInclude(s => s.Doctor)
            .Where(a => a.PatientId == patientId)
            .OrderByDescending(a => a.DoctorSchedule.StartTime);
    }

    public static IEnumerable<Doctor> GetDoctorsBySpecialty(MedCoreDbContext context, int specialtyId)
    {
        return context.Doctors
            .AsNoTracking()
            .Where(d => d.SpecialtyId == specialtyId)
            .OrderBy(d => d.FullName);
    }
}
