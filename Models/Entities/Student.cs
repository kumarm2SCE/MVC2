using System.Diagnostics.CodeAnalysis;

namespace MVC2.Models.Entities
{
    public class Student
    {
        public Guid Id { get; set; }
        public  string Name { get; set; } 
        public string email {  get; set; }

        public string Phone {  get; set; }
        public bool Subscribed {  get; set; }
    }
}
