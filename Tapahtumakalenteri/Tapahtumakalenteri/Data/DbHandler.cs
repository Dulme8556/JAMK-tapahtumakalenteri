using Microsoft.Data.SqlClient;
using System;
using Tapahtumakalenteri.Models;
using static System.Net.Mime.MediaTypeNames;

namespace Tapahtumakalenteri.Data
{
    public class DbHandler
    {
        string db;
        SqlConnection dbYhteys = new();

        public DbHandler()
        {
            db = "Data Source = kalenteridb.database.windows.net; Initial Catalog = kalenteriDb; User ID = Niklas; Password = Estola1!; Connect Timeout = 30; Encrypt = True; Trust Server Certificate = False; Application Intent = ReadWrite; Multi Subnet Failover = False";
        }

        public List<Category> readCategories()
        {
            using var dbConnection = new SqlConnection(db);
            dbConnection.Open();

            List<Category> category = new();

            using var command = new SqlCommand("SELECT TOP 100 * FROM Category", dbConnection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                Category c = new()
                {
                    Id = Convert.ToInt32(reader["ID"]),
                    Name = reader["Name"].ToString(),
                    Description = reader["Description"].ToString()
                };

                category.Add(c);
            }

            return category;
        }

        public List<User> readUsers()
        {
            using var dbConnection = new SqlConnection(db);
            dbConnection.Open();

            List<User> user = new();

            using var command = new SqlCommand("SELECT TOP 100 * FROM [User]", dbConnection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                User u = new()
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    FirstName = reader["FirstName"].ToString(),
                    LastName = reader["LastName"].ToString(),
                    Email = reader["Email"].ToString(),
                    PasswordHash = reader["PasswordHash"].ToString(),
                    Role = reader["Role"].ToString()
                };

                user.Add(u);
            }

            return user;
        }

        public List<EventFKFree> readEvents()
        {
            using var dbConnection = new SqlConnection(db);
            dbConnection.Open();

            List<EventFKFree> _event = new();

            using var command = new SqlCommand("SELECT E.Id, E.Title, E.Description, E.StartDate, E.EndDate, E.Location, C.Name, U.LastName FROM [Event] E\r\nLEFT JOIN Category C ON C.Id = E.CategoryId\r\nLEFT JOIN [User] U ON U.Id = E.CreatedBy", dbConnection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                DateOnly StartDate1 = DateOnly.FromDateTime(Convert.ToDateTime(reader["StartDate"]));
                DateOnly EndDate1 = DateOnly.FromDateTime(Convert.ToDateTime(reader["EndDate"]));

                EventFKFree e = new()
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Title = reader["Title"].ToString(),
                    Description = reader["Description"].ToString(),
                    StartDate = StartDate1,
                    EndDate = EndDate1,
                    Location = reader["Location"].ToString(),
                    Category = reader["Name"].ToString(),
                    CreatedBy = reader["LastName"].ToString()
                };


                _event.Add(e);
            }

            return _event;
        }
    }
}
