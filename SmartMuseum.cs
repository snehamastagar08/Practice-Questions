using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace Practice_M1
{

    public class Artifact
    {
        public static List<Artifact> ArtifactList = new List<Artifact>();
        public int ArtifactId { get; set; }
        public string ArtifactName { get; set; }
        public string MuseumSection { get; set; }
        public int ArtifactAge { get; set; }
        public string PreservationCondition { get; set; }
    }
    public class SmartMuseum
    {
        public void AddArtifact(int id, string name, string section, int age, string condition)
        {
            Artifact vars  = new Artifact()
            {
                ArtifactId = id,
                ArtifactName = name,
                MuseumSection = section,
                ArtifactAge = age,
                PreservationCondition = condition
            };
            Artifact.ArtifactList.Add(vars);
        }

        public List<Artifact> GetArtifactsBySection(string section)
        {
            List<Artifact> result = new List<Artifact>();

            foreach(var item in Artifact.ArtifactList)
            {
                if(item.MuseumSection == section)
                {
                    result.Add(item);
                }
            }
            return result;
        }

        public string CalculatePreservationClass(int id)
        {
            foreach(var item in Artifact.ArtifactList)
            {
                if(item.ArtifactId == id)
                {
                    if(item.ArtifactAge > 100 && item.PreservationCondition.ToUpper() == "POOR")
                    {
                        return "Critical Priority";
                    }
                    else if(item.ArtifactAge > 500)
                    {
                        return "High Priority";
                    }
                    else if(item.ArtifactAge > 100)
                    {
                        return "Moderate Priority";
                    }
                    else if(item.ArtifactAge <= 100)
                    {
                        return "Low Priority";
                    }
                }
            }
            return "";
        }
        public static void Main(string[] args)
        {
            SmartMuseum func = new SmartMuseum();

            while(true)
            {
                Console.WriteLine("1.Add Artifact");
                Console.WriteLine("2.List By Museum Section");
                Console.WriteLine("3.Calculate Preservation Class");
                Console.WriteLine("4.Exit");
                Console.WriteLine("Enter your choice:");

                int choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    Console.WriteLine("Enter Artifact Id:");
                    int ArtifactId = int.Parse(Console.ReadLine());

                    Console.WriteLine("Enter Artifact Name:");
                    string ArtifactName = Console.ReadLine();

                    Console.WriteLine("Enter Artifact Section:");
                    string MuseumSection = Console.ReadLine();

                    Console.WriteLine("Enter Artifact Age:");
                    int ArtifactAge = int.Parse(Console.ReadLine());

                    Console.WriteLine("Enter Preservation Condition:");
                    string PreservationCondition = Console.ReadLine();

                    func.AddArtifact(ArtifactId, ArtifactName, MuseumSection, ArtifactAge, PreservationCondition);

                    Console.WriteLine("Artifact record added successfully");
                }

                else if (choice == 2)
                {
                    Console.WriteLine("Enter Museum Section");
                    string MuseumSection = Console.ReadLine();

                    List<Artifact> ans = func.GetArtifactsBySection(MuseumSection);

                    Console.WriteLine("ID");
                    Console.WriteLine("Name");
                    Console.WriteLine("Section");
                    Console.WriteLine("Age");
                    Console.WriteLine("Condition");
                    
                    if(ans.Count > 0)
                    {
                        foreach (var item in ans)
                        {
                            Console.WriteLine(item.ArtifactId);
                            Console.WriteLine(item.ArtifactName);
                            Console.WriteLine(item.MuseumSection);
                            Console.WriteLine(item.ArtifactAge);
                            Console.WriteLine(item.PreservationCondition);
                        }
                    }
                    else
                    {
                        Console.WriteLine("No artifacts found in section " + MuseumSection);
                    }
                }

                else if (choice == 3)
                {
                    Console.WriteLine("Enter Artifact Id:");
                    int ArtifactId = int.Parse(Console.ReadLine());

                    bool found = false;

                    foreach (var item in Artifact.ArtifactList)
                    {
                        if(item.ArtifactId == ArtifactId)
                        {
                            string ans = func.CalculatePreservationClass(ArtifactId);
                            Console.WriteLine("Classification: " + ans +
                              ", Age: " + item.ArtifactAge +
                              " years, Condition: " + item.PreservationCondition);
                            found = true;
                            break;
                        }
                    }
                    if(!found)
                    {
                        Console.WriteLine("Artifact not found");
                    }
                }

                else
                {
                    Console.WriteLine("Exiting system. GoodBye!");
                    return;
                }
            }
        }
    }
}
