using System;
using System.Collections.Generic;

namespace FitnessClub.Models
{
    public static class AppData
    {
        public static List<Client> Clients { get; set; } = new List<Client>();
        public static List<MembershipType> MembershipTypes { get; set; } = new List<MembershipType>();
        public static List<Membership> Memberships { get; set; } = new List<Membership>();
        public static List<Visit> Visits { get; set; } = new List<Visit>();
        public static List<User> Users { get; set; } = new List<User>();
        public static List<Trainer> Trainers { get; set; } = new List<Trainer>();
        public static List<WorkoutType> WorkoutTypes { get; set; } = new List<WorkoutType>();
        public static List<WorkoutSchedule> Schedules { get; set; } = new List<WorkoutSchedule>();

        public static User CurrentUser { get; set; }

        // Конструктор статический - заполняем тестовыми данными
        static AppData()
        {
            // ПОЛЬЗОВАТЕЛИ
            Users.Add(new User { Id = 1, Login = "admin", Password = "12", FullName = "Администратор", RoleId = 1 });
            Users.Add(new User { Id = 2, Login = "manager", Password = "12", FullName = "Иванов Иван", RoleId = 2 });
            Users.Add(new User { Id = 3, Login = "trainer", Password = "12", FullName = "Петров Петр", RoleId = 3 });

            // ТИПЫ АБОНЕМЕНТОВ
            MembershipTypes.Add(new MembershipType { Id = 1, Name = "Месячный безлимит", DurationDays = 30, VisitsCount = 0, Price = 3000 });
            MembershipTypes.Add(new MembershipType { Id = 2, Name = "Годовой безлимит", DurationDays = 365, VisitsCount = 0, Price = 30000 });
            MembershipTypes.Add(new MembershipType { Id = 3, Name = "10 занятий", DurationDays = 60, VisitsCount = 10, Price = 2500 });

            // КЛИЕНТЫ
            Clients.Add(new Client
            {
                Id = 1,
                FullName = "Сидоров Алексей",
                Phone = "+7 (999) 123-45-67",
                Email = "alex@mail.ru",
                BirthDate = new DateTime(1990, 5, 15),
                RegistrationDate = DateTime.Now.AddMonths(-2),
                Notes = "Постоянный клиент"
            });

            Clients.Add(new Client
            {
                Id = 2,
                FullName = "Иванова Мария",
                Phone = "+7 (999) 765-43-21",
                Email = "maria@mail.ru",
                BirthDate = new DateTime(1995, 10, 20),
                RegistrationDate = DateTime.Now.AddMonths(-1),
                Notes = "Ходит на йогу"
            });

            // АБОНЕМЕНТЫ
            Memberships.Add(new Membership
            {
                Id = 1,
                ClientId = 1,
                MembershipTypeId = 1,
                StartDate = DateTime.Now.AddMonths(-1),
                EndDate = DateTime.Now.AddDays(20),
                StatusId = 1,
                Price = 3000,
                Client = Clients[0],          // ← добавить
                MembershipType = MembershipTypes[0] // ← добавить
            });

            Memberships.Add(new Membership
            {
                Id = 2,
                ClientId = 2,
                MembershipTypeId = 3,
                StartDate = DateTime.Now.AddDays(-10),
                EndDate = DateTime.Now.AddDays(50),
                StatusId = 1,
                Price = 2500,
                Client = Clients[1],          // ← добавить
                MembershipType = MembershipTypes[2] // ← добавить
            });

            // ПОСЕЩЕНИЯ
            Visits.Add(new Visit
            {
                Id = 1,
                ClientId = 1,
                VisitTime = DateTime.Now.AddDays(-2),
                MembershipId = 1,
                Client = Clients[0]  // ← добавляем ссылку на клиента
            });

            Visits.Add(new Visit
            {
                Id = 2,
                ClientId = 1,
                VisitTime = DateTime.Now.AddDays(-1),
                MembershipId = 1,
                Client = Clients[0]  // ← добавляем ссылку на клиента

            });
            // ТРЕНЕРЫ
Trainers.Add(new Trainer
{
    Id = 1,
    FullName = "Петров Петр",
    Specialization = "Силовые тренировки",
    Phone = "+7 (999) 111-22-33",
    Email = "petrov@fitness.ru"
});

            Trainers.Add(new Trainer
            {
                Id = 2,
                FullName = "Смирнова Анна",
                Specialization = "Йога",
                Phone = "+7 (999) 444-55-66",
                Email = "smirnova@fitness.ru"
            });

            // ТИПЫ ТРЕНИРОВОК
            WorkoutTypes.Add(new WorkoutType
            {
                Id = 1,
                Name = "Йога",
                Description = "Расслабляющая практика",
                DurationMinutes = 60
            });

            WorkoutTypes.Add(new WorkoutType
            {
                Id = 2,
                Name = "Силовая",
                Description = "Тренировка с отягощениями",
                DurationMinutes = 50
            });

            WorkoutTypes.Add(new WorkoutType
            {
                Id = 3,
                Name = "Пилатес",
                Description = "Укрепление мышц кора",
                DurationMinutes = 55
            });

            // РАСПИСАНИЕ
            Schedules.Add(new WorkoutSchedule
            {
                Id = 1,
                WorkoutTypeId = 1,
                TrainerId = 2,
                StartTime = DateTime.Today.AddHours(10), // сегодня в 10:00
                EndTime = DateTime.Today.AddHours(11),   // сегодня в 11:00
                MaxParticipants = 15,
                RoomNumber = 101,
                WorkoutType = WorkoutTypes[0],
                Trainer = Trainers[1]
            });

            Schedules.Add(new WorkoutSchedule
            {
                Id = 2,
                WorkoutTypeId = 2,
                TrainerId = 1,
                StartTime = DateTime.Today.AddHours(18), // сегодня в 18:00
                EndTime = DateTime.Today.AddHours(19),   // сегодня в 19:00
                MaxParticipants = 20,
                RoomNumber = 102,
                WorkoutType = WorkoutTypes[1],
                Trainer = Trainers[0]
            });

            Schedules.Add(new WorkoutSchedule
            {
                Id = 3,
                WorkoutTypeId = 3,
                TrainerId = 2,
                StartTime = DateTime.Today.AddDays(1).AddHours(9), // завтра в 9:00
                EndTime = DateTime.Today.AddDays(1).AddHours(10),  // завтра в 10:00
                MaxParticipants = 12,
                RoomNumber = 101,
                WorkoutType = WorkoutTypes[2],
                Trainer = Trainers[1]
            });
        }
    }
}

