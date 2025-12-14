using Gai.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gai.ViewModels
{
    public  class DriverViewModel : BaseViewModel
    {
        private Driver _driver;

        public DriverViewModel(Driver driver)
        {
            _driver = driver;
        }

        public int Id => _driver.Id;

        public string Фио
        {
            get => _driver.Фио;
            set
            {
                _driver.Фио = value;
                OnPropertyChanged(nameof(Фио));
            }
        }

        public string НомерВодительскогоУдостоверения
        {
            get => _driver.НомерВодительскогоУдостоверения;
            set
            {
                _driver.НомерВодительскогоУдостоверения = value;
                OnPropertyChanged(nameof(НомерВодительскогоУдостоверения));
            }
        }

        public string? Адрес
        {
            get => _driver.Адрес;
            set
            {
                _driver.Адрес = value;
                OnPropertyChanged(nameof(Адрес));
            }
        }

        public string? Телефон
        {
            get => _driver.Телефон;
            set
            {
                _driver.Телефон = value;
                OnPropertyChanged(nameof(Телефон));
            }
        }

        public DateTime? ДатаРождения => _driver.ДатаРождения;
        public DateTime? ДатаВыдачиПрав => _driver.ДатаВыдачиПрав;
        public DateTime? ДатаОкончанияПрав => _driver.ДатаОкончанияПрав;
        public string? КатегорииПрав => _driver.КатегорииПрав;
        public string? Статус => _driver.Статус;

        public List<Fine> Fines => _driver.Fines?.ToList() ?? new List<Fine>();
        public List<Vehicle> Vehicles => _driver.Vehicles?.ToList() ?? new List<Vehicle>();

        public Driver GetDriver() => _driver;
    }
}
