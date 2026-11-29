using Zentin.Payment.Common.Models;

namespace Zentin.Payment.Common.Response
{
    /// <summary>
    /// Paginated API response object
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ApiPageRes<T> : ApiRes
    {
        /// <summary>
        /// Business data
        /// </summary>
        public new PageBean<T> Data { get; set; }

        /// <summary>
        /// Business processing succeeded; wraps paginated data and returns only the necessary fields
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static ApiPageRes<T> Pages(PaginatedResult<T> data)
        {
            PageBean<T> innerPage = new PageBean<T>();
            innerPage.Records = data.Items; // record details
            innerPage.Total = data.TotalCount; // total count
            innerPage.Current = data.PageIndex; //current page number
            innerPage.HasNext = data.HasNextPage; // whether there is a next page

            ApiPageRes<T> result = new ApiPageRes<T>();
            result.Data = innerPage;
            result.Code = ApiCode.SUCCESS.GetCode();
            result.Msg = ApiCode.SUCCESS.GetMsg();

            return result;
        }
    }

    public class PageBean<T>
    {
        /// <summary>
        /// Data list
        /// </summary>
        public IList<T> Records { get; set; }

        /// <summary>
        /// Total count
        /// </summary>
        public long Total { get; set; }

        /// <summary>
        /// current page number
        /// </summary>
        public long Current { get; set; }

        /// <summary>
        /// Whether a next page exists; true: yes, false: no
        /// </summary>
        public bool HasNext { get; set; }
    }
}
