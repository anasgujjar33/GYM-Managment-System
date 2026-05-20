using System;
using System.IO;
using Microsoft.Data.Sqlite;
using GymManagementSystem.Models;
using System.Collections.Generic;

namespace GymManagementSystem.Database
{
    public static class DatabaseHelper
    {
        private static string dbFile = "gym.db";
        private static string connectionString = $"Data Source={dbFile}";

        public static void InitializeDatabase()
        {
            if (!File.Exists(dbFile))
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();

                    // Create Users Table
                    string createUsersTableQuery = @"
                        CREATE TABLE Users (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Username TEXT NOT NULL UNIQUE,
                            Password TEXT NOT NULL,
                            Role TEXT NOT NULL
                        );";
                    using (var command = new SqliteCommand(createUsersTableQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Create Members Table
                    string createMembersTableQuery = @"
                        CREATE TABLE Members (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            FullName TEXT NOT NULL,
                            Age INTEGER NOT NULL,
                            Gender TEXT NOT NULL,
                            Phone TEXT NOT NULL,
                            Address TEXT,
                            JoinDate TEXT NOT NULL,
                            MembershipPlan TEXT NOT NULL,
                            MonthlyFee DECIMAL NOT NULL
                        );";
                    using (var command = new SqliteCommand(createMembersTableQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Insert Default Admin User
                    string insertAdminQuery = @"
                        INSERT INTO Users (Username, Password, Role) 
                        VALUES ('admin', 'admin123', 'Admin');";
                    using (var command = new SqliteCommand(insertAdminQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        public static bool ValidateUser(string username, string password)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(1) FROM Users WHERE Username = @username AND Password = @password";
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);
                    long count = (long)command.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        public static List<Member> GetAllMembers()
        {
            var members = new List<Member>();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, FullName, Age, Gender, Phone, Address, JoinDate, MembershipPlan, MonthlyFee FROM Members";
                using (var command = new SqliteCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            members.Add(new Member
                            {
                                Id = reader.GetInt32(0),
                                FullName = reader.GetString(1),
                                Age = reader.GetInt32(2),
                                Gender = reader.GetString(3),
                                Phone = reader.GetString(4),
                                Address = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                JoinDate = DateTime.Parse(reader.GetString(6)),
                                MembershipPlan = reader.GetString(7),
                                MonthlyFee = reader.GetDecimal(8)
                            });
                        }
                    }
                }
            }
            return members;
        }

        public static void AddMember(Member member)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string query = @"
                    INSERT INTO Members (FullName, Age, Gender, Phone, Address, JoinDate, MembershipPlan, MonthlyFee) 
                    VALUES (@fullName, @age, @gender, @phone, @address, @joinDate, @membershipPlan, @monthlyFee)";
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@fullName", member.FullName);
                    command.Parameters.AddWithValue("@age", member.Age);
                    command.Parameters.AddWithValue("@gender", member.Gender);
                    command.Parameters.AddWithValue("@phone", member.Phone);
                    command.Parameters.AddWithValue("@address", member.Address ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@joinDate", member.JoinDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.Parameters.AddWithValue("@membershipPlan", member.MembershipPlan);
                    command.Parameters.AddWithValue("@monthlyFee", member.MonthlyFee);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateMember(Member member)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string query = @"
                    UPDATE Members SET 
                        FullName = @fullName,
                        Age = @age,
                        Gender = @gender,
                        Phone = @phone,
                        Address = @address,
                        JoinDate = @joinDate, 
                        MembershipPlan = @membershipPlan,
                        MonthlyFee = @monthlyFee
                    WHERE Id = @id";
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@fullName", member.FullName);
                    command.Parameters.AddWithValue("@age", member.Age);
                    command.Parameters.AddWithValue("@gender", member.Gender);
                    command.Parameters.AddWithValue("@phone", member.Phone);
                    command.Parameters.AddWithValue("@address", member.Address ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@joinDate", member.JoinDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.Parameters.AddWithValue("@membershipPlan", member.MembershipPlan);
                    command.Parameters.AddWithValue("@monthlyFee", member.MonthlyFee);
                    command.Parameters.AddWithValue("@id", member.Id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteMember(int id)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Members WHERE Id = @id";
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
