namespace SDT_PM04.Models
{
    public class Contractor
    {
        public string Name { get; set; }
        public double HoursWorked { get; set; }
        public int NumberOfDependents { get; set; }

        public Contractor(string name, double hoursWorked, int numberOfDependents)
        {
            Name = name;
            HoursWorked = hoursWorked;
            NumberOfDependents = numberOfDependents;
        }
    }
}
