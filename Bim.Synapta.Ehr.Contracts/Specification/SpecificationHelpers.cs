using Microsoft.AspNetCore.Http;

namespace Bim.Synapta.Ehr.Contracts.Specifications
{
    public class SpecificationHelpers
    {
        public static List<(string Column, bool Asc)> ParseSort(string? sort)
        {
            var list = new List<(string, bool)>();
            if (string.IsNullOrEmpty(sort)) return list;
            var parts = sort.Split(',', StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in parts) list.Add(p.StartsWith("-") ? (p.Substring(1), false) : (p, true));
            return list;
        }

        //API controller, pass Request.Query.ToDictionary(kv => kv.Key, kv => kv.Value.ToString())
        public static List<(string Field, FilterOperator Operator, object Value)> ParseQueryFilters(Dictionary<string, string> query)
        {
            var list = new List<(string, FilterOperator, object)>();
            foreach (var kv in query)
            {
                var key = kv.Key.ToLower();
                if (key is "search" or "sort" or "page" or "pagesize") continue;
                var valueStr = kv.Value;
                if (string.IsNullOrEmpty(valueStr)) continue;

                FilterOperator op = FilterOperator.Equals;
                string field = kv.Key;

                if (key.EndsWith("*")) { op = FilterOperator.Contains; field = kv.Key.TrimEnd('*'); }
                else if (key.EndsWith("^")) { op = FilterOperator.StartsWith; field = kv.Key.TrimEnd('^'); }
                else if (key.EndsWith(">=")) { op = FilterOperator.GreaterThanOrEqual; field = kv.Key[..^2]; }
                else if (key.EndsWith(">")) { op = FilterOperator.GreaterThan; field = kv.Key[..^1]; }
                else if (key.EndsWith("<=")) { op = FilterOperator.LessThanOrEqual; field = kv.Key[..^2]; }
                else if (key.EndsWith("<")) { op = FilterOperator.LessThan; field = kv.Key[..^1]; }

                list.Add((field, op, valueStr));
            }
            return list;
        }
    }

    public static class QueryCollectionExtensions
    {
        public static dynamic ParseQueryParameters(this IQueryCollection query)
        {
            var queryDict = query.ToDictionary(kv => kv.Key, kv => kv.Value.ToString());

            return new
            {
                Search = queryDict.ContainsKey("search") ? queryDict["search"] : null,
                Sort = queryDict.ContainsKey("sort") ? SpecificationHelpers.ParseSort(queryDict["sort"]) : null,
                Page = queryDict.ContainsKey("page") && int.TryParse(queryDict["page"], out var page) ? page : 1,
                PageSize = queryDict.ContainsKey("pagesize") && int.TryParse(queryDict["pagesize"], out var pageSize) ? pageSize : 10,
                Filters = SpecificationHelpers.ParseQueryFilters(queryDict).Select(f => new Filter
                {
                    Field = f.Field,
                    Operator = f.Operator,
                    Value = f.Value
                }).ToList(),
                QueryDictionary = queryDict
            };
        }
    }
}
