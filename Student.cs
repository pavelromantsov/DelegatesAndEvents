namespace DelegatesAndEvents
{
    public class Student
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public double AverageGrade { get; set; }
        public override string ToString() =>
            $"{Name} (возраст: {Age}, средний балл: {AverageGrade:F2})";
    }
}
