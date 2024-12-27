namespace Domain.DomainObjects
{
    public class BaseDomainObject<T>
    {
        public T? Id { get; private set; }

        protected BaseDomainObject()
        {
            IsNew = true;
        }

        protected BaseDomainObject(T id)
        {
            Id = id;
            IsNew = false;
        }

        public bool IsNew { get; private set; }

        public void UpdateIdAfterDbInsert(T id)
        {
            if (IsNew)
            {
                Id = id;
                IsNew = false;
            }
        }
    }
}
