using Carpool.Application.Interfaces.Services;
using IdGen;

namespace Carpool.Infrastructure.Services
{
    public class BigIntIdGenerator : IBigIntIdGenerator
    {
        private readonly IdGenerator _idGenerator;

        public BigIntIdGenerator(IdGenerator idGenerator)
        {
            _idGenerator = idGenerator;
        }
        public long CreateId()
        {
            return _idGenerator.CreateId();
        }
    }
}
