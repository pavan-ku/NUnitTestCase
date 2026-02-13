using Naava.Common;

namespace Naava.Application.Helpers
{
    public sealed class FilterConditionHelper
    {
        private static FilterConditionHelper? instance;
        private static readonly object lockObject = new object();
        public static FilterConditionHelper GetInstance()
        {
            lock (lockObject)
            {
                if (instance == null)
                {
                    instance = new FilterConditionHelper();
                }
            }
            return instance;
        }
        private FilterConditionHelper()
        {

        }
        public FilterCondition GetFilterCondition(string propertyName, string value, string type = "e", int combination = 1, int pageSize = 10, int pageNumber = 0)
        {
            return GetFilterCondition(new string[] { propertyName }, new string[] { value }, new string[] { type }, new int[] { combination }, pageSize, pageNumber);
        }

        public FilterCondition GetFilterCondition(string[] propertyName, string[] value, string[]? type = null, int[]? combination = null, int pageSize = 10, int pageNumber = 0)
        {
            if (type == null)
            {
                type = new string[propertyName.Length];
                for (int i = 0; i < type.Length; i++)
                {
                    type[i] = "e";
                }
            }

            if (combination == null)
            {
                combination = new int[propertyName.Length];
                for (int i = 0; i < combination.Length; i++)
                {
                    combination[i] = 1;
                }
            }
            return CreateFilterCondition(propertyName, value, type, combination, pageSize, pageNumber);
        }


        private FilterCondition CreateFilterCondition(string[] propertyName, string[] value, string[] type, int[] combination, int pageSize, int pageNumber)
        {
            List<FilterModel> filterModelsList = new();
            for (int i = 0; i < propertyName.Length; i++)
            {
                filterModelsList.Add(new FilterModel
                {
                    Key = propertyName[i],
                    Value = value[i],
                    Combination = (FilterCombination)combination[i],
                    Type = type[i]
                });
            }
            FilterCondition filterCondition = new()
            {
                FilterModels = new List<FilterModel[]> { filterModelsList.ToArray() },
                PageNumber = pageNumber,
                PageSize = pageSize,
                Combination = new FilterCombination[] { FilterCombination.And },
            };
            return filterCondition;
        }

    }
}
