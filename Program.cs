using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Threading.Tasks;
using Smtp_sender;

class Program
{


    public static string mailPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "mailToSend.txt");
    static async Task Main(string[] args)
    {
        Console.WriteLine("Entre ton smtp server : ");
        var smtpserver = Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Entre ton port : ");
        string portString = Console.ReadLine();
        Console.Clear();

        
        int port = int.Parse(portString);






        Console.WriteLine("Entre ton smtp user : ");
        var smtpUser = Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Entre ton smtp pass : ");
        var smtpPass = Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Entre le mail qui envoie : ");
        var fromEmail = Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Entre le mail destinataire : ");
        var toEmail = Console.ReadLine();
        Console.Clear();
        Console.WriteLine("Entre ton object d envoie : ");
        var subject = Console.ReadLine();
        Console.Clear();










        string[] lines = File.ReadAllLines(mailPath);

        foreach (string line in lines)
        {
            await Class1.sendFunc(line, smtpserver, port, smtpUser, smtpPass, fromEmail, toEmail, subject);

            Console.WriteLine(line);
        }



    }
}
