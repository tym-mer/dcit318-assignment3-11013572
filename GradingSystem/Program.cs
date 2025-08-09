using System;
using System.Collections.Generic;
using System.IO;
using GradingSystem.App;
using GradingSystem.Exceptions;
using GradingSystem.Models;

namespace GradingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var processor = new StudentResultProcessor();

            try
            {
                string inputPath = "students.txt";
                string outputPath = "report.txt";

                var students = processor.ReadStudentsFromFile(inputPath);
                processor.WriteReportToFile(students, outputPath);

                Console.WriteLine($"Report written to {outputPath}");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Error: Input file not found.");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (MissingFieldException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
            }
        }
    }
}
