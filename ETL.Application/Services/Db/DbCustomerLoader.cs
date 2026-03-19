using ETL.Application.Interfaces;
using ETL.Application.Interfaces.Db;
using ETL.Core.Entities.Csv;
using ETL.Core.Interfaces.Db;
using Microsoft.EntityFrameworkCore;
using proceso_etl.Entities.Db.dim;
using proceso_etl.Service;


namespace ETL.Application.Services.Db
{
    public class DbCustomerLoader : IDbCustomerLoader
    {
        static string basePath = AppContext.BaseDirectory;
        static string inputPath = Path.Combine(basePath, "Data", "Input");
        private readonly IDbCountrytRepository _countryRepository;
        private readonly IDbCityRepository _cityRepository;
        private readonly IDbCustomerRepository _customerRepository;
        private readonly IDbPhoneRepository _phoneRepository;

        public DbCustomerLoader(IDbCountrytRepository countryRepository , IDbCityRepository cityRepository, IDbCustomerRepository customerRepository, IDbPhoneRepository phoneRepository)
        {
            _countryRepository=countryRepository;
            _cityRepository = cityRepository;
            _customerRepository= customerRepository;
            _phoneRepository = phoneRepository;



        }
        public async Task LoadAsync()
        {
            var customerCsvReader = new CsvExtractor<CustomerCsvModel>();
            var customerCsvs = await customerCsvReader
                .ExtractAsync(Path.Combine(inputPath, "customers.csv"));

          

            var countriesCsv = customerCsvs
                .Select(p => p.Country.Trim())
                .Distinct()
                .ToList();

            var existingCountryNames = await _countryRepository.GetAllQuery()
                .Where(c => countriesCsv.Contains(c.CountryName))
                .Select(c => c.CountryName)
                .ToHashSetAsync();

            var newCountries = countriesCsv
                .Where(name => !existingCountryNames.Contains(name))
                .Select(name => new Country { CountryName = name })
                .ToList();

            if (newCountries.Any())
                await _countryRepository.InsertBulkAsync(newCountries);

            var countryDictionary = await _countryRepository.GetAllQuery()
                .Where(c => countriesCsv.Contains(c.CountryName))
                .ToDictionaryAsync(c => c.CountryName, c => c.CountryId);

            // =============================
            // 2️ PROCESAR CIUDADES
            // =============================

            var citiesCsv = customerCsvs
                .Select(p => new
                {
                    City = p.City.Trim(),
                    CountryId = countryDictionary[p.Country.Trim()]
                })
                .Distinct()
                .ToList();

            var cityKeys = citiesCsv
                .Select(x => $"{x.City}|{x.CountryId}")
                .ToList();

            var existingCityKeys = await _cityRepository.GetAllQuery()
                .Where(c => cityKeys.Contains(c.CityName + "|" + c.CountryId))
                .Select(c => c.CityName + "|" + c.CountryId)
                .ToHashSetAsync();

            var newCities = citiesCsv
                .Where(x => !existingCityKeys.Contains($"{x.City}|{x.CountryId}"))
                .Select(x => new City
                {
                    CityName = x.City,
                    CountryId = x.CountryId
                })
                .ToList();

            if (newCities.Any())
                await _cityRepository.InsertBulkAsync(newCities);

            var cityDictionary = await _cityRepository.GetAllQuery()
                .Where(c => cityKeys.Contains(c.CityName + "|" + c.CountryId))
                .ToDictionaryAsync(
                    c => (c.CityName, c.CountryId),
                    c => c.CityId
                );

            // =============================
            // 3️ PROCESAR CLIENTES
            // =============================

            var emailsCsv = customerCsvs
                .Select(c => c.Email.Trim())
                .Distinct()
                .ToList();

            var existingEmails = await _customerRepository.GetAllQuery()
                .Where(c => emailsCsv.Contains(c.Email))
                .Select(c => c.Email)
                .ToHashSetAsync();

            var clientes = customerCsvs
                .GroupBy(c => c.Email.Trim())
                .Select(g => g.First())
                .Where(p => !existingEmails.Contains(p.Email.Trim()))
                .Select(p => new Customer
                {
                    CustomerId = p.CustomerID,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    Email = p.Email.Trim(),
                    CityId = cityDictionary[
                        (
                            p.City.Trim(),
                            countryDictionary[p.Country.Trim()]
                        )
                    ]
                })
                .ToList();

            if (clientes.Any())
            {
                await _customerRepository.InsertBulkAsync(clientes, true);
               
            }

            // =============================
            // 4️ INSERTAR TELEFONOS
            // =============================

            var telefonos = customerCsvs
                .Where(p => !existingEmails.Contains(p.Email.Trim()))
                .Zip(clientes, (csv, cliente) => new Phone
                {
                    PhoneNumber = csv.Phone,
                    CustomerId = cliente.CustomerId
                })
                .ToList();

            if (telefonos.Any())
                await _phoneRepository.InsertBulkAsync(telefonos);

        }
    }
}
