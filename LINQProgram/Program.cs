using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.WebSockets;
using System.Text.RegularExpressions;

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
                new Student() {Id = 3, Name = "C" },
                new Student() {Id = 4, Name = "D", AddressId = 3 },
                new Student() {Id = 5, Name = "E", AddressId = 5 }
            };

            List<Address> address = new()
            {
                new Address() { Id = 1, AddressLine = "A address" },
                new Address() { Id = 2, AddressLine = "B address" },
                new Address() { Id = 3, AddressLine = "D address" },
            };

            // Left Join
            // In this join all data from first data source is returned, regardless of whether it has any related data in second data source.
            // If for few (or all) records data is not available in second data source then null value is returned for second data source.

            var qs = (from std in students
                     join add in address 
                     on std.AddressId equals add.Id into stdAddress
                     from studentAddress in stdAddress.DefaultIfEmpty()
                     select new
                     {
                         std, studentAddress
                     }).ToList();

            var qs1 = (from std in students
                      join add in address
                      on std.AddressId equals add.Id into stdAddress
                      from studentAddress in stdAddress.DefaultIfEmpty()
                      select new
                      {
                          StudentName = std.Name,
                          StudentAddress = studentAddress != null ? studentAddress.AddressLine : "No Address"
                      }).ToList();

            var ms = students.GroupJoin(address, std => std.AddressId, add => add.Id,
                (std, add) => new {std, add})
                .SelectMany(x => x.add.DefaultIfEmpty(), (studentData, addressData) => new { studentData.std, addressData}).ToList();


            Console.ReadLine();
        }
    }
}