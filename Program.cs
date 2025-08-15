using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_34
{
    internal class Service
    {
        public List<(TimeSpan, TimeSpan)> MergeSchedules(List<(TimeSpan, TimeSpan)> schedule1, List<(TimeSpan, TimeSpan)> schedule2, TimeSpan turnaroundTime, int platformCount)
        {
            List<(TimeSpan, TimeSpan)> mergedSchedule = new List<(TimeSpan, TimeSpan)>();
            int platformUsage = 0;

            var combinedSchedules = schedule1.Concat(schedule2).OrderBy(s => s.Item1).ToList();

            for (int i = 0; i < combinedSchedules.Count; i++)
            {
                var current = combinedSchedules[i];
                if (i > 0)
                {
                    var previous = mergedSchedule.Last();
                    if (current.Item1 < previous.Item2.Add(turnaroundTime))
                    {
                        Console.WriteLine("Conflict detected.");
                        continue;
                    }
                }

                if (platformUsage < platformCount)
                {
                    mergedSchedule.Add(current);
                    platformUsage++;
                }
                else
                {
                    Console.WriteLine("Not enough platforms available.");
                }
            }

            return mergedSchedule;
        }


        static void Main(string[] args)
        {
            Service service = new Service();
            List<(TimeSpan, TimeSpan)> schedule1 = new List<(TimeSpan, TimeSpan)>
        {
            (new TimeSpan(9, 0, 0), new TimeSpan(9, 30, 0)),
            (new TimeSpan(10, 0, 0), new TimeSpan(10, 30, 0))
        };

            List<(TimeSpan, TimeSpan)> schedule2 = new List<(TimeSpan, TimeSpan)>
        {
            (new TimeSpan(9, 15, 0), new TimeSpan(9, 45, 0)),
            (new TimeSpan(10, 30, 0), new TimeSpan(11, 0, 0))
        };

            var mergedSchedule = service.MergeSchedules(schedule1, schedule2, TimeSpan.FromMinutes(15), 2);

            foreach (var entry in mergedSchedule)
            {
                Console.WriteLine($"Train from {entry.Item1} to {entry.Item2}");
            }

        }
    }
}