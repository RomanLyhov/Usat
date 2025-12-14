using Gai.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Gai.Service
{
    public class DataService
    {
        private readonly ShtrafContext _context;

        public DataService()
        {
            _context = Service.DbService.Instance.Context;
        }

        // CRUD для водителей
        public async Task<List<Driver>> GetDriversAsync()
        {
            return await _context.Drivers
                .Include(d => d.Vehicles)
                .Include(d => d.Fines)
                .ThenInclude(f => f.IdСтатьиNavigation)
                .ToListAsync();
        }

        public async Task<Driver> GetDriverByIdAsync(int id)
        {
            return await _context.Drivers
                .Include(d => d.Vehicles)
                .Include(d => d.Fines)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task AddDriverAsync(Driver driver)
        {
            _context.Drivers.Add(driver);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateDriverAsync(Driver driver)
        {
            _context.Drivers.Update(driver);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteDriverAsync(int id)
        {
            var driver = await _context.Drivers.FindAsync(id);
            if (driver != null)
            {
                _context.Drivers.Remove(driver);
                await _context.SaveChangesAsync();
            }
        }

        // CRUD для ТС
        public async Task<List<Vehicle>> GetVehiclesAsync()
        {
            return await _context.Vehicles
                .Include(v => v.IdВладельцаNavigation)
                .Include(v => v.Fines)
                .ToListAsync();
        }

        public async Task<Vehicle> GetVehicleByIdAsync(int id)
        {
            return await _context.Vehicles
                .Include(v => v.IdВладельцаNavigation)
                .Include(v => v.Fines)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task AddVehicleAsync(Vehicle vehicle)
        {
            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateVehicleAsync(Vehicle vehicle)
        {
            _context.Vehicles.Update(vehicle);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteVehicleAsync(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle != null)
            {
                _context.Vehicles.Remove(vehicle);
                await _context.SaveChangesAsync();
            }
        }

        // CRUD для штрафов
        public async Task<List<Fine>> GetFinesAsync()
        {
            return await _context.Fines
                .Include(f => f.IdВодителяNavigation)
                .Include(f => f.IdТранспортногоСредстваNavigation)
                .Include(f => f.IdСтатьиNavigation)
                .Include(f => f.IdСотрудникаNavigation)
                .Include(f => f.Payments)
                .ToListAsync();
        }

        public async Task<Fine> GetFineByIdAsync(int id)
        {
            return await _context.Fines
                .Include(f => f.IdВодителяNavigation)
                .Include(f => f.IdТранспортногоСредстваNavigation)
                .Include(f => f.IdСтатьиNavigation)
                .Include(f => f.IdСотрудникаNavigation)
                .Include(f => f.Payments)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task AddFineAsync(Fine fine)
        {
            _context.Fines.Add(fine);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateFineAsync(Fine fine)
        {
            _context.Fines.Update(fine);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteFineAsync(int id)
        {
            var fine = await _context.Fines.FindAsync(id);
            if (fine != null)
            {
                _context.Fines.Remove(fine);
                await _context.SaveChangesAsync();
            }
        }

        // Оплата штрафа
        public async Task PayFineAsync(int fineId)
        {
            var fine = await _context.Fines.FindAsync(fineId);
            if (fine != null)
            {
                fine.СтатусОплаты = "оплачен";
                await _context.SaveChangesAsync();
            }
        }

        // Добавление платежа
        public async Task AddPaymentAsync(Payment payment)
        {
            _context.Payments.Add(payment);

            // Обновляем статус штрафа
            var fine = await _context.Fines.FindAsync(payment.IdШтрафа);
            if (fine != null)
            {
                fine.СтатусОплаты = "оплачен";
            }

            await _context.SaveChangesAsync();
        }

        // CRUD для статей
        public async Task<List<Article>> GetArticlesAsync()
        {
            return await _context.Articles.ToListAsync();
        }

        public async Task<Article> GetArticleByIdAsync(int id)
        {
            return await _context.Articles.FindAsync(id);
        }

        public async Task AddArticleAsync(Article article)
        {
            _context.Articles.Add(article);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateArticleAsync(Article article)
        {
            _context.Articles.Update(article);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteArticleAsync(int id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article != null)
            {
                _context.Articles.Remove(article);
                await _context.SaveChangesAsync();
            }
        }

        // CRUD для сотрудников
        public async Task<List<PoliceOfficer>> GetPoliceOfficersAsync()
        {
            return await _context.PoliceOfficers.ToListAsync();
        }

        public async Task<PoliceOfficer> GetPoliceOfficerByIdAsync(int id)
        {
            return await _context.PoliceOfficers.FindAsync(id);
        }

        public async Task AddPoliceOfficerAsync(PoliceOfficer officer)
        {
            _context.PoliceOfficers.Add(officer);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePoliceOfficerAsync(PoliceOfficer officer)
        {
            _context.PoliceOfficers.Update(officer);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePoliceOfficerAsync(int id)
        {
            var officer = await _context.PoliceOfficers.FindAsync(id);
            if (officer != null)
            {
                _context.PoliceOfficers.Remove(officer);
                await _context.SaveChangesAsync();
            }
        }

        // Статистика
        public async Task<(int total, int paid, int unpaid, decimal totalAmount)> GetFinesStatisticsAsync()
        {
            var fines = await _context.Fines
                .Include(f => f.IdСтатьиNavigation)
                .ToListAsync();

            var total = fines.Count;
            var paid = fines.Count(f => f.СтатусОплаты?.ToLower() == "оплачен");
            var unpaid = total - paid;
            var totalAmount = fines.Sum(f => f.IdСтатьиNavigation?.МинимальнаяСуммаШтрафа ?? 0);

            return (total, paid, unpaid, totalAmount);
        }

        // Поиск
        public async Task<List<Driver>> SearchDriversAsync(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return await GetDriversAsync();

            return await _context.Drivers
                .Where(d => d.Фио.Contains(searchText) ||
                           d.НомерВодительскогоУдостоверения.Contains(searchText))
                .Include(d => d.Vehicles)
                .Include(d => d.Fines)
                .ThenInclude(f => f.IdСтатьиNavigation)
                .ToListAsync();
        }

        public async Task<List<Vehicle>> SearchVehiclesAsync(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return await GetVehiclesAsync();

            return await _context.Vehicles
                .Where(v => v.ГосударственныйНомер.Contains(searchText) ||
                           v.Vin.Contains(searchText) ||
                           v.IdВладельцаNavigation.Фио.Contains(searchText))
                .Include(v => v.IdВладельцаNavigation)
                .Include(v => v.Fines)
                .ToListAsync();
        }

        public async Task<List<Fine>> SearchFinesAsync(string searchText, string status = null)
        {
            var query = _context.Fines
                .Include(f => f.IdВодителяNavigation)
                .Include(f => f.IdТранспортногоСредстваNavigation)
                .Include(f => f.IdСтатьиNavigation)
                .Include(f => f.IdСотрудникаNavigation)
                .Include(f => f.Payments)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(f =>
                    f.Уин.Contains(searchText) ||
                    f.IdВодителяNavigation.Фио.Contains(searchText) ||
                    f.IdТранспортногоСредстваNavigation.ГосударственныйНомер.Contains(searchText));
            }

            if (!string.IsNullOrWhiteSpace(status) && status != "Все")
            {
                query = query.Where(f => f.СтатусОплаты == status);
            }

            return await query.ToListAsync();
        }

        // Метод для получения контекста напрямую (если нужно)
        public ShtrafContext GetContext() => _context;
    }
}
