using ForumApp.Core.Models.Countries;

namespace ForumApp.Core.Services.Contracts
{
    public interface ICountriesService
    {
        Task<IEnumerable<CountryViewModel>> GetAllAsync();

        Task<bool> ExistsByIdAsync(int countryId); 
    }
}
