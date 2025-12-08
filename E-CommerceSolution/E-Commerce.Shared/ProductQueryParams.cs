using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared
{
    public class ProductQueryParams
    {
        public int? TypeId { get; set; }
        public int? BrandId { get; set; }
        public string? Search {  get; set; }
        public ProductSortingOptions Sort { get; set; }

        private int pageIndex = 1;
        public int PageIndex
        {
            get { return pageIndex; }
            set
            {
                pageIndex = (value <= 0 ? 1 : value);
            }
        }
        private const int DefaultPageSize = 5;
        private const int MaxPageSize = 10;
        private int pageSize = DefaultPageSize;

        public int PageSize
        {
            get { return pageSize; }
            set {
                pageSize = value <= 0 ? DefaultPageSize : Math.Min(MaxPageSize, value);
            }
        }
    }
}
