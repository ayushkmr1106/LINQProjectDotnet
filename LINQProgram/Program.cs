namespace LINQProgram
{
    class Program
    {
        static void Main(string[] args)
        {

            // Join Operations
            // A Join of two data sourrces is the association of objects in one data source with objects that share a common attribute in another data source.

            List<Student> students = new()
            {
                new Student() {Id = 1, Name = "A", AddressId = 1 },
                new Student() {Id = 2, Name = "B", AddressId = 2 },
                new Student() {Id = 3, Name = "C"},
                new Student() {Id = 4, Name = "D", AddressId = 3 },
                new Student() {Id = 5, Name = "E", AddressId = 5 }
            };

            List<Address> addresses = new()
            {
                new Address() { Id = 1, AddressLine = "A address" },
                new Address() { Id = 2, AddressLine = "B address" },
                new Address() { Id = 3, AddressLine = "C address" },
            };

            // Left Join/Left Outer Join
            // In this join all data from first data source is returned, regardless of whether it has any related data in second data source.

            var qs = (from std in students
                      join adr in addresses 
                      on std.AddressId equals adr.Id into stdAddress
                      from studentAddress in stdAddress.DefaultIfEmpty()
                      select new { std, studentAddress }).ToList();
            
            Console.ReadLine();
        }
    }
}