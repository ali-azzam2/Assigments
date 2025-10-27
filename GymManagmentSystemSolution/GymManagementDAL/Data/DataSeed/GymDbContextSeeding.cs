using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GymManagementDAL.Data.DataSeed
{
    public static class GymDbContextSeeding
    {
        public static bool SeedData(GymDbContext dbContext)
        {
            try
            {
                var hasPlans = dbContext.Plans.Any();
                var hasCategories = dbContext.Categories.Any();
                if (hasPlans && hasCategories) return false;

                if (!hasPlans)
                {
                    var Plans = LoadDataFromJsonFile<Plan>("plans.json");
                    dbContext.AddRange(Plans);
                }
                if (!hasCategories)
                {
                    var Categories = LoadDataFromJsonFile<Category>("categories.json");
                    dbContext.AddRange(Categories);
                }

                return dbContext.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Failed : {ex}");
                return false;
            }
        }

        public static List<T> LoadDataFromJsonFile<T>(string fileName)
        {
            //E:\DotnetProjecs\GymSystemMVC\GymManagmentSystemSolution\GymManagmentPL\wwwroot\Files\categories.json
            var filePath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\Files" ,fileName);
            // GetCurrentDirectory will 'Dinamically' Get The path till /E:\DotnetProjecs\GymSystemMVC\GymManagmentSystemSolution\GymManagmentPL

            if (!File.Exists(filePath)) throw new FileNotFoundException();

            string data = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true, // name of the fields 
            };
            
            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
           
        }
    }
}
