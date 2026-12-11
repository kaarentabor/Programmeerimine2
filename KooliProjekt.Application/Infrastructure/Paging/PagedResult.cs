using System;
using System.Collections.Generic;
using System.Linq;

namespace KooliProjekt.Application.Infrastructure.Paging
{
    public class PagedResult<T> : PagedResultBase
    {
        public IList<T> Results { get; set; }

        public PagedResult()
        {
            Results = new List<T>();
        }

        public PagedResult<TResult> Map<TResult>(Func<T, TResult> map)
        {
            return new PagedResult<TResult>
            {
                CurrentPage = CurrentPage,
                PageCount = PageCount,
                PageSize = PageSize,
                RowCount = RowCount,
                Results = Results.Select(map).ToList()
            };
        }
    }
}