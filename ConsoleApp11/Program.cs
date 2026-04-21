using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ConsoleApp11
{
    internal class Program
    {
        static int port = 4040;
        static string address = "127.0.0.1";

        static void Main(string[] args)
        {
            Console.WriteLine("1 - Server");
            Console.WriteLine("2 - Client");
            Console.Write("Choose: ");
            string choice = Console.ReadLine()!;

            if (choice == "1")
                RunServer();
            else
                RunClient();
        }

        static void RunServer()
        {
            UdpClient server = new UdpClient(port);
            IPEndPoint remotePoint = new IPEndPoint(IPAddress.Any, 0);

            Dictionary<string, List<string>> answers = new Dictionary<string, List<string>>()
            {
                { "hello", new List<string> { "Hi!", "Hello!", "Hey!" } },
                { "how are you", new List<string> { "I'm fine", "Doing well ", "All good" } }
            };

            Console.WriteLine("Server started...");

            while (true)
            {
                byte[] data = server.Receive(ref remotePoint);
                string message = Encoding.UTF8.GetString(data).ToLower();

                Console.WriteLine($"Client: {message}");

                string response;

                if (answers.ContainsKey(message))
                {
                    Random rnd = new Random();
                    var list = answers[message];
                    response = list[rnd.Next(list.Count)];
                }
                else
                {
                    response = "I don't know how to respond. Please add an option:";

                    byte[] req = Encoding.UTF8.GetBytes(response);
                    server.Send(req, req.Length, remotePoint);

                    data = server.Receive(ref remotePoint);
                    string newAnswer = Encoding.UTF8.GetString(data);

                    if (!answers.ContainsKey(message))
                        answers[message] = new List<string>();

                    answers[message].Add(newAnswer);

                    response = "Ok, got it!";
                }

                byte[] sendData = Encoding.UTF8.GetBytes(response);
                server.Send(sendData, sendData.Length, remotePoint);
            }
        }

        static void RunClient()
        {
            UdpClient client = new UdpClient();
            IPEndPoint endPoint = new IPEndPoint(IPAddress.Parse(address), port);

            string message = "";

            while (message != "end")
            {
                Console.Write("Enter message: ");
                message = Console.ReadLine()!;

                byte[] data = Encoding.UTF8.GetBytes(message);
                client.Send(data, data.Length, endPoint);

                IPEndPoint remotePoint = new IPEndPoint(IPAddress.Any, 0);
                data = client.Receive(ref remotePoint);
                string response = Encoding.UTF8.GetString(data);

                Console.WriteLine($"Server: {response}");

                if (response.Contains("Please add an option"))
                {
                    Console.Write("Your answer: ");
                    string newAnswer = Console.ReadLine()!;

                    byte[] newData = Encoding.UTF8.GetBytes(newAnswer);
                    client.Send(newData, newData.Length, endPoint);

                    data = client.Receive(ref remotePoint);
                    Console.WriteLine($"Server: {Encoding.UTF8.GetString(data)}");
                }
            }

            client.Close();
        }
    }
}

