using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VendorManagement.Core.Entities;

namespace VendorManagement.Common.Utilities
{
    ///// <summary>
    ///// Generic search/filter helper ।
    ///// IQueryable query  filter ।
    ///// </summary>
    //public static class SearchHelper
    //{
    //    public static IQueryable<T> ApplySearch<T>(IQueryable<T> query, string keyword, params string[] searchFields)
    //    {
    //        if (string.IsNullOrWhiteSpace(keyword) || searchFields == null || searchFields.Length == 0)
    //            return query;

    //        keyword = keyword.ToLower();

    //        // Expression dynamically Make,  LINQ using
    //        return query.Where(item =>
    //            searchFields.Any(field =>
    //                (item.GetType().GetProperty(field)?.GetValue(item)?.ToString() ?? "")
    //                .ToLower().Contains(keyword)
    //            )
    //        );
    //    }
    //}

    public static class SearchHelper
    {
        /// <summary>
        /// Vendor টেবিলের ওপর keyword ভিত্তিক সার্চ ফিল্টার করে।
        /// </summary>
        /// <param name="query">IQueryable of Vendor</param>
        /// <param name="keyword">যা দিয়ে সার্চ হবে</param>
        /// <returns>Filtered IQueryable<Vendor></returns>
        public static IQueryable<Vendor> ApplySearch(this IQueryable<Vendor> query, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return query;

            keyword = keyword.Trim().ToLower();

            // ❌ কোনো null-propagating operator (?.) ব্যবহার করা হয়নি
            // ✅ EF Core compatible এবং null-safe কোড
            return query.Where(v =>
                (v.VendorName ?? "").ToLower().Contains(keyword) ||
                (v.VendorCode ?? "").ToLower().Contains(keyword) ||
                (v.VendorEmail ?? "").ToLower().Contains(keyword) ||
                (v.CountryName ?? "").ToLower().Contains(keyword)
            );
        }

        /// <summary>
        /// Status দ্বারা ফিল্টার করার জন্য Optional Extension।
        /// </summary>
        public static IQueryable<Vendor> ApplyStatusFilter(this IQueryable<Vendor> query, int? status)
        {
            if (status.HasValue)
            {
                query = query.Where(v => (int)v.Status == status.Value);
            }
            return query;
        }

        /// <summary>
        /// Date Range ফিল্টার প্রয়োগ করতে চাইলে Optional Extension।
        /// </summary>
        public static IQueryable<Vendor> ApplyDateRange(this IQueryable<Vendor> query, DateTime? startDate, DateTime? endDate)
        {
            if (startDate.HasValue)
                query = query.Where(v => v.CreatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(v => v.CreatedAt <= endDate.Value);

            return query;
        }
    }
}
