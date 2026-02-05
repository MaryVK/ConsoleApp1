using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;


// все атрибуты  -  аннотации

namespace ConsoleApp1.Entities
{
    [PrimaryKey(nameof(Id))]
    [Index(nameof(Email), IsUnique = true)]
    public class Teacher
    {
        public int Id { get; set; }

        [Required(AllowEmptyStrings = false)]  // ограничение, в это поле нельзя добавить пустую строку
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        [MaxLength(200)]

        public string Email { get; set; } = null!;
        [Column("Teacher Salary")]
        public decimal Salary { get; set; }

        public List<Subject> Subjects { get; set; }
    }
}
