using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using subscription_booking_app.backend.Data;
using subscription_booking_app.backend.Models;
using Microsoft.EntityFrameworkCore;

namespace subscription_booking_app.backend.Services
{
    public class SeedDataService
    {
        private readonly AppDbContext _context;

        public SeedDataService(AppDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            try
            {
                // Recrear la base de datos completamente para evitar conflictos de claves
                Console.WriteLine("🗑️ Eliminando base de datos existente...");
                await _context.Database.EnsureDeletedAsync();
                
                Console.WriteLine("🔄 Creando nueva base de datos...");
                await _context.Database.EnsureCreatedAsync();

                Console.WriteLine("🔄 Regenerando datos de prueba con citas de ejemplo...");

                // Buscar usuario admin existente primero
                var existingAdmin = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == "admin@heero.test" && u.IsAdmin);

                User adminUser;
                if (existingAdmin != null)
                {
                    // Usar el admin existente y actualizar sus datos
                    adminUser = existingAdmin;
                    adminUser.FullName = "Admin Heero";
                    adminUser.Phone = "+1-555-0001";
                    adminUser.Avatar = "https://i.pravatar.cc/100?img=5";
                }
                else
                {
                    // Crear nuevo usuario administrador de prueba solo si no existe
                    adminUser = new User
                    {
                        Id = Guid.NewGuid(),
                        Username = "admin@heero.test",
                        Email = "admin@heero.test",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                        IsAdmin = true,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true,
                        FullName = "Admin Heero",
                        Phone = "+1-555-0001",
                        Avatar = "https://i.pravatar.cc/100?img=5"
                    };
                    _context.Users.Add(adminUser);
                }

                // Crear administrador adicional
                var adminUser2 = new User
                {
                    Id = Guid.NewGuid(),
                    Username = "admin.demo@heero.com",
                    Email = "admin.demo@heero.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("demo123"),
                    IsAdmin = true,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    FullName = "Admin Demo",
                    Phone = "+1-555-0002",
                    Avatar = "https://i.pravatar.cc/100?img=6"
                };

                _context.Users.Add(adminUser2);

                // Crear usuario cliente de prueba
                var testUser = new User
                {
                    Id = Guid.NewGuid(),
                    Username = "cliente@test.com",
                    Email = "cliente@test.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("cliente123"),
                    IsAdmin = false,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    TrialEndDate = DateTime.UtcNow.AddDays(7)
                };

                _context.Users.Add(testUser);

                // Crear más usuarios de prueba
                var user2 = new User
                {
                    Id = Guid.NewGuid(),
                    Username = "maria.gonzalez@test.com",
                    Email = "maria.gonzalez@test.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("maria123"),
                    IsAdmin = false,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    TrialEndDate = DateTime.UtcNow.AddDays(14)
                };

                var user3 = new User
                {
                    Id = Guid.NewGuid(),
                    Username = "carlos.rodriguez@test.com",
                    Email = "carlos.rodriguez@test.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("carlos123"),
                    IsAdmin = false,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    TrialEndDate = DateTime.UtcNow.AddDays(21)
                };

                var user4 = new User
                {
                    Id = Guid.NewGuid(),
                    Username = "ana.martinez@test.com",
                    Email = "ana.martinez@test.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("ana123"),
                    IsAdmin = false,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    TrialEndDate = DateTime.UtcNow.AddDays(10)
                };

                _context.Users.AddRange(new[] { user2, user3, user4 });

                // Crear múltiples perfiles de negocio
                var businessProfile1 = new BusinessProfile
                {
                    Id = Guid.NewGuid(),
                    AdminId = adminUser.Id,
                    BusinessName = "Heero Business Demo",
                    BusinessType = "Servicios Profesionales",
                    Email = "info@heerobusiness.com",
                    Phone = "+1-555-0123",
                    Address = "123 Demo Street, Demo City, DC 12345",
                    Description = "Negocio de demostración para Heero Business App con servicios de consultoría y desarrollo",
                    Website = "https://heerobusiness.example.com",
                    Logo = "https://dummyimage.com/120x120/667eea/ffffff&text=HB",
                    PrimaryColor = "#667eea",
                    SecondaryColor = "#764ba2",
                    WorkingDays = "1,2,3,4,5", // Lunes a Viernes
                    StartTime = TimeSpan.FromHours(9),
                    EndTime = TimeSpan.FromHours(18),
                    SlotDurationMinutes = 60,
                    BreakTimeMinutes = 0,
                    AllowOnlinePayments = false,
                    RequireAdvancePayment = false,
                    AdvancePaymentPercentage = 50.00m,
                    SendEmailReminders = true,
                    SendWhatsAppReminders = false,
                    ReminderHours = 24,
                    AllowCancellation = true,
                    CancellationHours = 24,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var businessProfile2 = new BusinessProfile
                {
                    Id = Guid.NewGuid(),
                    AdminId = adminUser2.Id,
                    BusinessName = "Clínica Salud Integral",
                    BusinessType = "Salud",
                    Email = "citas@saludintegral.com",
                    Phone = "+1-555-0234",
                    Address = "456 Health Ave, Medical District, MD 23456",
                    Description = "Centro médico especializado en consultas generales, fisioterapia y nutrición. Atención personalizada con profesionales certificados.",
                    Website = "https://saludintegral.example.com",
                    Logo = "https://dummyimage.com/120x120/2ecc71/ffffff&text=SI",
                    PrimaryColor = "#2ecc71",
                    SecondaryColor = "#27ae60",
                    WorkingDays = "1,2,3,4,5,6", // Lunes a Sábado
                    StartTime = TimeSpan.FromHours(8),
                    EndTime = TimeSpan.FromHours(19),
                    SlotDurationMinutes = 30,
                    BreakTimeMinutes = 15,
                    AllowOnlinePayments = true,
                    RequireAdvancePayment = false,
                    AdvancePaymentPercentage = 0,
                    SendEmailReminders = true,
                    SendWhatsAppReminders = true,
                    ReminderHours = 48,
                    AllowCancellation = true,
                    CancellationHours = 12,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var businessProfile3 = new BusinessProfile
                {
                    Id = Guid.NewGuid(),
                    AdminId = adminUser.Id, // Mismo admin puede tener múltiples negocios
                    BusinessName = "Bella Estética & Spa",
                    BusinessType = "Belleza",
                    Email = "reservas@bellaestetika.com",
                    Phone = "+1-555-0345",
                    Address = "789 Beauty Boulevard, Fashion District, FD 34567",
                    Description = "Spa y centro de belleza premium. Servicios de peluquería, tratamientos faciales, manicure, pedicure y relajación. Productos de alta calidad.",
                    Website = "https://bellaestetika.example.com",
                    Logo = "https://dummyimage.com/120x120/e74c3c/ffffff&text=BE",
                    PrimaryColor = "#e74c3c",
                    SecondaryColor = "#c0392b",
                    WorkingDays = "2,3,4,5,6", // Martes a Sábado
                    StartTime = TimeSpan.FromHours(10),
                    EndTime = TimeSpan.FromHours(20),
                    SlotDurationMinutes = 45,
                    BreakTimeMinutes = 15,
                    AllowOnlinePayments = true,
                    RequireAdvancePayment = true,
                    AdvancePaymentPercentage = 25.00m,
                    SendEmailReminders = true,
                    SendWhatsAppReminders = true,
                    ReminderHours = 24,
                    AllowCancellation = true,
                    CancellationHours = 4,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var businessProfile4 = new BusinessProfile
                {
                    Id = Guid.NewGuid(),
                    AdminId = adminUser2.Id,
                    BusinessName = "Academia Smart Learning",
                    BusinessType = "Educación",
                    Email = "info@smartlearning.edu",
                    Phone = "+1-555-0456",
                    Address = "321 Education Street, University District, UD 45678",
                    Description = "Centro educativo especializado en tutorías personalizadas, clases de idiomas y preparación académica. Metodología innovadora.",
                    Website = "https://smartlearning.example.com",
                    Logo = "https://dummyimage.com/120x120/f39c12/ffffff&text=SL",
                    PrimaryColor = "#f39c12",
                    SecondaryColor = "#d68910",
                    WorkingDays = "1,2,3,4,5,6", // Lunes a Sábado
                    StartTime = TimeSpan.FromHours(9),
                    EndTime = TimeSpan.FromHours(21),
                    SlotDurationMinutes = 60,
                    BreakTimeMinutes = 0,
                    AllowOnlinePayments = true,
                    RequireAdvancePayment = false,
                    AdvancePaymentPercentage = 0,
                    SendEmailReminders = true,
                    SendWhatsAppReminders = false,
                    ReminderHours = 48,
                    AllowCancellation = true,
                    CancellationHours = 24,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var businessProfile5 = new BusinessProfile
                {
                    Id = Guid.NewGuid(),
                    AdminId = adminUser.Id,
                    BusinessName = "Bufete Jurídico González & Asociados",
                    BusinessType = "Legal",
                    Email = "consultas@gonzalezabogados.com",
                    Phone = "+1-555-0567",
                    Address = "654 Law Firm Plaza, Legal District, LD 56789",
                    Description = "Firma legal especializada en derecho civil, mercantil y laboral. Más de 15 años de experiencia brindando asesoría jurídica.",
                    Website = "https://gonzalezabogados.example.com",
                    Logo = "https://dummyimage.com/120x120/34495e/ffffff&text=BG",
                    PrimaryColor = "#34495e",
                    SecondaryColor = "#2c3e50",
                    WorkingDays = "1,2,3,4,5", // Lunes a Viernes
                    StartTime = TimeSpan.FromHours(9),
                    EndTime = TimeSpan.FromHours(17),
                    SlotDurationMinutes = 45,
                    BreakTimeMinutes = 15,
                    AllowOnlinePayments = false,
                    RequireAdvancePayment = false,
                    AdvancePaymentPercentage = 0,
                    SendEmailReminders = true,
                    SendWhatsAppReminders = false,
                    ReminderHours = 48,
                    AllowCancellation = true,
                    CancellationHours = 48,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var businessProfile6 = new BusinessProfile
                {
                    Id = Guid.NewGuid(),
                    AdminId = adminUser2.Id,
                    BusinessName = "TechSolutions Pro",
                    BusinessType = "Tecnología",
                    Email = "soporte@techsolutions.com",
                    Phone = "+1-555-0678",
                    Address = "987 Tech Park, Innovation Hub, IH 67890",
                    Description = "Empresa de desarrollo de software y consultoría tecnológica. Especialistas en desarrollo web, apps móviles y transformación digital.",
                    Website = "https://techsolutions.example.com",
                    Logo = "https://dummyimage.com/120x120/9b59b6/ffffff&text=TS",
                    PrimaryColor = "#9b59b6",
                    SecondaryColor = "#8e44ad",
                    WorkingDays = "1,2,3,4,5", // Lunes a Viernes
                    StartTime = TimeSpan.FromHours(8),
                    EndTime = TimeSpan.FromHours(18),
                    SlotDurationMinutes = 90,
                    BreakTimeMinutes = 30,
                    AllowOnlinePayments = true,
                    RequireAdvancePayment = true,
                    AdvancePaymentPercentage = 50.00m,
                    SendEmailReminders = true,
                    SendWhatsAppReminders = true,
                    ReminderHours = 24,
                    AllowCancellation = true,
                    CancellationHours = 48,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.BusinessProfiles.AddRange(new[] { businessProfile1, businessProfile2, businessProfile3, businessProfile4, businessProfile5, businessProfile6 });

                // Crear categorías de servicio para cada negocio
                var categories = new List<ServiceCategory>();

                // Categorías para Heero Business Demo (Servicios Profesionales)
                categories.AddRange(new[]
                {
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        BusinessProfileId = businessProfile1.Id,
                        Name = "Consultoría",
                        Description = "Servicios de consultoría profesional y asesoramiento empresarial",
                        Color = "#667eea",
                        DisplayOrder = 1,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        BusinessProfileId = businessProfile1.Id,
                        Name = "Desarrollo",
                        Description = "Servicios de desarrollo de software y tecnología",
                        Color = "#764ba2",
                        DisplayOrder = 2,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                });

                // Categorías para Clínica Salud Integral
                categories.AddRange(new[]
                {
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        BusinessProfileId = businessProfile2.Id,
                        Name = "Consulta Médica",
                        Description = "Consultas médicas generales y especializadas",
                        Color = "#2ecc71",
                        DisplayOrder = 1,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        BusinessProfileId = businessProfile2.Id,
                        Name = "Fisioterapia",
                        Description = "Tratamientos de rehabilitación y fisioterapia",
                        Color = "#27ae60",
                        DisplayOrder = 2,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        BusinessProfileId = businessProfile2.Id,
                        Name = "Nutrición",
                        Description = "Consultas nutricionales y planes alimentarios",
                        Color = "#16a085",
                        DisplayOrder = 3,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                });

                // Categorías para Bella Estética & Spa
                categories.AddRange(new[]
                {
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        BusinessProfileId = businessProfile3.Id,
                        Name = "Peluquería",
                        Description = "Servicios de corte, peinado y tratamientos capilares",
                        Color = "#e74c3c",
                        DisplayOrder = 1,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        BusinessProfileId = businessProfile3.Id,
                        Name = "Estética Facial",
                        Description = "Tratamientos faciales y cuidado de la piel",
                        Color = "#c0392b",
                        DisplayOrder = 2,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        BusinessProfileId = businessProfile3.Id,
                        Name = "Manicure & Pedicure",
                        Description = "Cuidado completo de uñas de manos y pies",
                        Color = "#e67e22",
                        DisplayOrder = 3,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                });

                // Categorías para Academia Smart Learning
                categories.AddRange(new[]
                {
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        BusinessProfileId = businessProfile4.Id,
                        Name = "Idiomas",
                        Description = "Clases de idiomas personalizadas",
                        Color = "#f39c12",
                        DisplayOrder = 1,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        BusinessProfileId = businessProfile4.Id,
                        Name = "Tutorías Académicas",
                        Description = "Apoyo en materias específicas",
                        Color = "#d68910",
                        DisplayOrder = 2,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                });

                // Categorías para Bufete Jurídico
                categories.AddRange(new[]
                {
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        BusinessProfileId = businessProfile5.Id,
                        Name = "Consulta Legal",
                        Description = "Asesoramiento jurídico general",
                        Color = "#34495e",
                        DisplayOrder = 1,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        BusinessProfileId = businessProfile5.Id,
                        Name = "Derecho Civil",
                        Description = "Servicios de derecho civil y familiar",
                        Color = "#2c3e50",
                        DisplayOrder = 2,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                });

                // Categorías para TechSolutions Pro
                categories.AddRange(new[]
                {
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        BusinessProfileId = businessProfile6.Id,
                        Name = "Desarrollo Web",
                        Description = "Desarrollo de aplicaciones web",
                        Color = "#9b59b6",
                        DisplayOrder = 1,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new ServiceCategory
                    {
                        Id = Guid.NewGuid(),
                        BusinessProfileId = businessProfile6.Id,
                        Name = "Apps Móviles",
                        Description = "Desarrollo de aplicaciones móviles",
                        Color = "#8e44ad",
                        DisplayOrder = 2,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                });

                _context.ServiceCategories.AddRange(categories);

                // Crear servicios específicos para cada negocio
                var services = new List<Service>();

                // SERVICIOS PARA HEERO BUSINESS DEMO (Servicios Profesionales)
                services.AddRange(new[]
                {
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser.Id,
                        Name = "Consultoría Estratégica",
                        Description = "Análisis y planificación estratégica para negocios. Incluye evaluación de procesos, identificación de oportunidades de mejora y desarrollo de planes de acción.",
                        Duration = TimeSpan.FromMinutes(60),
                        Price = 150.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Consultoría",
                        ServiceType = "Consultoría",
                        Instructions = "Por favor traiga documentos financieros recientes y plan de negocio actual."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser.Id,
                        Name = "Consultoría Financiera",
                        Description = "Asesoramiento en gestión financiera, inversiones y planificación fiscal para empresas y particulares.",
                        Duration = TimeSpan.FromMinutes(90),
                        Price = 200.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Consultoría",
                        ServiceType = "Consultoría",
                        Instructions = "Traiga estados financieros de los últimos 3 años y documentación fiscal."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser.Id,
                        Name = "Desarrollo Web Personalizado",
                        Description = "Desarrollo de aplicaciones web personalizadas con tecnologías modernas. Incluye frontend, backend y base de datos.",
                        Duration = TimeSpan.FromMinutes(120),
                        Price = 250.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Desarrollo",
                        ServiceType = "Desarrollo",
                        Instructions = "Traiga wireframes, mockups y especificaciones técnicas si los tiene disponibles."
                    }
                });

                // SERVICIOS PARA CLÍNICA SALUD INTEGRAL
                services.AddRange(new[]
                {
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser2.Id,
                        Name = "Consulta Médica General",
                        Description = "Consulta médica general para chequeos de rutina, síntomas menores y seguimiento de tratamientos.",
                        Duration = TimeSpan.FromMinutes(30),
                        Price = 80.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Consulta Médica",
                        ServiceType = "Salud",
                        Instructions = "Traiga historial médico reciente y lista de medicamentos actuales."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser2.Id,
                        Name = "Consulta Especializada",
                        Description = "Consulta médica especializada para casos específicos que requieren atención detallada.",
                        Duration = TimeSpan.FromMinutes(45),
                        Price = 120.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Consulta Médica",
                        ServiceType = "Salud",
                        Instructions = "Traiga estudios previos y referencia del médico derivante."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser2.Id,
                        Name = "Sesión de Fisioterapia",
                        Description = "Tratamiento de fisioterapia para rehabilitación, dolor muscular y mejora de movilidad.",
                        Duration = TimeSpan.FromMinutes(45),
                        Price = 60.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Fisioterapia",
                        ServiceType = "Salud",
                        Instructions = "Use ropa cómoda y traiga estudios médicos relacionados con su condición."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser2.Id,
                        Name = "Consulta Nutricional",
                        Description = "Asesoramiento nutricional personalizado, plan de alimentación y seguimiento de objetivos de salud.",
                        Duration = TimeSpan.FromMinutes(50),
                        Price = 70.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Nutrición",
                        ServiceType = "Salud",
                        Instructions = "Complete el cuestionario alimentario previo y traiga análisis clínicos recientes."
                    }
                });

                // SERVICIOS PARA BELLA ESTÉTICA & SPA
                services.AddRange(new[]
                {
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser.Id,
                        Name = "Corte y Peinado",
                        Description = "Servicio completo de corte de cabello y peinado personalizado según su estilo y preferencias.",
                        Duration = TimeSpan.FromMinutes(60),
                        Price = 45.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Peluquería",
                        ServiceType = "Belleza",
                        Instructions = "Venga con el cabello limpio y traiga fotos de referencia si tiene algún estilo en mente."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser.Id,
                        Name = "Coloración y Mechas",
                        Description = "Servicio de coloración completa, mechas, balayage y tratamientos de color profesionales.",
                        Duration = TimeSpan.FromMinutes(120),
                        Price = 85.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Peluquería",
                        ServiceType = "Belleza",
                        Instructions = "No lave el cabello 24-48 horas antes del servicio. Traiga foto del color deseado."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser.Id,
                        Name = "Tratamiento Facial Hidratante",
                        Description = "Limpieza facial profunda, hidratación y tratamiento personalizado según tipo de piel.",
                        Duration = TimeSpan.FromMinutes(75),
                        Price = 65.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Estética Facial",
                        ServiceType = "Belleza",
                        Instructions = "No use productos agresivos en la piel 24 horas antes del tratamiento."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser.Id,
                        Name = "Manicure Completa",
                        Description = "Servicio completo de cuidado de uñas de manos, incluye esmaltado y diseños básicos.",
                        Duration = TimeSpan.FromMinutes(60),
                        Price = 35.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Manicure & Pedicure",
                        ServiceType = "Belleza",
                        Instructions = "Retire esmalte anterior y evite cortar cutículas 2 días antes."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser.Id,
                        Name = "Pedicure Spa",
                        Description = "Tratamiento completo de pies con exfoliación, hidratación y esmaltado profesional.",
                        Duration = TimeSpan.FromMinutes(75),
                        Price = 45.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Manicure & Pedicure",
                        ServiceType = "Belleza",
                        Instructions = "Use calzado abierto y evite depilarse las piernas 24 horas antes."
                    }
                });

                // SERVICIOS PARA ACADEMIA SMART LEARNING
                services.AddRange(new[]
                {
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser2.Id,
                        Name = "Clases de Inglés Personalizada",
                        Description = "Clases individuales de inglés adaptadas a su nivel y objetivos específicos de aprendizaje.",
                        Duration = TimeSpan.FromMinutes(60),
                        Price = 40.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Idiomas",
                        ServiceType = "Educación",
                        Instructions = "Traiga material de estudio actual y defina sus objetivos de aprendizaje."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser2.Id,
                        Name = "Preparación TOEFL/IELTS",
                        Description = "Preparación intensiva para exámenes internacionales de inglés con técnicas específicas.",
                        Duration = TimeSpan.FromMinutes(90),
                        Price = 60.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Idiomas",
                        ServiceType = "Educación",
                        Instructions = "Realice el examen de diagnóstico online antes de la primera clase."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser2.Id,
                        Name = "Tutoría de Matemáticas",
                        Description = "Apoyo académico en matemáticas para estudiantes de secundaria y universitarios.",
                        Duration = TimeSpan.FromMinutes(50),
                        Price = 35.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Tutorías Académicas",
                        ServiceType = "Educación",
                        Instructions = "Traiga los temas específicos donde necesita ayuda y ejercicios de práctica."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser2.Id,
                        Name = "Apoyo en Física y Química",
                        Description = "Clases de refuerzo en ciencias exactas con experimentos prácticos y teoría aplicada.",
                        Duration = TimeSpan.FromMinutes(60),
                        Price = 40.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Tutorías Académicas",
                        ServiceType = "Educación",
                        Instructions = "Traiga su programa de estudios y exámenes anteriores para revisión."
                    }
                });

                // SERVICIOS PARA BUFETE JURÍDICO GONZÁLEZ & ASOCIADOS
                services.AddRange(new[]
                {
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser.Id,
                        Name = "Consulta Jurídica General",
                        Description = "Asesoramiento legal general, revisión de contratos y orientación en temas legales básicos.",
                        Duration = TimeSpan.FromMinutes(45),
                        Price = 120.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Consulta Legal",
                        ServiceType = "Legal",
                        Instructions = "Traiga toda la documentación relevante al caso y prepare una descripción detallada de la situación."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser.Id,
                        Name = "Asesoría en Derecho Laboral",
                        Description = "Especialización en conflictos laborales, despidos, acuerdos y derechos del trabajador.",
                        Duration = TimeSpan.FromMinutes(60),
                        Price = 150.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Derecho Civil",
                        ServiceType = "Legal",
                        Instructions = "Traiga contrato laboral, comunicaciones con la empresa y documentación del conflicto."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser.Id,
                        Name = "Redacción de Contratos",
                        Description = "Elaboración y revisión de contratos comerciales, de servicios y acuerdos legales.",
                        Duration = TimeSpan.FromMinutes(90),
                        Price = 200.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Derecho Civil",
                        ServiceType = "Legal",
                        Instructions = "Defina claramente los términos del acuerdo y traiga borradores existentes si los tiene."
                    }
                });

                // SERVICIOS PARA TECHSOLUTIONS PRO
                services.AddRange(new[]
                {
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser2.Id,
                        Name = "Desarrollo de Sitio Web Empresarial",
                        Description = "Creación de sitios web corporativos con diseño responsive, CMS y optimización SEO.",
                        Duration = TimeSpan.FromMinutes(120),
                        Price = 300.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Desarrollo Web",
                        ServiceType = "Tecnología",
                        Instructions = "Prepare su contenido, logo, imágenes y defina las funcionalidades requeridas."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser2.Id,
                        Name = "E-commerce Personalizado",
                        Description = "Desarrollo de tiendas online con carrito de compras, pasarelas de pago y gestión de inventario.",
                        Duration = TimeSpan.FromMinutes(150),
                        Price = 450.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Desarrollo Web",
                        ServiceType = "Tecnología",
                        Instructions = "Prepare catálogo de productos, métodos de pago y políticas de envío."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser2.Id,
                        Name = "App Móvil Nativa",
                        Description = "Desarrollo de aplicaciones móviles nativas para iOS y Android con diseño intuitivo.",
                        Duration = TimeSpan.FromMinutes(180),
                        Price = 500.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Apps Móviles",
                        ServiceType = "Tecnología",
                        Instructions = "Defina las funcionalidades principales, público objetivo y plataformas requeridas."
                    },
                    new Service
                    {
                        Id = Guid.NewGuid(),
                        CreatedByUserId = adminUser2.Id,
                        Name = "Mantenimiento y Soporte Técnico",
                        Description = "Servicio de mantenimiento continuo, updates de seguridad y soporte técnico para aplicaciones.",
                        Duration = TimeSpan.FromMinutes(60),
                        Price = 80.00m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Category = "Apps Móviles",
                        ServiceType = "Tecnología",
                        Instructions = "Describa los problemas actuales y proporcione acceso a los sistemas."
                    }
                });

                _context.Services.AddRange(services);

                // Crear empleados para cada negocio
                var employees = new List<User>();

                // Empleados para Heero Business Demo (Servicios Profesionales)
                employees.AddRange(new[]
                {
                    new User
                    {
                        Id = Guid.NewGuid(),
                        Username = "sofia.consultora@heero.com",
                        Email = "sofia.consultora@heero.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("sofia123"),
                        FullName = "Sofía Herrera",
                        Phone = "+1-555-0201",
                        IsEmployee = true,
                        BusinessId = businessProfile1.Id,
                        EmployeeRole = "Consultora Senior",
                        Specializations = "Consultoría Estratégica, Análisis de Procesos",
                        CanManageAppointments = true,
                        CanViewReports = true,
                        CanManageServices = false,
                        CommissionPercentage = 25.0m,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    },
                    new User
                    {
                        Id = Guid.NewGuid(),
                        Username = "diego.developer@heero.com",
                        Email = "diego.developer@heero.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("diego123"),
                        FullName = "Diego Ramírez",
                        Phone = "+1-555-0202",
                        IsEmployee = true,
                        BusinessId = businessProfile1.Id,
                        EmployeeRole = "Desarrollador Full Stack",
                        Specializations = "React, .NET, Azure, Consultoría Técnica",
                        CanManageAppointments = true,
                        CanViewReports = false,
                        CanManageServices = false,
                        CommissionPercentage = 20.0m,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    }
                });

                // Empleados para Clínica Salud Integral
                employees.AddRange(new[]
                {
                    new User
                    {
                        Id = Guid.NewGuid(),
                        Username = "dra.patricia@saludintegral.com",
                        Email = "dra.patricia@saludintegral.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("patricia123"),
                        FullName = "Dra. Patricia López",
                        Phone = "+1-555-0301",
                        IsEmployee = true,
                        BusinessId = businessProfile2.Id,
                        EmployeeRole = "Médico General",
                        Specializations = "Medicina General, Consultas Preventivas",
                        CanManageAppointments = true,
                        CanViewReports = true,
                        CanManageServices = false,
                        CommissionPercentage = 40.0m,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    },
                    new User
                    {
                        Id = Guid.NewGuid(),
                        Username = "enfermera.carmen@saludintegral.com",
                        Email = "enfermera.carmen@saludintegral.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("carmen123"),
                        FullName = "Carmen Ruiz",
                        Phone = "+1-555-0302",
                        IsEmployee = true,
                        BusinessId = businessProfile2.Id,
                        EmployeeRole = "Enfermera",
                        Specializations = "Primeros Auxilios, Cuidados Básicos, Laboratorio",
                        CanManageAppointments = true,
                        CanViewReports = false,
                        CanManageServices = false,
                        CommissionPercentage = 15.0m,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    }
                });

                // Empleados para Bella Estética & Spa
                employees.AddRange(new[]
                {
                    new User
                    {
                        Id = Guid.NewGuid(),
                        Username = "valentina.esteticista@bellaestetica.com",
                        Email = "valentina.esteticista@bellaestetica.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("valentina123"),
                        FullName = "Valentina Torres",
                        Phone = "+1-555-0401",
                        IsEmployee = true,
                        BusinessId = businessProfile3.Id,
                        EmployeeRole = "Esteticista Senior",
                        Specializations = "Tratamientos Faciales, Limpieza Profunda, Anti-aging",
                        CanManageAppointments = true,
                        CanViewReports = true,
                        CanManageServices = false,
                        CommissionPercentage = 35.0m,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    },
                    new User
                    {
                        Id = Guid.NewGuid(),
                        Username = "lucia.masajista@bellaestetica.com",
                        Email = "lucia.masajista@bellaestetica.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("lucia123"),
                        FullName = "Lucía Mendoza",
                        Phone = "+1-555-0402",
                        IsEmployee = true,
                        BusinessId = businessProfile3.Id,
                        EmployeeRole = "Masajista Terapéutica",
                        Specializations = "Masajes Relajantes, Terapéuticos, Piedras Calientes",
                        CanManageAppointments = true,
                        CanViewReports = false,
                        CanManageServices = false,
                        CommissionPercentage = 30.0m,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    }
                });

                // Empleados para Academia Smart Learning
                employees.AddRange(new[]
                {
                    new User
                    {
                        Id = Guid.NewGuid(),
                        Username = "prof.martinez@smartlearning.com",
                        Email = "prof.martinez@smartlearning.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("martinez123"),
                        FullName = "Prof. Roberto Martínez",
                        Phone = "+1-555-0501",
                        IsEmployee = true,
                        BusinessId = businessProfile4.Id,
                        EmployeeRole = "Profesor de Matemáticas",
                        Specializations = "Matemáticas, Física, Preparación Universitaria",
                        CanManageAppointments = true,
                        CanViewReports = false,
                        CanManageServices = false,
                        CommissionPercentage = 50.0m,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    },
                    new User
                    {
                        Id = Guid.NewGuid(),
                        Username = "prof.elena@smartlearning.com",
                        Email = "prof.elena@smartlearning.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("elena123"),
                        FullName = "Prof. Elena Castillo",
                        Phone = "+1-555-0502",
                        IsEmployee = true,
                        BusinessId = businessProfile4.Id,
                        EmployeeRole = "Profesora de Idiomas",
                        Specializations = "Inglés, Francés, Español para Extranjeros",
                        CanManageAppointments = true,
                        CanViewReports = false,
                        CanManageServices = false,
                        CommissionPercentage = 45.0m,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    }
                });

                // Empleados para Bufete Jurídico González
                employees.AddRange(new[]
                {
                    new User
                    {
                        Id = Guid.NewGuid(),
                        Username = "abogada.fernandez@bufetelegal.com",
                        Email = "abogada.fernandez@bufetelegal.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("fernandez123"),
                        FullName = "Lic. María Fernández",
                        Phone = "+1-555-0601",
                        IsEmployee = true,
                        BusinessId = businessProfile5.Id,
                        EmployeeRole = "Abogada Especialista",
                        Specializations = "Derecho Laboral, Civil, Contratos",
                        CanManageAppointments = true,
                        CanViewReports = true,
                        CanManageServices = false,
                        CommissionPercentage = 60.0m,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    }
                });

                // Empleados para TechSolutions Pro
                employees.AddRange(new[]
                {
                    new User
                    {
                        Id = Guid.NewGuid(),
                        Username = "tecnico.andres@techsolutions.com",
                        Email = "tecnico.andres@techsolutions.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("andres123"),
                        FullName = "Andrés Vargas",
                        Phone = "+1-555-0701",
                        IsEmployee = true,
                        BusinessId = businessProfile6.Id,
                        EmployeeRole = "Técnico Senior",
                        Specializations = "Reparación Hardware, Redes, Soporte Técnico",
                        CanManageAppointments = true,
                        CanViewReports = false,
                        CanManageServices = false,
                        CommissionPercentage = 30.0m,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    },
                    new User
                    {
                        Id = Guid.NewGuid(),
                        Username = "especialista.sara@techsolutions.com",
                        Email = "especialista.sara@techsolutions.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("sara123"),
                        FullName = "Sara Morales",
                        Phone = "+1-555-0702",
                        IsEmployee = true,
                        BusinessId = businessProfile6.Id,
                        EmployeeRole = "Especialista en Software",
                        Specializations = "Configuración Software, Capacitación, Instalaciones",
                        CanManageAppointments = true,
                        CanViewReports = false,
                        CanManageServices = false,
                        CommissionPercentage = 25.0m,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    }
                });

                _context.Users.AddRange(employees);
                Console.WriteLine($"✅ {employees.Count} empleados creados para los negocios");

                // Crear perfiles de clientes para diferentes negocios
                var customerProfiles = new List<CustomerProfile>();

                // Cliente para Heero Business Demo
                customerProfiles.Add(new CustomerProfile
                {
                    Id = Guid.NewGuid(),
                    UserId = testUser.Id,
                    BusinessId = businessProfile1.Id,
                    FirstName = "Cliente",
                    LastName = "Demo",
                    Phone = "+1-555-0456",
                    PreferredContactMethod = "email",
                    TotalSpent = 0,
                    TotalAppointments = 0,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Status = "Active"
                });

                // Cliente para Clínica Salud Integral
                customerProfiles.Add(new CustomerProfile
                {
                    Id = Guid.NewGuid(),
                    UserId = user2.Id,
                    BusinessId = businessProfile2.Id,
                    FirstName = "María",
                    LastName = "González",
                    Phone = "+1-555-0789",
                    PreferredContactMethod = "email",
                    TotalSpent = 150.00m,
                    TotalAppointments = 2,
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow,
                    Status = "Active",
                    CustomerSegment = "Regular"
                });

                // Cliente para Bella Estética & Spa
                customerProfiles.Add(new CustomerProfile
                {
                    Id = Guid.NewGuid(),
                    UserId = user3.Id,
                    BusinessId = businessProfile3.Id,
                    FirstName = "Carlos",
                    LastName = "Rodríguez",
                    Phone = "+1-555-0987",
                    PreferredContactMethod = "email",
                    TotalSpent = 500.00m,
                    TotalAppointments = 5,
                    CreatedAt = DateTime.UtcNow.AddDays(-60),
                    UpdatedAt = DateTime.UtcNow,
                    Status = "Active",
                    CustomerSegment = "VIP"
                });

                // Cliente para Academia Smart Learning
                customerProfiles.Add(new CustomerProfile
                {
                    Id = Guid.NewGuid(),
                    UserId = user4.Id,
                    BusinessId = businessProfile4.Id,
                    FirstName = "Ana",
                    LastName = "Martínez",
                    Phone = "+1-555-0654",
                    PreferredContactMethod = "email",
                    TotalSpent = 80.00m,
                    TotalAppointments = 1,
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    UpdatedAt = DateTime.UtcNow,
                    Status = "Active",
                    CustomerSegment = "New"
                });

                // Clientes adicionales para otros negocios
                customerProfiles.Add(new CustomerProfile
                {
                    Id = Guid.NewGuid(),
                    UserId = testUser.Id,
                    BusinessId = businessProfile5.Id, // Bufete Jurídico
                    FirstName = "Cliente",
                    LastName = "Demo",
                    Phone = "+1-555-0456",
                    PreferredContactMethod = "email",
                    TotalSpent = 240.00m,
                    TotalAppointments = 2,
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    UpdatedAt = DateTime.UtcNow,
                    Status = "Active",
                    CustomerSegment = "Regular"
                });

                customerProfiles.Add(new CustomerProfile
                {
                    Id = Guid.NewGuid(),
                    UserId = user2.Id,
                    BusinessId = businessProfile6.Id, // TechSolutions Pro
                    FirstName = "María",
                    LastName = "González",
                    Phone = "+1-555-0789",
                    PreferredContactMethod = "email",
                    TotalSpent = 800.00m,
                    TotalAppointments = 3,
                    CreatedAt = DateTime.UtcNow.AddDays(-45),
                    UpdatedAt = DateTime.UtcNow,
                    Status = "Active",
                    CustomerSegment = "VIP"
                });

                _context.CustomerProfiles.AddRange(customerProfiles);

                // Asegurar que el negocio principal del admin tenga más clientes para el panel
                // Si faltan perfiles para Heero Business Demo, crear para usuarios existentes
                var extraCustomers = new List<CustomerProfile>();
                if (!customerProfiles.Any(cp => cp.BusinessId == businessProfile1.Id && cp.UserId == user2.Id))
                {
                    extraCustomers.Add(new CustomerProfile
                    {
                        Id = Guid.NewGuid(),
                        UserId = user2.Id,
                        BusinessId = businessProfile1.Id,
                        FirstName = "María",
                        LastName = "González",
                        Phone = "+1-555-0789",
                        PreferredContactMethod = "Email",
                        TotalSpent = 220.00m,
                        TotalAppointments = 2,
                        CreatedAt = DateTime.UtcNow.AddDays(-20),
                        UpdatedAt = DateTime.UtcNow,
                        Status = "Active",
                        CustomerSegment = "Regular"
                    });
                }
                if (!customerProfiles.Any(cp => cp.BusinessId == businessProfile1.Id && cp.UserId == user4.Id))
                {
                    extraCustomers.Add(new CustomerProfile
                    {
                        Id = Guid.NewGuid(),
                        UserId = user4.Id,
                        BusinessId = businessProfile1.Id,
                        FirstName = "Ana",
                        LastName = "Martínez",
                        Phone = "+1-555-0654",
                        PreferredContactMethod = "WhatsApp",
                        TotalSpent = 95.00m,
                        TotalAppointments = 1,
                        CreatedAt = DateTime.UtcNow.AddDays(-12),
                        UpdatedAt = DateTime.UtcNow,
                        Status = "Active",
                        CustomerSegment = "New"
                    });
                }
                if (extraCustomers.Any())
                {
                    customerProfiles.AddRange(extraCustomers);
                    _context.CustomerProfiles.AddRange(extraCustomers);
                }

                // Crear citas de ejemplo distribuidas entre los diferentes negocios
                var appointments = new List<Appointment>();
                
                var today = DateTime.Today;
                var tomorrow = DateTime.Today.AddDays(1);
                var dayAfterTomorrow = DateTime.Today.AddDays(2);
                var nextWeek = DateTime.Today.AddDays(7);

                // Citas para Heero Business Demo (Consultoría)
                var consultoriaServices = services.Where(s => s.Name.Contains("Consultoría") || s.Name.Contains("Estrategia") || s.Name.Contains("Auditoría")).ToList();
                if (consultoriaServices.Any())
                {
                    appointments.AddRange(new[]
                    {
                        new Appointment
                        {
                            Id = Guid.NewGuid(),
                            UserId = user2.Id, // Maria García
                            ServiceId = consultoriaServices.First().Id,
                            AppointmentDate = today.AddHours(10), // 10:00 AM hoy
                            Status = "Confirmed",
                            Notes = "Consultoría inicial para nueva estrategia empresarial",
                            CreatedAt = DateTime.UtcNow.AddDays(-2),
                            UpdatedAt = DateTime.UtcNow.AddDays(-2)
                        },
                        new Appointment
                        {
                            Id = Guid.NewGuid(),
                            UserId = user4.Id, // Ana López
                            ServiceId = consultoriaServices.Skip(1).FirstOrDefault()?.Id ?? consultoriaServices.First().Id,
                            AppointmentDate = tomorrow.AddHours(14), // 2:00 PM mañana
                            Status = "Confirmed",
                            Notes = "Revisión de auditoría financiera",
                            CreatedAt = DateTime.UtcNow.AddDays(-1),
                            UpdatedAt = DateTime.UtcNow.AddDays(-1)
                        }
                    });
                }

                // Citas para Clínica Salud Integral
                var healthServices = services.Where(s => s.Name.Contains("Médica") || s.Name.Contains("Cardiología") || s.Name.Contains("Dermatología")).ToList();
                if (healthServices.Any())
                {
                    appointments.AddRange(new[]
                    {
                        new Appointment
                        {
                            Id = Guid.NewGuid(),
                            UserId = user3.Id, // Carlos Rodriguez
                            ServiceId = healthServices.First().Id,
                            AppointmentDate = today.AddHours(15), // 3:00 PM hoy
                            Status = "Confirmed",
                            Notes = "Consulta médica general - checkup anual",
                            CreatedAt = DateTime.UtcNow.AddDays(-3),
                            UpdatedAt = DateTime.UtcNow.AddDays(-3)
                        },
                        new Appointment
                        {
                            Id = Guid.NewGuid(),
                            UserId = user3.Id, // Carlos Rodriguez
                            ServiceId = healthServices.Skip(1).FirstOrDefault()?.Id ?? healthServices.First().Id,
                            AppointmentDate = dayAfterTomorrow.AddHours(9), // 9:00 AM pasado mañana
                            Status = "Confirmed",
                            Notes = "Consulta de cardiología - seguimiento",
                            CreatedAt = DateTime.UtcNow.AddHours(-18),
                            UpdatedAt = DateTime.UtcNow.AddHours(-18)
                        }
                    });
                }

                // Citas para Bella Estética & Spa
                var beautyServices = services.Where(s => s.Name.Contains("Facial") || s.Name.Contains("Manicure") || s.Name.Contains("Masaje")).ToList();
                if (beautyServices.Any())
                {
                    appointments.AddRange(new[]
                    {
                        new Appointment
                        {
                            Id = Guid.NewGuid(),
                            UserId = user2.Id, // Maria García
                            ServiceId = beautyServices.First().Id,
                            AppointmentDate = tomorrow.AddHours(11), // 11:00 AM mañana
                            Status = "Confirmed",
                            Notes = "Tratamiento facial hidratante - sesión mensual",
                            CreatedAt = DateTime.UtcNow.AddDays(-1),
                            UpdatedAt = DateTime.UtcNow.AddDays(-1)
                        },
                        new Appointment
                        {
                            Id = Guid.NewGuid(),
                            UserId = user4.Id, // Ana López
                            ServiceId = beautyServices.Skip(1).FirstOrDefault()?.Id ?? beautyServices.First().Id,
                            AppointmentDate = nextWeek.AddHours(16), // 4:00 PM próxima semana
                            Status = "Confirmed",
                            Notes = "Manicure y pedicure para evento especial",
                            CreatedAt = DateTime.UtcNow.AddHours(-6),
                            UpdatedAt = DateTime.UtcNow.AddHours(-6)
                        }
                    });
                }

                // Citas para Academia Smart Learning
                var educationServices = services.Where(s => s.Name.Contains("Inglés") || s.Name.Contains("Programación") || s.Name.Contains("Excel")).ToList();
                if (educationServices.Any())
                {
                    appointments.AddRange(new[]
                    {
                        new Appointment
                        {
                            Id = Guid.NewGuid(),
                            UserId = user3.Id, // Carlos Rodriguez
                            ServiceId = educationServices.First().Id,
                            AppointmentDate = dayAfterTomorrow.AddHours(18), // 6:00 PM pasado mañana
                            Status = "Confirmed",
                            Notes = "Clase de inglés nivel intermedio",
                            CreatedAt = DateTime.UtcNow.AddDays(-4),
                            UpdatedAt = DateTime.UtcNow.AddDays(-4)
                        },
                        new Appointment
                        {
                            Id = Guid.NewGuid(),
                            UserId = user4.Id, // Ana López
                            ServiceId = educationServices.Skip(1).FirstOrDefault()?.Id ?? educationServices.First().Id,
                            AppointmentDate = nextWeek.AddHours(19), // 7:00 PM próxima semana
                            Status = "Confirmed",
                            Notes = "Tutoría de programación - proyecto final",
                            CreatedAt = DateTime.UtcNow.AddHours(-12),
                            UpdatedAt = DateTime.UtcNow.AddHours(-12)
                        }
                    });
                }

                // Citas para TechSolutions Pro
                var techServices = services.Where(s => s.Name.Contains("Soporte") || s.Name.Contains("Desarrollo") || s.Name.Contains("Cloud")).ToList();
                if (techServices.Any())
                {
                    appointments.AddRange(new[]
                    {
                        new Appointment
                        {
                            Id = Guid.NewGuid(),
                            UserId = user2.Id, // Maria García
                            ServiceId = techServices.First().Id,
                            AppointmentDate = tomorrow.AddHours(9), // 9:00 AM mañana
                            Status = "Confirmed",
                            Notes = "Soporte técnico - migración a cloud",
                            CreatedAt = DateTime.UtcNow.AddDays(-2),
                            UpdatedAt = DateTime.UtcNow.AddDays(-2)
                        },
                        new Appointment
                        {
                            Id = Guid.NewGuid(),
                            UserId = user4.Id, // Ana López
                            ServiceId = techServices.Skip(1).FirstOrDefault()?.Id ?? techServices.First().Id,
                            AppointmentDate = nextWeek.AddHours(10), // 10:00 AM próxima semana
                            Status = "Confirmed",
                            Notes = "Reunión de desarrollo - planning sprint",
                            CreatedAt = DateTime.UtcNow.AddHours(-8),
                            UpdatedAt = DateTime.UtcNow.AddHours(-8)
                        }
                    });
                }

                // Agregar algunas citas canceladas y pendientes para mostrar diferentes estados
                if (consultoriaServices.Any())
                {
                    appointments.Add(new Appointment
                    {
                        Id = Guid.NewGuid(),
                        UserId = user3.Id,
                        ServiceId = consultoriaServices.First().Id,
                        AppointmentDate = tomorrow.AddHours(12), // 12:00 PM mañana
                        Status = "Cancelled",
                        Notes = "Cita cancelada por conflicto de horarios",
                        CreatedAt = DateTime.UtcNow.AddHours(-10),
                        UpdatedAt = DateTime.UtcNow.AddHours(-2)
                    });
                }

                if (healthServices.Any())
                {
                    appointments.Add(new Appointment
                    {
                        Id = Guid.NewGuid(),
                        UserId = user2.Id,
                        ServiceId = healthServices.First().Id,
                        AppointmentDate = nextWeek.AddHours(8), // 8:00 AM próxima semana
                        Status = "Pending",
                        Notes = "Cita pendiente de confirmación",
                        CreatedAt = DateTime.UtcNow.AddHours(-4),
                        UpdatedAt = DateTime.UtcNow.AddHours(-4)
                    });
                }

                _context.Appointments.AddRange(appointments);

                // CONFIGURACIONES: Templates de notificaciones base por negocio
                var notificationTemplates = new List<NotificationTemplate>();
                var allBusinesses = new[] { businessProfile1, businessProfile2, businessProfile3, businessProfile4, businessProfile5, businessProfile6 };
                foreach (var biz in allBusinesses)
                {
                    notificationTemplates.AddRange(new[]
                    {
                        new NotificationTemplate
                        {
                            Id = Guid.NewGuid(),
                            BusinessId = biz.Id,
                            Type = "appointment_confirmation",
                            Channel = "email",
                            Subject = "Confirmación de cita",
                            Message = "Hola {CustomerFirstName}, tu cita para {ServiceName} el {AppointmentDate} a las {AppointmentTime} ha sido confirmada.",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        },
                        new NotificationTemplate
                        {
                            Id = Guid.NewGuid(),
                            BusinessId = biz.Id,
                            Type = "appointment_reminder",
                            Channel = "email",
                            Subject = "Recordatorio de cita",
                            Message = "Recordatorio: {ServiceName} el {AppointmentDate} a las {AppointmentTime}. ¡Te esperamos!",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        },
                        new NotificationTemplate
                        {
                            Id = Guid.NewGuid(),
                            BusinessId = biz.Id,
                            Type = "appointment_reminder",
                            Channel = "whatsapp",
                            Subject = string.Empty,
                            Message = "Recordatorio: {ServiceName} {AppointmentDate} {AppointmentTime}",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        },
                        new NotificationTemplate
                        {
                            Id = Guid.NewGuid(),
                            BusinessId = biz.Id,
                            Type = "appointment_cancelled",
                            Channel = "email",
                            Subject = "Cita cancelada",
                            Message = "Tu cita para {ServiceName} del {AppointmentDate} ha sido cancelada.",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        },
                        new NotificationTemplate
                        {
                            Id = Guid.NewGuid(),
                            BusinessId = biz.Id,
                            Type = "payment_pending",
                            Channel = "email",
                            Subject = "Pago pendiente",
                            Message = "Tienes un pago pendiente asociado a tu próxima cita.",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        }
                    });
                }
                _context.NotificationTemplates.AddRange(notificationTemplates);

                // ANALÍTICAS: marcar algunas citas como completadas y crear pagos
                var rand = new Random();
                var methodOptions = new[] { "mercadopago", "stripe", "cash", "transfer" };

                // Mapa rápido de servicios y negocios
                var serviceMap = services.ToDictionary(s => s.Id, s => s);
                var businessList = allBusinesses.ToList(); // Lista en lugar de diccionario para permitir múltiples negocios por admin

                var completedAppointments = appointments
                    .Where(a => a.AppointmentDate <= DateTime.UtcNow.AddHours(-1))
                    .Take(8)
                    .ToList();

                // Construir lookup de usuarios (admins, clientes y empleados)
                var allUsers = new List<User> { adminUser, adminUser2, testUser, user2, user3, user4 };
                allUsers.AddRange(employees);

                foreach (var appt in completedAppointments)
                {
                    appt.Status = "Completed";
                    var service = serviceMap[appt.ServiceId];
                    var biz = businessList.FirstOrDefault(b => b.AdminId == service.CreatedByUserId);

                    // Buscar perfil de cliente para este negocio; si no existe, crearlo básico
                    var cp = customerProfiles.FirstOrDefault(c => c.UserId == appt.UserId && c.BusinessId == biz.Id);
                    if (cp == null)
                    {
                        var email = allUsers.FirstOrDefault(u => u.Id == appt.UserId)?.Email ?? "cliente@test.com";
                        var (fn, ln) = GetNamesForUser(email);
                        cp = new CustomerProfile
                        {
                            Id = Guid.NewGuid(),
                            UserId = appt.UserId,
                            BusinessId = biz.Id,
                            FirstName = fn,
                            LastName = ln,
                            Phone = "+1-555-0100",
                            PreferredContactMethod = "Email",
                            TotalSpent = 0,
                            TotalAppointments = 0,
                            CreatedAt = DateTime.UtcNow.AddDays(-7),
                            UpdatedAt = DateTime.UtcNow,
                            Status = "Active",
                            CustomerSegment = "New"
                        };
                        customerProfiles.Add(cp);
                        _context.CustomerProfiles.Add(cp);
                    }

                    // Crear pago completado por el total del servicio
                    var payment = new Payment
                    {
                        Id = Guid.NewGuid(),
                        AppointmentId = appt.Id,
                        CustomerId = cp.Id,
                        PaymentType = "full_payment",
                        Amount = service.Price,
                        Currency = "ARS",
                        Status = "completed",
                        PaymentMethod = methodOptions[rand.Next(methodOptions.Length)],
                        ExternalPaymentId = $"TXN_{DateTime.UtcNow.Ticks}_{rand.Next(1000,9999)}",
                        PaymentGatewayResponse = "{\"status\":\"approved\"}",
                        PaidAt = appt.AppointmentDate <= DateTime.UtcNow ? appt.AppointmentDate.AddHours(1) : DateTime.UtcNow,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    _context.Payments.Add(payment);
                }

                // Guardar todos los cambios
                await _context.SaveChangesAsync();
                
                Console.WriteLine("🎉 ¡Datos de prueba regenerados exitosamente!");
                Console.WriteLine($"🏢 Total de negocios creados: 6");
                Console.WriteLine($"📋 Total de servicios creados: {services.Count}");
                Console.WriteLine($"📅 Total de citas creadas: {appointments.Count}");
                Console.WriteLine($"👥 Total de usuarios creados: 4 (1 admin + 3 clientes)");
                Console.WriteLine($"👨‍💼 Total de empleados creados: {employees.Count()}");
                Console.WriteLine($"🏷️ Total de categorías creadas: {categories.Count}");
                Console.WriteLine("🏆 Negocios disponibles:");
                Console.WriteLine("   • Heero Business Demo (Consultoría Empresarial)");
                Console.WriteLine("   • Clínica Salud Integral (Servicios Médicos)");
                Console.WriteLine("   • Bella Estética & Spa (Belleza y Bienestar)");
                Console.WriteLine("   • Academia Smart Learning (Educación)");
                Console.WriteLine("   • Bufete Jurídico González (Servicios Legales)");
                Console.WriteLine("   • TechSolutions Pro (Tecnología)");
                Console.WriteLine("📊 Cada negocio tiene servicios específicos para pruebas realistas de agendamiento");
            }
            catch (Exception ex)
            {
                // Log del error (en una implementación real usarías un logger)
                throw new Exception($"Error al crear datos de prueba: {ex.Message}", ex);
            }
        }

        private Task<List<Appointment>> CreateAdminTestData(List<BusinessProfile> businessProfiles, List<Service> services, List<User> users, List<User> employees)
        {
            var appointments = new List<Appointment>();
            var today = DateTime.Today;
            var random = new Random();

            // Crear citas distribuidas en diferentes fechas para simular actividad real
            var dates = new[]
            {
                today.AddDays(-7), // Semana pasada
                today.AddDays(-5),
                today.AddDays(-3),
                today.AddDays(-1), // Ayer
                today,             // Hoy
                today.AddDays(1),  // Mañana
                today.AddDays(3),
                today.AddDays(7),  // Próxima semana
                today.AddDays(10),
                today.AddDays(14)
            };

            var statuses = new[] { "Confirmed", "Pending", "Completed", "Cancelled", "NoShow" };
            var timeSlots = new[] { 9, 10, 11, 14, 15, 16, 17 };

            var customerUsers = users.Where(u => !u.IsAdmin && !u.IsEmployee).ToList();

            // Crear 30-40 citas distribuidas entre todos los negocios
            for (int i = 0; i < 35; i++)
            {
                var randomBusiness = businessProfiles[random.Next(businessProfiles.Count)];
                var businessServices = services.Where(s => s.CreatedByUserId == randomBusiness.AdminId).ToList();
                
                if (!businessServices.Any()) continue;

                var randomService = businessServices[random.Next(businessServices.Count)];
                var randomCustomer = customerUsers[random.Next(customerUsers.Count)];
                var randomDate = dates[random.Next(dates.Length)];
                var randomHour = timeSlots[random.Next(timeSlots.Length)];
                var appointmentDateTime = randomDate.AddHours(randomHour);

                // Determinar status basado en la fecha
                string status;
                if (appointmentDateTime < today.AddDays(-1))
                {
                    // Citas pasadas: principalmente completadas o no show
                    status = random.Next(100) < 85 ? "Completed" : "NoShow";
                }
                else if (appointmentDateTime < today)
                {
                    // Ayer: mix de completadas y canceladas
                    status = random.Next(100) < 70 ? "Completed" : "Cancelled";
                }
                else if (appointmentDateTime.Date == today)
                {
                    // Hoy: confirmadas o en progreso
                    status = "Confirmed";
                }
                else
                {
                    // Futuras: confirmadas o pendientes
                    status = random.Next(100) < 80 ? "Confirmed" : "Pending";
                }

                // Asignar empleado si el negocio tiene empleados
                var businessEmployees = employees.Where(e => e.BusinessId == randomBusiness.Id).ToList();
                var assignedEmployee = businessEmployees.Any() ? businessEmployees[random.Next(businessEmployees.Count)] : null;

                var appointment = new Appointment
                {
                    Id = Guid.NewGuid(),
                    UserId = randomCustomer.Id,
                    ServiceId = randomService.Id,
                    AppointmentDate = appointmentDateTime,
                    Status = status,
                    AssignedEmployeeId = assignedEmployee?.Id,
                    Notes = GenerateAppointmentNotes(randomService.Name, status),
                    EmployeeNotes = assignedEmployee != null ? GenerateEmployeeNotes(status) : null,
                    CustomerPreferredEmployee = assignedEmployee?.FullName,
                    CreatedAt = appointmentDateTime.AddDays(-random.Next(1, 7)),
                    UpdatedAt = DateTime.UtcNow
                };

                appointments.Add(appointment);
            }

            return Task.FromResult(appointments);
        }

        private List<Payment> CreateTestPayments(List<Appointment> appointments)
        {
            var payments = new List<Payment>();
            var random = new Random();
            var paymentMethods = new[] { "mercadopago", "stripe", "cash", "transfer" };

            // Crear pagos para citas completadas
            var completedAppointments = appointments.Where(a => a.Status == "Completed").ToList();

            foreach (var appointment in completedAppointments)
            {
                var amount = random.Next(50, 500); // Montos entre $50-500
                var paymentMethod = paymentMethods[random.Next(paymentMethods.Length)];

                var payment = new Payment
                {
                    Id = Guid.NewGuid(),
                    AppointmentId = appointment.Id,
                    CustomerId = appointment.UserId, // Asumiendo que UserId es el cliente
                    Amount = amount,
                    Currency = "USD",
                    PaymentMethod = paymentMethod,
                    PaymentType = "full_payment",
                    Status = "completed",
                    PaidAt = appointment.AppointmentDate.AddHours(random.Next(0, 2)),
                    ExternalPaymentId = $"TXN_{DateTime.Now.Ticks}_{random.Next(1000, 9999)}",
                    PaymentGatewayResponse = $"{{\"reference\": \"REF_{random.Next(100000, 999999)}\", \"status\": \"approved\"}}",
                    CreatedAt = appointment.AppointmentDate,
                    UpdatedAt = appointment.AppointmentDate
                };

                payments.Add(payment);
            }

            // Agregar algunos pagos pendientes o fallidos
            var confirmedAppointments = appointments.Where(a => a.Status == "Confirmed" && a.AppointmentDate > DateTime.Today).Take(5);
            foreach (var appointment in confirmedAppointments)
            {
                var amount = random.Next(50, 300);
                var payment = new Payment
                {
                    Id = Guid.NewGuid(),
                    AppointmentId = appointment.Id,
                    CustomerId = appointment.UserId,
                    Amount = amount,
                    Currency = "USD",
                    PaymentMethod = "mercadopago",
                    PaymentType = "advance_payment",
                    Status = random.Next(100) < 20 ? "failed" : "pending",
                    PaidAt = null,
                    ExternalPaymentId = null,
                    PaymentGatewayResponse = $"{{\"reference\": \"REF_{random.Next(100000, 999999)}\", \"status\": \"pending\"}}",
                    CreatedAt = DateTime.UtcNow.AddDays(-random.Next(1, 3)),
                    UpdatedAt = DateTime.UtcNow
                };

                payments.Add(payment);
            }

            return payments;
        }

        private string GenerateAppointmentNotes(string serviceName, string status)
        {
            var notes = new Dictionary<string, string[]>
            {
                ["Completed"] = new[]
                {
                    "Servicio completado satisfactoriamente",
                    "Cliente muy satisfecho con el resultado",
                    "Tratamiento aplicado según protocolo",
                    "Sesión completada sin inconvenientes",
                    "Excelente feedback del cliente"
                },
                ["Cancelled"] = new[]
                {
                    "Cliente canceló por conflicto de horarios",
                    "Cancelación por motivos personales",
                    "Reprogramación solicitada por el cliente",
                    "Cancelación de último momento",
                    "Cliente no pudo asistir por trabajo"
                },
                ["NoShow"] = new[]
                {
                    "Cliente no se presentó a la cita",
                    "No show sin notificación previa",
                    "Cliente no respondió llamadas de confirmación",
                    "Ausencia sin justificación"
                },
                ["Pending"] = new[]
                {
                    "Pendiente de confirmación del cliente",
                    "Esperando confirmación de horario",
                    "Cliente solicitó recordatorio",
                    "Pendiente de verificación de disponibilidad"
                },
                ["Confirmed"] = new[]
                {
                    "Cita confirmada por el cliente",
                    "Recordatorio enviado exitosamente",
                    "Cliente confirmó asistencia",
                    "Preparativos listos para la cita"
                }
            };

            var random = new Random();
            if (notes.ContainsKey(status))
            {
                var statusNotes = notes[status];
                return statusNotes[random.Next(statusNotes.Length)];
            }

            return $"Cita para {serviceName} - {status}";
        }

        private string GenerateEmployeeNotes(string status)
        {
            var employeeNotes = new Dictionary<string, string[]>
            {
                ["Completed"] = new[]
                {
                    "Servicio realizado según estándares de calidad",
                    "Cliente respondió bien al tratamiento",
                    "Recomendaciones de seguimiento dadas al cliente",
                    "Protocolo seguido correctamente",
                    "Cliente programó próxima sesión"
                },
                ["Confirmed"] = new[]
                {
                    "Materiales preparados para la sesión",
                    "Espacio de trabajo listo",
                    "Cliente tiene alergias - revisar protocolo",
                    "Primera visita - explicar procedimientos",
                    "Cliente regular - aplicar descuento"
                },
                ["Cancelled"] = new[]
                {
                    "Horario liberado para otros clientes",
                    "Materiales regresados al inventario",
                    "Cliente rescheduló para próxima semana"
                },
                ["NoShow"] = new[]
                {
                    "Tiempo de espera completado - horario liberado",
                    "Contactar al cliente para reagendar",
                    "Aplicar política de no-show según reglamento"
                }
            };

            var random = new Random();
            if (employeeNotes.ContainsKey(status))
            {
                var notes = employeeNotes[status];
                return notes[random.Next(notes.Length)];
            }

            return "Notas del empleado para seguimiento";
        }

        private List<NotificationTemplate> CreateAdminNotifications(List<BusinessProfile> businesses, List<User> users, List<User> employees, List<Appointment> appointments)
        {
            var notifications = new List<NotificationTemplate>();
            var random = new Random();

            foreach (var business in businesses)
            {
                // Notificaciones de citas para hoy
                var todayAppointments = appointments.Where(a => a.AppointmentDate.Date == DateTime.Today).Count();
                if (todayAppointments > 0)
                {
                    notifications.Add(new NotificationTemplate
                    {
                        Id = Guid.NewGuid(),
                        BusinessId = business.Id,
                        Subject = "Citas de Hoy",
                        Message = $"Tienes {todayAppointments} citas programadas para hoy en {business.BusinessName}",
                        Type = "appointment_reminder",
                        Channel = "email",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }

                // Notificaciones de pagos pendientes
                var pendingPayments = appointments.Where(a => a.Status == "Confirmed" && a.AppointmentDate > DateTime.Today).Count();
                if (pendingPayments > 0)
                {
                    notifications.Add(new NotificationTemplate
                    {
                        Id = Guid.NewGuid(),
                        BusinessId = business.Id,
                        Subject = "Pagos Pendientes",
                        Message = $"{pendingPayments} pagos pendientes de confirmación en {business.BusinessName}",
                        Type = "payment_pending",
                        Channel = "email",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddHours(-2),
                        UpdatedAt = DateTime.UtcNow.AddHours(-2)
                    });
                }

                // Notificaciones de nuevos empleados
                var businessEmployees = employees.Where(e => e.BusinessId == business.Id).ToList();
                if (businessEmployees.Any())
                {
                    notifications.Add(new NotificationTemplate
                    {
                        Id = Guid.NewGuid(),
                        BusinessId = business.Id,
                        Subject = "Personal Activo",
                        Message = $"{businessEmployees.Count} empleados activos en {business.BusinessName}. Revisa su rendimiento mensual.",
                        Type = "employee_update",
                        Channel = "email",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-1),
                        UpdatedAt = DateTime.UtcNow.AddDays(-1)
                    });
                }

                // Notificaciones de ingresos
                var monthlyRevenue = random.Next(5000, 25000);
                notifications.Add(new NotificationTemplate
                {
                    Id = Guid.NewGuid(),
                    BusinessId = business.Id,
                    Subject = "Reporte Mensual",
                    Message = $"Ingresos del mes: ${monthlyRevenue:N0}. Ver reporte detallado de {business.BusinessName}.",
                    Type = "financial_report",
                    Channel = "email",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-7),
                    UpdatedAt = DateTime.UtcNow.AddDays(-7)
                });

                // Notificaciones de citas canceladas
                var cancelledToday = appointments.Where(a => a.Status == "Cancelled" && a.UpdatedAt.Date == DateTime.Today).Count();
                if (cancelledToday > 0)
                {
                    notifications.Add(new NotificationTemplate
                    {
                        Id = Guid.NewGuid(),
                        BusinessId = business.Id,
                        Subject = "Citas Canceladas",
                        Message = $"{cancelledToday} citas canceladas hoy en {business.BusinessName}. Considera contactar a los clientes.",
                        Type = "appointment_cancelled",
                        Channel = "email",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddHours(-3),
                        UpdatedAt = DateTime.UtcNow.AddHours(-3)
                    });
                }
            }

            // Notificaciones generales del sistema
            var firstBusiness = businesses.FirstOrDefault();
            if (firstBusiness != null)
            {
                notifications.AddRange(new[]
                {
                    new NotificationTemplate
                    {
                        Id = Guid.NewGuid(),
                        BusinessId = firstBusiness.Id,
                        Subject = "Bienvenido al Panel Administrativo",
                        Message = "¡Datos de prueba cargados exitosamente! Explora todas las funcionalidades disponibles.",
                        Type = "system_welcome",
                        Channel = "email",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new NotificationTemplate
                    {
                        Id = Guid.NewGuid(),
                        BusinessId = firstBusiness.Id,
                        Subject = "Sistema Actualizado",
                        Message = "El sistema de empleados ha sido activado. Ahora puedes gestionar tu personal completo.",
                        Type = "system_update",
                        Channel = "email",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddHours(-6),
                        UpdatedAt = DateTime.UtcNow.AddHours(-6)
                    },
                    new NotificationTemplate
                    {
                        Id = Guid.NewGuid(),
                        BusinessId = firstBusiness.Id,
                        Subject = "Backup Completado",
                        Message = "Respaldo de datos completado exitosamente. Todos tus datos están seguros.",
                        Type = "system_backup",
                        Channel = "email",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-1),
                        UpdatedAt = DateTime.UtcNow.AddDays(-1)
                    }
                });
            }

            return notifications;
        }

        private List<CustomerProfile> CreateEnhancedCustomerProfiles(List<User> users, List<Appointment> appointments, List<BusinessProfile> businesses)
        {
            var customerProfiles = new List<CustomerProfile>();
            var random = new Random();
            
            var phoneNumbers = new[] { "+1-555-0198", "+1-555-0267", "+1-555-0334", "+1-555-0445" };
            var addresses = new[] 
            {
                "456 Oak Avenue, Downtown, DT 67890",
                "789 Pine Street, Midtown, MT 54321",
                "321 Elm Boulevard, Uptown, UT 98765",
                "654 Maple Lane, Suburbs, SB 13579"
            };
            
            var segments = new[] { "VIP", "Regular", "New", "Returning" };
            var contactMethods = new[] { "Email", "WhatsApp", "SMS" };
            var timeSlots = new[] { "morning", "afternoon", "evening", "morning,afternoon", "afternoon,evening" };

            var customerUsers = users.Where(u => !u.IsAdmin && !u.IsEmployee).ToList();

            // Si no hay negocios, no podemos crear perfiles de clientes
            if (!businesses.Any())
            {
                Console.WriteLine("⚠️ No hay negocios disponibles para crear perfiles de clientes.");
                return new List<CustomerProfile>();
            }

            for (int i = 0; i < customerUsers.Count; i++)
            {
                var user = customerUsers[i];
                var userAppointments = appointments.Where(a => a.UserId == user.Id).ToList();
                var completedAppointments = userAppointments.Where(a => a.Status == "Completed").Count();
                var cancelledAppointments = userAppointments.Where(a => a.Status == "Cancelled").Count();
                var noShowAppointments = userAppointments.Where(a => a.Status == "NoShow").Count();
                var totalSpent = completedAppointments * random.Next(75, 300);

                var (firstName, lastName) = GetNamesForUser(user.Email);

                var profile = new CustomerProfile
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    BusinessId = businesses[i % businesses.Count].Id, // Asignar a diferentes negocios
                    FirstName = firstName,
                    LastName = lastName,
                    DateOfBirth = DateTime.Today.AddYears(-random.Next(25, 65)).AddDays(-random.Next(1, 365)),
                    Phone = phoneNumbers[i % phoneNumbers.Length],
                    Address = addresses[i % addresses.Length],
                    Notes = GenerateCustomerNotes(completedAppointments),
                    PreferredContactMethod = contactMethods[random.Next(contactMethods.Length)],
                    AllowMarketing = random.Next(2) == 0,
                    PreferredTimeSlots = timeSlots[random.Next(timeSlots.Length)],
                    TotalAppointments = userAppointments.Count,
                    CompletedAppointments = completedAppointments,
                    CancelledAppointments = cancelledAppointments,
                    NoShowAppointments = noShowAppointments,
                    LastAppointmentDate = userAppointments.OrderByDescending(a => a.AppointmentDate).FirstOrDefault()?.AppointmentDate,
                    NextAppointmentDate = userAppointments.Where(a => a.AppointmentDate > DateTime.UtcNow).OrderBy(a => a.AppointmentDate).FirstOrDefault()?.AppointmentDate,
                    TotalSpent = totalSpent,
                    Status = "Active",
                    CustomerSegment = segments[i % segments.Length],
                    CreatedAt = DateTime.UtcNow.AddDays(-random.Next(30, 365)),
                    UpdatedAt = DateTime.UtcNow.AddDays(-random.Next(1, 30))
                };

                customerProfiles.Add(profile);
            }

            return customerProfiles;
        }

        private (string firstName, string lastName) GetNamesForUser(string email)
        {
            var nameMap = new Dictionary<string, (string, string)>
            {
                ["cliente@test.com"] = ("Juan Carlos", "Pérez"),
                ["maria.gonzalez@test.com"] = ("María", "González Rodríguez"), 
                ["carlos.rodriguez@test.com"] = ("Carlos", "Rodríguez López"),
                ["ana.martinez@test.com"] = ("Ana", "Martínez Silva")
            };

            return nameMap.ContainsKey(email) ? nameMap[email] : ("Cliente", "Ejemplo");
        }

        private string GenerateCustomerNotes(int completedAppointments)
        {
            if (completedAppointments == 0)
                return "Cliente nuevo - primera cita pendiente.";
            
            if (completedAppointments == 1)
                return "Cliente satisfecho con su primera experiencia.";
            
            if (completedAppointments < 5)
                return "Cliente regular, buen cumplimiento de citas.";
            
            return "Cliente VIP - excelente historial y fidelidad.";
        }
    }
}