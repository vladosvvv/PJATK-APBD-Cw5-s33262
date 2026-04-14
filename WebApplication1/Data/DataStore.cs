using WebApplication1.Models;

namespace WebApplication1.Data;

public static class DataStore
{
    public static List<Room> Rooms =
    [
        new Room
        {
            Id = 1,
            Name = "Sala A101",
            BuildingCode = "A",
            Floor = 1,
            Capacity = 20,
            HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 2,
            Name = "Sala A202",
            BuildingCode = "A",
            Floor = 2,
            Capacity = 30,
            HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 3,
            Name = "Lab B105",
            BuildingCode = "B",
            Floor = 1,
            Capacity = 16,
            HasProjector = false,
            IsActive = true
        },
        new Room
        {
            Id = 4,
            Name = "Sala B204",
            BuildingCode = "B",
            Floor = 2,
            Capacity = 24,
            HasProjector = true,
            IsActive = false
        },
        new Room
        {
            Id = 5,
            Name = "Sala C301",
            BuildingCode = "C",
            Floor = 3,
            Capacity = 40,
            HasProjector = true,
            IsActive = true
        }
    ];

    public static List<Reservation> Reservations =
    [
        new Reservation
        {
            Id = 1,
            RoomId = 1,
            OrganizerName = "Anna Kowalska",
            Topic = "Warsztaty HTTP",
            Date = new DateOnly(2026, 5, 10),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(11, 0),
            Status = "confirmed"
        },
        new Reservation
        {
            Id = 2,
            RoomId = 2,
            OrganizerName = "Piotr Nowak",
            Topic = "Konsultacje REST",
            Date = new DateOnly(2026, 5, 10),
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(12, 30),
            Status = "planned"
        },
        new Reservation
        {
            Id = 3,
            RoomId = 3,
            OrganizerName = "Maria Wisniewska",
            Topic = "Postman",
            Date = new DateOnly(2026, 5, 11),
            StartTime = new TimeOnly(8, 30),
            EndTime = new TimeOnly(10, 0),
            Status = "confirmed"
        },
        new Reservation
        {
            Id = 4,
            RoomId = 5,
            OrganizerName = "Ewa Malinowska",
            Topic = "ASP.NET Core",
            Date = new DateOnly(2026, 5, 12),
            StartTime = new TimeOnly(14, 0),
            EndTime = new TimeOnly(16, 0),
            Status = "confirmed"
        }
    ];
}