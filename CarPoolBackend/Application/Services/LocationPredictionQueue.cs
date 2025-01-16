using Carpool.Domain.DomainObjects;
using System.Collections.Concurrent;

namespace Carpool.Application.Services
{
    public class LocationPredictionQueue
    {
        private readonly ConcurrentQueue<LocationPrediction> _queue = new ConcurrentQueue<LocationPrediction>();

        public void Enqueue(LocationPrediction prediction)
        {
            _queue.Enqueue(prediction);
        }

        public bool IsEmpty()
        {
            return _queue.IsEmpty;
        }

        public IEnumerable<LocationPrediction> DequeueBatch(int batchSize)
        {
            var batch = new List<LocationPrediction>();
            for (int i = 0; i < batchSize; i++)
            {
                if (_queue.TryDequeue(out var prediction))
                {
                    batch.Add(prediction);
                }
                else
                {
                    break;
                }
            }
            return batch;
        }


    }
}
