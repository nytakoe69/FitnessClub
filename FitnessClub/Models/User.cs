namespace FitnessClub.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public int RoleId { get; set; }

        public string RoleName
        {
            get
            {
                if (RoleId == 1) return "Администратор";
                if (RoleId == 2) return "Управляющий";
                if (RoleId == 3) return "Тренер";
                return "Неизвестно";
            }
        }
    }
}
