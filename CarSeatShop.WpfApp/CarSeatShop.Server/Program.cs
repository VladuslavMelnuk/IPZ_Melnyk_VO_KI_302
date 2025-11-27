using Microsoft.Data.Sqlite;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text; 
using System.Threading.Tasks;


const string connectionString = "Data Source=CarSeatShopDB.db";
TcpListener server = null;

try
{
    int port = 8888;
    IPAddress localAddr = IPAddress.Parse("127.0.0.1");
    server = new TcpListener(localAddr, port);
    server.Start();
    Console.WriteLine("Server started on port 8888...");
    Console.WriteLine("Waiting for connections...");

    while (true)
    {
        TcpClient client = await server.AcceptTcpClientAsync();
        Console.WriteLine("Client connected!");
        _ = Task.Run(() => HandleClient(client));
    }
}
catch (Exception e) { Console.WriteLine($"FATAL ERROR: {e.Message}"); }
finally { server?.Stop(); }

void HandleClient(TcpClient client)
{
    NetworkStream stream = client.GetStream();
    byte[] buffer = new byte[4096];
    int bytesRead;

    try
    {
        while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) != 0)
        {
            string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine($"Received from client: {request}");

            string[] parts = request.Split('|');
            string command = parts[0];
            string response = "";

            switch (command)
            {
                case "LOGIN":
                    if (parts.Length == 3)
                    {
                        if (TryLoginUser(parts[1], parts[2]))
                            response = "LOGIN_SUCCESS";
                        else
                            response = "LOGIN_FAIL";
                    }
                    break;
                case "REGISTER":
                    if (parts.Length == 4)
                    {
                        if (TryRegisterUser(parts[1], parts[2], parts[3]))
                            response = "REGISTER_SUCCESS";
                        else
                            response = "REGISTER_FAIL_LOGIN_TAKEN";
                    }
                    break;
                case "GET_PRODUCTS":
                    response = GetProductsFromDB();
                    break;
                case "PLACE_ORDER":
                    if (parts.Length == 3)
                    {
                        if (TryPlaceOrder(parts[1], parts[2]))
                            response = "ORDER_SUCCESS";
                        else
                            response = "ORDER_FAIL";
                    }
                    break;
                default:
                    response = "UNKNOWN_COMMAND";
                    break;
            }

            byte[] responseBytes = Encoding.UTF8.GetBytes(response);
            stream.Write(responseBytes, 0, responseBytes.Length);
            Console.WriteLine($"Sent response (first 100 chars): {response.Substring(0, Math.Min(response.Length, 100))}...");
        }
    }
    catch (Exception e) { Console.WriteLine($"Error handling client: {e.Message}"); }
    finally
    {
        client.Close();
        Console.WriteLine("Client disconnected.");
    }
}

bool TryPlaceOrder(string userId, string productIds)
{
    try
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            string sql = "INSERT INTO Orders (UserID, ProductIDs, OrderDate) VALUES ($userId, $productIds, datetime('now'))";
            using (var command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("$userId", int.Parse(userId));
                command.Parameters.AddWithValue("$productIds", productIds);

                command.ExecuteNonQuery();
                Console.WriteLine($"New order placed by UserID: {userId} with products: {productIds}");
                return true;
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database error placing order: {ex.Message}");
        return false;
    }
}

bool TryLoginUser(string login, string password)
{
    try
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            string sql = "SELECT COUNT(1) FROM Users WHERE UserLogin = $login AND UserPassword = $password";
            using (var command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("$login", login);
                command.Parameters.AddWithValue("$password", password);
                long result = (long)command.ExecuteScalar();
                return result == 1;
            }
        }
    }
    catch (Exception ex) { Console.WriteLine($"Database error: {ex.Message}"); return false; }
}


bool TryRegisterUser(string login, string password, string email)
{
    try
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            
            string checkSql = "SELECT COUNT(1) FROM Users WHERE UserLogin = $login";
            using (var checkCmd = new SqliteCommand(checkSql, connection))
            {
                checkCmd.Parameters.AddWithValue("$login", login);
                long result = (long)checkCmd.ExecuteScalar();
                if (result > 0)
                {
                    Console.WriteLine($"Registration failed: Login '{login}' already taken.");
                    return false; 
                }
            }

            
            string insertSql = "INSERT INTO Users (UserLogin, UserPassword, Email) VALUES ($login, $password, $email)";
            using (var insertCmd = new SqliteCommand(insertSql, connection))
            {
                insertCmd.Parameters.AddWithValue("$login", login);
                insertCmd.Parameters.AddWithValue("$password", password);
                insertCmd.Parameters.AddWithValue("$email", email);
                insertCmd.ExecuteNonQuery();

                Console.WriteLine($"Registration successful: User '{login}' created.");
                return true; 
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database error during registration: {ex.Message}");
        return false; 
    }
    
}

string GetProductsFromDB()
{
 
    StringBuilder productsString = new StringBuilder();
    try
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            string sql = "SELECT ID, Name, Brand, Price, Description FROM Products";
            using (var command = new SqliteCommand(sql, connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader.GetInt32(0).ToString();
                        string name = reader.GetString(1);
                        string brand = reader.GetString(2);
                        string price = reader.GetDouble(3).ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
                        string description = reader.GetString(4);

                        productsString.Append($"{id}^{name}^{brand}^{price}^{description}|");
                    }
                }
            }
        }
        if (productsString.Length > 0)
        {
            productsString.Remove(productsString.Length - 1, 1);
        }
        return productsString.ToString();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database error getting products: {ex.Message}");
        return "ERROR_DB_READ";
    }
}