using Microsoft.EntityFrameworkCore;
using coursemanagement.Models;

namespace coursemanagement.Data;

public static class DbInitializer
{
    public static void Seed(IApplicationBuilder applicationBuilder)
    {
        using (var serviceScope = applicationBuilder.ApplicationServices.CreateScope())
        {
            var context = serviceScope.ServiceProvider.GetRequiredService<AppDbContext>();

           
            context.Database.Migrate();

         
            if (context.Courses.Any())
            {
                context.Courses.RemoveRange(context.Courses);
            }
            if (context.Categories.Any())
            {
                context.Categories.RemoveRange(context.Categories);
            }
            context.SaveChanges(); 

        
            var categories = new List<Category>
            {
                new Category { Name = "Công nghệ thông tin", Description = "Lập trình viên phần mềm, quản trị mạng, an ninh mạng" },
                new Category { Name = "Kinh tế & Tài chính", Description = "Quản trị kinh doanh, kế toán, marketing, đầu tư chứng khoán" },
                new Category { Name = "Ngoại ngữ", Description = "Tiếng Anh giao tiếp, tiếng Nhật, tiếng Hàn thương mại" },
                new Category { Name = "Thiết kế đồ họa", Description = "Thiết kế UI/UX, edit video, dựng hình 3D" },
                new Category { Name = "Kỹ năng mềm", Description = "Thuyết trình trước đám đông, quản lý thời gian, tư duy phản biện" }
            };

            context.Categories.AddRange(categories);
            context.SaveChanges(); 

          
            int itId = categories[0].Id;
            int ecoId = categories[1].Id;
            int langId = categories[2].Id;
            int designId = categories[3].Id;
            int skillId = categories[4].Id;

            var courses = new List<Course>();

            
            for (int i = 1; i <= 4; i++)
            {
                courses.Add(new Course {
                    Title = $"Khóa học Lập trình ASP.NET Core MVC Pro - Khóa {i}", 
                    Description = "Học phát triển ứng dụng Web chuyên nghiệp với .NET 8 và MySQL từ cơ bản đến nâng cao.",
                    Content = "<p>Nội dung khóa học bao gồm: <strong>MVC Architecture</strong>, Entity Framework Core, Identity Security...</p>", // Định dạng HTML
                    ImageURL = "https://res.cloudinary.com/demo/image/upload/v1234567/sample.jpg", 
                    Price = 2500000 + (i * 100000),
                    StartDate = DateTime.Now.AddDays(5),
                    EndDate = DateTime.Now.AddMonths(2),
                    CategoryId = itId,
                    Status = 1
                });

                courses.Add(new Course {
                    Title = $"Khóa học Quản trị Kinh doanh Startup thực chiến {i}",
                    Description = "Xây dựng mô hình kinh doanh, gọi vốn đầu tư và quản trị dòng tiền doanh nghiệp.",
                    Content = "<p>Học viên sẽ được thực hành lập <em>Business Plan</em> và phân tích case-study thực tế.</p>",
                    ImageURL = "https://res.cloudinary.com/demo/image/upload/v1234567/sample.jpg",
                    Price = 3000000,
                    StartDate = DateTime.Now.AddDays(10),
                    EndDate = DateTime.Now.AddMonths(3),
                    CategoryId = ecoId,
                    Status = 1
                });

                courses.Add(new Course {
                    Title = $"Khóa học Tiếng Anh Giao tiếp Thành thạo cấp tốc {i}",
                    Description = "Luyện phản xạ nghe nói tự nhiên với giáo viên bản xứ chỉ sau 3 tháng học.",
                    Content = "<p>Tập trung cải thiện <strong>Phát âm (Pronunciation)</strong> và mở rộng vốn từ vựng thông dụng.</p>",
                    ImageURL = "https://res.cloudinary.com/demo/image/upload/v1234567/sample.jpg",
                    Price = 1800000,
                    StartDate = DateTime.Now.AddDays(3),
                    EndDate = DateTime.Now.AddMonths(1),
                    CategoryId = langId,
                    Status = 1
                });

                courses.Add(new Course {
                    Title = $"Khóa học Thiết kế đồ họa UI/UX Figma Advanced {i}",
                    Description = "Làm chủ công cụ Figma, thiết kế giao diện Mobile App và Web Responsive chuẩn trải nghiệm.",
                    Content = "<p>Hướng dẫn xây dựng <em>Design System</em>, Wireframe và Prototype tương tác cao cấp.</p>",
                    ImageURL = "https://res.cloudinary.com/demo/image/upload/v1234567/sample.jpg",
                    Price = 3500000,
                    StartDate = DateTime.Now.AddDays(7),
                    EndDate = DateTime.Now.AddMonths(2),
                    CategoryId = designId,
                    Status = 1
                });

                courses.Add(new Course {
                    Title = $"Khóa học Kỹ năng Thuyết trình và Biện luận {i}",
                    Description = "Vượt qua nỗi sợ nói trước đám đông, làm chủ ngôn ngữ cơ thể và tư duy phản biện.",
                    Content = "<p>Phương pháp xây dựng cấu trúc bài nói <strong>Storytelling</strong> lôi cuốn người nghe.</p>",
                    ImageURL = "https://res.cloudinary.com/demo/image/upload/v1234567/sample.jpg",
                    Price = 1200000,
                    StartDate = DateTime.Now.AddDays(15),
                    EndDate = DateTime.Now.AddMonths(1),
                    CategoryId = skillId,
                    Status = 1
                });
            }

            context.Courses.AddRange(courses);
            context.SaveChanges(); 
        }
    }
}