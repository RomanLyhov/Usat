using Gai.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gai.Service
{
    public class DbService
    {
        private ShtrafContext? _context;
        public ShtrafContext Context => _context ??= new ShtrafContext();

        private static DbService? _instance;
        public static DbService Instance => _instance ??= new DbService();

        private DbService() { }
    }
}
