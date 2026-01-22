using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9;
class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string host = "127.0.0.1";
        int port = 5003;

        try
        {
            using var client = new TcpClient();
            await client.ConnectAsync(host, port);

            using var stream = client.GetStream();
            using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
            using var writer = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true) { AutoFlush = true };

            // Прочитати привітання сервера (1 рядок)
            string? hello = await reader.ReadLineAsync();
            if (!string.IsNullOrEmpty(hello))
                Console.WriteLine(hello.StartsWith("INFO|") ? hello.Substring("INFO|".Length) : hello);

            Console.WriteLine("Команди: [Enter] або 'get' — отримати цитату | 'q' — вийти");

            while (true)
            {
                Console.Write("> ");
                string input = (Console.ReadLine() ?? "").Trim();

                if (string.IsNullOrEmpty(input) || input.Equals("get", StringComparison.OrdinalIgnoreCase))
                {
                    await writer.WriteLineAsync("GET");
                    string? resp = await reader.ReadLineAsync();
                    if (resp == null) break;

                    if (resp.StartsWith("QUOTE|"))
                        Console.WriteLine("Цитата: " + resp.Substring("QUOTE|".Length));
                    else
                        Console.WriteLine(resp);
                }
                else if (input.Equals("q", StringComparison.OrdinalIgnoreCase) ||
                         input.Equals("quit", StringComparison.OrdinalIgnoreCase) ||
                         input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    await writer.WriteLineAsync("QUIT");
                    string? resp = await reader.ReadLineAsync();
                    if (resp != null && resp.StartsWith("BYE"))
                        Console.WriteLine("Від’єднано.");
                    break;
                }
                else
                {
                    Console.WriteLine("Невідома команда. Натисни Enter/get або q.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR: " + ex.Message);
        }
    }
}
