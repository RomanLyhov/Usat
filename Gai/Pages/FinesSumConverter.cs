using Gai.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Gai.Pages
{
    public class FinesSumConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ICollection<Fine> fines)
            {
                decimal totalSum = 0;
                foreach (var fine in fines)
                {
                    // Используем безопасное получение суммы штрафа
                    if (fine?.IdСтатьиNavigation?.МинимальнаяСуммаШтрафа != null)
                    {
                        totalSum += fine.IdСтатьиNavigation.МинимальнаяСуммаШтрафа;
                    }
                }
                return $"{totalSum:C}"; // Форматируем как денежную сумму
            }
            return "0 ₽";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
