using EventApp.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Xml.Linq;
using EventApp.DataLayer;

namespace EventApp.DataLayer
{
    public class DL
    {
        private static readonly string connectionString = @"Data Source=EUGENE\SQLEXPRESS;Initial Catalog=EventApp;Integrated Security=True;";

        public static async Task <List<EventModel>> EventsAll()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string com = "eventsAll_";
                SqlDataAdapter _adapter = new SqlDataAdapter(com, con);
                _adapter.InsertCommand = new SqlCommand("eventsAll_", con);
                _adapter.InsertCommand.CommandType = CommandType.StoredProcedure;
                _adapter.SelectCommand = _adapter.InsertCommand;
                DataSet ds = new DataSet();
                _adapter.Fill(ds, "Events");
                DataTable dt = ds.Tables["Events"];
                List<EventModel> events = new List<EventModel>();
                foreach (DataRow row in dt.Rows)
                {
                    events.Add(new EventModel
                    {
                        Id = (int)row["Id"],
                        ScheduleId = (int)row["ScheduleId"], 
                        Name_ = row["Name_"].ToString(),
                        Type_ = row["Type_"].ToString(),
                        Image_ = row["Image_"] as byte[],
                        Country = row["Country"].ToString(),
                        City = row["City"].ToString(),
                        Place = row["Place"].ToString(),
                        Date_ = (DateTime)row["Date_"],
                        Time_ = (TimeSpan)row["Time_"]
                    });
                }
                return events;
            }
        }

        public static async Task EventAdd(string name, string type, byte[] img, string country, string city, string place, DateTime date, TimeSpan time)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("eventAdd_", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Type", type);
                cmd.Parameters.AddWithValue("@Image", (object)img ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Country", country);
                cmd.Parameters.AddWithValue("@City", city);
                cmd.Parameters.AddWithValue("@Place", place);
                cmd.Parameters.AddWithValue("@Date", date);
                cmd.Parameters.AddWithValue("@Time", time);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static async Task EventDelete(int scheduleId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("eventDelete_", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ScheduleId", scheduleId);
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("Не удалось удалить событие: " + ex.Message);
                }
            }
        }


        public static async Task <List<VisitorModel>> VisitorsAll()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string com = "visitorsAll_";
                SqlDataAdapter _adapter = new SqlDataAdapter(com, con);
                _adapter.InsertCommand = new SqlCommand("visitorsAll_", con);
                _adapter.InsertCommand.CommandType = CommandType.StoredProcedure;
                _adapter.SelectCommand = _adapter.InsertCommand;
                DataSet ds = new DataSet();
                _adapter.Fill(ds, "Visitors");
                DataTable dt = ds.Tables["Visitors"];
                List<VisitorModel> visitors = new List<VisitorModel>();
                foreach (DataRow row in dt.Rows)
                {
                    visitors.Add(new VisitorModel
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        FirstName = row["FirstName"].ToString(),
                        LastName = row["LastName"].ToString(),
                        Age = Convert.ToInt32(row["Age"]),
                        Email = row["Email"].ToString(),
                        GroupId = Convert.ToInt32(row["GroupId"]),
                        Ticket = Convert.ToInt32(row["TicketId"]),
                        TotalTickets = Convert.ToInt32(row["TotalTickets"]),
                    });
                }
                return visitors;
            }
        }

        public static int VisitorAdd(string _name, string _surname, int _age, string _email, int ticket, int _count, int group)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("visitorAdd_", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlCommandBuilder.DeriveParameters(cmd);
                cmd.Parameters["@FirstName"].Value = _name;
                cmd.Parameters["@LastName"].Value = _surname;
                cmd.Parameters["@Age"].Value = _age;
                cmd.Parameters["@Email"].Value = _email;
                cmd.Parameters["@TicketId"].Value = ticket;
                cmd.Parameters["@Count"].Value = _count;
                cmd.Parameters["@GroupId"].Value = group;
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        public static int VisitorDelete(int _id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("visitorDelete_", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlCommandBuilder.DeriveParameters(cmd);
                cmd.Parameters[1].Value = _id;
                int res = cmd.ExecuteNonQuery();
                return res;
            }
        }

        public static async Task <List<TicketModel>> TicketsAll()
        {
            var list = new List<TicketModel>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("ticketsAll_", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(new TicketModel
                        {
                            Id = rdr["Id"] == DBNull.Value ? 0 : Convert.ToInt32(rdr["Id"]),
                            Name_ = rdr["Name_"].ToString(),
                            Date_ = Convert.ToDateTime(rdr["Date_"]),
                            Time_ = (TimeSpan)rdr["Time_"],
                            ScheduleId = Convert.ToInt32(rdr["Sch"]),
                            Count_ = Convert.ToInt32(rdr["Count_"]),
                            Price_ = Convert.ToDecimal(rdr["Price_"]),
                            Image = rdr["Image_"] as byte[],
                        });
                    }
                }
            }
            return list;
        }

        public static bool  AddTicket(int scheduleId, decimal price, int count)
        {
            
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("ticketAdd_", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ScheduleId", scheduleId);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Count", count);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return Convert.ToInt32(result) == 1;
                }
        }

        public static void DeleteTicket(int ticketId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("ticketDelete_", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TicketId", ticketId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static List<TicketView> GetTickets()
        {
            var list = new List<TicketView>();

            using (var conn = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand("ticketsFull_", conn); 
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new TicketView
                        {
                            TicketId = (int)reader["TicketId"],
                            EventName = reader["EventName"].ToString(),
                            EventType = reader["EventType"].ToString(),
                            Country = reader["Country"].ToString(),
                            City = reader["City"].ToString(),
                            Place = reader["Place"].ToString(),
                            Date_ = (DateTime)reader["Date_"],
                            Time_ = (TimeSpan)reader["Time_"],
                            Price = (decimal)reader["Price"],
                            Count_ = (int)reader["Count_"],
                            Image= reader["Image_"] as byte[],
                        });
                    }
                }
            }
            return list;
        }

        public static bool PurchaseTicket(string fName, string lName, int age, string email, int ticketId, int quantity)
        {
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("purchaseTicket_", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FirstName", fName);
                cmd.Parameters.AddWithValue("@LastName", lName);
                cmd.Parameters.AddWithValue("@Age", age);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@TicketId", ticketId);
                cmd.Parameters.AddWithValue("@Quantity", quantity);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка покупки", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Системная ошибка: " + ex.Message);
                    return false;
                }
            }
        }

        public  static async Task ArchiveSelectedEvent(int eventScheduleId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand("ArchiveEvent", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@EventId", eventScheduleId);
                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }

        public static async Task <List<EventArchiveModel>> LoadArchive()
        {
            var ArchiveList = new List<EventArchiveModel>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand("GetEventsArchive", connection);
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    ArchiveList.Add(new EventArchiveModel
                    {
                        Id = (int)reader["Id"],
                        Name_ = reader["Name_"].ToString(),
                        Type_ = reader["Type_"].ToString(),
                        Image_ = reader["Image_"] as byte[], 
                        Date_ = Convert.ToDateTime(reader["Date_"]),
                        ArchiveDate = Convert.ToDateTime(reader["ArchiveDate"])
                    });
                }
                return ArchiveList;
            }
        }

        public static async Task ArchiveClear()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand("ClearArchive", connection);
                command.CommandType = CommandType.StoredProcedure;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static async Task <List<GroupModel>> GetGroups()
        {
            var data = new List<GroupModel>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("groupsAll_", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.Add(new GroupModel
                        {
                            Id = (int)reader["Id"],
                            GroupName = reader["GroupName"].ToString(),
                            Price = (decimal)reader["Price"],
                            EventName = reader["EventName"].ToString(),
                            VisitorsCount = (int)reader["VisitorsCount"],
                        });
                    }
                }
            }
            return data;
        }

        public static void AddNewGroup(string groupName, decimal price, int eventId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                    SqlCommand command = new SqlCommand("[dbo].[groupsAdd__]", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@GroupName", SqlDbType.NVarChar, 20).Value = groupName;
                    command.Parameters.Add("@Price", SqlDbType.Money).Value = price;
                    command.Parameters.Add("@EventId", SqlDbType.Int).Value = eventId;
                    connection.Open();
                    command.ExecuteNonQuery(); 
            }
        }
        public  static void DeleteGroup(int groupId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand command = new SqlCommand("[dbo].[groupDelete_]", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@GroupId", SqlDbType.Int).Value = groupId;
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Ошибка базы данных: " + ex.Message, "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Общая ошибка: " + ex.Message);
                }
            }
        }

        public static void SaveGroupChanges(int groupId, string newName, decimal newPrice, string eventName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand command = new SqlCommand("groupUpdate_", connection);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@GroupId", SqlDbType.Int).Value = groupId;
                    command.Parameters.Add("@NewGroupName", SqlDbType.NVarChar, 20).Value = newName;
                    command.Parameters.Add("@NewPrice", SqlDbType.Money).Value = newPrice;
                    command.Parameters.Add("@NewEventName", SqlDbType.NVarChar, 30).Value = eventName;
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {

                    MessageBox.Show("Ошибка базы данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }
    }
}

    







