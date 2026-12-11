using System;
using System.Collections;
using System.Collections.Generic;

namespace exmlab.fnl
{
    class program
    {
        static void Main(string[] args)
        {
            HashSet<string> idSet = new HashSet<string>();
            Hashtable nameTable = new Hashtable();
            Dictionary<string, int> scoreDict = new Dictionary<string, int>();
            string choice = "";

            while (choice != "5")
            {
                Console.WriteLine("\n================================================");
                Console.WriteLine("\n      TOURNAMENT RANKING MANAGEMENT SYSTEM      ");
                Console.WriteLine("\n================================================");
                Console.WriteLine("1. Register Participant");
                Console.WriteLine("2. Search Participant");
                Console.WriteLine("3. Display All Participant");
                Console.WriteLine("2. Display Top Scorer ");
                Console.WriteLine("5. Exit");
                Console.Write("Enter choice: ");
                choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Enter Participant ID: ");
                    string id = Console.ReadLine().Trim();


                    if (idSet.Contains(id))
                    {
                        Console.WriteLine("ID already exists na nak. Registration failed.");
                    }
                    else
                    {
                        Console.Write("Enter Participant Name: ");
                        string name = Console.ReadLine();

                        Console.Write("Enter Score: ");
                        int score = int.Parse(Console.ReadLine());

                        idSet.Add(id);
                        nameTable.Add(id, name);
                        scoreDict.Add(id, score);
                        Console.WriteLine("Participant registered.");
                    }
                }
                else if (choice == "2")
                {

                    Console.Write("Enter  Participant ID to search: ");
                    string id = Console.ReadLine().Trim();


                    if (nameTable.ContainsKey(id) && scoreDict.ContainsKey(id))
                    {
                        Console.WriteLine("Participant found!");
                        Console.WriteLine($"ID    : {id}");
                        Console.WriteLine($"Name  : {nameTable[id]}");
                        Console.WriteLine($"Score : {scoreDict[id]}");

                    }
                    else
                    {
                        Console.WriteLine("Participant not found.");
                    }
                }
                else if (choice == "3")
                {
                    if (scoreDict.Count == 0)
                    {
                        Console.WriteLine("No participants registered.");
                    }
                    else
                    {
                     
                        Console.WriteLine("\t-ID-\t-Name-\t-Score-");
                        foreach (KeyValuePair<string, int> i in scoreDict)
                        {
                            Console.WriteLine($"\t{i.Key}\t{nameTable[i.Key]}\t{i.Value}");
                        }
                        Console.WriteLine($"Total participants: {scoreDict.Count}");
                    }
                }
                else if (choice == "4")
                {
                  
                    if (scoreDict.Count == 0)
                    {
                        Console.WriteLine("No participants registered.");
                    }
                    else
                    {
                        int highest = 0;
                        bool first = true;
                        foreach (KeyValuePair<string, int> i in scoreDict)
                        {
                            if (first || i.Value > highest)
                            {
                                highest = i.Value;
                                first = false;
                            }
                        
                            if (i.Value == highest)
                            {
                                Console.WriteLine(
                                    "ID : " + i.Key +
                                    " | Name: " + i.Value +
                                    " | Score: " + i.Value);
                            }
                        }
                    }
                }
                else if (choice == "5")
                {
                    Console.WriteLine("Program ended. Thank you!");
                }
                else
                {
                    Console.WriteLine("Invalid choice. Try again.");
                }
            }

            Console.ReadKey();
        }
    }
}