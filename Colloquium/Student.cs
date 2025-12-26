using System;
using System.Collections.Generic;
using System.Text;

namespace Colloquium
{
    public enum SchoolStage
    {
        Elementary,
        Secondary,
        Higher
    }

    public class Student
    {
        public string FIO { get; private set; }
        public int Grade { get; private set; }
        public double Performance { get; private set; }

        private static int cnt = 0;

        public Student()
        {
            cnt++;
            FIO = ((char)('A' + (cnt - 1))).ToString();

            Random rnd = new Random();
            Grade = rnd.Next(1, 12);

            double randomPerf = 2.0 + rnd.NextDouble() * (5.0 - 2.0);
            Performance = Math.Round(randomPerf, 1);
        }

        public Student(string fio, int grade, double performance)
        {
            FIO = fio;
            Grade = grade;
            Performance = performance;
        }

        public void Pass()
        {
            if (Grade < 11)
                Grade++;
        }

        public SchoolStage Stage
        {
            get
            {
                if (Grade <= 4) return SchoolStage.Elementary;
                if (Grade <= 8) return SchoolStage.Secondary;
                return SchoolStage.Higher;
            }
        }

        private string StageToString()
        {
            string res = "младшая школа";

            switch (Stage)
            {
                case SchoolStage.Secondary:
                    res = "средняя школа";
                    break;
                case SchoolStage.Higher:
                    res = "старшая школа";
                    break;
                default:
                    break;
            }

            return res;
        }

        public override string ToString()
        {
            string perfStr = Performance.ToString();
            return $"{FIO}, {StageToString()}, {Grade} класс, {perfStr} балла";
        }
    }
}
