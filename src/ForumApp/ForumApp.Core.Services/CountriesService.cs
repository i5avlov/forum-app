using ForumApp.Core.Models.Countries;
using ForumApp.Core.Services.Contracts;
using ForumApp.Data;
using Microsoft.EntityFrameworkCore;

namespace ForumApp.Core.Services
{
    public class CountriesService : ICountriesService
    {
        private readonly ForumAppContext context;

        public CountriesService(ForumAppContext context)
        {
            this.context = context;
        } 

        public async Task<bool> ExistsByIdAsync(int countryId)
        {
            return await this.context.Countries
                .AnyAsync(c => c.Id == countryId); 
        }

        public async Task<IEnumerable<CountryViewModel>> GetAllAsync()
        {
            return await this.context.Countries
                .Select(c => new CountryViewModel()
                {
                    Id = c.Id, 
                    Name = c.Name 
                })
                .ToListAsync(); 
        }
    }
}
