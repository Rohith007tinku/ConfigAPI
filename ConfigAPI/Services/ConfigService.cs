using ConfigAPI.Data;
using ConfigAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;

namespace ConfigAPI.Services
{
    public class ConfigService
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _http;

        public ConfigService(AppDbContext context, HttpClient http)
        {
            _context = context;
            _http = http;
        }

        // 🔥 GET CONFIG (FINAL CORRECT LOGIC)
        public async Task<List<EntityResponse>> GetConfig(string entity)
        {
            // Step 1: Call Source APIs
            var defaultFields = await _http.GetFromJsonAsync<List<string>>(
                $"https://localhost:7227/api/defaultfields/{entity}");

            var customFields = await _http.GetFromJsonAsync<List<string>>(
                $"https://localhost:7227/api/customfields/{entity}");

            defaultFields ??= new List<string>();
            customFields ??= new List<string>();

            // Step 2: Merge fields with source tagging
            var source1 = defaultFields.Select(f => new { Name = f, Source = "Source1" });
            var source2 = customFields.Select(f => new { Name = f, Source = "Source2" });

            var allFields = source1.Concat(source2).ToList();

            // Step 3: Get DB configs
            var dbConfigs = await _context.FieldConfigs
                .Where(x => x.EntityName.ToLower() == entity.ToLower())
                .ToListAsync();

            // Step 4: Build final response (KEY LOGIC)
            var fields = allFields.Select(f =>
            {
                var db = dbConfigs.FirstOrDefault(x => x.FieldName == f.Name);

                return new FieldResponse
                {
                    Field = f.Name,
                    IsRequired = db != null ? db.IsRequired : false,
                    MaxLength = db != null ? db.MaxLength : 0,
                    Source = f.Source
                };
            }).ToList();

            return new List<EntityResponse>
            {
                new EntityResponse
                {
                    EntityName = entity,
                    Fields = fields
                }
            };
        }

        // 🔥 SAVE CONFIG (UPSERT)
        public async Task SaveConfig(List<EntityResponse> request)
        {
            foreach (var entity in request)
            {
                foreach (var field in entity.Fields)
                {
                    var existing = await _context.FieldConfigs.FirstOrDefaultAsync(x =>
                        x.EntityName == entity.EntityName &&
                        x.FieldName == field.Field);

                    if (existing != null)
                    {
                        // UPDATE
                        existing.IsRequired = field.IsRequired;
                        existing.MaxLength = field.MaxLength;
                        existing.Source = field.Source;
                    }
                    else
                    {
                        // INSERT
                        await _context.FieldConfigs.AddAsync(new FieldConfig
                        {
                            EntityName = entity.EntityName,
                            FieldName = field.Field,
                            IsRequired = field.IsRequired,
                            MaxLength = field.MaxLength,
                            Source = field.Source
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}