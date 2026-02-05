namespace ConsoleApp1.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime BirthDate { get; set; }
        public decimal? Schoolarship { get; set; }

        public AttendanceForm AttendanceForm { get; set; }
        public DateTime RegistrationDT { get; set; }   //  дата и время регистрации 


        //  навигационные особенности - создать связь между таблицами , между Entities
        public int GroupId { get; set; }     
        public Group Group { get; set; } = null!;   // CTRL + . 

        public StudentPassport Passport = new StudentPassport();


        public override string ToString()
        {
            return
                $"{Id}. {LastName}. {Email}. {BirthDate:d}";
        }
    }

    public enum AttendanceForm
    {
        Offline, Online, Hybrid
    }
}
