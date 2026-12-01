using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLHS
{
    internal class ChuongTrinh
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Khởi tạo danh sách chứa sẵn 6 học sinh
            List<HocSinh> dsHocSinh = new List<HocSinh>(){
                new HocSinh(1, "An Nguyen", 16),
                new HocSinh(2, "Binh Tran", 14),
                new HocSinh(3, "Anh Le", 18),
                new HocSinh(4, "Cuong Pham", 20),
                new HocSinh(5, "Dung Hoang", 15),
                new HocSinh(6, "Hoa Vo", 20)
            };
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("================ MENU QUẢN LÝ HỌC SINH ================");
                Console.WriteLine("1. Thêm học sinh mới");
                Console.WriteLine("a. In toàn bộ danh sách học sinh");
                Console.WriteLine("b. Tìm và in học sinh có tuổi từ 15 đến 18");
                Console.WriteLine("c. Tìm và in học sinh có tên bắt đầu bằng chữ \"A\"");
                Console.WriteLine("d. Tính tổng tuổi của tất cả học sinh");
                Console.WriteLine("e. Tìm và in học sinh có tuổi lớn nhất");
                Console.WriteLine("f. Sắp xếp danh sách học sinh theo tuổi tăng dần");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn chức năng: ");
                string choice = Console.ReadLine()?.Trim().ToLower();

                Console.WriteLine();
                switch (choice)
                {
                    case "1":
                        AddHocSinh(dsHocSinh);
                        break;
                    case "a":
                        Console.WriteLine("=== a. Toàn bộ danh sách học sinh ===");
                        DisplayHocSinhList(dsHocSinh);
                        break;
                    case "b":
                        DisplayHocSinhByAgeRange(dsHocSinh, 15, 18);
                        break;
                    case "c":
                        DisplayHocSinhStartingWith(dsHocSinh, "A");
                        break;
                    case "d":
                        CalculateTotalAge(dsHocSinh);
                        break;
                    case "e":
                        DisplayOldestHocSinh(dsHocSinh);
                        break;
                    case "f":
                        SortHocSinhByAge(dsHocSinh);
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Kết thúc chương trình.");
                        break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ, vui lòng chọn lại.");
                        break;
                }
                Console.WriteLine();
            }
        }
        static void AddHocSinh(List<HocSinh> dsHocSinh)
        {
            Console.WriteLine("=== Nhập thông tin học sinh mới ===");
            HocSinh hs = new HocSinh();
            hs.Input();
            dsHocSinh.Add(hs);
            Console.WriteLine("Thêm học sinh thành công!");
        }

        // Câu a: In toàn bộ danh sách học sinh
        static void DisplayHocSinhList(List<HocSinh> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Danh sách trống!");
                return;
            }
            foreach (HocSinh hs in list)
            {
                hs.Show();
            }
        }

        static void DisplayHocSinhByAgeRange(List<HocSinh> dsHocSinh, int minAge, int maxAge)
        {
            Console.WriteLine($"=== b. Danh sách học sinh có tuổi từ {minAge} đến {maxAge} ===");
            var result = dsHocSinh
                .Where(s => s.Age >= minAge && s.Age <= maxAge)
                .ToList();
            DisplayHocSinhList(result);
        }
        static void DisplayHocSinhStartingWith(List<HocSinh> dsHocSinh, string prefix)
        {
            Console.WriteLine($"=== c. Danh sách học sinh có tên bắt đầu bằng \"{prefix}\" ===");
            var result = dsHocSinh
                .Where(s => s.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                .ToList();
            DisplayHocSinhList(result);
        }

        static void CalculateTotalAge(List<HocSinh> dsHocSinh)
        {
            int totalAge = dsHocSinh.Sum(s => s.Age);
            Console.WriteLine($"=== d. Tổng tuổi của tất cả học sinh là: {totalAge} ===");
        }

        static void DisplayOldestHocSinh(List<HocSinh> dsHocSinh)
        {
            Console.WriteLine("=== e. Học sinh có tuổi lớn nhất ===");
            if (dsHocSinh.Count == 0)
            {
                Console.WriteLine("Danh sách trống!");
                return;
            }
            int maxAge = dsHocSinh.Max(s => s.Age);
            var oldestList = dsHocSinh
                .Where(s => s.Age == maxAge)
                .ToList();
            DisplayHocSinhList(oldestList);
        }

        static void SortHocSinhByAge(List<HocSinh> dsHocSinh)
        {
            Console.WriteLine("=== f. Danh sách học sinh sắp xếp theo tuổi tăng dần ===");
            var sortedList = dsHocSinh
                .OrderBy(s => s.Age)
                .ToList();
            DisplayHocSinhList(sortedList);
        }
    }
}
