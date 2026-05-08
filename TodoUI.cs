using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
    
namespace TodoApp
{
    public class TodoUI
    {
        private readonly TodoService _service;
        public TodoUI()
        {
            _service = new TodoService();
        }

        public void ShowTodos()
        {
            var todos = _service.Getall();
            Console.WriteLine("====Danh sách công việc====");
            foreach (var todo in todos)
            {
                Console.WriteLine(todo.ToString());
            }
            if(todos.Count <=0)
            {
                Console.WriteLine("KHÔNG CÓ CÔNG VIỆC LÀO");
            }
        }
        public void ShowMenu()
        {
            Console.WriteLine("====Chức Năng====");
            Console.WriteLine("1. Thêm công việc");
            Console.WriteLine("2. Đánh dấu đã hoàn thành");
            Console.WriteLine("3. Sửa công việc");
            Console.WriteLine("4. Xóa công việc");
            Console.WriteLine("0. Thoát");
        }
        private void AddTodo()
        {
            Console.WriteLine("Nhập tiêu đề công việc : ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Tiêu đề không được để trống.");
                return;
            }

            var todo = _service.AddTodo(input);
            Console.WriteLine($"Đã thêm công việc: {todo}");
        }
        private void DeleteTodo()
        {
            Console.WriteLine("Nhập id công việc muốn xóa : ");
            int id = int.Parse(Console.ReadLine());
            _service.DeleteTodo(id);
            Console.WriteLine($"Đã xóa công việc: {id}");

        }
        private void ToggleTodo()
        {
            Console.WriteLine("Nhập id công việc muốn đánh dấu : ");
            int id = int.Parse(Console.ReadLine());
            _service.ToggleTodo(id);
            Console.WriteLine($"Đã cập nhật công việc: {id}");
        }
        private void UpdateTodo()
        {
            Console.WriteLine("Nhập id công việc muốn đánh dấu : ");
            int id = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhập nội dung mới : ");
            string content = Console.ReadLine();
            _service.UpdateTodo(id, content);
            Console.WriteLine($"Đã cập nhật công việc: {id}, {content}");
        }
        public void run()
        {
            while (true)
            {
                Console.Clear();
                ShowTodos();
                ShowMenu();
                Console.WriteLine("Nhập lựa chọn : ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddTodo();
                        break;
                    case "2":
                        ToggleTodo();
                        break;
                    case "3":
                        UpdateTodo();
                        break;
                    case "4":
                        DeleteTodo();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ, vui lòng thử lại.");
                        break;
                }
                Console.WriteLine("Nhấn Enter để tiếp tục...");
                Console.ReadLine();
            }
         }
    }
}