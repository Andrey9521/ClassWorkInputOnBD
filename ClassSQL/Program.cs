using Microsoft.Data.SqlClient;
using System.Threading.Tasks;


//string connectionString = "Server=(localdb)\\mssqllocaldb;Database=master;Trusted_Connection=True;";
string connectionString = "Server=localhost;Database=adonetdb;Trusted_Connection=True;TrustServerCertificate=True;";
//string sqlExpresion = "CREATE TABLE Users (Id INT PRIMARY KEY IDENTITY, Age INT NOT NULL, Name NVARCHAR(50) NOT NULL)";
//string inputExpresion = "INSERT INTO Users (Age, Name) VALUES (25, 'John Doe') ,  (30, 'Oleg')";

    
while (true)
{
    Console.WriteLine("Enter command (insert, delete, update, exit): ");
    string command = Console.ReadLine();
    if (command == "insert")
    {
        Console.WriteLine("Enter age: ");
        int age = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter name: ");
        string name = Console.ReadLine();
        insertUser(connectionString, age, name);
    }
    else if (command == "delete")
    {
        Console.WriteLine("Enter id: ");
        int id = int.Parse(Console.ReadLine());
        deleteUser(connectionString, id);
    }
    else if (command == "update")
    {
        Console.WriteLine("Enter id: ");
        int id = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter age: ");
        int age = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter name: ");
        string name = Console.ReadLine();
        updateUser(connectionString, id, age, name);
    }
    else if (command == "exit")
    {
        break;
    }
    else
    {
        Console.WriteLine("Unknown command");
    }
}


void insertUser(string cs, int age, string name)
{
    using (SqlConnection connection = new SqlConnection(cs))
    {
        connection.Open();
        string sqlExpresion = $"INSERT INTO Users (Age, Name) VALUES ({age}, '{name}')";
        SqlCommand comand = new SqlCommand(sqlExpresion, connection);
        comand.ExecuteNonQuery();
        
    }
    
}
void deleteUser(string cs, int id)
{
    using (SqlConnection connection = new SqlConnection(cs))
    {
        connection.Open();
        string sqlExpresion = $"DELETE FROM Users WHERE Id = {id}";
        SqlCommand comand = new SqlCommand(sqlExpresion, connection);
        comand.ExecuteNonQuery();
    }
}

void updateUser(string cs, int id, int age, string name)
{
    using (SqlConnection connection = new SqlConnection(cs))
    {
        connection.Open();
        string sqlExpresion = $"UPDATE Users SET Age = {age}, Name = '{name}' WHERE Id = {id}";
        SqlCommand comand = new SqlCommand(sqlExpresion, connection);
        comand.ExecuteNonQuery();
    }
}









//await connection.CloseAsync();
//Console.WriteLine("Connection Opened");
//Console.WriteLine("Property conection: ");
//Console.WriteLine($"ConnectionString: {connection.ConnectionString}");
//Console.WriteLine($"Database: {connection.Database}");
//Console.WriteLine($"DataSource: {connection.DataSource}");
//Console.WriteLine($"ServerVersion: {connection.ServerVersion}");
//Console.WriteLine($"State: {connection.State}");
//Console.WriteLine($"WorkStation: {connection.WorkstationId}");