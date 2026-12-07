using System.Collections.Generic;

namespace MOP.Common.Interfaces
{
internal interface IManager<T>
{
	int Count { get; }

	List<T> GetAll { get; }

	int EnabledCount { get; }

	T Add(T obj);

	void Remove(T obj);

	void RemoveAt(int index);
}
}
