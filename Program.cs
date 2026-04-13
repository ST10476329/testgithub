using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;
using System.Runtime.InteropServices;

namespace POE_Part_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string audioPath = "Welcome.wav";
            SoundPlayer player = new SoundPlayer(audioPath);

            try
            {
                player.Play();
                Console.WriteLine("Cyber Security Awareness");
                Console.WriteLine("Playing greeting message...");
            }
            catch (Exception e)
            {
                Console.WriteLine($"There was a problem playing the audio: {e.Message}");
            }

            ClassArray.DrawLine();
            Console.WriteLine("               CYBER   SECURITY   BOT");
            ClassArray.DrawLine();

            string name = ClassArray.nameValidation();

            Console.Clear();
            ClassArray.displayLogo();
            ClassArray.DrawLine();

            Console.WriteLine($"\n[CHATBOT] : Hello there {name.ToUpper()}, how can I help you today?");

            string[] keywords = { "how are you", "purpose", "about", "password", "phishing", "browsing" };
            string[] response = {
                "I'm doing very well, thanks! :)",
                "I'm here to tell you more about cyber security.",
                "You can ask me anything regarding cyber security topics.",
                "Password safety is vital. Use a mix of uppercase, lowercase, symbols, and numbers.",
                "Phishing involves criminals stealing data via fake emails. Never click suspicious links!",
                "To keep data secure on new websites, check for HTTPS and consider incognito mode."
            };

            int num = ClassArray.userNum();

            while (num > 0)
            {
                ClassArray.printHeader("Conversation");
                Console.WriteLine("You may ask me anyting regarding phishing, passwords, web browsing and also what my purpose is!");

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write($"{name} > ");
                string question = Console.ReadLine()?.ToLower() ?? "";
                Console.ResetColor();

                bool found = false;
                string[] splitted = question.Split(' ');

                foreach (string s in splitted)
                {
                    for (int i = 0; i < keywords.Length; i++)
                    {
                        if (s.Contains(keywords[i]))
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine($"Chatbot: {response[i]}");
                            Console.ResetColor();
                            found = true;
                        }
                    }
                }

                if (!found)
                {
                    Console.WriteLine("Chatbot: I didn't quite understand that. Could you rephrase.");
                }

                ClassArray.DrawLine();


                num = ClassArray.userNum();
            }

            Console.WriteLine("\nThank you for using the Cyber Security Bot. Stay safe online!");
            Console.ReadKey();
        }

    }
}

