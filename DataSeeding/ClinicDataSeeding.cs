using ClinicSystem.Contexts;
using ClinicSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ClinicSystem.DataSeeding
{
    public static class ClinicDataSeeding
    {
        public static async Task SeedAsync(ClinicDbContext dbContext,string folderPath ,CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.Clinics.AnyAsync())
                {
                    var clinics = LoadFromJsonFile<Clinic>(folderPath, "clinics.json");
                    dbContext.Clinics.AddRange(clinics);
                    if (dbContext.ChangeTracker.HasChanges())
                    {
                        await dbContext.SaveChangesAsync(ct);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
             
            }
        }
        private static List<T> LoadFromJsonFile<T>(string folderPath,string filerName)
        {
            var fullPath = Path.Combine(folderPath, filerName);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException();
            
            var data = File.ReadAllText(fullPath);
            var options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
        }
    }
}
