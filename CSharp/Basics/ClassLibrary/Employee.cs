namespace Classes
{
    public class Employee : ICloneable
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Position { get; set; }
        public string? Location { get; set; }

        public object Clone() 
        {
            return new Employee() 
            { 
                Id = this.Id, Name = this.Name, Position = this.Position, Location = this.Location 
            };
        }
        public override string? ToString()
        {
            return $"Id: {Id}. Name: {Name}. Position: {Position}. Location: {Location}";
        }
    }
}
