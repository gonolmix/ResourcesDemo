using Microsoft.EntityFrameworkCore;

namespace Company.Resources.Web.Models
{
    public class PaginatedList<T> : List<T>
    {
        public int PageIndex { get; private set; }
        public int TotalPages { get; private set; }
        public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
        {
            PageIndex = pageIndex;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            AddRange(items);
        }
        public static PaginatedList<T> Create(List<T> source, int pageIndex, int pageSize)
        {
            var count = source.Count;
            var items = source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            return new PaginatedList<T>(items, count, pageIndex, pageSize);
        }
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;
        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int
       pageSize)
        {
            var count = await source.CountAsync();
            var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PaginatedList<T>(items, count, pageIndex, pageSize);
        }
        public List<int> GetPageNumbers(int maxPages = 5)
        {
            var pages = new List<int>();

            if (TotalPages <= maxPages)
            {
                for (int i = 1; i <= TotalPages; i++)
                    pages.Add(i);

                return pages;
            }

            int start = Math.Max(1, PageIndex - 2);
            int end = Math.Min(TotalPages, PageIndex + 2);

            if (start > 1)
                pages.Add(1);

            if (start > 2)
                pages.Add(-1); 

            for (int i = start; i <= end; i++)
                pages.Add(i);

            if (end < TotalPages - 1)
                pages.Add(-1); 

            if (end < TotalPages)
                pages.Add(TotalPages);

            return pages;
        }

    }

}
