using System;
using System.Collections.Generic;
using System.Text;

namespace Colloquium
{
    public class School
    {
        public string Name { get; private set; }
        private List<Student> listStudents;

        public School(string name)
        {
            listStudents = new List<Student>();
            Name = name;
        }

        public void Add(Student student)
        {
            listStudents.Add(student);
        }

        public void Sort()
        {
            listStudents.Sort((a, b) =>
            {
                return string.Compare(a.FIO, b.FIO);
            });
        }

        public void Sort(Func<Student, bool> func)
        {
            var filtered = listStudents.Where(func).ToList();

            filtered.Sort((a, b) =>
            {
                return string.Compare(a.FIO, b.FIO);
            });

            listStudents = filtered;
        }

        public override string ToString()
        {
            if (listStudents.Count == 0)
                return "Школа пуста.";

            var lines = new List<string>();
            for (int i = 0; i < listStudents.Count; i++)
            {
                lines.Add($"{i + 1}. {listStudents[i]}");
            }
            return string.Join("\n", lines);
        }
    }
}
