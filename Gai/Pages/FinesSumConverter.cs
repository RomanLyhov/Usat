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
            if (value is ICollection<Fine> fines && fines.Any())
            {
                // Суммируем СуммаШтрафа, а не минимальные суммы
                return fines.Sum(f => f.СуммаШтрафа).ToString("N2") + " руб.";
            }
            return "0,00 руб.";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

