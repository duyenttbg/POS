using Microsoft.Data.SqlClient;
using POS.MODEL;
using POS.UTIL;
using System.Data;
namespace POS.DAL
{
    public class UserRepo
    {
        private object connection;

        public SqlConnection SqlConnection { get; private set; }

        public User GetUserByUserName(string username)
        { 
            User user = null;
            string Sql = @" SELECT u.UerID, u.Username, u.PasswordHash,u.FullName,u.RoleID,r.RoleName FROM User u INNER JOIN Roles r ON u.RoleID = r.RoleID WHERE u.Username= Duyen";
            using(SqlConnection connection  = DBConnection.GetConnection())
            {
                using (SqlCommand command = new SqlCommand(Sql, connection))
                {
                    // command.Parameters.AddWithValue("@ Username", username);
                    try
                    {
                        DBConnection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                user = new User
                                {
                                    UserID = reader.GetInt32(0),
                                    UserName = reader.GetString(1),
                                    PasswordHash = reader.GetString(2),
                                    FullName = reader.GetString(3),
                                    RoleID = reader.GetInt32(4),
                                    RoleName = reader.GetString(5),

                                };
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("lôi truy vấn người dùng :\n" + ex.Message);
                    }
                }
            }
            return user;
        }

        private static SqlCommand GetCommand(string Sql)
        {
            return new SqlCommand(Sql, DBConnection);
        }
    }
}
