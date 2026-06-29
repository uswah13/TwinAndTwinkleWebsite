using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using TwinandTwinkle.Models;
using TwinandTwinkle.Models.Interfaces;

public class ContactService : IContactService
{
    private readonly string _connectionString;
    public ContactService(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection");
    }

    private IDbConnection Connection => new SqlConnection(_connectionString);

    public void SubmitContact(Contact contact)
    {
        using var db = Connection;
        string sql = "INSERT INTO Contacts(Name, Email, Subject, MessageBody, CreatedAt) VALUES(@Name,@Email,@Subject,@MessageBody,@CreatedAt)";
        db.Execute(sql, contact);
    }
}
