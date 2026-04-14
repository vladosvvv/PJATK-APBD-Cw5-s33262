using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var reservations = DataStore.Reservations.AsEnumerable();

        if (date.HasValue)
            reservations = reservations.Where(r => r.Date == date.Value);

        if (!string.IsNullOrWhiteSpace(status))
            reservations = reservations.Where(r => r.Status.ToLower() == status.ToLower());

        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value);

        return Ok(reservations);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation == null)
            return NotFound();

        return Ok(reservation);
    }

    [HttpPost]
    public IActionResult Add([FromBody] Reservation reservation)
    {
        if (reservation.EndTime <= reservation.StartTime)
            return BadRequest("EndTime musi być późniejsze niż StartTime.");

        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);

        if (room == null)
            return NotFound("Sala nie istnieje.");

        if (!room.IsActive)
            return Conflict("Nie można dodać rezerwacji do nieaktywnej sali.");

        var conflict = DataStore.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            reservation.StartTime < r.EndTime &&
            reservation.EndTime > r.StartTime);

        if (conflict)
            return Conflict("Rezerwacja koliduje czasowo z istniejącą rezerwacją.");

        reservation.Id = DataStore.Reservations.Count == 0 ? 1 : DataStore.Reservations.Max(r => r.Id) + 1;
        DataStore.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Reservation updatedReservation)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation == null)
            return NotFound();

        if (updatedReservation.EndTime <= updatedReservation.StartTime)
            return BadRequest("EndTime musi być późniejsze niż StartTime.");

        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == updatedReservation.RoomId);

        if (room == null)
            return NotFound("Sala nie istnieje.");

        if (!room.IsActive)
            return Conflict("Nie można dodać rezerwacji do nieaktywnej sali.");

        var conflict = DataStore.Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == updatedReservation.RoomId &&
            r.Date == updatedReservation.Date &&
            updatedReservation.StartTime < r.EndTime &&
            updatedReservation.EndTime > r.StartTime);

        if (conflict)
            return Conflict("Rezerwacja koliduje czasowo z istniejącą rezerwacją.");

        reservation.RoomId = updatedReservation.RoomId;
        reservation.OrganizerName = updatedReservation.OrganizerName;
        reservation.Topic = updatedReservation.Topic;
        reservation.Date = updatedReservation.Date;
        reservation.StartTime = updatedReservation.StartTime;
        reservation.EndTime = updatedReservation.EndTime;
        reservation.Status = updatedReservation.Status;

        return Ok(reservation);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation == null)
            return NotFound();

        DataStore.Reservations.Remove(reservation);

        return NoContent();
    }
}