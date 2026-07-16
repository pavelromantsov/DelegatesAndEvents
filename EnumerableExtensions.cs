namespace DelegatesAndEvents
{
    public static class EnumerableExtensions
    {
        // Находит и возвращает элемент коллекции, для которого делегат
        // convertToNumber возвращает максимальное значение.>
        public static T? GetMax<T>(this IEnumerable<T> collection, Func<T, float> convertToNumber) where T : class
        {
            ArgumentNullException.ThrowIfNull(collection);
            ArgumentNullException.ThrowIfNull(convertToNumber);

            T? maxElement = null;
            float maxValue = float.MinValue;
            bool hasElements = false;

            foreach (var item in collection)
            {
                if (item == null) continue;

                float value = convertToNumber(item);
                if (!hasElements || value > maxValue)
                {
                    maxValue = value;
                    maxElement = item;
                }
                hasElements = true;
            }

            if (!hasElements)
                throw new InvalidOperationException("Коллекция пуста или содержит только null-элементы.");

            return maxElement;
        }
    }
}
