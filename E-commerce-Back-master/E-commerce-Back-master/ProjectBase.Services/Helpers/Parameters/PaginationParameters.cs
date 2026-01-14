using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBase.Services.Helpers.Parameters
{
    public class PaginationParameters
    {
        private const int _maxSize = 100;
        private int _size = 10;

        public int Page { get; set; } = 1;

        public int Size
        {
            get => _size;
            set => _size = Math.Min(_maxSize, value);
        }
    }
}
