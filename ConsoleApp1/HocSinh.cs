using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLHS
{
    internal class HocSinh
    {
        private int id;
        private string name;
        private int age;
        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public int Age { get => age; set => age = value; }

        public HocSinh() { }
        public HocSinh(int id, string name, int age)
        {
            this.id = id;
            this.name = name;
            this.age = age;
        }
        public void Input()
        {
            Console.Write("Nhap id hoc sinh: ");
            Id = int.Parse(Console.ReadLine());
            Console.Write("Nhap ten hoc sinh: ");
            Name = Console.ReadLine();
            Console.Write("Nhap tuoi hoc sinh: ");
            Age = int.Parse(Console.ReadLine());
        }
        public void Show()
        {
            Console.WriteLine($"ID: {this.Id,-5}| Ten: {this.Name,-18}| Tuoi: {this.Age}");
        }
    }
}
