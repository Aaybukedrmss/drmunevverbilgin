using Microsoft.EntityFrameworkCore;
using DoctorPresentation.Models;

namespace DoctorPresentation.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Veritabanının oluşturulduğundan emin ol
            context.Database.EnsureCreated();

            // Eğer veriler zaten varsa, seed işlemini atla
            if (context.Departments.Any())
            {
                return;
            }

            // Bölümler
            var departments = new Department[]
            {
                new Department { Name = "Kardiyoloji", Description = "Kalp ve damar hastalıkları", HeadOfDepartment = "Prof. Dr. Ahmet Yılmaz", Location = "1. Kat" },
                new Department { Name = "Nöroloji", Description = "Sinir sistemi hastalıkları", HeadOfDepartment = "Prof. Dr. Ayşe Demir", Location = "2. Kat" },
                new Department { Name = "Ortopedi", Description = "Kemik ve eklem hastalıkları", HeadOfDepartment = "Prof. Dr. Mehmet Kaya", Location = "3. Kat" },
                new Department { Name = "Dermatoloji", Description = "Cilt hastalıkları", HeadOfDepartment = "Doç. Dr. Fatma Özkan", Location = "4. Kat" },
                new Department { Name = "Gastroenteroloji", Description = "Sindirim sistemi hastalıkları", HeadOfDepartment = "Prof. Dr. Ali Çelik", Location = "5. Kat" }
            };

            foreach (var department in departments)
            {
                context.Departments.Add(department);
            }
            context.SaveChanges();

            // Uzmanlık Alanları
            var specializations = new Specialization[]
            {
                new Specialization { Name = "Kalp Cerrahisi", Description = "Kalp ameliyatları" },
                new Specialization { Name = "Anjiyografi", Description = "Damar görüntüleme" },
                new Specialization { Name = "Beyin Cerrahisi", Description = "Beyin ameliyatları" },
                new Specialization { Name = "Epilepsi", Description = "Sara hastalığı tedavisi" },
                new Specialization { Name = "Protez Cerrahisi", Description = "Eklem protezleri" },
                new Specialization { Name = "Spor Yaralanmaları", Description = "Sporcu yaralanmaları" },
                new Specialization { Name = "Akne Tedavisi", Description = "Sivilce tedavisi" },
                new Specialization { Name = "Cilt Kanseri", Description = "Melanom tedavisi" },
                new Specialization { Name = "Endoskopi", Description = "İç organ görüntüleme" },
                new Specialization { Name = "Karaciğer Hastalıkları", Description = "Hepatit tedavisi" }
            };

            foreach (var specialization in specializations)
            {
                context.Specializations.Add(specialization);
            }
            context.SaveChanges();

            // Doktorlar
            var doctors = new Doctor[]
            {
                new Doctor
                {
                    FirstName = "Ahmet",
                    LastName = "Yılmaz",
                    Title = "Prof. Dr.",
                    Email = "ahmet.yilmaz@hospital.com",
                    Phone = "0532 123 45 67",
                    Address = "İstanbul, Türkiye",
                    BirthDate = new DateTime(1970, 5, 15),
                    Gender = "Erkek",
                    Biography = "25 yıllık deneyime sahip kardiyoloji uzmanı. Kalp cerrahisi konusunda uzmanlaşmıştır.",
                    DepartmentId = departments[0].Id
                },
                new Doctor
                {
                    FirstName = "Ayşe",
                    LastName = "Demir",
                    Title = "Prof. Dr.",
                    Email = "ayse.demir@hospital.com",
                    Phone = "0533 234 56 78",
                    Address = "İstanbul, Türkiye",
                    BirthDate = new DateTime(1968, 8, 22),
                    Gender = "Kadın",
                    Biography = "Nöroloji alanında 20 yıllık deneyim. Epilepsi tedavisi konusunda uzman.",
                    DepartmentId = departments[1].Id
                },
                new Doctor
                {
                    FirstName = "Mehmet",
                    LastName = "Kaya",
                    Title = "Prof. Dr.",
                    Email = "mehmet.kaya@hospital.com",
                    Phone = "0534 345 67 89",
                    Address = "İstanbul, Türkiye",
                    BirthDate = new DateTime(1972, 3, 10),
                    Gender = "Erkek",
                    Biography = "Ortopedi ve travmatoloji uzmanı. Protez cerrahisi konusunda deneyimli.",
                    DepartmentId = departments[2].Id
                },
                new Doctor
                {
                    FirstName = "Fatma",
                    LastName = "Özkan",
                    Title = "Doç. Dr.",
                    Email = "fatma.ozkan@hospital.com",
                    Phone = "0535 456 78 90",
                    Address = "İstanbul, Türkiye",
                    BirthDate = new DateTime(1975, 12, 5),
                    Gender = "Kadın",
                    Biography = "Dermatoloji uzmanı. Cilt kanseri tedavisi konusunda uzman.",
                    DepartmentId = departments[3].Id
                },
                new Doctor
                {
                    FirstName = "Ali",
                    LastName = "Çelik",
                    Title = "Prof. Dr.",
                    Email = "ali.celik@hospital.com",
                    Phone = "0536 567 89 01",
                    Address = "İstanbul, Türkiye",
                    BirthDate = new DateTime(1965, 7, 18),
                    Gender = "Erkek",
                    Biography = "Gastroenteroloji uzmanı. Endoskopi konusunda deneyimli.",
                    DepartmentId = departments[4].Id
                }
            };

            foreach (var doctor in doctors)
            {
                context.Doctors.Add(doctor);
            }
            context.SaveChanges();

            // Doktor-Uzmanlık ilişkileri
            var doctorSpecializations = new DoctorSpecialization[]
            {
                new DoctorSpecialization { DoctorId = doctors[0].Id, SpecializationId = specializations[0].Id },
                new DoctorSpecialization { DoctorId = doctors[0].Id, SpecializationId = specializations[1].Id },
                new DoctorSpecialization { DoctorId = doctors[1].Id, SpecializationId = specializations[2].Id },
                new DoctorSpecialization { DoctorId = doctors[1].Id, SpecializationId = specializations[3].Id },
                new DoctorSpecialization { DoctorId = doctors[2].Id, SpecializationId = specializations[4].Id },
                new DoctorSpecialization { DoctorId = doctors[2].Id, SpecializationId = specializations[5].Id },
                new DoctorSpecialization { DoctorId = doctors[3].Id, SpecializationId = specializations[6].Id },
                new DoctorSpecialization { DoctorId = doctors[3].Id, SpecializationId = specializations[7].Id },
                new DoctorSpecialization { DoctorId = doctors[4].Id, SpecializationId = specializations[8].Id },
                new DoctorSpecialization { DoctorId = doctors[4].Id, SpecializationId = specializations[9].Id }
            };

            foreach (var ds in doctorSpecializations)
            {
                context.DoctorSpecializations.Add(ds);
            }
            context.SaveChanges();

            // Eğitim bilgileri
            var educations = new Education[]
            {
                new Education
                {
                    Institution = "İstanbul Üniversitesi Tıp Fakültesi",
                    Degree = "Tıp Doktoru",
                    FieldOfStudy = "Tıp",
                    StartDate = new DateTime(1988, 9, 1),
                    EndDate = new DateTime(1994, 6, 1),
                    DoctorId = doctors[0].Id
                },
                new Education
                {
                    Institution = "Hacettepe Üniversitesi",
                    Degree = "Uzmanlık",
                    FieldOfStudy = "Kardiyoloji",
                    StartDate = new DateTime(1995, 9, 1),
                    EndDate = new DateTime(2000, 6, 1),
                    DoctorId = doctors[0].Id
                }
            };

            foreach (var education in educations)
            {
                context.Educations.Add(education);
            }
            context.SaveChanges();

            // Deneyim bilgileri
            var experiences = new Experience[]
            {
                new Experience
                {
                    Institution = "İstanbul Üniversitesi Hastanesi",
                    Position = "Kardiyoloji Uzmanı",
                    StartDate = new DateTime(2000, 7, 1),
                    EndDate = new DateTime(2010, 6, 30),
                    IsCurrentPosition = false,
                    DoctorId = doctors[0].Id
                },
                new Experience
                {
                    Institution = "Bu Hastane",
                    Position = "Kardiyoloji Bölüm Başkanı",
                    StartDate = new DateTime(2010, 7, 1),
                    IsCurrentPosition = true,
                    DoctorId = doctors[0].Id
                }
            };

            foreach (var experience in experiences)
            {
                context.Experiences.Add(experience);
            }
            context.SaveChanges();
        }
    }
}
