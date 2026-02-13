using System.ComponentModel;

namespace Naava.Common
{
    public class FilterModel
    {
        public string? Key { get; set; }
        public string? Value { get; set; }
        public string Type { get; set; }
        public FilterCombination Combination { get; set; }
    }
    public class FilterCondition
    {
        [DefaultValue(null)]
        public List<FilterModel[]>? FilterModels { get; set; }

        public FilterCombination[]? Combination { get; set; }
        [DefaultValue(10)]
        public int PageSize { get; set; } = 10;  //default value 10
        [DefaultValue(0)]
        public int PageNumber { get; set; } = 0; //default value 1
        [DefaultValue("none")]
        public string SortField { get; set; } = string.Empty; //default none
        [DefaultValue(1)]
        public int SortOrder { get; set; } = 1; //default 1 or -1


    }




}
